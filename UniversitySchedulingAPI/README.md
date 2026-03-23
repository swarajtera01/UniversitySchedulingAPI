# University Scheduling API

A RESTful backend API for university course registration and scheduling built with **.NET 10**, **C# 14**, **Entity Framework Core**, and **SQLite**. This implementation supports core workflows for students to browse and register for courses, and for administrators to manage offerings and enrollments.

## Prerequisites

- **.NET 10 SDK** ([download](https://dotnet.microsoft.com/download))
- **Visual Studio 2022 or later** (Community, Professional, or Enterprise)
- **Git** (for cloning)

## Quick Start

### 1. Clone the Repository

```bash
git clone <repository-url>
cd UniversitySchedulingAPI
```

### 2. Restore NuGet Packages

```bash
dotnet restore
```

### 3. Build the Solution

```bash
dotnet build
```

### 4. Create & Initialize the Database

The database is automatically created and seeded on startup. No manual migration is required - just run the application.

**First run only:**
- The application will apply the `InitialCreate` migration
- Sample data (students, courses, instructors, terms, offerings) will be seeded
- SQLite database file `university.db` will be created in the project directory

### 5. Run the API

**Option A: Visual Studio**
- Press `F5` or click "Run"
- Swagger UI will automatically open in your default browser

**Option B: Command Line**
```bash
dotnet run
```
The API will be available at:
- HTTP: `http://localhost:5210`
- HTTPS: `https://localhost:7046`

### 6. Access Swagger Documentation

Open your browser and navigate to:
- **`https://localhost:7046/swagger/index.html`** (HTTPS)
- **`http://localhost:5210/swagger/index.html`** (HTTP)

Swagger provides interactive API documentation where you can test all endpoints directly.

## Architecture & Design

### Domain Model

The solution implements 8 core entities:

- **SubjectArea**: Academic departments/disciplines (e.g., Computer Science, English)
- **Course**: Catalog course definitions with credits and status
- **Term**: Academic terms with registration open/close dates
- **Instructor**: Faculty members assigned to offerings
- **Student**: Students who register for courses
- **ScheduledOffering**: Specific instances of courses offered in a term (section, capacity, modality)
- **Meeting**: Meeting schedule for each offering (day, time, location)
- **Registration**: Student enrollment records with status (Enrolled/Dropped)

All relationships are properly modeled with foreign keys and navigation properties.

### API Endpoints

#### Student-Facing Workflow

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/api/offerings` | GET | View all available scheduled offerings for registration |
| `/api/offerings/{id}` | GET | View details of a specific offering (course, instructor, meetings, capacity) |
| `/api/registrations/register` | POST | Register for a scheduled offering (validates business rules) |
| `/api/registrations/drop` | POST | Drop an existing registration |
| `/api/registrations/student/{studentId}/schedule` | GET | View current enrolled schedule with meeting details |
| `/api/registrations/student/{studentId}/registrations` | GET | View all registration records (current and dropped) |

#### Administrator-Facing Workflow

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/api/offerings` | GET | View all offerings (same data as student view) |
| `/api/offerings/admin/{id}` | GET | View offering with enrollment details and all registered students |

### Business Rules Enforced

The API enforces all required business rules:

1. ✅ Students **cannot register twice** for the same offering
2. ✅ Students **cannot register** if offering status is not "Open"
3. ✅ Students **cannot register** if capacity limit is reached
4. ✅ Students **cannot register** after term registration close date
5. ✅ Students **can drop** enrolled courses, changing status to "Dropped"
6. ✅ **Meeting times validated** (start time must be before end time)
7. ✅ Offerings must reference valid courses and terms
8. ✅ Request validation with meaningful error responses

## Sample Data

The `DbSeeder` populates sample data on first run:

- **Subject Areas**: Computer Science, English
- **Courses**: 3 courses (CS 101, CS 201, ENG 101)
- **Term**: Fall 2026 (with registration dates)
- **Instructor**: Ada Lovelace
- **Students**: Alice Smith (S1000), Bob Jones (S1001)
- **Offerings**: 2 scheduled offerings (CS 101 Section A in-person, CS 201 Section B online)
- **Meetings**: Meeting schedules for each offering

Use these IDs when testing:
- **Student IDs**: 1 (Alice), 2 (Bob)
- **Offering IDs**: 1, 2

## Testing the API

### Example: Register a Student

**Request:**
```json
POST /api/registrations/register

{
  "studentId": 1,
  "scheduledOfferingId": 1
}
```

**Response (Success):**
```json
{
  "id": 1
}
```

### Example: View Student Schedule

**Request:**
```
GET /api/registrations/student/1/schedule
```

**Response:**
```json
[
  {
    "id": 1,
    "offeringId": 1,
    "course": "CS 101 - Intro to Programming",
    "section": "A",
    "termId": 1,
    "instructor": "Ada Lovelace",
    "meetings": [
      {
        "dayOfWeek": 1,
        "startTime": "09:00:00",
        "endTime": "10:15:00",
        "location": "Room 101"
      }
    ]
  }
]
```

## Database

- **Type**: SQLite
- **File**: `university.db` (created in project root on first run)
- **Migrations**: Code-first using EF Core 8.0.0
- **Migration Location**: `Migrations/InitialCreate.cs`

To manually apply migrations:
```bash
dotnet ef database update -p UniversitySchedulingAPI -s UniversitySchedulingAPI
```

## Testing

The solution includes automated unit tests using **xUnit**:

```bash
dotnet test
```

Tests cover:
- Duplicate registration prevention
- Capacity limit enforcement
- Registration status updates
- Schedule and registration retrieval

**Run specific test:**
```bash
dotnet test --filter "MethodName=Student_Cannot_Register_Twice"
```

## Project Structure

```
UniversitySchedulingAPI/
├── Models/                          # Domain entities
│   ├── SubjectArea.cs
│   ├── Course.cs
│   ├── Term.cs
│   ├── Instructor.cs
│   ├── Student.cs
│   ├── ScheduledOffering.cs
│   ├── Meeting.cs
│   └── Registration.cs
├── Controllers/                     # API endpoints
│   ├── OfferingsController.cs
│   └── RegistrationsController.cs
├── Data/
│   ├── ApplicationDbContext.cs      # EF Core DbContext
│   └── DbSeeder.cs                  # Sample data
├── Migrations/                      # EF Core migrations
├── Program.cs                       # Startup configuration
├── appsettings.json
└── launchSettings.json

UniversitySchedulingAPI.Tests/
├── RegistrationTests.cs             # xUnit tests
```

## Key Design Decisions

1. **Code-First EF Core**: Domain model drives database schema, enabling source control of database structure
2. **RESTful Design**: Standard HTTP methods (GET/POST) with appropriate status codes (200, 400, 404, 409)
3. **In-Memory Testing**: Tests use EF Core's in-memory database provider for fast, isolated testing
4. **Seed Data Strategy**: Sample data provided through `DbSeeder` on startup for easy demonstration
5. **SQLite for Portability**: No database installation required; file-based database works everywhere
6. **Swagger Integration**: Interactive API exploration and testing without external tools

## Assumptions & Notes

- **No Authentication**: The solution does not implement authentication/authorization. In production, add JWT or OAuth2.
- **Simplified Status Tracking**: Registration status is limited to "Enrolled" and "Dropped". Real systems might have additional states (Waitlisted, Cancelled, etc.).
- **Single Instructor per Offering**: Each offering has one instructor. Real systems might support team-teaching.
- **No Conflict Detection**: The API does not detect scheduling conflicts. Students can register for overlapping meeting times.
- **No Waiting List**: Dropped spots are not tracked for subsequent registration.

## Troubleshooting

**Issue: Database not created**
- Solution: Run the application once; migrations and seed data execute on startup

**Issue: Swagger page not opening**
- Solution: Check that you're using `https://localhost:7046/swagger` (HTTPS endpoint)

**Issue: Port already in use**
- Solution: Modify `launchSettings.json` to use different ports

## Support & Questions

For questions about the implementation, refer to the `REQUIREMENTS_COVERAGE_ANALYSIS.md` document, which maps all business requirements to implemented functionality.

---

**Built with**: .NET 10 | C# 14 | EF Core 8.0.0 | SQLite | Swashbuckle 6.6.0 | xUnit
