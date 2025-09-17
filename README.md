# Therapist Chat Application with CMS

A comprehensive therapist chat application with a dark-themed CMS for admin management, built with clean architecture principles.

## Features

### Chat Application
- Real-time chat interface with AI therapist
- Voice recording and transcription support
- Message persistence in database
- User session management

### Admin CMS
- Dark theme with modern UI design
- Admin authentication with JWT tokens
- Dashboard with system statistics
- Chat conversation management
- User activity monitoring
- Real-time chat viewing

## Architecture

The application follows Clean Architecture principles with the following layers:

### Domain Layer
- **Entities**: User, Chat, Message, Admin
- **Interfaces**: Repository contracts and service interfaces

### Application Layer
- **Services**: ChatService, AdminService
- **Interfaces**: Service contracts

### Infrastructure Layer
- **Data**: Entity Framework DbContext
- **Repositories**: Concrete implementations of domain interfaces

### Presentation Layer
- **Backend**: ASP.NET Core Web API
- **Frontend**: React with modern UI components

## Technology Stack

### Backend
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core with SQLite
- JWT Authentication
- Clean Architecture

### Frontend
- React 19
- React Router
- Lucide React (icons)
- Date-fns (date formatting)
- React Markdown

## Database Schema

### Users
- Id (Guid)
- Name (string)
- Email (string, optional)
- CreatedAt (DateTime)
- LastActiveAt (DateTime)

### Chats
- Id (Guid)
- UserId (Guid, FK)
- Title (string, optional)
- CreatedAt (DateTime)
- UpdatedAt (DateTime)

### Messages
- Id (Guid)
- ChatId (Guid, FK)
- Role (string: "user", "assistant", "system")
- Content (string)
- CreatedAt (DateTime)
- Model (string, optional)
- Temperature (double, optional)

### Admins
- Id (Guid)
- Username (string, unique)
- Email (string, unique)
- PasswordHash (string)
- CreatedAt (DateTime)
- LastLoginAt (DateTime)
- IsActive (boolean)

## Getting Started

### Prerequisites
- .NET 8 SDK
- Node.js 18+
- npm or yarn

### Backend Setup
1. Navigate to the backend directory:
   ```bash
   cd backend
   ```

2. Restore packages:
   ```bash
   dotnet restore
   ```

3. Create and update database:
   ```bash
   dotnet ef database update
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

The backend will be available at `https://localhost:5001` or `http://localhost:5000`.

### Frontend Setup
1. Navigate to the frontend directory:
   ```bash
   cd frontend
   ```

2. Install dependencies:
   ```bash
   npm install --legacy-peer-deps
   ```

3. Run the development server:
   ```bash
   npm run dev
   ```

The frontend will be available at `http://localhost:5173`.

## Usage

### Chat Application
- Access the main chat interface at `http://localhost:5173`
- Start chatting with the AI therapist
- Use voice recording for hands-free interaction
- All conversations are automatically saved

### Admin CMS
- Access the admin panel at `http://localhost:5173/admin`
- Default credentials:
  - Username: `admin`
  - Password: `admin123`
- View dashboard statistics
- Browse all chat conversations
- Click on any chat to view detailed conversation history

## API Endpoints

### Chat API
- `POST /api/chat/completions` - Send chat messages
- `POST /api/chat/transcriptions` - Audio transcription

### Admin API
- `POST /api/admin/login` - Admin authentication
- `GET /api/admin/chats` - Get all chats
- `GET /api/admin/chats/{id}` - Get chat details
- `GET /api/admin/stats` - Get system statistics

## Security

- JWT-based authentication for admin access
- API key authentication for chat endpoints
- Password hashing for admin accounts
- CORS configuration for frontend access

## Development

### Database Migrations
To create a new migration:
```bash
dotnet ef migrations add MigrationName
```

To update the database:
```bash
dotnet ef database update
```

### Adding New Features
1. Add domain entities and interfaces
2. Implement application services
3. Create infrastructure repositories
4. Add API controllers
5. Update frontend components

## Deployment

The application is designed to be deployed as:
- Backend: ASP.NET Core application
- Frontend: Static files served by the backend
- Database: SQLite file (can be migrated to SQL Server for production)

## Contributing

1. Follow clean architecture principles
2. Maintain separation of concerns
3. Write comprehensive tests
4. Update documentation

## License

This project is licensed under the MIT License.




