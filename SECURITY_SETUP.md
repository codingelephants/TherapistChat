# Security Setup Guide

This guide will help you secure your ChatGPT API key and prevent unauthorized access to your backend.

## Overview

The new security system implements:
1. **Domain Restrictions**: Only allowed domains can access the API
2. **API Key Authorization**: Frontend must provide a valid API key to access backend endpoints
3. **Secure API Key Handling**: ChatGPT API key is never exposed to the frontend
4. **Configurable Security**: Easy to add/remove allowed domains

## Backend Configuration

### 1. Update appsettings.json

Edit `backend/appsettings.json` and set a secure API key:

```json
{
  "Security": {
    "AllowedDomains": [
      "http://localhost:5173",
      "http://localhost:5174", 
      "http://localhost:5175",
      "https://psycho.codingelephants.com"
    ],
    "ApiKeyHeaderName": "X-API-Key",
    "ApiKeyValue": "your-secure-api-key-here"
  }
}
```

**Important**: Replace `"your-secure-api-key-here"` with a strong, unique API key.

### 2. Add New Domains

To allow additional frontend domains, add them to the `AllowedDomains` array:

```json
"AllowedDomains": [
  "http://localhost:5173",
  "https://yourdomain.com",
  "https://app.yourdomain.com"
]
```

## Frontend Configuration

### 1. Create Environment File

Create a `.env` file in the `frontend/` directory:

```bash
# Backend API Configuration
VITE_BACKEND_API_KEY=your-secure-api-key-here
```

**Important**: The `VITE_BACKEND_API_KEY` value must match the `ApiKeyValue` in your backend `appsettings.json`.

### 2. Environment Variables for Production

For production deployment, set the environment variable:

```bash
VITE_BACKEND_API_KEY=your-secure-api-key-here
```

## Security Features

### 1. Domain Restrictions (CORS)

- Only domains listed in `AllowedDomains` can access the API
- Requests from unauthorized domains will be blocked
- Easy to manage through `appsettings.json`

### 2. API Key Authorization

- All API endpoints require the `X-API-Key` header
- Frontend must provide the correct API key
- Unauthorized requests return 401 Unauthorized

### 3. Secure API Key Handling

- ChatGPT API key is stored only on the backend
- Frontend never sees or handles the ChatGPT API key directly
- All ChatGPT API calls are proxied through the backend

## API Endpoints

### Protected Endpoints

All endpoints now require the `X-API-Key` header:

- `GET /api/config` - Get configuration (prompt only, no API key)
- `POST /api/chat/completions` - Chat completions (proxied to OpenAI)
- `POST /api/chat/transcriptions` - Audio transcription (proxied to OpenAI)

### Request Headers

All requests must include:

```
X-API-Key: your-secure-api-key-here
```

## Testing

### 1. Test with Postman

Requests without the API key will fail:

```
GET https://psychoapi.codingelephants.com/api/config
// Returns 401 Unauthorized
```

Requests with the API key will succeed:

```
GET https://psychoapi.codingelephants.com/api/config
X-API-Key: your-secure-api-key-here
// Returns 200 OK with configuration
```

### 2. Test Domain Restrictions

Requests from unauthorized domains will be blocked by CORS.

## Deployment Checklist

- [ ] Set secure `ApiKeyValue` in `backend/appsettings.json`
- [ ] Set matching `VITE_BACKEND_API_KEY` in frontend environment
- [ ] Add all production domains to `AllowedDomains`
- [ ] Test API key authorization
- [ ] Test domain restrictions
- [ ] Verify ChatGPT API calls work through backend proxy

## Security Best Practices

1. **Use Strong API Keys**: Generate a strong, random API key
2. **Rotate Keys Regularly**: Change the API key periodically
3. **Monitor Access**: Log and monitor API access
4. **HTTPS Only**: Ensure all production traffic uses HTTPS
5. **Environment Variables**: Use environment variables for sensitive data in production

## Troubleshooting

### 401 Unauthorized Errors
- Check that the API key in frontend matches backend
- Verify the `X-API-Key` header is being sent
- Ensure the API key is not empty

### CORS Errors
- Verify the domain is in `AllowedDomains`
- Check that the domain protocol (http/https) matches exactly
- Ensure no trailing slashes in domain configuration

### ChatGPT API Errors
- Verify the ChatGPT API key in `api-key.config` is valid
- Check that the backend can reach OpenAI API
- Review OpenAI API rate limits and quotas
