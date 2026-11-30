# Hospital Management System

## Project Overview
A hospital management system built with ASP.NET Core Web API, ASP.NET Core MVC, Entity Framework Core and SQL Server. It manages departments, doctors, patients, appointments and prescriptions.

## Features
- Hospital dashboard and appointment statistics.
- Department, doctor, patient and appointment management.
- Patient appointment history and doctor availability.
- Search, filtering, sorting and pagination.
- DTO validation and centralized exception handling.
- Soft deletion and relationship protection.
- Daily summary reports.
- Prescription management through the API.
- JWT authentication and role-based authorization.
- Doctor-specific appointment and prescription workspace.
- Serilog structured logging.
- xUnit automated tests.
- Docker Compose support.

## Technologies
- .NET 10 and ASP.NET Core
- ASP.NET Core MVC and REST Web API
- Entity Framework Core 10
- Microsoft SQL Server
- ASP.NET Core Identity and JWT
- Bootstrap, HTML, CSS and JavaScript
- Swagger / OpenAPI and Postman
- Serilog and xUnit
- Docker and Docker Compose

## Project Structure
| Project | Responsibility |
|---|---|
| HospitalManagementAPI | REST API, controllers, DTOs, services, database and migrations |
| HospitalManagementUI | MVC web interface and API integration |
| HospitalManagementAPI.Tests | Automated service tests |
| docs | ERD, Swagger and Postman documentation |

The API follows a Controllers -> Services -> Data architecture. DTOs separate API contracts from database entities.

## Database Design
The main entities are Department, Doctor, Patient, Appointment and Prescription. ASP.NET Core Identity manages users and roles. Domain entities support audit timestamps and soft deletion.

![Hospital Management ERD](docs/Hospital_ERD.png)

[Mermaid ERD source](docs/Hospital_ERD.mmd)

## Business Rules
- Patient MRN must be unique.
- Appointments cannot be booked in the past.
- Appointment slots are 30 minutes, Sunday through Thursday, between 08:00 and 15:00.
- Conflicting doctor appointments are rejected.
- Booked appointments can transition to CheckedIn, Cancelled or NoShow.
- CheckedIn appointments can transition to Completed.
- Prescriptions require a CheckedIn or Completed appointment.
- Active related records are protected against invalid deletion.
- Soft-deleted records are excluded from normal queries.

## Authentication and Authorization
JWT protects API endpoints. The MVC application uses cookie authentication and server-side session storage for the access token.

| Role | Permissions |
|---|---|
| Admin | Dashboard, departments, doctors, patients, appointments, prescriptions and reports |
| Receptionist | Patient and appointment management; read-only departments and doctors |
| Doctor | Own appointments and prescriptions through the doctor workspace |

Demo accounts: admin@hospital.example, receptionist@hospital.example and doctor@hospital.example. Passwords are configured locally and are not committed to Git.

## Documentation
- [Postman Collection](docs/HospitalManagement.postman_collection.json)
- [OpenAPI specification](docs/swagger.json)
- [Database ERD](docs/Hospital_ERD.png)

The API exposes 34 endpoints, including its health check. The Postman collection contains 36 requests, including separate login requests for all three roles.

## Error Handling and Logging
The API uses ProblemDetails responses, validation errors, appropriate HTTP status codes and centralized exception handling. Serilog writes structured logs to the console and rolling JSON files.

## Automated Testing
The xUnit test project covers appointment rules, patient validation and doctor data isolation. Tests require a local SQL Server Express instance.

```powershell
dotnet test HospitalManagementAPI.Tests/HospitalManagementAPI.Tests.csproj
```

## Security Notes
Keep passwords, JWT signing keys, connection credentials and certificate files outside source control. Docker configuration is intended for local development and demonstration, not production hosting.

## Repository
https://github.com/Nado-19/HospitalManagementSystem

## API Endpoints

| Method | Endpoint |
|---|---|
| GET | /api/Appointments |
| POST | /api/Appointments |
| GET | /api/Appointments/{id} |
| PUT | /api/Appointments/{id} |
| DELETE | /api/Appointments/{id} |
| PATCH | /api/Appointments/{id}/status |
| POST | /api/Auth/login |
| GET | /api/Dashboard |
| GET | /api/Departments |
| POST | /api/Departments |
| GET | /api/Departments/{id} |
| PUT | /api/Departments/{id} |
| DELETE | /api/Departments/{id} |
| GET | /api/Doctors |
| POST | /api/Doctors |
| GET | /api/Doctors/{id} |
| PUT | /api/Doctors/{id} |
| DELETE | /api/Doctors/{id} |
| GET | /api/Doctors/{id}/slots |
| GET | /api/doctor-workspace/appointments |
| GET | /api/doctor-workspace/prescriptions |
| GET | /health |
| GET | /api/Patients |
| POST | /api/Patients |
| GET | /api/Patients/{id} |
| PUT | /api/Patients/{id} |
| DELETE | /api/Patients/{id} |
| GET | /api/Patients/{id}/appointments |
| GET | /api/Prescriptions |
| POST | /api/Prescriptions |
| GET | /api/Prescriptions/{id} |
| PUT | /api/Prescriptions/{id} |
| DELETE | /api/Prescriptions/{id} |
| GET | /api/Reports/daily-summary |

## Local Installation and Setup

### Prerequisites
- .NET 10 SDK
- SQL Server Express
- EF Core CLI tools
- Git

### Clone and Restore
```powershell
git clone https://github.com/Nado-19/HospitalManagementSystem.git
cd HospitalManagementSystem
dotnet restore HospitalManagementAPI.slnx
```

### Configure User Secrets
Run the following commands from the repository root. Replace password and JWT placeholders with strong, unique values before execution.

```powershell
dotnet user-secrets init --project HospitalManagementAPI
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=HospitalManagementDB;Trusted_Connection=True;TrustServerCertificate=True;" --project HospitalManagementAPI
dotnet user-secrets set "Jwt:Key" "REPLACE_WITH_RANDOM_SECRET_AT_LEAST_32_BYTES" --project HospitalManagementAPI
dotnet user-secrets set "Jwt:Issuer" "HospitalManagementAPI" --project HospitalManagementAPI
dotnet user-secrets set "Jwt:Audience" "HospitalManagementUI" --project HospitalManagementAPI
dotnet user-secrets set "SeedAdmin:Email" "admin@hospital.example" --project HospitalManagementAPI
dotnet user-secrets set "SeedAdmin:Password" "REPLACE_WITH_STRONG_ADMIN_PASSWORD" --project HospitalManagementAPI
dotnet user-secrets set "SeedReceptionist:Email" "receptionist@hospital.example" --project HospitalManagementAPI
dotnet user-secrets set "SeedReceptionist:Password" "REPLACE_WITH_STRONG_RECEPTIONIST_PASSWORD" --project HospitalManagementAPI
dotnet user-secrets set "SeedDoctor:Email" "doctor@hospital.example" --project HospitalManagementAPI
dotnet user-secrets set "SeedDoctor:Password" "REPLACE_WITH_STRONG_DOCTOR_PASSWORD" --project HospitalManagementAPI
dotnet user-secrets set "SeedDoctor:DoctorId" "1" --project HospitalManagementAPI
```

Passwords must contain at least 12 characters, including uppercase, lowercase, numeric and special characters. DoctorId 1 assumes a fresh seeded database.

### Database Migrations and Seed Data

```powershell
dotnet ef database update --project HospitalManagementAPI --startup-project HospitalManagementAPI
```

EF Core migrations create the database schema. A fresh empty database is seeded with 5 departments, 10 doctors, 15 patients and 20 appointments. Identity accounts are initialized when the API starts.

### Run the Application
Trust the development certificate:

```powershell
dotnet dev-certs https --trust
```

Terminal 1:

```powershell
dotnet run --project HospitalManagementAPI --launch-profile https
```

Terminal 2:

```powershell
dotnet run --project HospitalManagementUI --launch-profile https
```

- API: https://localhost:7275
- Swagger: https://localhost:7275/swagger
- Web UI: https://localhost:7062

## Docker Compose Setup

Docker Compose runs the API, MVC UI and SQL Server in separate containers.

### Prerequisites
- Docker Desktop with Linux containers
- .NET SDK for development certificate generation

### Generate Local Secrets

```powershell
Copy-Item .env.example .env
$keys = @("SQL_PASSWORD","JWT_KEY","ADMIN_PASSWORD","RECEPTIONIST_PASSWORD","DOCTOR_PASSWORD","CERT_PASSWORD")
$keys | ForEach-Object { "$_=Aa9!$([guid]::NewGuid().ToString('N'))$([guid]::NewGuid().ToString('N'))" } | Set-Content .env -Encoding ASCII
```

Generate secrets only for a new installation. Do not overwrite existing credentials for a running database.

### Configure HTTPS Certificate

```powershell
New-Item -ItemType Directory -Force .docker-certs | Out-Null
$certPassword = (Get-Content .env -Raw | ConvertFrom-StringData)["CERT_PASSWORD"]
dotnet dev-certs https --trust
dotnet dev-certs https -ep .docker-certs/hospital.pfx -p $certPassword
```

### Build and Start

```powershell
docker compose up -d --build --wait --wait-timeout 300
docker compose ps
```

Database migrations and initial seed data are applied automatically.

| Service | URL |
|---|---|
| Web UI | https://localhost:8443 |
| API | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger |
| API Health | http://localhost:8080/health |
| UI Health | https://localhost:8443/health |

### Stop Containers

```powershell
docker compose down
```

SQL Server data, API logs and UI Data Protection keys are stored in Docker volumes. Do not use docker compose down -v unless you intentionally want to remove stored data.

The Docker setup uses local development credentials and is not a production deployment.

## API Testing with Swagger and Postman

### Swagger
1. Open Swagger UI.
2. Execute POST /api/Auth/login with a configured account.
3. Copy the JWT token and click Authorize.
4. Execute endpoints permitted for the selected role.

### Postman
1. Import docs/HospitalManagement.postman_collection.json.
2. Set baseUrl to http://localhost:8080 for Docker or https://localhost:7275 for local execution.
3. Configure role passwords locally without sharing them.
4. Execute the corresponding login request.
5. Set valid IDs and dates before testing mutation requests.
6. Enable optional query parameters as needed.

Do not run the entire collection against important data. Never export or commit credentials or tokens.

## Verification Status
- API authentication and role authorization verified.
- Docker health checks and administrator dashboard verified.
- Postman collection import verified; Newman selected requests passed 20 assertions. Full CRUD collection execution was not performed.
- Local IIS deployment verified; public internet hosting was not performed.

## Final Verification Results

| Verification | Result |
|---|---|
| xUnit tests | 23 passed, 0 failed |
| Newman selected requests | 20 assertions passed, 0 failed |
| Clean GitHub clone and database migration | Passed on the development machine |
| Docker Compose | All three containers healthy |
| IIS deployment | API and MVC UI healthy over HTTPS |
| IIS authentication | All three roles passed |
| IIS authorization | 12 of 12 checks passed |
| IIS MVC dashboard login | Passed |

## Local IIS Deployment

- Windows IIS 10 with .NET 10 Hosting Bundle and ASP.NET Core Module V2.
- Separate Release publications for API and MVC UI.
- Dedicated application pools: HospitalAPI and HospitalUI.
- Independent SQL Server database: HospitalManagementIIS.
- Windows authentication with database reader and writer permissions for the API pool.
- Database migrations applied before application startup.
- HTTPS bindings on IPv4 and IPv6 loopback addresses.
- API: https://localhost:9443
- MVC UI: https://localhost:9444
- Health endpoints: /health on both applications.
- Local trusted self-signed certificate for demonstration.
- Production configuration stored outside the repository with restricted Windows file permissions.
- Seed account password reset disabled after initial setup.

This IIS deployment is local, not publicly hosted. Newman verification covers selected requests rather than a complete CRUD collection run.
