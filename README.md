DTS Task Manager – Backend API

This is the backend API for the DTS Developer Technical Test.
It provides endpoints to create and manage tasks, designed to work with the Angular frontend.

🚀 Features

Create a task with:

Title

Optional description

Status (0 = Not Started, 1 = In Progress, 2 = Complete)

Due date/time

Validation:

Title is required (max 200 characters)

Status must be 0–2

Due date/time must be in the future

Returns JSON responses for success or errors

Built with ASP.NET Core 10 and Entity Framework Core 10 using SQLite

🛠️ Tech Stack

ASP.NET Core 10 / .NET 10

Entity Framework Core 10 (SQLite)

C# 12

Swagger / OpenAPI for API exploration

Dependency Injection for services

Unit Tests using xUnit

📦 Project Setup

Install dependencies and run migrations:

dotnet restore
dotnet ef database update

▶️ Running the API

Run locally:

dotnet run


By default, the API will be available at:

http://localhost:5201
https://localhost:5201


You can explore the API using Swagger:

https://localhost:5201/swagger/index.html

🔗 CORS Setup

To allow requests from the Angular frontend (http://localhost:4200), CORS is configured in Program.cs:

app.UseCors(policy =>
    policy.WithOrigins("http://localhost:4200")
          .AllowAnyHeader()
          .AllowAnyMethod());

🧪 Testing

Run unit tests with xUnit:

dotnet test
