# StudentLoggingAPI

A learning project demonstrating structured logging in an ASP.NET Core Web API using Serilog.

## Features

- Retrieve a student by ID.
- Log successful lookups at `Information` level.
- Log missing students at `Warning` level and return HTTP 404.
- Log unexpected exceptions at `Error` level, including exception details, and return HTTP 500.
- Write logs to the console and daily rolling files.

## Tech stack

- C#
- ASP.NET Core Web API (.NET 8)
- Serilog
- Swagger / OpenAPI

## Project structure

```text
StudentLoggingAPI/
├── Controllers/
│   └── StudentsController.cs
├── Models/
│   └── Student.cs
├── Properties/
│   └── launchSettings.json
├── logs/
│   └── .gitkeep
├── Program.cs
├── appsettings.json
├── StudentLoggingAPI.csproj
├── .gitignore
└── README.md
```

## Prerequisites

- .NET 8 SDK

Check your installation:

```bash
dotnet --version
```

## Run locally

From the folder containing `StudentLoggingAPI.csproj`:

```bash
dotnet restore
dotnet run
```

Open Swagger at:

- http://localhost:5080/swagger

The application also prints its listening URLs in the terminal.

## Test the API

| Request | Expected response |
|---|---|
| `GET /api/students/101` | 200 OK – Arun |
| `GET /api/students/102` | 200 OK – Kumar |
| `GET /api/students/999` | 404 Not Found |
| `GET /api/students/-1` | 500 Internal Server Error (simulated exception) |

Example using curl:

```bash
curl http://localhost:5080/api/students/101
curl http://localhost:5080/api/students/999
curl http://localhost:5080/api/students/-1
```

## Log files

Serilog writes to:

- Console
- `logs/student-api-YYYYMMDD.txt` (one file per day)

The `logs/` folder is included in Git with `.gitkeep`, but generated `.txt` log files are ignored so runtime logs are not committed.

## Push to GitHub

Create an empty repository on GitHub, then run these commands from the project folder:

```bash
git init
git add .
git commit -m "Add Student API with Serilog logging"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/StudentLoggingAPI.git
git push -u origin main
```

Replace the remote URL with your own GitHub repository URL.

## Notes

- Student records are stored in a static in-memory list for demonstration. They reset when the application restarts.
- The `-1` student ID is a test-only way to demonstrate exception logging. Remove this simulation in a real application.
- Do not commit secrets, credentials, or generated log files.

