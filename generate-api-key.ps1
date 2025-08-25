# Generate a secure API key for the backend
# Run this script to generate a new API key

# Generate a secure random API key
$apiKey = -join ((48..57) + (97..122) | Get-Random -Count 64 | ForEach-Object {[char]$_})

Write-Host "Generated API Key:"
Write-Host $apiKey
Write-Host ""
Write-Host "Add this to your backend/appsettings.json:"
Write-Host "`"ApiKeyValue`": `"$apiKey`""
Write-Host ""
Write-Host "And to your frontend .env file:"
Write-Host "VITE_BACKEND_API_KEY=$apiKey"
