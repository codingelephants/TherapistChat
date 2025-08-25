# Deployment Guide

## OpenAI API Key Configuration

This application requires an OpenAI API key to function. For security reasons, the API key should be configured server-side and not exposed in the frontend code.

### Option 1: .NET Secure Server Configuration (Recommended)

1. Edit the `api-key.config` file in the root directory and add your OpenAI API key:
```bash
# Edit api-key.config
your_actual_openai_api_key_here
```

2. Build and start the .NET server:
```bash
# Option A: Using the batch file (Windows)
run.bat

# Option B: Manual steps
npm run build
mkdir wwwroot
xcopy dist\* wwwroot\ /s /e /y
dotnet build
dotnet run
```

**Note**: This method is secure as the API key file is not exposed to the web and is only accessible through the .NET API endpoint.

### Option 2: Environment Variables (Recommended for Vite/React)

1. Create a `.env` file in the root directory:
```bash
REACT_APP_OPENAI_API_KEY=your_actual_openai_api_key_here
```

2. For production deployment, set the environment variable on your server:
   - **Vercel**: Add `REACT_APP_OPENAI_API_KEY` in the Environment Variables section
   - **Netlify**: Add `REACT_APP_OPENAI_API_KEY` in the Environment Variables section
   - **Railway**: Add `REACT_APP_OPENAI_API_KEY` in the Variables section
   - **Heroku**: Use `heroku config:set REACT_APP_OPENAI_API_KEY=your_key`

### Option 2: Server-Side Configuration

For better security, you can configure the API key server-side:

1. **Express.js Backend**: Set the API key in your server environment
2. **Next.js**: Use `NEXT_PUBLIC_OPENAI_API_KEY` or server-side API routes
3. **Custom Backend**: Inject the API key via `window.OPENAI_API_KEY` in your HTML template

### Option 3: Backend Proxy (Most Secure)

For maximum security, create a backend proxy that handles API calls:

1. Create a backend service (Node.js/Express, Python/Flask, etc.)
2. Store the API key securely on the server
3. Create API endpoints that proxy requests to OpenAI
4. Update the frontend to call your backend instead of OpenAI directly

### Security Notes

- Never commit API keys to version control
- Use environment variables for configuration
- Consider using a backend proxy for production applications
- Regularly rotate your API keys

### Local Development

1. Copy `env.example` to `.env`
2. Add your OpenAI API key to the `.env` file
3. Restart your development server

```bash
cp env.example .env
# Edit .env and add your API key
npm run dev
```

### Editing API Key After Deployment

#### If using Text File method:
1. Edit `public/api-key.txt` in your codebase
2. Redeploy your application

#### If using Environment Variables:
Follow the platform-specific instructions above to update the environment variable in your hosting platform's dashboard.

#### If using Backend Proxy:
Update the API key in your backend server configuration and restart the service.
