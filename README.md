# AI-Assisted Code Review and Skill Tracker

A full-stack, enterprise-grade web application developed according to the exact problem statement and technology requirements specified by **HCL Technologies** for B.Tech students.

The application allows students to submit C# coding solutions through a modern React web interface, receive automated Roslyn-powered code review feedback, and track their programming proficiency across key C# topics via backend LINQ analytics.

---

## 1. Technology Stack

- **Frontend**: React 19, JavaScript (ES6+), Axios, Recharts, React Router v7, HTML5, Modern Responsive CSS.
- **Backend**: C# (.NET 10.0), ASP.NET Core Web API, Entity Framework Core, Microsoft.CodeAnalysis.CSharp (Roslyn).
- **Database**: SQLite (via `Microsoft.EntityFrameworkCore.Sqlite`) for zero-configuration, cross-platform portability, with standard Entity Framework Core relational modeling.
- **Authentication**: JWT-based bearer authentication with custom claims (`StudentId`, `email`) and secure BCrypt password hashing.
- **Architecture**: Decoupled Client-Server RESTful architecture. Frontend communicates strictly through REST APIs.

---

## 2. Implementation Mapping: Where Each Requirement is Located

| Concept / Requirement | File Path | Description |
|---|---|---|
| **REST APIs** | `backend/CodeReviewApi/Controllers/` | `AuthController.cs` (`/api/auth/register`, `/api/auth/login`), `SubmissionsController.cs` (`/api/submissions`, `/my-submissions`, `/{id}`), `AnalyticsController.cs` (`/api/analytics/*`) |
| **C# Classes** | `backend/CodeReviewApi/Rules/` & `Services/` | `CodeReviewEngine`, `CodeSubmission`, `OOPRule`, `CollectionsRule`, `LinqRule`, `ExceptionHandlingRule`, `AsyncProgrammingRule`, `CodeEvaluationService` |
| **C# Records** | `backend/CodeReviewApi/Rules/CoreTypes.cs` | Immutable result types: `FeedbackResult`, `TestCaseResult`, `CodeReviewResult` |
| **C# Generics** | `backend/CodeReviewApi/Rules/` | Generic rule contract `ICodeRule<T> where T : class` and generic evaluation service `EvaluationService<T> where T : class` |
| **C# Delegates** | `backend/CodeReviewApi/Rules/CoreTypes.cs` & `CodeReviewEngine.cs` | Delegate `public delegate FeedbackResult CodeCheckDelegate(string code);` used for pluggable rule registration and execution |
| **LINQ Queries** | `backend/CodeReviewApi/Controllers/AnalyticsController.cs` | LINQ queries utilizing `Where()`, `GroupBy()`, `Select()`, `SelectMany()`, `Count()`, `Average()`, `OrderBy()`, `OrderByDescending()` |
| **Database Integration** | `backend/CodeReviewApi/Data/AppDbContext.cs` & `Models/` | EF Core `AppDbContext`, 1-to-many relationships for `Student -> Submissions -> TestResults & Feedbacks` |
| **Authentication & Authorization** | `backend/CodeReviewApi/Services/JwtTokenService.cs` & `JwtAuthenticationHandler.cs` | JWT generation with 24h expiration, BCrypt password hashing, `[Authorize]` attributes, and strict student ownership checks |

---

## 3. Project Directory Structure

```text
c:\Users\HP\Downloads\hcl project\
|-- backend/
|   |-- CodeReviewApi/
|       |-- Controllers/
|       |   |-- AnalyticsController.cs
|       |   |-- AuthController.cs
|       |   |-- SubmissionsController.cs
|       |-- Data/
|       |   |-- AppDbContext.cs
|       |-- DTOs/
|       |   |-- DTOs.cs
|       |-- Models/
|       |   |-- Student.cs
|       |   |-- Submission.cs
|       |   |-- TestResult.cs
|       |   |-- Feedback.cs
|       |-- Rules/
|       |   |-- CoreTypes.cs            <-- Records, Generic Interface, Delegate, Submission class
|       |   |-- CodeReviewEngine.cs     <-- Pluggable delegate-based rule execution engine
|       |   |-- EvaluationService.cs    <-- Generic evaluation service
|       |   |-- OOPRule.cs              <-- Roslyn syntax analysis for OOP
|       |   |-- CollectionsRule.cs      <-- Roslyn syntax analysis for Collections
|       |   |-- LinqRule.cs             <-- Roslyn syntax analysis for LINQ
|       |   |-- ExceptionHandlingRule.cs<-- Roslyn syntax analysis for Exception Handling
|       |   |-- AsyncProgrammingRule.cs <-- Roslyn syntax analysis for Async/Await
|       |-- Services/
|       |   |-- CodeEvaluationService.cs
|       |   |-- JwtTokenService.cs
|       |   |-- JwtAuthenticationHandler.cs
|       |   |-- PasswordHasher.cs
|       |-- Validators/
|       |   |-- SubmissionValidator.cs
|       |-- appsettings.json
|       |-- Program.cs
|       |-- CodeReviewApi.csproj
|
|-- frontend/
|   |-- src/
|   |   |-- components/
|   |   |   |-- Navbar.jsx
|   |   |   |-- ProtectedRoute.jsx
|   |   |-- context/
|   |   |   |-- AuthContext.jsx
|   |   |-- pages/
|   |   |   |-- AnalyticsPage.jsx       <-- Recharts graphs for LINQ analytics
|   |   |   |-- DashboardPage.jsx
|   |   |   |-- LoginPage.jsx
|   |   |   |-- RegisterPage.jsx
|   |   |   |-- ReviewResultPage.jsx    <-- Test cases, score, feedback, improvement suggestions
|   |   |   |-- SubmissionHistoryPage.jsx
|   |   |   |-- SubmitCodePage.jsx      <-- Monospace C# editor, topic selection, length validation
|   |   |-- services/
|   |   |   |-- api.js                  <-- Centralized Axios client with JWT interceptor
|   |   |-- styles/
|   |   |   |-- App.css
|   |   |-- App.jsx
|   |   |-- main.jsx
|   |-- package.json
|   |-- vite.config.js
|
|-- test_integration.ps1                <-- Complete automated end-to-end verification suite
|-- README.md
```

---

## 4. Five Core Requirements Validated

### Requirement 1: Submit Code Snippets with Validation and Size Limits
- Input validation via `SubmissionValidator.cs` verifying code presence, allowed topic enum, and strict max length limit (`<= 10,000` characters).
- Rejects invalid or oversized code with HTTP 400 Bad Request.

### Requirement 2: Database Storage with Entity Framework Core
- Relational schema persisted in `codereview.db` with proper Primary Keys and Foreign Keys:
  - `Student` (PK: `StudentId`, unique `Email`)
  - `Submission` (PK: `SubmissionId`, FK: `StudentId`, `Code`, `Language`, `Topic`, `SubmissionDate`, `Score`)
  - `TestResult` (PK: `TestResultId`, FK: `SubmissionId`, `TestCaseName`, `ExpectedOutput`, `ActualOutput`, `IsPassed`)
  - `Feedback` (PK: `FeedbackId`, FK: `SubmissionId`, `RuleName`, `FeedbackMessage`, `IsPassed`)

### Requirement 3: Pluggable Rule Engine (Classes, Records, Generics, Delegates)
- Uses **Roslyn AST (Abstract Syntax Tree)** parsing to genuinely inspect student code.
- Supported topics:
  1. **Object-Oriented Programming (OOP)**: Checks class declarations, inheritance/interfaces, constructors, access modifiers (`public`/`private`/`protected`), properties, methods.
  2. **Collections**: Checks generic collection types (`List<T>`, `Dictionary<TKey, TValue>`), collection method invocations (`Add`, `Remove`, `ContainsKey`), iteration (`foreach`).
  3. **LINQ**: Checks query syntax (`from ... select`) and method syntax (`.Where`, `.Select`, `.OrderBy`), lambdas, and namespace imports.
  4. **Exception Handling**: Checks `try-catch` structures, specific exception catching, `finally` blocks, and `throw` statements.
  5. **Asynchronous Programming**: Checks `async` modifiers, `await` keywords, `Task`/`Task<T>` return signatures, and `ConfigureAwait` / `CancellationToken`.

### Requirement 4: Analytics Generated via LINQ
Real-time queries executed on SQL records:
1. `GET /api/analytics/most-attempted-topics`: Grouped by `Topic`, counted via `Count()`, ordered by `OrderByDescending()`.
2. `GET /api/analytics/average-score`: Calculated with `Average()`.
3. `GET /api/analytics/weak-areas`: Calculated with `GroupBy()` + `Average()`, filtered where `AverageScore < OverallAverage` using `Where()`.
4. `GET /api/analytics/improvement-trend`: Grouped by calendar week period with `GroupBy()`, averaged with `Average()`, sorted with `OrderBy()`.
5. `GET /api/analytics/summary`: Aggregate test pass statistics across submissions using `SelectMany()`.

### Requirement 5: Student-Specific Access & Data Isolation
- JWT token passed via `Authorization: Bearer <token>` on all submission and analytics routes.
- Backend resolves `StudentId` strictly from verified token claims (`User.FindFirst("StudentId")`).
- `GET /api/submissions/{id}` enforces backend ownership verification (`submission.StudentId == studentId`); returns **HTTP 403 Forbidden** if a student attempts to view another student's submission.

---

## 5. Execution Instructions

### A. Run Automated End-to-End Test Suite
To automatically run the backend, register test students, submit C# solutions across all 5 topics, verify LINQ analytics, and validate the HTTP 403 ownership security boundary:

```powershell
powershell -ExecutionPolicy Bypass -File "test_integration.ps1"
```

### B. Running the Backend Manually
```powershell
cd "backend\CodeReviewApi"
dotnet run --urls "http://localhost:5000"
```
The backend will automatically create and initialize the database schema on startup at `http://localhost:5000`.

### C. Running the Frontend Manually
```powershell
cd "frontend"
node node_modules/vite/bin/vite.js --host
```
Open your browser at `http://localhost:5173`.

---

## 6. Verification Results

All tests have been run and verified:
- `dotnet build`: **Succeeded (0 Errors)**
- Frontend Vite build: **Succeeded (0 Errors)**
- End-to-End Automated Test Suite: **Passed 6/6 Phases**
  - Registration & Login: **Passed**
  - Rule Engine (OOP, Collections, LINQ, Exception Handling, Async): **Passed**
  - Submission Retrieval & Detail Breakdown: **Passed**
  - LINQ Analytics: **Passed**
  - Ownership Check & 403 Forbidden Isolation: **Passed**
