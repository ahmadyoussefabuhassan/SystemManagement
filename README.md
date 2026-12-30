# System Management — Desktop Task Manager

![C#](https://img.shields.io/badge/C%23-WinForms-239120?style=for-the-badge&logo=csharp)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet)
![Database](https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver)

A Windows Forms desktop application written in C# and targeting **.NET Framework 4.7.2**. The program starts with a login form and provides separate manager and employee screens for task and department workflows.

## 📌 Table of Contents
- [Overview](#-overview)
- [Features](#-features)
- [Project Structure](#-project-structure)
- [Technology Stack](#-technology-stack)
- [Getting Started](#-getting-started)
- [Configuration](#-configuration)
- [Important Notes](#-important-notes)

## 🎯 Overview

The application is organized around Windows Forms screens and data-access classes. The manager and employee screens provide different task-management workflows, while the Data folder contains classes for interacting with departments, employees and tasks.

## ✨ Features

| Module | Functionality |
|---|---|
| Authentication UI | Login form and account creation form. |
| Manager | Manager dashboard and department management screen. |
| Employee | Employee dashboard and profile-oriented workflow. |
| Tasks | Task management form and task data-access class. |
| Departments | Department screen and department data-access class. |
| Account Recovery | Remember-password form. |

## 🗂️ Project Structure

| Path | Purpose |
|---|---|
| SystemManagement/Program.cs | Entry point; starts the Login form. |
| SystemManagement/LogIn.cs | Login form logic. |
| SystemManagement/CreateAccount.cs | Account creation form. |
| SystemManagement/HomeManager.cs | Manager dashboard. |
| SystemManagement/HomeEmployees.cs | Employee dashboard. |
| SystemManagement/Department.cs | Department UI. |
| SystemManagement/Takses.cs | Task UI (existing project spelling). |
| SystemManagement/Data/Connection.cs | SQL Server connection wrapper. |
| SystemManagement/Data/DepartmentData.cs | Department data operations. |
| SystemManagement/Data/EmployeeData.cs | Employee data operations. |
| SystemManagement/Data/TaksData.cs | Task data operations. |

## 🧰 Technology Stack

| Category | Technology |
|---|---|
| Language | C# |
| UI | Windows Forms |
| Runtime | .NET Framework 4.7.2 |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET / System.Data.SqlClient |
| Querying | LINQ |

## 🚀 Getting Started

### Requirements
- Windows
- Visual Studio with .NET Framework 4.7.2 targeting pack
- SQL Server and SQL Server Management Studio (SSMS)

### 1. Clone

~~~bash
git clone https://github.com/ahmadyoussefabuhassan/SystemManagement.git
cd SystemManagement
~~~

### 2. Configure SQL Server

The checked-in connection class currently contains a placeholder server name. Update the local connection value in SystemManagement/Data/Connection.cs to point to your SQL Server instance and the database expected by the application.

### 3. Open and Run

1. Open SystemManagement.sln in Visual Studio.
2. Restore any required references.
3. Build the solution.
4. Set SystemManagement as the startup project and run it.

## ⚙️ Configuration

The app uses a SQL Server connection string in the Data layer. Do not commit personal server names, SQL passwords or production connection information.

## ⚠️ Important Notes

- This is a Windows desktop project using the legacy .NET Framework 4.7.2 target.
- The repository does not currently document a complete database creation script at its root. Confirm the expected schema before attempting a fresh setup.
- Review password storage and account-recovery flows before using the project with real accounts.

---

**Maintainer:** Ahmad Youssef Abu Hassan
