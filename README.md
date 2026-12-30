# Enterprise Task Management System

A C# desktop application built with .NET Framework and SQL Server to support task assignment and progress tracking across manager and employee workflows.

## Features
### Manager Portal
- Create, view, update, and delete tasks.
- Filter tasks by department, priority, and status using LINQ.
- Review employee workloads.
- Manage departments.

### Employee Portal
- View tasks assigned to the signed-in employee.
- Update task status, including marking tasks as completed.
- View profile and department information.

### Access and Account Workflows
- Role-based access for Manager and Employee roles.
- Password-recovery workflow using the registered email address.

## Technology Stack
- C#
- .NET Framework 4.7.2+
- Windows desktop UI
- Microsoft SQL Server
- ADO.NET / SQL Client
- LINQ
- Layered structure: UI, data access, and models

## Database Overview
The documented schema includes departments, employees, and tasks, with department-to-employee and employee-to-task relationships.

## Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/ahmadyoussefabuhassan/SystemManagement.git
   ```
2. Run the database setup script in SQL Server Management Studio (SSMS), or create the documented database and tables using the provided project scripts.
3. Update the local server name and database in `Data/Connection.cs`.
4. Open the solution in Visual Studio, build it, and run the application.

## Security Note
The existing documentation describes a password field in the employee schema. Ensure passwords are stored using an appropriate password-hashing mechanism, never as plaintext. Keep local connection details and credentials out of source control.

---
Author: Ahmad Youssef Abu Hassan.
