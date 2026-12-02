# School Management System

A web-based School Management System built with **ASP.NET Core MVC** and **Entity Framework Core**, designed to centralize school administration and academic management.

## Overview

The School Management System provides a centralized platform for managing students, teachers, parents, user accounts, and academic activities.

It includes dedicated modules for managing school records, tracking academic performance, handling attendance, organizing timetables, and facilitating communication.

## Key Features

### User & Account Management
- User registration and login
- User management and role assignment
- Profile management
- Student, teacher, and parent records
- Role-based access and functionality

### Academic Management
- Class and subject management
- Attendance tracking
- Grade and exam management
- Timetable management
- Student academic records and report cards

### Communication & Assignments
- School announcements
- Assignment management and submissions
- AI-powered announcement drafting using the Groq API

### Dashboards
- Role-specific dashboard views
- Academic and administrative information
- Statistics and records relevant to each user role

## Role-Based Access Control

The application provides different functionality according to user roles:

| Role | Main Responsibilities |
|---|---|
| **Admin** | Manage users, roles, classes, timetables, and subjects |
| **Teacher** | Manage attendance, assignments, grades, and timetables |
| **Student** | View personal timetable, attendance history, and grades |
| **Parent** | View child-related attendance records and academic progress |

## Technical Architecture

The project follows the **Model-View-Controller (MVC)** architectural pattern, separating application logic, data handling, and the user interface.

- **Models:** Represent application entities and data structures.
- **Views:** Razor views provide the user interface.
- **Controllers:** Handle requests and coordinate application operations.
- **Services:** Contain application services and supporting functionality.
- **ViewModels:** Transfer data between controllers and views.
- **Entity Framework Core:** Handles database operations and relationships.

The database uses primary and foreign key relationships, with configured delete behaviors to help maintain relational integrity.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application programming language |
| ASP.NET Core MVC (.NET 10) | Web application framework |
| Entity Framework Core | ORM and database operations |
| SQL Server | Relational database |
| Razor Views | Dynamic user interface |
| HTML5 & CSS3 | Frontend structure and styling |
| Bootstrap 5 | Responsive UI components |
| JavaScript | Client-side functionality |
| Groq API | AI-powered announcement drafting |

## Database Design

The application uses Entity Framework Core migrations and relational data modeling.

Key entities include:

- **User & Role:** Account management and user classification.
- **Student, Teacher & Parent:** Profiles associated with user accounts.
- **Class & Subject:** Academic organization and course management.
- **Attendance:** Student attendance records.
- **Grade & Exam:** Academic assessment and performance records.
- **Timetable:** Class and subject scheduling.
- **Announcement & Assignment:** School communication and academic tasks.

The project also includes fictional sample data for demonstration purposes.

## Project Structure

```text
School_Management_System/
├── Controllers/
├── Data/
├── Migrations/
├── Models/
├── Services/
├── ViewModels/
├── Views/
├── wwwroot/
├── Properties/
├── Program.cs
├── appsettings.json
└── School_Management_System.csproj
```

## Screenshots

Application screenshots will be added here to demonstrate the main interfaces and features.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server
- Visual Studio with the ASP.NET and web development workload

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/Taqwa-Ahmed/School_Management_System.git
   ```

2. Open `School_Management_System.sln` in Visual Studio.

3. Restore the NuGet packages.

4. Configure your database connection string using your local configuration.

5. Configure your Groq API key if you want to use the AI announcement feature.

6. Apply the Entity Framework Core migrations using the Package Manager Console:

   ```powershell
   Update-Database
   ```

7. Run the application using Visual Studio (`F5`) or:

   ```bash
   dotnet run
   ```

## Configuration & Security Notes

- Configure your own database connection string before running the application.
- Provide your own Groq API key to enable AI announcement drafting.
- Keep API keys, passwords, and other sensitive credentials out of version control.
- The repository includes fictional sample data for demonstration purposes.
- Do not use demonstration credentials or sample configuration values in a production environment.

## Contributors

This project was developed collaboratively by:

- **Taqwa Ahmed Abdalaziz**
- **Hazem Shaban**
- **Doaa Sorour**

---

**Repository:** [School Management System](https://github.com/Taqwa-Ahmed/School_Management_System)