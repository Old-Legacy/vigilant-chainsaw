# Employee Management System

A simple, fully functional Visual Basic (VB.NET) employee management application built with ASP.NET Core Web API and a responsive web interface.

## Features

- **Employee Management**: Add, edit, view, and delete employee records
- **Employee Notes**: Add and manage notes for each employee
- **Document Management**: Upload, download, and delete documents associated with employees
- **Search Functionality**: Search employees by name, email, or department
- **Data Persistence**: SQLite database for persistent storage
- **Responsive Web UI**: Modern, mobile-friendly interface
- **Swagger API Documentation**: Built-in API documentation and testing

## Technology Stack

- **Backend**: VB.NET with ASP.NET Core 8.0
- **Database**: SQLite with Entity Framework Core
- **Frontend**: HTML5, CSS3, JavaScript (vanilla)
- **API Documentation**: Swagger/OpenAPI

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/Old-Legacy/vigilant-chainsaw.git
cd vigilant-chainsaw
```

### 2. Navigate to the Project Directory

```bash
cd EmployeeManagement
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Build the Application

```bash
dotnet build
```

### 5. Run the Application

```bash
dotnet run
```

The application will start and display:
```
Employee Management Application is running!
Open http://localhost:5050 in your browser
API available at http://localhost:5050/api/employees
Swagger UI available at http://localhost:5050/swagger
```

### 6. Access the Application

- **Web Interface**: http://localhost:5050
- **API Documentation (Swagger)**: http://localhost:5050/swagger
- **API Endpoints**: http://localhost:5050/api/employees

## Project Structure

```
EmployeeManagement/
├── Controllers/
│   ├── EmployeesController.vb    # Employee CRUD operations
│   ├── NotesController.vb        # Employee notes management
│   └── DocumentsController.vb    # Document upload/download
├── Data/
│   └── EmployeeDbContext.vb      # Database context and seeding
├── Models/
│   ├── Employee.vb               # Employee entity
│   ├── EmployeeNote.vb           # Note entity
│   └── EmployeeDocument.vb       # Document entity
├── wwwroot/
│   └── index.html                # Web interface
├── Program.vb                    # Application entry point
├── appsettings.json              # Configuration
└── EmployeeManagement.vbproj     # Project file
```

## API Endpoints

### Employees
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/employees` | Get all employees |
| GET | `/api/employees/{id}` | Get employee by ID |
| POST | `/api/employees` | Create new employee |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Delete employee |

### Notes
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/employees/{id}/notes` | Get employee notes |
| GET | `/api/employees/{id}/notes/{noteId}` | Get specific note |
| POST | `/api/employees/{id}/notes` | Add note to employee |
| PUT | `/api/employees/{id}/notes/{noteId}` | Update note |
| DELETE | `/api/employees/{id}/notes/{noteId}` | Delete note |

### Documents
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/employees/{id}/documents` | Get employee documents |
| GET | `/api/employees/{id}/documents/{docId}` | Get document metadata |
| GET | `/api/employees/{id}/documents/{docId}/download` | Download document |
| POST | `/api/employees/{id}/documents` | Upload document |
| DELETE | `/api/employees/{id}/documents/{docId}` | Delete document |

## Sample Data

The application comes pre-seeded with three sample employees:
- John Doe (Engineering - Senior Developer)
- Jane Smith (Marketing - Marketing Manager)
- Bob Johnson (Human Resources - HR Specialist)

## Screenshots

### Main Interface
![Employee Management System](https://github.com/user-attachments/assets/a08c403d-b3b3-4e3a-9c8c-3d27de7ab316)

### Employee Details Modal
![Employee Details](https://github.com/user-attachments/assets/4b4643f1-01a9-4bc5-8db8-b35a1986ffa1)

## License

This project is open source and available under the MIT License.