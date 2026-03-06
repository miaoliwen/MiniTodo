[Version]
Class=IEXPRESS
SEDVersion=3
[Options]
PackagePurpose=InstallApp
ShowInstallProgramWindow=1
HideExtractAnimation=0
UseLongFileName=1
InsideCompressed=0
CAB_FixedSize=0
CAB_ResvCodeSigning=0
RebootMode=N
InstallPrompt=%InstallPrompt%
DisplayLicense=%DisplayLicense%
FinishMessage=%FinishMessage%
TargetName=%TargetName%
FriendlyName=%FriendlyName%
AppLaunched=%AppLaunched%
PostInstallCmd=%PostInstallCmd%
AdminQuietInstCmd=%AdminQuietInstCmd%
UserQuietInstCmd=%UserQuietInstCmd%
SourceFiles=SourceFiles
[Strings]
InstallPrompt=即将为当前用户安装 MiniTodo。安装位置为 %%LOCALAPPDATA%%\MiniTodo，是否继续？
DisplayLicense=
FinishMessage=MiniTodo 安装完成。已创建桌面快捷方式和开始菜单入口。
TargetName=C:\Users\ROG\Documents\Playground\MiniTodo\dist\MiniTodo-Setup.exe
FriendlyName=MiniTodo 安装向导
AppLaunched=cmd.exe /d /s /c ""install.cmd""
PostInstallCmd=<None>
AdminQuietInstCmd=cmd.exe /d /s /c ""install.cmd""
UserQuietInstCmd=cmd.exe /d /s /c ""install.cmd""
FILE0="MiniTodo.exe"
FILE1="install.cmd"
FILE2="uninstall.cmd"
[SourceFiles]
SourceFiles0=C:\Users\ROG\Documents\Playground\MiniTodo\installer\
[SourceFiles0]
%FILE0%=
%FILE1%=
%FILE2%=