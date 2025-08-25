# .NET Backend Deployment Guide

## Overview
This guide covers deploying the .NET backend for the CBT Therapist Chat application.

## Prerequisites
- .NET 8.0 SDK installed
- Node.js for building React frontend
- Your OpenAI API key

## Local Development

### Quick Start
```bash
# Build and run everything
run.bat

# Or manually:
npm run build
mkdir wwwroot
xcopy dist\* wwwroot\ /s /e /y
dotnet build
dotnet run
```

### Development Server
- **URL**: http://localhost:5000
- **API Endpoint**: http://localhost:5000/api/config

## Production Build

### Option 1: PowerShell Script
```powershell
.\build-production.ps1
```

### Option 2: Manual Steps
```bash
# 1. Build React app
npm run build

# 2. Copy to wwwroot
mkdir wwwroot
xcopy dist\* wwwroot\ /s /e /y

# 3. Build .NET in Release mode
dotnet build --configuration Release

# 4. Publish for production
dotnet publish --configuration Release --output ./publish
```

## Deployment Options

### 1. Self-Hosted (Windows/Linux)
```bash
# Copy published files to server
dotnet ./publish/TherapistChatAPI.dll
```

### 2. Docker Deployment
```bash
# Build Docker image
docker build -t therapist-chat-api .

# Run container
docker run -p 80:80 -p 443:443 therapist-chat-api
```

### 3. Azure App Service
```bash
# Deploy to Azure
az webapp up --name your-app-name --resource-group your-rg
```

### 4. IIS (Windows)
1. Copy published files to IIS directory
2. Configure application pool for .NET Core
3. Set up reverse proxy if needed

## Configuration

### API Key Setup
1. Create `api-key.config` file in root directory
2. Add your OpenAI API key (one line, no quotes)
3. Ensure file is not exposed to web

### Environment Variables
```bash
# Set production environment
set ASPNETCORE_ENVIRONMENT=Production

# Set custom port (optional)
set ASPNETCORE_URLS=http://localhost:8080
```

### CORS Configuration
Update `Program.cs` to allow your domain:
```csharp
policy.WithOrigins("https://yourdomain.com")
```

## Security Considerations

### ✅ Secure Practices
- API key file not in public directory
- HTTPS enabled in production
- CORS properly configured
- Error messages don't expose sensitive data

### 🔒 Additional Security
- Add authentication to API endpoints
- Use Azure Key Vault for API keys
- Implement rate limiting
- Add request logging

## Monitoring & Logging

### Application Logs
```bash
# View logs
dotnet run --environment Production

# Or check Windows Event Logs
```

### Health Checks
Add health check endpoint:
```csharp
app.MapHealthChecks("/health");
```

## Troubleshooting

### Common Issues
1. **Port already in use**: Change port in `appsettings.json`
2. **CORS errors**: Update origins in `Program.cs`
3. **API key not found**: Check `api-key.config` file path
4. **Build errors**: Ensure .NET 8.0 SDK is installed

### Debug Mode
```bash
# Run in debug mode
dotnet run --environment Development
```

## Performance Optimization

### Production Settings
- Use Release configuration
- Enable compression
- Configure caching headers
- Use CDN for static files

### Scaling
- Load balancer for multiple instances
- Database for session storage
- Redis for caching
- CDN for global distribution
