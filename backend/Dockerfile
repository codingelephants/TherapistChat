# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY TherapistChatAPI.csproj .
COPY Controllers/ ./Controllers/
COPY Program.cs .
COPY appsettings.json .

# Restore dependencies
RUN dotnet restore

# Build the application
RUN dotnet build -c Release -o /app/build

# Publish stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy the built application
COPY --from=build /app/build .

# Copy React build files
COPY wwwroot/ ./wwwroot/

# Expose port
EXPOSE 80
EXPOSE 443

# Set environment
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:80;https://+:443

# Start the application
ENTRYPOINT ["dotnet", "TherapistChatAPI.dll"]
