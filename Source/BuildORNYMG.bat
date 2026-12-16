dotnet build ORTS.sln -t:Rebuild -p:Configuration=Release -p:Platform="x86"
cd ..\Program
DEL Runactivity32.*
REN Runactivity.exe Runactivity32.exe"
REN Runactivity.pdb "Runactivity32.pdb"
REN Runactivity.exe.config "Runactivity32.exe.config"
cd ..\Source
dotnet build ORTS.sln -t:Rebuild -p:Configuration=Release -p:Platform="Any CPU"
cd Locales
Net6-Update-DLL
IF "%~1"=="" PAUSE