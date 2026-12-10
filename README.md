# Company-Management-System

Company-Management-System is a web-based company database management system built with ASP.NET Core Razor Pages and SQL Server. It provides a centralized interface for managing employees, departments, projects, attendance, payroll, invoices, reports, and role-based access.

## Features

- Employee management, department filtering, and employment status tracking
- Attendance registration and monthly attendance summaries
- Project and employee assignment management
- Invoice creation, editing, payment, and overdue tracking
- Payroll generation and payslip reporting
- Department, invoice, and attendance reports
- Employee salary and status audit history
- Role-based access for administrators, HR, finance, and reporting users
- SQL Server views, functions, stored procedures, triggers, constraints, and indexes

## Technology Stack

- **Application:** ASP.NET Core Razor Pages
- **Framework:** .NET 10
- **Database:** Microsoft SQL Server
- **Data Access:** Entity Framework Core 10 and ADO.NET
- **Frontend:** HTML, CSS, Bootstrap, JavaScript, and jQuery
- **Database Language:** T-SQL
- **Language and Collation:** Persian (`fa-IR`) interface with `Persian_100_CI_AS` database collation

## Project Structure

```text
CompanyDB/
├── CompanyDB.Web/        Razor Pages web application
│   ├── Auth/             Cookie authentication user store
│   ├── Data/             EF Core context and database view models
│   ├── Models/           Entity models
│   ├── Pages/            Application pages and Razor components
│   ├── Services/         SQL procedure and reporting services
│   └── wwwroot/          Static CSS, JavaScript, and libraries
├── Database/
│   ├── CompanyDB.sql     Database schema, sample data, and SQL objects
│   └── Queries.sql       Sample T-SQL queries
├── docs/
│   └── PROJECT_DOCUMENT.md
└── CompanyDB.sln
```

## Database Overview

The database includes the following main entities:

- Departments
- Employees
- Employee audit records
- Clients
- Projects
- Project assignments
- Invoices
- Attendance
- Payroll

The SQL script also provides:

- Database views for employee details, department statistics, unpaid invoices, attendance, and payslips
- Functions for employee service duration and weekly project hours
- Stored procedures for salary raises, project assignments, invoice payments, and payroll generation
- Triggers for employee auditing, assignment hour validation, and paid-invoice protection
- Constraints and indexes for data integrity and query performance

## Prerequisites

- .NET SDK 10
- Microsoft SQL Server
- SQL Server Management Studio or `sqlcmd`
- Windows authentication or a valid SQL Server connection configuration

## Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/setarenajafian/CompanyDB.git
   cd CompanyDB
   ```

2. Initialize the SQL Server database.

   Open `Database/CompanyDB.sql` in SQL Server Management Studio and execute it, or run:

   ```powershell
   sqlcmd -S . -E -i .\Database\CompanyDB.sql
   ```

   The script creates or resets the `CompanyDB` database and inserts sample data and SQL objects.

3. Configure the database connection in `CompanyDB.Web/appsettings.json` if required:

   ```json
   "ConnectionStrings": {
     "CompanyDb": "Server=.;Database=CompanyDB;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

4. Run the application:

   ```powershell
   dotnet run --project .\CompanyDB.Web
   ```

5. Open the URL shown in the terminal. The development launch profile commonly uses:

   - `http://localhost:5194`
   - `https://localhost:7124`

## Demo Accounts

| Username | Password | Role |
|---|---|---|
| `admin` | `admin123` | Administrator |
| `hr` | `hr123` | Human Resources |
| `finance` | `fin123` | Finance |
| `reports` | `rep123` | Reports |

> **Security notice:** These accounts are intended for demonstration and development only. Replace the fixed in-memory user store and plaintext credentials before production use.

## Access Control

The application uses ASP.NET Core cookie authentication and role-based policies:

- **Admin:** Full access to protected application areas
- **HR:** Employees, projects, and attendance
- **Finance:** Payroll and invoices
- **Reports:** Reporting pages

The web roles are separate from the optional SQL Server database roles included in the database script.

## Development Notes

- Normal CRUD operations use Entity Framework Core.
- Database views are mapped as read-only keyless entities.
- Stored procedures and functions are invoked through `ProcedureService` using parameterized ADO.NET commands.
- Reports are executed through a fixed `ReportCatalog` and `ReportService` rather than accepting arbitrary user SQL.
- SQL errors are translated into application-friendly messages.

## Documentation

Detailed database design, application architecture, installation guidance, test scenarios, and known limitations are available in:

- [Project Document](docs/PROJECT_DOCUMENT.md)
- [Database Schema Script](Database/CompanyDB.sql)
- [Sample Queries](Database/Queries.sql)

## Limitations

- Authentication uses an in-memory demo user store.
- Employee records use status-based termination rather than immediate physical deletion.
- SQL Server roles and web application roles are separate authorization layers.
- The application does not expose a free-form SQL query interface.
- Project creation is currently handled primarily through the database seed script.

## License

No license has been specified for this repository. All rights remain with the repository owner unless a license is added.
