# Build the React app
Write-Host "Building React app..." -ForegroundColor Green
npm run build

# Copy React build to wwwroot
Write-Host "Copying React build to wwwroot..." -ForegroundColor Green
if (Test-Path "wwwroot") {
    Remove-Item "wwwroot" -Recurse -Force
}
New-Item -ItemType Directory -Name "wwwroot"
Copy-Item "dist\*" "wwwroot\" -Recurse

# Build and run .NET app
Write-Host "Building and running .NET app..." -ForegroundColor Green
dotnet build
dotnet run
