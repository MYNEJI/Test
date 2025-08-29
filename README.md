# Project Management Web Application

This is a web application built with **ASP.NET Core MVC** to manage projects, employees, and project documents.  
It demonstrates **Repository** and **Unit of Work** patterns for data access.

---

## Features

- Manage **Projects**, **Employees**, and **Project Documents**
- View project details with assigned employees and uploaded documents
- Create, edit, and delete employees and projects
- Clean separation of concerns using Repository and Unit of Work patterns

---

## Technologies Used

- ASP.NET Core MVC
- Entity Framework Core
- C#
- Bootstrap 5 for UI
- SQL Server (or any EF Core supported database)

---

## Project Structure

- `Models` – contains `Project`, `Employee`, `ProjectDocument`, `ProjectEmployee` classes
- `DataAccess` – contains `ApplicationDbContext`, repositories, and Unit of Work implementation
- `Controllers` – contains MVC controllers (`ProjectController`, `EmployeeController`, etc.)
- `Views` – contains Razor views for listing, creating, editing, and viewing details
- `wwwroot` – static files (CSS, JS)

---

## Setup

1. Clone the repository:
git clone https://github.com/MYNEJI/project-management.git
cd project-management

2. Configure the database connection in appsettings.json:
"ConnectionStrings": {
    "DefaultConnection": "Server=your_server;Database=Test;Trusted_Connection=True;TrustServerCertificate=True"
}

3. Apply migrations and update the database:
dotnet ef database update

4. Run the application:
dotnet run
