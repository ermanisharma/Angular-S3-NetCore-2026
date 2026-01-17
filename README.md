# Angular-S3-NetCore-2026

A full-stack enterprise application built with Angular 20 frontend, .NET Core 8 Web API backend, and AWS S3 cloud storage integration with AI capabilities.

## 🏗️ Architecture Overview

### Frontend
- **Angular 20** with TypeScript
- **Material Web Components** for UI
- **Service Worker** for PWA capabilities
- **RxJS** for reactive programming

### Backend
- **.NET Core 8** Web API
- **Clean Architecture** (Domain, Application, Infrastructure, Presentation layers)
- **AWS S3 SDK** for cloud storage
- **Health Checks** and monitoring
- **CORS** configuration for cross-origin requests

### Cloud Infrastructure
- **AWS S3** for document storage
- **Docker** containerization support
- **GitHub Actions** CI/CD workflows

## 🚀 Current Features (Phase 1)

### Document Management
- **S3 Integration**: Documents stored in AWS S3 buckets
- **File Streaming**: Efficient file download via server-side streaming
- **Content Retrieval**: Text content extraction from S3 objects
- **Secure Links**: Pre-signed URL generation for temporary access
- **Bucket/Key Access**: Simple file access using bucket name and file key

### API Endpoints
- `GET /api/s3/content?key={fileKey}` - Retrieve file content as text
- `GET /api/s3/download?key={fileKey}` - Stream file download
- `GET /api/s3/secure-link?key={fileKey}` - Generate pre-signed URLs
- `GET /health` - Application health check

### Technical Features
- **Structured Logging** with ILogger
- **Error Handling** with custom error responses
- **Response Compression** for optimized data transfer
- **Environment-based Configuration** (Development/Production)
- **Swagger Documentation** (Development only)

## 🛣️ Roadmap (Phase 2)

### Enhanced Security & Authentication
- **Auth0 Integration** for user authentication and authorization
- **Role-based Access Control** (RBAC) for document permissions
- **User Management** with role assignments

### Advanced Document Management
- **Unique File Paths**: Enhanced file organization with dedicated path structure
- **Metadata Management**: File categorization and tagging
- **Version Control**: Document versioning capabilities
- **Access Permissions**: Granular file-level permissions based on user roles

### Content & Discovery
- **Blogs & Articles**: Expanded content management system
- **Advanced Filtering**: Search and filter capabilities across content
- **Content Categories**: Organized content taxonomy

### AI Integration & Search
- **MCP Server**: Model Context Protocol server implementation
- **AI-Powered Search**: Intelligent document search using RAG (Retrieval-Augmented Generation)
- **Task Generation**: Automated task creation based on document analysis
- **Content Recommendations**: AI-driven content suggestions

### Enhanced Monitoring & Logging
- **Structured Logging**: Enhanced ILogger implementation with correlation IDs
- **Application Insights**: Detailed performance monitoring
- **Audit Trails**: User activity tracking and compliance logging

## 🛠️ Development Setup

### Prerequisites
- Node.js 18+
- .NET 8 SDK
- AWS CLI configured
- Docker (optional)

### Backend Setup
```bash
cd Server
dotnet restore
dotnet run --project Presentation.API
```

### Frontend Setup
```bash
cd src/client-app
npm install
npm start
```

### Configuration
- Configure AWS credentials and S3 bucket in `appsettings.json`
- Update CORS origins for your development environment

## 📁 Project Structure

```
├── Server/                     # .NET Core Backend
│   ├── Core.Domain/           # Domain entities and interfaces
│   ├── Core.Application/      # Business logic and services
│   ├── Infrastructure/        # External services (S3, etc.)
│   └── Presentation.API/      # Web API controllers
├── src/client-app/            # Angular Frontend
├── .github/workflows/         # CI/CD pipelines
└── docs/                      # Project documentation
```

## 🔧 Technologies Used

**Frontend**: Angular 20, TypeScript, Material Web, RxJS, Service Worker  
**Backend**: .NET Core 8, C#, AWS SDK, Entity Framework (planned)  
**Cloud**: AWS S3, Docker  
**DevOps**: GitHub Actions, Docker Compose  
**Future**: Auth0, AI/ML services, MCP Protocol
