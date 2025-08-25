@echo off
echo Building React app...
npm run build

echo Copying React build to wwwroot...
if exist wwwroot rmdir /s /q wwwroot
mkdir wwwroot
xcopy dist\* wwwroot\ /s /e /y

echo Building and running .NET app...
dotnet build
dotnet run
