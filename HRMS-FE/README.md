# HRMS Frontend - Human Resource Management System

This is the frontend application for the Human Resource Management System built with ASP.NET Core Razor Pages.

## Features

### Department Management
- **View Departments** - List all departments with details
- **Department Details** - View detailed information about a specific department
- **Create Department** - Add new departments to the system
- **Update Department** - Edit department information
- **Set Department Lead** - Assign or change the head of department
- **Delete Department** - Remove departments from the system

### Employee Management
- **View Employees** - List all employees with filtering options
- **Filter by Department** - View employees in specific departments
- **Filter by Status** - Filter active/inactive employees
- **Search** - Search employees by name or email

## Technology Stack

- **ASP.NET Core 8.0** - Razor Pages
- **Bootstrap 5** - UI Framework
- **Bootstrap Icons** - Icon library
- **jQuery** - AJAX calls to backend API

## Configuration

Update the API base URL in `appsettings.json`:

```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:7001"
  }
}
```

## Project Structure

```
HRMS-FE/
├── Pages/
│   ├── Departments/
│   │   ├── Index.cshtml          - Department list
│   │   ├── Details.cshtml        - Department details
│   │   ├── Create.cshtml         - Create department
│   │   ├── Edit.cshtml           - Edit department
│   │   └── SetLead.cshtml        - Set department lead
│   ├── Employees/
│   │   └── Index.cshtml          - Employee list
│   └── Shared/
│       └── _Layout.cshtml        - Main layout
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
└── appsettings.json
```

## API Endpoints Used

### Department Endpoints
- `GET /api/Department` - Get all departments
- `GET /api/Department/{id}` - Get department by ID
- `POST /api/Department` - Create new department
- `PUT /api/Department/{id}` - Update department
- `DELETE /api/Department/{id}` - Delete department
- `PUT /api/Department/{id}/lead` - Set department lead

### Employee Endpoints
- `GET /api/Employee` - Get all employees
- `GET /api/Employee/{id}` - Get employee by ID
- `GET /api/Employee/department/{departmentId}` - Get employees by department

## Running the Application

1. Ensure the backend API is running on the configured URL
2. Run the frontend application:
   ```bash
   dotnet run
   ```
3. Navigate to `https://localhost:5001` (or the configured port)

## Features Overview

### Department Management
- Create departments with code, name, description, and optional head
- View department details including employee count
- Edit department information (name, description, status)
- Assign employees as department heads
- Delete departments
- Filter and search departments

### Employee Management
- View all employees in the system
- Filter employees by department
- Filter by active/inactive status
- Search employees by name or email
- View employee details including department and manager information

## Notes

- All API calls are made using AJAX for a smooth user experience
- Forms include client-side validation
- Bootstrap is used for responsive design
- Icons from Bootstrap Icons library enhance the UI
- The application uses jQuery for DOM manipulation and AJAX calls

