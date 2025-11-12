# Document Management API (.NET 8)

This project provides a backend API for managing documents.  
It supports document upload, listing, downloading, updating, deletion, and sharing, with user authentication via JWT and role-based access.

## Repository
https://github.com/wgalfaro2016/ArionKoderTest

---

## Technologies

- .NET 8 / ASP.NET Core
- MediatR (CQRS pattern)
- Entity Framework Core / SQL Server
- API Versioning
- JWT Authentication
- Swagger UI

---

## Project Structure


## DocumentManagement
├── Application/ # Use cases, Commands, Queries, DTOs
├── Controllers/ # Main controllers (Auth and Documents)
├── Domain/ # Domain entities and enums
├── Infrastructure/ # Repositories, services, persistence
├── Middleware/ # Custom middlewares
├── Scripts/ # Database creation scripts
│ └── Database and Tables Creation.sql
├── appsettings.json # Configuration file
└── Program.cs

## Requirements

- .NET 8 SDK  
- SQL Server (local or remote instance)  
- Visual Studio 2022 or VS Code  


## Database Setup

-Execute the SQL script located at:  
- Scripts/Database and Tables Creation.sql

- This script creates the database and the required tables.


 2. Update your connection string in `appsettings.json`:

json
{
  "ConnectionStrings": {
    "DocumentManagementDB": "Server=.;Database=DocumentManagement;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Issuer": "DocumentManagement",
    "Audience": "DocumentManagementClient",
    "Key": "CHANGE_THIS_SECRET_KEY"
  }
}


## running the Application
dotnet restore
dotnet build
dotnet run

The API will start on the following endpoints:

Swagger UI: https://localhost:7252/swagger

Base API URL: https://localhost:7252/api/v1