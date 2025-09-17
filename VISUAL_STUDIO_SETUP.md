# Visual Studio Setup Guide

This guide will help you set up the Therapist Chat application in Visual Studio IDE.

## Prerequisites

- Visual Studio 2022 (Community, Professional, or Enterprise)
- .NET 8 SDK
- Node.js 18+ 
- npm or yarn

## Setup Instructions

### 1. Open the Solution

1. Open Visual Studio 2022
2. Click "Open a project or solution"
3. Navigate to the project folder and select `TherapistChat.sln`
4. Click "Open"

### 2. Solution Structure

The solution contains:
- **TherapistChatAPI** (Backend) - ASP.NET Core Web API project
- **TherapistChatFrontend** (Frontend) - React project with .NET project wrapper
- **Solution Items** - Documentation and configuration files

### 3. Restore Dependencies

#### Backend Dependencies
1. Right-click on the `TherapistChatAPI` project
2. Select "Restore NuGet Packages"
3. Wait for packages to be restored

#### Frontend Dependencies
1. Open Terminal in Visual Studio (View → Terminal)
2. Navigate to frontend directory:
   ```bash
   cd frontend
   ```
3. Install npm packages:
   ```bash
   npm install --legacy-peer-deps
   ```

### 4. Database Setup

1. Open Package Manager Console (Tools → NuGet Package Manager → Package Manager Console)
2. Set the default project to `TherapistChatAPI`
3. Run the following commands:
   ```powershell
   Update-Database
   ```

### 5. Running the Application

#### Option 1: Use the Batch Scripts
- Double-click `start-dev.bat` (Windows) or run `start-dev.ps1` (PowerShell)
- This will start both backend and frontend automatically

#### Option 2: Run from Visual Studio

**Backend:**
1. Right-click on `TherapistChatAPI` project
2. Select "Set as Startup Project"
3. Press F5 or click "Start Debugging"

**Frontend:**
1. Open Terminal in Visual Studio
2. Navigate to frontend directory:
   ```bash
   cd frontend
   ```
3. Start the development server:
   ```bash
   npm run dev
   ```

#### Option 3: Use Multiple Startup Projects
1. Right-click on the solution in Solution Explorer
2. Select "Properties"
3. Go to "Multiple startup projects"
4. Set both projects to "Start"
5. Press F5 to start both projects

### 6. Access Points

Once running, you can access:
- **Main Chat Application**: http://localhost:5173
- **Admin CMS**: http://localhost:5173/admin
- **Backend API**: https://localhost:5001

### 7. Default Admin Credentials

- **Username**: admin
- **Password**: admin123

## Development Workflow

### Backend Development
- The backend uses Entity Framework Core with SQLite
- Database migrations are in the `Migrations` folder
- API controllers are in the `Controllers` folder
- Services follow clean architecture principles

### Frontend Development
- React application with modern hooks
- Components are in `src/CMS/components`
- Styling uses CSS custom properties for theming
- State management with React hooks

### Debugging
- Set breakpoints in both backend and frontend code
- Use Visual Studio's debugging tools
- Browser developer tools for frontend debugging

## Project Configuration

### Launch Settings
- Backend runs on ports 5000 (HTTP) and 5001 (HTTPS)
- Frontend runs on port 5173
- CORS is configured to allow frontend-backend communication

### Environment Variables
- Backend: Configured in `appsettings.json`
- Frontend: Uses Vite environment variables

## Troubleshooting

### Common Issues

1. **Port Already in Use**
   - Change ports in `launchSettings.json` (backend)
   - Change port in `vite.config.js` (frontend)

2. **Database Connection Issues**
   - Ensure SQLite database file is created
   - Run `Update-Database` in Package Manager Console

3. **Frontend Dependencies**
   - Delete `node_modules` folder
   - Run `npm install --legacy-peer-deps` again

4. **Build Errors**
   - Clean solution (Build → Clean Solution)
   - Rebuild solution (Build → Rebuild Solution)

### Performance Tips

1. **Backend Performance**
   - Use SQLite for development
   - Consider SQL Server for production

2. **Frontend Performance**
   - Use React DevTools for debugging
   - Monitor bundle size with Vite

## Deployment

### Backend Deployment
1. Right-click on `TherapistChatAPI` project
2. Select "Publish"
3. Choose deployment target (Azure, IIS, etc.)
4. Configure connection strings for production

### Frontend Deployment
1. Build the frontend: `npm run build`
2. Deploy the `dist` folder to a web server
3. Configure API endpoints for production

## Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [React Documentation](https://reactjs.org/docs/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Vite Documentation](https://vitejs.dev/guide/)

## Support

For issues or questions:
1. Check the README.md file
2. Review the code comments
3. Check the console output for errors
4. Ensure all dependencies are properly installed




