@echo off

:: 检查..\Bin\Database\目录是否存在，如果不存在，则使用md命令创建该目录
if not exist %~dp0..\SDCBin\Database\ (
	md %~dp0..\SDCBin\Database\
) 

:: 检查..\Bin\Database\MaxwellDatabase.db文件是否存在，如果不存在，则使用xcopy命令复制..\Ref\Database\目录中的所有文件到..\Bin\Database\目录中
xcopy /Y %~dp0..\Ref\Database\*.* %~dp0..\SDCBin\Database

:: 将Ref\package内的文件复制进对应的package包内
xcopy %~dp0..\Ref\packages %~dp0..\packages /E /I /Y /F

:: 将Ref文件夹内的项目配置文件复制至SDCBin下的配置文件路径内
echo 错误码：%errorlevel%

set SourceFolder=%~dp0..\Ref\Configuration
set DestinationFolder=%~dp0..\SDCBin\Configuration

echo 错误码：%errorlevel%

:: 使用 xcopy 复制文件夹内容
xcopy "%SourceFolder%" "%DestinationFolder%" /E /I /Y /F

echo 错误码：%errorlevel%

:: %~dp0 常用于引用与批处理文件同一目录或相对路径中的文件和目录
@echo on