<div align="center">

<img src="Screenshots/logo.svg" alt="School MS - School Management System" width="720"/>

# School Management System

**Manage students, teachers, parents & academics, all in one place.**

*Shaping tomorrow's leaders today.*

<br/>

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?logo=dotnet&logoColor=white&labelColor=555555)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-Code--First-512BD4?logo=dotnet&logoColor=white&labelColor=555555)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white&labelColor=7952B3)
![Groq](https://img.shields.io/badge/Groq-AI_Drafting-F55036?logoColor=white)

![Status](https://img.shields.io/badge/Status-Completed-2563EB?labelColor=555555)

[Demo Video](#demo-video) · [Screenshots](#screenshots) · [Getting Started](#getting-started) · [Contributors](#contributors)

</div>

---

## About

**School MS** is a web-based school management platform built for **administrators, teachers, students, and parents**. Admins manage users, classes, subjects, and timetables. Teachers handle attendance, assignments, and grades. Students and parents follow timetables, attendance, and academic progress, all through role-specific dashboards.

Built with **ASP.NET Core MVC** and **Entity Framework Core**, and includes an AI-powered announcement drafting tool using the Groq API.

## Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [Role-Based Access Control](#role-based-access-control)
- [Technical Architecture](#technical-architecture)
- [Technology Stack](#technology-stack)
- [Database Design](#database-design)
- [Project Structure](#project-structure)
- [Demo Video](#demo-video)
- [Screenshots](#screenshots)
- [Collaboration & Development History](#collaboration--development-history)
- [Getting Started](#getting-started)
- [Configuration & Security Notes](#configuration--security-notes)
- [Contributors](#contributors)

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
├── Properties/
├── Screenshots/
├── Services/
├── ViewModels/
├── Views/
├── wwwroot/
├── Program.cs
├── appsettings.json
└── School_Management_System.csproj
```

## Demo Video

Watch the application demo to explore its main features, user interfaces, and functionality.

https://github.com/user-attachments/assets/58c39148-ac87-4efe-9516-d62f139a06d0

## Screenshots

Here are some previews of the application's main interfaces.


### Application Preview

<table>
  <tr>
    <td width="33%">
      <img src="Screenshots/Screenshot%202026-12-02%20205842.png" width="100%" alt="Screenshot 01"/>
    </td>
    <td width="33%">
      <img src="Screenshots/Screenshot%202026-12-02%20205855.png" width="100%" alt="Screenshot 02"/>
    </td>
    <td width="33%">
      <img src="Screenshots/Screenshot%202026-12-02%20205912.png" width="100%" alt="Screenshot 03"/>
    </td>
  </tr>
  <tr>
    <td width="33%">
      <img src="Screenshots/Screenshot%202026-12-02%20205919.png" width="100%" alt="Screenshot 04"/>
    </td>
    <td width="33%">
      <img src="Screenshots/Screenshot%202026-12-02%20205930.png" width="100%" alt="Screenshot 05"/>
    </td>
    <td width="33%">
      <img src="Screenshots/Screenshot%202026-12-02%20205942.png" width="100%" alt="Screenshot 06"/>
    </td>
  </tr>
</table>

### More Screenshots

The remaining application screenshots are available in the [Screenshots folder](Screenshots/).

<details>
<summary>View all screenshot files</summary>

7. [Screenshot 07](Screenshots/Screenshot%202026-12-02%20210000.png)
8. [Screenshot 08](Screenshots/Screenshot%202026-12-02%20210015.png)
9. [Screenshot 09](Screenshots/Screenshot%202026-12-02%20210028.png)
10. [Screenshot 10](Screenshots/Screenshot%202026-12-02%20210043.png)
11. [Screenshot 11](Screenshots/Screenshot%202026-12-02%20210100.png)
12. [Screenshot 12](Screenshots/Screenshot%202026-12-02%20210117.png)
13. [Screenshot 13](Screenshots/Screenshot%202026-12-02%20210129.png)
14. [Screenshot 14](Screenshots/Screenshot%202026-12-02%20210202.png)
15. [Screenshot 15](Screenshots/Screenshot%202026-12-02%20210218.png)
16. [Screenshot 16](Screenshots/Screenshot%202026-12-02%20210230.png)
17. [Screenshot 17](Screenshots/Screenshot%202026-12-02%20210414.png)
18. [Screenshot 18](Screenshots/Screenshot%202026-12-02%20210531.png)
19. [Screenshot 19](Screenshots/Screenshot%202026-12-02%20210543.png)
20. [Screenshot 20](Screenshots/Screenshot%202026-12-02%20210612.png)
21. [Screenshot 21](Screenshots/Screenshot%202026-12-02%20210620.png)
22. [Screenshot 22](Screenshots/Screenshot%202026-12-02%20210635.png)
23. [Screenshot 23](Screenshots/Screenshot%202026-12-02%20210825.png)
24. [Screenshot 24](Screenshots/Screenshot%202026-12-02%20210848.png)
25. [Screenshot 25](Screenshots/Screenshot%202026-12-02%20210848.png)

</details>

## Collaboration & Development History

This project was developed collaboratively by a team of three. The following screenshots provide a reference to the original repository's Git history and branches.

<table>
  <tr>
    <td width="50%" align="center">
      <strong>Commit History</strong><br/>
      <img src="Screenshots/git-history-1.png" width="100%" alt="Original repository commit history"/>
    </td>
    <td width="50%" align="center">
      <strong>Branch History</strong><br/>
      <img src="Screenshots/git-history-2.png" width="100%" alt="Original repository branch history"/>
    </td>
  </tr>
</table>

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server
- Visual Studio with the ASP.NET and web development workload

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/Taqwa-Ahmed/School_Management_System.git
   ```

2. Open `School_Management_System.slnx` in Visual Studio.

3. Restore the NuGet packages.

4. Configure your database connection string using your local configuration.

5. Configure your Groq API key if you want to use the AI announcement feature.

6. Apply the Entity Framework Core migrations using the Package Manager Console:

   ```powershell
   Update-Database
   ```

7. Run the application using Visual Studio (F5) or:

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

- [Taqwa Ahmed Abdalaziz](https://github.com/Taqwa-Ahmed)
- [Hazem Shaban](https://github.com/hazemshaban925)
- [Doaa Sorour](https://github.com/ds1533)

**Repository:** [School Management System](https://github.com/Taqwa-Ahmed/School_Management_System)
