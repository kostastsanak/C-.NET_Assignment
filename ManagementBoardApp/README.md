# Management Board Microservices Application

A C# .NET 8.0 microservices application inspired by management board applications like Trello/Jira, built with ASP.NET Core, Entity Framework, PostgreSQL, and RabbitMQ.

## 🏗️ Architecture Overview

This application consists of two microservices:

- **ProjectService**: Manages projects with CRUD operations
- **TaskService**: Manages tasks with CRUD operations and links to projects
- **Inter-service Communication**: 
  - Synchronous: HTTP REST calls for data aggregation
  - Asynchronous: RabbitMQ for event-driven communication
- **Databases**: Separate PostgreSQL databases for each service
- **Message Broker**: RabbitMQ for loose coupling between services

## 🚀 Features

### ProjectService
- Create, Read, Update, Delete projects
- Project fields: title, description, owner name, progress (0-100), start/finish dates
- **Aggregator endpoint**: `/api/project/{id}/with-tasks` - retrieves project with related tasks
- Publishes `ProjectDeleted` events to RabbitMQ when projects are deleted

### TaskService
- Create, Read, Update, Delete tasks
- Task fields: title, description, parent project ID, progress (0-100), status (TODO/IN-PROGRESS/IN-REVIEW/DONE), start/finish dates
- Listens for `ProjectDeleted` events and automatically deletes related tasks
- Provides task summaries for ProjectService aggregation

### Additional Features
- **Swagger API Documentation** for both services
- **Docker containerization** with docker-compose
- **CORS support** for development
- **Comprehensive logging**
- **Database indexing** for performance
- **Error handling** and graceful degradation

## 🛠️ Technology Stack

- **Framework**: .NET 8.0, ASP.NET Core Web API
- **Database**: PostgreSQL with Entity Framework Core
- **Message Broker**: RabbitMQ
- **Containerization**: Docker & Docker Compose
- **Documentation**: Swagger/OpenAPI
- **HTTP Client**: Built-in HttpClient for inter-service calls

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)

## ⚡ Quick Start

### 1. Clone the Repository
```bash
git clone <your-repository-url>
cd ManagementBoardApp
```

### 2. Start Infrastructure Services
```bash
docker-compose up -d
```
This starts:
- PostgreSQL databases (ports 5432, 5433)
- RabbitMQ (port 5672, management UI: 15672)

### 3. Verify Infrastructure
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)
- **PostgreSQL**: Use pgAdmin or any PostgreSQL client

### 4. Run Database Migrations

Open **Package Manager Console** in Visual Studio:

```powershell
# For ProjectService
Add-Migration InitialCreate -Project "ProjectService" -StartupProject "ProjectService"
Update-Database -Project "ProjectService" -StartupProject "ProjectService"

# For TaskService  
Add-Migration TaskServiceInitialCreate -Project "TaskService" -StartupProject "TaskService"
Update-Database -Project "TaskService" -StartupProject "TaskService"
```

### 5. Run the Services

#### Option A: Visual Studio
1. Set **ProjectService** as startup project → Press F5
2. Set **TaskService** as startup project → Press F5 (in another instance)

#### Option B: Command Line
```bash
# Terminal 1 - ProjectService
cd ProjectService
dotnet run

# Terminal 2 - TaskService  
cd TaskService
dotnet run
```

### 6. Access the APIs
- **ProjectService**: https://localhost:7130/swagger
- **TaskService**: https://localhost:7036/swagger

## 🧪 Testing the Application

### 1. Test Individual Services
1. **ProjectService**: Create a project via Swagger
2. **TaskService**: Create tasks for the project

### 2. Test Inter-Service Communication
1. Create a project (note the ID)
2. Create several tasks with that project ID
3. **Test Aggregator**: GET `/api/project/{id}/with-tasks`
4. **Test RabbitMQ**: DELETE the project → verify tasks are auto-deleted

### 3. Example API Calls

#### Create Project
```json
POST /api/project
{
  "title": "My Project",
  "description": "A sample project",
  "ownerName": "John Doe", 
  "progress": 25,
  "startDate": "2025-01-01T00:00:00.000Z",
  "finishDate": "2025-12-31T23:59:59.000Z"
}
```

#### Create Task
```json
POST /api/task
{
  "title": "My Task",
  "description": "A sample task",
  "parentProjectId": 1,
  "progress": 50,
  "status": "IN_PROGRESS",
  "startDate": "2025-01-01T00:00:00.000Z", 
  "finishDate": "2025-06-30T23:59:59.000Z"
}
```

## 🐳 Docker Deployment

### Full Container Deployment
```bash
# Build and run all services
docker-compose up --build

# Run in background
docker-compose up -d --build

# Stop all services
docker-compose down
```

Services will be available at:
- **ProjectService**: http://localhost:5023
- **TaskService**: http://localhost:5036
- **RabbitMQ Management**: http://localhost:15672

## 📊 Database Access

### Using pgAdmin
1. Install [pgAdmin](https://www.pgadmin.org/download/)
2. Connect to `localhost:5432` with username `postgres`, password `tsanak`
3. Access databases: `projectservice_db`, `taskservice_db`

### Using Command Line
```bash
# ProjectService database
psql -h localhost -p 5432 -U postgres -d projectservice_db

# TaskService database  
psql -h localhost -p 5432 -U postgres -d taskservice_db
```

### Useful SQL Commands
```sql
-- View projects
SELECT * FROM "Projects";

-- View tasks
SELECT * FROM "Tasks";

-- Count records
SELECT COUNT(*) FROM "Projects";
SELECT COUNT(*) FROM "Tasks";
```

## 🔧 Configuration

### Database Connections
- **ProjectService**: `projectservice_db` on port 5432
- **TaskService**: `taskservice_db` on port 5432 (separate database)

### RabbitMQ Settings
- **Host**: localhost:5672
- **Credentials**: guest/guest
- **Exchange**: project_events
- **Queue**: task_service_project_events

### Service URLs
- **ProjectService**: https://localhost:7130 (dev), http://localhost:5023 (docker)
- **TaskService**: https://localhost:7036 (dev), http://localhost:5036 (docker)

## 📝 API Documentation

Both services provide comprehensive Swagger documentation:
- Interactive API testing
- Request/response schemas
- Authentication details
- Example payloads

Access via `/swagger` endpoint on each service.

## 🔍 Monitoring & Debugging

### Logs
- Application logs available in console output
- EF Core SQL queries logged in Development environment
- RabbitMQ message processing logged

### RabbitMQ Monitoring
- Management UI: http://localhost:15672
- Monitor message flows, queue lengths, and consumer status

### Database Monitoring
- Use pgAdmin or any PostgreSQL client
- Monitor query performance and data integrity

## 🛠️ Development


### Adding New Features
1. Update the appropriate model and DTO classes
2. Add/update controller endpoints
3. Update database via EF Core migrations
4. Update Swagger documentation
5. Add appropriate logging and error handling

## ❗ Troubleshooting

### Common Issues

1. **Connection String Issues**
   - Verify PostgreSQL containers are running
   - Check connection strings in appsettings.Development.json

2. **RabbitMQ Connection Failed**
   - Ensure RabbitMQ container is running: `docker ps`
   - Check RabbitMQ management UI: http://localhost:15672

3. **Port Conflicts**
   - Stop other services using ports 5432, 5672, 7130, 7036
   - Update ports in configuration files if needed

4. **Migration Issues**
   - Ensure correct project is selected in Package Manager Console
   - Verify database containers are running before migrations

5. **Swagger Not Loading**
   - Check Program.cs Swagger configuration
   - Verify service is running on expected port

### Getting Help
- Check application logs for detailed error messages
- Verify all Docker containers are healthy: `docker ps`
- Ensure all NuGet packages are properly installed

## 📄 License

This project is for educational/demonstration purposes.

## 👥 Contributors

- Konstantinos Tsanaktsis - Initial development and documentation