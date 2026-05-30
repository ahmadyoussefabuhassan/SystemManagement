# Enterprise Task Management System 🚀

A high-performance C# desktop application built with **.NET Framework** and **SQL Server**. This system is designed to manage corporate workflows, allowing managers to assign tasks and employees to track and update their progress in real-time.

## 📋 Key Features

### 👤 Manager Portal
* **Task Lifecycle Management:** Full CRUD operations for tasks (Create, Read, Update, Delete).
* **Advanced Data Filtering:** Utilizes **LINQ** for instant in-memory filtering by Department, Priority (High/Medium/Low), and Status.
* **Employee Oversight:** Real-time monitoring of all staff members and their active workloads.
* **Department Administration:** Ability to scale the organization by adding and managing departments.

### 👥 Employee Portal
* **Personalized Dashboard:** Secure view showing only tasks assigned to the authenticated user.
* **Status Tracking:** Quick-action updates to mark tasks as "Completed," automatically logging server-side timestamps.
* **Enterprise Profile:** View personal professional data and department affiliation.

### 🔐 Core Security
* **Role-Based Access Control (RBAC):** Automatic redirection to specific dashboards based on user role (Manager vs. Employee).
* **Credential Recovery:** Integrated system for retrieving passwords via registered email.

## 🛠 Technical Stack

* **Language:** C#
* **Framework:** .NET Framework 4.7.2+
* **Database:** Microsoft SQL Server
* **Data Access Layer:** ADO.NET (SQL Client)
* **Query Language:** LINQ (Language Integrated Query)
* **Design Pattern:** Layered Architecture (UI -> Data Access -> Models)

## 🏗 Database Schema (Mermaid ERD)

The system is powered by a relational schema optimized for referential integrity:

```mermaid
erDiagram
    DEPRTMENT ||--o{ EMPLOYEES : "has many"
    EMPLOYEES ||--o{ TAKSES : "is assigned"
    
    DEPRTMENT {
        int ID PK
        string TITLE
    }
    EMPLOYEES {
        int ID PK
        string FULLNAME
        string EMAIL UK
        string PASSWORD
        string PHONE_NUMBER
        bit ISMANEGER
        int DEPRTMENTID FK
    }
    TAKSES {
        int ID PK
        string TAKS_TITLE
        string TAKS_DESCRIPTION
        string LEVELENAME
        string STATUS
        string NOTS
        datetime CREATEDAT
        datetime ENDTAKS
        int EMPLOYEEID FK
    }
```

## 🚀 Setup & Configuration

### 1. Database Initialization
Run the following script in your **SQL Server Management Studio (SSMS)**:

```sql
CREATE DATABASE SYSTEM_MANAGEMENT;
GO
USE SYSTEM_MANAGEMENT;
-- Create tables for Departments, Employees, and Tasks...
```

### 2. Configure Connection String
Update the `Connection.cs` file in the `/Data` directory with your local server name:

```csharp
string Connectionstring = "Server=YOUR_SERVER_NAME; Database=SYSTEM_MANAGEMENT; Integrated Security=True;";
```

### 3. Implementation Highlight (LINQ Filtering)
The system uses **LINQ to DataRow** to provide a seamless filtering experience:

```csharp
public object GetFilteredData(string deptTitle, string levelName, bool excludeCompleted)
{
    var query = dataTable.AsEnumerable();
    if (deptTitle != "All")
        query = query.Where(r => r.Field<string>("TITLE") == deptTitle);
    
    return query.Select(r => new {
        ID = r.Field<int>("ID"),
        Task = r.Field<string>("TAKS_TITLE"),
        Status = r.Field<string>("STATUS")
    }).ToList();
}
```

## 📸 Project Screenshots
| Login Screen | Manager Dashboard |
| :--- | :--- |
| ![Login](https://via.placeholder.com/400x250?text=Login+Interface) | ![Dashboard](https://via.placeholder.com/400x250?text=Manager+Dashboard) |



### ملاحظات:
1. المخطط (Mermaid ERD) سيظهر بشكل رسومي جميل جداً مباشرة على GitHub.
2. الكود يتضمن شرحاً تقنياً لكيفية استخدامك لـ **LINQ**، وهو أمر يبهر مدراء التوظيف.
3. تأكد من تغيير `[Your Name]` في الأسفل لاسمك الحقيقي.
4. الصور (Screenshots) وضعت لها روابط مؤقتة، يفضل أن ترفع صورك الحقيقية وتضع روابطها مكانها.
