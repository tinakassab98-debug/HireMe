# HireMe.AI

An AI-powered job search assistant built with ASP.NET Core Web API (.NET 10) and React.

HireMe.AI helps job seekers improve their LinkedIn profiles, evaluate their professional posts, and measure how well their profiles match job descriptions.

## Features

### 1. Profile Analysis
- Analyzes LinkedIn profile content.
- Generates a profile score out of 100.
- Identifies weaknesses and areas for improvement.
- Provides actionable suggestions.

### 2. Post Analysis
- Evaluates LinkedIn posts.
- Analyzes content quality, clarity, and engagement.
- Identifies weaknesses.
- Provides suggestions to improve posts.

### 3. Job Description Matching
- Compares a user's profile with a job description.
- Calculates a matching score.
- Identifies missing skills and qualifications.
- Provides recommendations to improve job compatibility.
- Supports AI-powered analysis using Google Gemini.

### 4. Analysis History
- Saves previous analyses.
- Retrieves analysis history.
- Stores analysis scores, types, feedback, and creation dates.

### 5. Authentication
- User registration and login.
- JWT-based authentication.
- Protected API endpoints.
- Role-based user management.

## Technology Stack

### Backend
- ASP.NET Core Web API (.NET 10)
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- FluentValidation
- AutoMapper
- Google Gemini API

### Frontend
- React
- JavaScript
- Vite
- CSS

### Tools
- Visual Studio
- SQL Server
- Swagger / OpenAPI
- Git & GitHub

## Architecture

The backend follows a layered architecture:

| Project | Folder | Responsibility |
|---|---|---|
| HireMe.Domains | ClassLibrary1 | Entities, Enums, Repository Interfaces |
| HireMe.Utils | ClassLibrary2 | Constants, ClaimsProvider, PredicateBuilder |
| HireMe.Application | ClassLibrary3 | Services, DTOs, Input Models, Validators, Analyzers |
| HireMe.MSSQL.Data | ClassLibrary4 | AppDbContext, Repository, Entity Configurations, Migrations |
| HireMe.Api | WebApplication1 | Controllers, Request Models, Response Models |

### Request Flow

Request Model → Validation Model → Validator → Input Model → Service → Analyzer → DTO → Response Model

### Analysis Architecture

The application supports different analysis strategies:

- AI-based analysis using Google Gemini.
- Rule-based analysis as an alternative analysis approach.

## Database

The project uses SQL Server with Entity Framework Core.

Database management includes:
- Code-based entity configurations.
- Entity Framework Core migrations.
- Repository pattern.
- Seeded user roles.
- Analysis records and feedback.

## Requirements

- .NET 10 SDK
- SQL Server
- Node.js and npm
- Google Gemini API Key

## Setup

### 1. Clone the Repository

```bash
git clone https://github.com/tinakassab98-debug/HireMe.git
```

### 2. Configure Backend

Navigate to the backend project.

Configure the required application settings, including:

- SQL Server connection string.
- JWT secret key.
- Google Gemini API key.

Never commit API keys, passwords, or other secrets to GitHub.

### 3. Run the Backend

```bash
dotnet run --project WebApplication1
```

The application applies database migrations automatically on startup.

### 4. Open Swagger

```text
https://localhost:7164/swagger
```

### 5. Run the Frontend

Open another terminal:

```bash
cd HireMe.Frontend
npm install
npm run dev
```

Open the local URL displayed by Vite in your browser.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/user` | Register a new user |
| POST | `/api/user/login` | Login |
| GET | `/api/user/me` | Get current authenticated user |
| POST | `/api/analysis/profile` | Analyze a LinkedIn profile |
| POST | `/api/analysis/post` | Analyze a LinkedIn post |
| POST | `/api/analysis/job-match` | Match a profile with a job description |
| GET | `/api/analysis/history` | Retrieve analysis history |

Authenticated endpoints require a JWT token.

Authorization header:

```text
Authorization: Bearer <token>
```

## Security

- JWT authentication.
- Password validation.
- Protected endpoints.
- Role-based authorization.
- API keys and secrets stored outside source control.

## Future Improvements

- Enhanced AI recommendations.
- More detailed job compatibility analysis.
- Additional LinkedIn optimization tools.
- Improved analytics and reporting.

## Author

Christianne Houssein Kassab

Graduation Project – HireMe.AI