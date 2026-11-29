@echo off
setlocal EnableExtensions

rem Builds Binarius for x86 and x64 and copies each build into its own release folder.
rem
rem   MakeRelease.bat [release folder]
rem
rem The release folder holds "_Read Me.txt"; the builds go to its x86 and x64 subfolders, together with the read me and
rem DOCUMENTATION.md from the Endscript repository. DevIL.dll and ILU.dll are native libraries that each build takes from
rem ILWrapper: the 32-bit ones from ILWrapper\ILWrapper, the 64-bit ones from ILWrapper\ILWrapper\x64Libs.

set "REPO=%~dp0"
set "RELEASE=C:\nlgxzef Works\NFS Works\Binarius\Release"
if not "%~1"=="" set "RELEASE=%~1"
set "DOCS=%REPO%..\Endscript\DOCUMENTATION.md"

if not exist "%RELEASE%\_Read Me.txt" (
	echo "%RELEASE%\_Read Me.txt" was not found.
	rem goto :failed
)

if not exist "%DOCS%" (
	echo "%DOCS%" was not found.
	rem goto :failed
)

echo Building x86...
dotnet build "%REPO%Binary.sln" -c Release -v:q -nologo || goto :failed

echo Building x64...
dotnet build "%REPO%Binary.sln" -c Release -p:Platform=x64 -v:q -nologo || goto :failed

call :copy x86 "%REPO%Binary\bin\Release\net6.0-windows" || goto :failed
call :copy x64 "%REPO%Binary\bin\x64\Release\net6.0-windows" || goto :failed

echo.
echo Done: "%RELEASE%\x86" and "%RELEASE%\x64".
exit /b 0

:failed
echo.
echo The release was not made.
exit /b 1


rem Copies one build to its release folder: call :copy <arch> <build folder>
:copy
set "ARCH=%~1"
set "FROM=%~2"
set "TO=%RELEASE%\%ARCH%"
echo.
echo Copying the %ARCH% build to "%TO%"...

if not exist "%TO%" mkdir "%TO%" || exit /b 1

for %%F in (
	Binarius.exe Binarius.dll Binarius.dll.config Binarius.deps.json Binarius.runtimeconfig.json Binarius.pdb
	CoreExtensions.dll CoreExtensions.pdb
	Endscript.dll Endscript.pdb
	Footman.dll Footman.pdb
	ILWrapper.dll ILWrapper.pdb
	Nikki.dll Nikki.pdb
	SpeedReflect.asi
) do (
	copy /y "%FROM%\%%F" "%TO%\" >nul || (
		echo %%F is missing from "%FROM%".
		exit /b 1
	)
)

rem the native image libraries, from the build; a build without them keeps the ones already in the release folder
for %%F in (DevIL.dll ILU.dll) do (
	if exist "%FROM%\%%F" (
		copy /y "%FROM%\%%F" "%TO%\" >nul || exit /b 1
	) else (
		echo WARNING: the %ARCH% build has no %%F. For x64, put the 64-bit one in ILWrapper\ILWrapper\x64Libs and run this again.
	)
)

rem the folders the program reads; userkeys ships empty
robocopy "%FROM%\Themes" "%TO%\Themes" /MIR /NJH /NJS /NFL /NDL /NP >nul
if errorlevel 8 exit /b 1
robocopy "%FROM%\mainkeys" "%TO%\mainkeys" /MIR /NJH /NJS /NFL /NDL /NP >nul
if errorlevel 8 exit /b 1
if not exist "%TO%\userkeys" mkdir "%TO%\userkeys" || exit /b 1

copy /y "%DOCS%" "%TO%\" >nul || exit /b 1
copy /y "%RELEASE%\_Read Me.txt" "%TO%\" >nul || exit /b 1
copy /y "%RELEASE%\_Changelog.txt" "%TO%\" >nul || exit /b 1

rem replaced by Footman
if exist "%TO%\LZCompressLib.dll" del "%TO%\LZCompressLib.dll"

exit /b 0
