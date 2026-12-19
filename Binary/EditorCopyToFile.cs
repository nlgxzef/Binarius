using Binary.Prompt;
using Binary.Properties;

using CoreExtensions.Management;

using Endscript.Core;

using Nikki.Reflection.Abstract;
using Nikki.Reflection.Enum;
using Nikki.Reflection.Interface;
using Nikki.Utils;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Binary
{
    /// <summary>
    /// Copy to File: copies a node to another open file of the same game. A launcher's files all qualify; loose files
    /// do when they are of the same game, and a file of another build gets the node in its own build's layout.
    /// </summary>
    public partial class Editor
    {
        private ToolStripMenuItem _copyToFileItem;

        private void InitializeCopyToFile()
        {
            this._copyToFileItem = new ToolStripMenuItem("Copy to File") { Enabled = false };

            var index = this.EditorContextMenu.Items.IndexOf(this.copyNodeToolStripMenuItem);
            this.EditorContextMenu.Items.Insert(index + 1, this._copyToFileItem);
            this.EditorContextMenu.Opening += this.EditorContextMenu_OpeningCopyToFile;
        }

        // Lists the files the selected node can be copied to
        private void EditorContextMenu_OpeningCopyToFile(object sender, System.ComponentModel.CancelEventArgs e)
        {
            this._copyToFileItem.DropDownItems.Clear();
            this._copyToFileItem.Visible = Configurations.Default.ExperimentalCopyToFile; // experimental
            if (!Configurations.Default.ExperimentalCopyToFile) return;

            this._copyToFileItem.BackColor = this.copyNodeToolStripMenuItem.BackColor;
            this._copyToFileItem.ForeColor = this.copyNodeToolStripMenuItem.ForeColor;
            this._copyToFileItem.DropDown.BackColor = this.copyNodeToolStripMenuItem.BackColor; // the list of files is a menu of its own
            this._copyToFileItem.DropDown.ForeColor = this.copyNodeToolStripMenuItem.ForeColor;

            var node = this.EditorTreeView.SelectedNode;
            var targets = node?.Level == 2 ? this.GetCopyTargets(node.Parent.Parent.Text, node.Parent.Text) : new List<SynchronizedDatabase>();

            foreach (var target in targets)
            {
                var item = new ToolStripMenuItem(this.DescribeCopyTarget(target).Replace("&", "&&"))
                {
                    BackColor = this.copyNodeToolStripMenuItem.BackColor,
                    ForeColor = this.copyNodeToolStripMenuItem.ForeColor,
                    ToolTipText = target.FullPath,
                };

                item.Click += (_, _) => this.CopyNodeToFile(node, target);
                this._copyToFileItem.DropDownItems.Add(item);
            }

            this._copyToFileItem.Enabled = targets.Count > 0;
        }

        // The other open files of the same game whose manager can take the node
        private List<SynchronizedDatabase> GetCopyTargets(string filename, string mname)
        {
            var source = this.Profile?.Find(_ => _.Filename == filename);
            if (source?.Database.GetManager(mname) is null) return new List<SynchronizedDatabase>();

            return this.Profile.Where(_ => _ != source && _.Database.GameINT == source.Database.GameINT &&
                _.Database.GetManager(mname) is IManager manager && !manager.IsReadOnly).ToList();
        }

        // Loose files by the end of their paths, as the tree shows them, with the build when the files are of several
        private string DescribeCopyTarget(SynchronizedDatabase target)
        {
            if (this.LooseFiles is null) return target.Filename;

            var paths = this.Profile.Select(_ => _.Filename).ToList();
            var name = GetShortName(target.Filename, paths);
            var builds = this.Profile.Where(_ => _.Database.GameINT == target.Database.GameINT).Select(_ => BuildOf(_)).Distinct().Count();

            return builds > 1 ? $"{name} ({BuildOf(target)})" : name;
        }

        private static string BuildOf(SynchronizedDatabase sdb) =>
            String.IsNullOrWhiteSpace(sdb.Build) ? Nikki.Core.GameBuilds.Default(sdb.Database.GameINT) : sdb.Build;

        private void CopyNodeToFile(TreeNode node, SynchronizedDatabase target)
        {
            var source = this.Profile.Find(_ => _.Filename == node.Parent.Parent.Text);
            var manager = source.Database.GetManager(node.Parent.Text);
            var to = target.Database.GetManager(manager.Name);
            var cname = node.Text;
            var name = cname;
            var type = SerializeType.Negate;

            // A file with none of the manager may be one the game doesn't read it from
            if (to.Count == 0 && !Configurations.Default.CopyToFileSkipEmptyWarning)
            {
                using var warning = new Choice("Copy to File", $"{this.DescribeCopyTarget(target)} has no nodes in {manager.Name}. " +
                    "The game may not read them from this file." + Environment.NewLine + Environment.NewLine + "Copy it anyway?",
                    new[] { "Copy", "Cancel" }, 0, 1, "Don't warn about this again", false);

                if (warning.ShowDialog(this) != DialogResult.OK || warning.Value != 0) return;

                if (warning.Checked)
                {
                    Configurations.Default.CopyToFileSkipEmptyWarning = true;
                    Configurations.Default.Save();
                }
            }

            if (to.FindIndex(cname) != -1)
            {
                // A new name needs a copy under that name in this file first, which only nodes Copy Node works on have
                var renames = this.copyNodeToolStripMenuItem.Enabled;
                var buttons = renames ? new[] { "Replace", "Copy with a new name", "Cancel" } : new[] { "Replace", "Cancel" };

                using var prompt = new Choice("Copy to File", $"{this.DescribeCopyTarget(target)} already has {cname} in {manager.Name}.",
                    buttons, 0, buttons.Length - 1);
                prompt.ShowDialog(this);

                if (prompt.Value == 0) type = SerializeType.Override;
                else if (renames && prompt.Value == 1)
                {
                    name = this.AskCopyName(manager, to, cname);
                    if (name is null) return;
                }
                else return;
            }

            try
            {
                byte[] data;
                var copied = name != cname;
                if (copied) manager.Clone(name, cname); // removed right after

                try
                {
                    using var stream = new MemoryStream();
                    using var bw = new BinaryWriter(stream);
                    manager.Export(name, bw, true, target.Build);
                    data = stream.ToArray();
                }
                finally
                {
                    if (copied) manager.Remove(name);
                }

                using var br = new EndiannessAwareBinaryReader(new MemoryStream(data));
                to.Import(type, br);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.GetLowestMessage(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var copy = to.FindIndex(name) is int index && index != -1 ? (to[index] as Collectable)?.CollectionName ?? name : name;
            this.MarkEdited(target.Filename);
            this.LoadTreeView(String.Join(this.EditorTreeView.PathSeparator, target.Filename, to.Name, copy));
            this.EditorStatusLabel.Text = $"Copied {cname} to {(this.LooseFiles is null ? target.Filename : target.FullPath)}" +
                (copy != cname ? $" as {copy}" : String.Empty) + (BuildOf(source) != BuildOf(target) ? $", converted to {BuildOf(target)}" : String.Empty);
        }

        // A name neither file has; null if cancelled
        private string AskCopyName(IManager manager, IManager to, string cname)
        {
            using var input = new Input("Enter name of the copy", _ => !String.IsNullOrWhiteSpace(_) && manager.FindIndex(_) == -1 && to.FindIndex(_) == -1,
                "A node with this name already exists in one of the files, or the name is empty.", cname);

            return input.ShowDialog(this) == DialogResult.OK ? input.Value : null;
        }
    }
}
