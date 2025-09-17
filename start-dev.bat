@echo off
echo Starting Therapist Chat Application...
echo.

echo Starting Backend API...
start "Backend API" cmd /k "cd backend && dotnet run"

timeout /t 3 /nobreak > nul

echo Starting Frontend Development Server...
start "Frontend Dev Server" cmd /k "cd frontend && npm run dev"

echo.
echo Both applications are starting...
echo Backend will be available at: https://localhost:5001
echo Frontend will be available at: http://localhost:5173
echo Admin CMS will be available at: http://localhost:5173/admin
echo.
echo Default admin credentials:
echo Username: admin
echo Password: admin123
echo.
pause




