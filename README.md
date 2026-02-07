# 🚀 TITAN PRO - Enterprise Employee Management System

**TITAN PRO** is a high-fidelity, enterprise-grade human resource infrastructure platform. Built with **ASP.NET Core 9.0 MVC**, it features a cutting-edge **Glassmorphism Design System (Titan Design)**, precision analytics, and role-based access control.

---

## Login Credentials
HR : HR / hr1234
Admin : admin / admin123

## 🛠 Project Tech Stack

- **Framework**: .NET 9.0 (ASP.NET Core MVC)
- **Language**: C# 13
- **Database**: Microsoft SQL Server / Azure SQL
- **ORM**: **NONE** (Pure ADO.NET)
- **Data Access**: Stored Procedures & `Microsoft.Data.SqlClient`
- **Design System**: Titan High-Fidelity Design (Glassmorphism, CSS3, HSL transitions)
- **Security**: Cookie-based Authentication & Role-Based Authorization

---

## 🎨 Titan Design System (Glassmorphism)

TITAN PRO uses a custom-built design system defined in `wwwroot/css/site.css`. It focuses on depth, luster, and fluid motion.

### Core Visual Tokens
- **Primary Color**: `hsl(225, 100%, 65%)` (Vibrant Blue)
- **Secondary Color**: `hsl(270, 100%, 65%)` (Royal Purple)
- **Background**: Deep Onyx (`#06080c`) with radial gradient overlays.
- **Glass Effect**: `blur(30px)` with low-opacity white borders for a frosted-glass look.

---

## 🏗 Project Architecture

The project follows the standard **MVC (Model-View-Controller)** architectural pattern with ADO.NET Data Access:

- **Models**: `Employee.cs`, `AppUser.cs`, `ContactMessage.cs`.
- **Views**: Premium Razor views using the Titan Design System and FontAwesome 6.4.
- **Controllers**: 
    - `AdminController`: Systems administration using ADO.NET & SPs.
    - `HRController`: Employee management using ADO.NET & SPs.
    - `AuthController`: Security using `sp_ValidateUser`.
- **Data (ADO.NET)**: `AdoHelper.cs` managing `SqlConnection` and Stored Procedure execution.

---

## 🏁 A-Z Setup Guide (ADO.NET Version)

### Step 1: Initialize Project & Database
1.  Open **Visual Studio 2022** and create an **ASP.NET Core MVC** app named `EMS`.
2.  Execute the provided **SQL Script** on your server (`sql.bsite.net\MSSQL2016`) to create tables, indexes, and stored procedures.

### Step 2: Install ADO.NET Client
```powershell
dotnet add package Microsoft.Data.SqlClient
```

### Step 3: Configure Connection
Update `appsettings.json` with your credentials:
```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=sql.bsite.net\\MSSQL2016;User ID=titanproems_Db;Password=123456;Trust Server Certificate=True"
}
```

### Step 4: Register AdoHelper
In `Program.cs`, register the utility:
```csharp
builder.Services.AddSingleton<AdoHelper>();
```

---

## 🚀 Running the Project
1.  Press `F5` to start the development server.
2.  Navigate to `/` for the landing page.
3.  Login via `/Auth/Login` to access role-specific dashboards.

---

**Developed with Passion for Modern Enterprises.**
