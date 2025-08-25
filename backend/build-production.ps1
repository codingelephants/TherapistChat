# Production Build Script for .NET Backend

Write-Host "=== Building Production Backend ===" -ForegroundColor Green

# Build React app
Write-Host "1. Building React app..." -ForegroundColor Yellow
npm run build

# Copy React build to wwwroot
Write-Host "2. Copying React build to wwwroot..." -ForegroundColor Yellow
if (Test-Path "wwwroot") {
    Remove-Item "wwwroot" -Recurse -Force
}
New-Item -ItemType Directory -Name "wwwroot"
Copy-Item "dist\*" "wwwroot\" -Recurse

# Build .NET app in Release mode
Write-Host "3. Building .NET app (Release mode)..." -ForegroundColor Yellow
dotnet build --configuration Release

# Publish .NET app
Write-Host "4. Publishing .NET app..." -ForegroundColor Yellow
dotnet publish --configuration Release --output ./publish

Write-Host "=== Production Build Complete ===" -ForegroundColor Green
Write-Host "Published files are in: ./publish" -ForegroundColor Cyan
Write-Host "To run: dotnet ./publish/TherapistChatAPI.dll" -ForegroundColor Cyan
