# System Management — Desktop Task Manager

SystemManagement is a Windows Forms desktop application written in C# and targeting **.NET Framework 4.7.2**. It starts at the login form and contains manager and employee screens backed by SQL Server.

## What it does
- Provides account creation and login forms.
- Provides manager and employee home screens.
- Includes department, employee and task data-access classes.
- Includes task and department management forms and a remember-password workflow.

## Project structure
- **Forms:** Login, CreateAccount, HomeManager, HomeEmployees, Department, Takses and RememberPassword.
- **Data:** Connection, DepartmentData, EmployeeData and TaksData.
- **Model:** EmployeeModel and related form models.
- **Entry point:** Program.cs starts the LogIn form.

## Technology
- C#, Windows Forms
- .NET Framework 4.7.2
- SQL Server
- ADO.NET / System.Data.SqlClient
- LINQ

## Run locally
### Requirements
- Windows
- Visual Studio with .NET Framework 4.7.2 developer/targeting pack
- SQL Server and SQL Server Management Studio (SSMS)

### Steps
1. Clone:
   ```bash
   git clone https://github.com/ahmadyoussefabuhassan/SystemManagement.git
   cd SystemManagement
   ```
2. Create or restore the SQL Server database expected by the application. The repository's current connection class points to a placeholder server name, so update the local connection string in SystemManagement/Data/Connection.cs before running.
3. Open SystemManagement.sln in Visual Studio.
4. Build the solution and run the SystemManagement project.

## Important
- The committed connection string contains a placeholder, not a ready-to-use SQL Server instance.
- Review password storage and authentication implementation before using this project with real accounts.
- The project targets the legacy .NET Framework 4.7.2 and is intended for Windows.

---

Maintainer: Ahmad Youssef Abu Hassan.
