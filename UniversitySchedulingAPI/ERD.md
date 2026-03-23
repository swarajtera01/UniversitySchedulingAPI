# Entity Relationship Diagram (ERD)

## University Scheduling API - Data Model

---

## 📊 Visual ERD

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                                                                             │
│  ┌──────────────┐         ┌──────────────┐        ┌─────────────┐          │
│  │ SubjectArea  │         │   Course     │        │    Term     │          │
│  ├──────────────┤         ├──────────────┤        ├─────────────┤          │
│  │ Id (PK)      │◄────────│ Id (PK)      │        │ Id (PK)     │          │
│  │ Code (UK)    │ 1    *  │ SubjectAreaId│        │ Name        │          │
│  │ Name         │         │ Number (UK)  │        │ StartDate   │          │
│  └──────────────┘         │ Title        │        │ EndDate     │          │
│                           │ Description  │        │ Registration│          │
│                           │ Credits      │        │ Open        │          │
│                           │ IsActive     │        │ Registration│          │
│                           └──────────────┘        │ Close       │          │
│                                 │                 └─────────────┘          │
│                                 │                                           │
│                                 │ 1           *                            │
│                                 └──────────────────────────┐                │
│                                                            │                │
│  ┌──────────────┐        ┌──────────────────────┐  ┌──────────────────┐    │
│  │ Instructor   │        │ ScheduledOffering    │  │    Meeting       │    │
│  ├──────────────┤        ├──────────────────────┤  ├──────────────────┤    │
│  │ Id (PK)      │◄───┐   │ Id (PK)              │  │ Id (PK)          │    │
│  │ EmployeeNumber   │ *  │ CourseId (FK)        │  │ ScheduledOfferingId   │
│  │ FirstName    │   │ 1..* TermId (FK)           │  │ DayOfWeek        │    │
│  │ LastName     │   │   │ Section              │  │ StartTime        │    │
│  │ Email        │   │   │ InstructorId (FK) ◄──┼──┼─ EndTime         │    │
│  └──────────────┘   │   │ Capacity             │  │ Location         │    │
│                     │   │ Status               │  └──────────────────┘    │
│                     │   │ Modality             │         ▲ 1             │
│                     └───│─                     │         │               │
│                         └──────────────────────┘         │ *             │
│                               ▲ 1                        │               │
│                               │                          │               │
│                               │ *                   ┌────┴────────────┐  │
│  ┌──────────────┐             │                     │   Registration  │  │
│  │   Student    │             │              ┌──────┤                │  │
│  ├──────────────┤         ┌───┼──────────────┤ Id (PK)              │  │
│  │ Id (PK)      │    *    │   │              │ StudentId (FK)  ◄────┼──┼──┐
│  │ StudentNumber│◄────────┼───┤ Registration│ ScheduledOfferingId  │  │  │
│  │ FirstName    │    1    │   │              │ (FK)                │  │  │
│  │ LastName     │         │   │              │ CreatedAt           │  │  │
│  │ Email        │         │   │              │ Status              │  │  │
│  │ Status       │         └───┴──────────────┤                     │  │  │
│  └──────────────┘                            └─────────────────────┘  │  │
│                                                                        │  │
│                                               ┌────────────────────────┘  │
│                                               │ ScheduledOffering 1       │
│                                               │ * Registration            │
│                                                                           │
└─────────────────────────────────────────────────────────────────────────────┘

Legend:
  PK  = Primary Key
  FK  = Foreign Key
  UK  = Unique Key
  1   = One (1:1 or 1:*)
  *   = Many (0..*)
```

---

## 📋 Entity Definitions

### 1. SubjectArea
**Purpose:** Represents academic subject areas (e.g., Computer Science, English)

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | int | PK, Identity | Primary key |
| Code | string | UK, Not Null | Unique subject code (e.g., "CS", "ENG") |
| Name | string | Not Null | Subject name |

**Relationships:**
- 1:* with Course (one subject area has many courses)

**Example Data:**
```
Id=1, Code="CS",  Name="Computer Science"
Id=2, Code="ENG", Name="English"
```

---

### 2. Course
**Purpose:** Represents catalog course definitions

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | int | PK, Identity | Primary key |
| SubjectAreaId | int | FK, Not Null | References SubjectArea.Id |
| Number | int | UK (with SubjectAreaId) | Course number (e.g., 101, 201) |
| Title | string | Not Null | Course title |
| Description | string | Optional | Detailed course description |
| Credits | int | Not Null | Credit hours |
| IsActive | bool | Not Null | Whether course is currently active |

**Relationships:**
- *:1 with SubjectArea
- 1:* with ScheduledOffering

**Constraints:**
- Unique index on (SubjectAreaId, Number)

**Example Data:**
```
Id=1, SubjectAreaId=1, Number=101, Title="Intro to Programming", Credits=3, IsActive=true
Id=2, SubjectAreaId=1, Number=201, Title="Data Structures", Credits=3, IsActive=true
Id=3, SubjectAreaId=2, Number=101, Title="English Composition", Credits=3, IsActive=true
```

---

### 3. Term
**Purpose:** Represents academic terms (semesters)

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | int | PK, Identity | Primary key |
| Name | string | Not Null | Term name (e.g., "Fall 2026") |
| StartDate | DateOnly | Not Null | Term start date |
| EndDate | DateOnly | Not Null | Term end date |
| RegistrationOpen | DateOnly | Not Null | When registration opens |
| RegistrationClose | DateOnly | Not Null | When registration closes |

**Relationships:**
- 1:* with ScheduledOffering

**Example Data:**
```
Id=1, Name="Fall 2026", 
StartDate=2026-09-01, EndDate=2026-12-15,
RegistrationOpen=2026-08-01, RegistrationClose=2026-09-15
```

---

### 4. Instructor
**Purpose:** Represents faculty members teaching courses

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | int | PK, Identity | Primary key |
| EmployeeNumber | string | Not Null | Employee ID |
| FirstName | string | Not Null | First name |
| LastName | string | Not Null | Last name |
| Email | string | Not Null | Email address |

**Relationships:**
- 1:* with ScheduledOffering

**Example Data:**
```
Id=1, EmployeeNumber="E001", FirstName="Ada", LastName="Lovelace", 
Email="ada@univ.edu"
```

---

### 5. Student
**Purpose:** Represents enrolled students

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | int | PK, Identity | Primary key |
| StudentNumber | string | Not Null | Student ID (e.g., "S1000") |
| FirstName | string | Not Null | First name |
| LastName | string | Not Null | Last name |
| Email | string | Not Null | Email address |
| Status | string | Not Null | Status (e.g., "Active", "Inactive") |

**Relationships:**
- 1:* with Registration

**Example Data:**
```
Id=1, StudentNumber="S1000", FirstName="Alice", LastName="Smith", 
Email="alice@univ.edu", Status="Active"
Id=2, StudentNumber="S2000", FirstName="Bob", LastName="Jones", 
Email="bob@univ.edu", Status="Active"
```

---

### 6. ScheduledOffering
**Purpose:** Represents a specific instance of a course being taught in a term

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | int | PK, Identity | Primary key |
| CourseId | int | FK, Not Null | References Course.Id |
| TermId | int | FK, Not Null | References Term.Id |
| Section | string | Not Null | Section letter (e.g., "A", "B") |
| InstructorId | int | FK, Not Null | References Instructor.Id |
| Capacity | int | Not Null | Maximum students allowed |
| Status | string | Not Null | Status (e.g., "Open", "Closed") |
| Modality | string | Not Null | Delivery method (e.g., "InPerson", "Online") |

**Relationships:**
- *:1 with Course
- *:1 with Term
- *:1 with Instructor
- 1:* with Meeting
- 1:* with Registration

**Example Data:**
```
Id=1, CourseId=1, TermId=1, Section="A", InstructorId=1, 
Capacity=30, Status="Open", Modality="InPerson"
Id=2, CourseId=2, TermId=1, Section="A", InstructorId=1, 
Capacity=25, Status="Open", Modality="InPerson"
```

---

### 7. Meeting
**Purpose:** Represents when and where a scheduled offering meets

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | int | PK, Identity | Primary key |
| ScheduledOfferingId | int | FK, Not Null | References ScheduledOffering.Id |
| DayOfWeek | DayOfWeek | Not Null | Day of week (Monday-Sunday) |
| StartTime | TimeOnly | Not Null | Class start time |
| EndTime | TimeOnly | Not Null | Class end time |
| Location | string | Not Null | Room/building location |

**Relationships:**
- *:1 with ScheduledOffering

**Validation:**
- StartTime < EndTime (enforced in model)

**Example Data:**
```
Id=1, ScheduledOfferingId=1, DayOfWeek=Monday, 
StartTime=09:00, EndTime=10:15, Location="Room 101"
Id=2, ScheduledOfferingId=1, DayOfWeek=Wednesday, 
StartTime=09:00, EndTime=10:15, Location="Room 101"
```

---

### 8. Registration
**Purpose:** Represents a student's enrollment in a scheduled offering

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| Id | int | PK, Identity | Primary key |
| StudentId | int | FK, Not Null | References Student.Id |
| ScheduledOfferingId | int | FK, Not Null | References ScheduledOffering.Id |
| CreatedAt | DateTime | Not Null | Registration timestamp |
| Status | string | Not Null | Status (e.g., "Enrolled", "Dropped") |

**Relationships:**
- *:1 with Student
- *:1 with ScheduledOffering

**Constraints:**
- Unique index on (StudentId, ScheduledOfferingId) - prevents duplicate enrollment

**Business Rules:**
- Student cannot register twice for same offering
- Cannot register when capacity is reached
- Cannot register after registration close date
- Can drop an enrolled registration

**Example Data:**
```
Id=1, StudentId=1, ScheduledOfferingId=1, 
CreatedAt=2026-08-15 10:30:00, Status="Enrolled"
Id=2, StudentId=2, ScheduledOfferingId=1, 
CreatedAt=2026-08-16 14:00:00, Status="Enrolled"
Id=3, StudentId=1, ScheduledOfferingId=2, 
CreatedAt=2026-08-20 09:00:00, Status="Dropped"
```

---

## 🔗 Relationship Summary

### One-to-Many Relationships

| Parent | Child | Cardinality | Description |
|--------|-------|-------------|-------------|
| SubjectArea | Course | 1:* | One subject area has many courses |
| Course | ScheduledOffering | 1:* | One course has many offerings (different terms/sections) |
| Term | ScheduledOffering | 1:* | One term has many scheduled offerings |
| Instructor | ScheduledOffering | 1:* | One instructor teaches many offerings |
| ScheduledOffering | Meeting | 1:* | One offering has many meetings (M/W/F, etc.) |
| ScheduledOffering | Registration | 1:* | One offering has many student registrations |
| Student | Registration | 1:* | One student has many registrations |

### Unique Constraints

| Entity | Fields | Purpose |
|--------|--------|---------|
| SubjectArea | Code | Prevent duplicate subject codes |
| Course | (SubjectAreaId, Number) | Prevent duplicate courses in same subject |
| Registration | (StudentId, ScheduledOfferingId) | Prevent duplicate enrollment |

---

## 📊 Relationship Diagrams by Feature

### Course Hierarchy
```
SubjectArea
    ↓ (1:*)
Course
    ↓ (1:*)
ScheduledOffering
    ├─ (1:*) Meeting
    ├─ (1:*) Registration
    ├─ (*:1) Term
    └─ (*:1) Instructor
```

### Student Registration Flow
```
Student
    ↓ (1:*)
Registration
    ↓ (*:1)
ScheduledOffering
    ├─ (*:1) Course
    │         └─ (*:1) SubjectArea
    ├─ (1:*) Meeting
    └─ (*:1) Instructor
```

### Term Structure
```
Term
    ↓ (1:*)
ScheduledOffering
    ├─ (*:1) Course
    ├─ (*:1) Instructor
    ├─ (1:*) Meeting
    └─ (1:*) Registration
```

---

## 🗄️ Database Schema

### CREATE TABLE Scripts

```sql
-- SubjectArea
CREATE TABLE SubjectArea (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Code NVARCHAR(10) NOT NULL UNIQUE,
    Name NVARCHAR(100) NOT NULL
);

-- Course
CREATE TABLE Course (
    Id INT PRIMARY KEY IDENTITY(1,1),
    SubjectAreaId INT NOT NULL,
    Number INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Credits INT NOT NULL,
    IsActive BIT NOT NULL,
    CONSTRAINT FK_Course_SubjectArea FOREIGN KEY (SubjectAreaId) 
        REFERENCES SubjectArea(Id),
    CONSTRAINT UK_Course_SubjectNumber UNIQUE (SubjectAreaId, Number)
);

-- Term
CREATE TABLE Term (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    RegistrationOpen DATE NOT NULL,
    RegistrationClose DATE NOT NULL
);

-- Instructor
CREATE TABLE Instructor (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EmployeeNumber NVARCHAR(20) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL
);

-- Student
CREATE TABLE Student (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentNumber NVARCHAR(20) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Status NVARCHAR(20) NOT NULL
);

-- ScheduledOffering
CREATE TABLE ScheduledOffering (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CourseId INT NOT NULL,
    TermId INT NOT NULL,
    Section NVARCHAR(5) NOT NULL,
    InstructorId INT NOT NULL,
    Capacity INT NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    Modality NVARCHAR(20) NOT NULL,
    CONSTRAINT FK_ScheduledOffering_Course FOREIGN KEY (CourseId) 
        REFERENCES Course(Id),
    CONSTRAINT FK_ScheduledOffering_Term FOREIGN KEY (TermId) 
        REFERENCES Term(Id),
    CONSTRAINT FK_ScheduledOffering_Instructor FOREIGN KEY (InstructorId) 
        REFERENCES Instructor(Id)
);

-- Meeting
CREATE TABLE Meeting (
    Id INT PRIMARY KEY IDENTITY(1,1),
    ScheduledOfferingId INT NOT NULL,
    DayOfWeek INT NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    Location NVARCHAR(100) NOT NULL,
    CONSTRAINT FK_Meeting_ScheduledOffering FOREIGN KEY (ScheduledOfferingId) 
        REFERENCES ScheduledOffering(Id)
);

-- Registration
CREATE TABLE Registration (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT NOT NULL,
    ScheduledOfferingId INT NOT NULL,
    CreatedAt DATETIME NOT NULL,
    Status NVARCHAR(20) NOT NULL,
    CONSTRAINT FK_Registration_Student FOREIGN KEY (StudentId) 
        REFERENCES Student(Id),
    CONSTRAINT FK_Registration_ScheduledOffering FOREIGN KEY (ScheduledOfferingId) 
        REFERENCES ScheduledOffering(Id),
    CONSTRAINT UK_Registration_StudentOffering UNIQUE (StudentId, ScheduledOfferingId)
);
```

---

## 📈 Cardinality Overview

```
SubjectArea (1) ←→ (*) Course
               │
               ↓
         ScheduledOffering (1) ←→ (*) Meeting
               │
          ┌────┴────┐
          │          │
       Term (1)    Instructor (1)
       
       ScheduledOffering (1) ←→ (*) Registration
                              │
                              ├─→ (*:1) Student
                              └─→ (*:1) ScheduledOffering
```

---

## 🎯 Key Design Decisions

### 1. Unique Composite Key on Registration
- **Why:** Prevents student from registering twice for same offering
- **Implementation:** `UNIQUE INDEX (StudentId, ScheduledOfferingId)`

### 2. Separate Meeting Entity
- **Why:** One offering can have multiple meeting times (M/W/F, etc.)
- **Implementation:** 1:* relationship with ScheduledOffering

### 3. Status Fields
- **Course.IsActive:** Indicates if course is still offered
- **ScheduledOffering.Status:** Indicates if specific section is open for registration
- **Student.Status:** Indicates if student is active, inactive, etc.
- **Registration.Status:** Tracks "Enrolled" vs "Dropped"

### 4. DateOnly for Dates, TimeOnly for Times
- **Why:** .NET 10 supports these types natively
- **Benefit:** Type-safe, clear intent

### 5. Modality Field
- **Purpose:** Support different delivery methods (InPerson, Online, Hybrid)
- **Flexibility:** Easy to add new delivery methods

---

## 📊 Data Integrity

### Foreign Key Constraints
```
Course.SubjectAreaId → SubjectArea.Id
ScheduledOffering.CourseId → Course.Id
ScheduledOffering.TermId → Term.Id
ScheduledOffering.InstructorId → Instructor.Id
Meeting.ScheduledOfferingId → ScheduledOffering.Id
Registration.StudentId → Student.Id
Registration.ScheduledOfferingId → ScheduledOffering.Id
```

### Unique Constraints
```
SubjectArea.Code (UNIQUE)
Course.(SubjectAreaId, Number) (UNIQUE)
Registration.(StudentId, ScheduledOfferingId) (UNIQUE)
```

### Check Constraints (Enforced in Code)
```
Meeting: StartTime < EndTime
Term: RegistrationOpen ≤ RegistrationClose
Term: StartDate ≤ EndDate
ScheduledOffering.Capacity > 0
```

---

## 📚 Example Queries

### Get Student's Schedule
```sql
SELECT 
    c.Title,
    c.Number,
    sa.Code,
    m.DayOfWeek,
    m.StartTime,
    m.EndTime,
    m.Location,
    i.FirstName,
    i.LastName
FROM Registration r
JOIN ScheduledOffering so ON r.ScheduledOfferingId = so.Id
JOIN Course c ON so.CourseId = c.Id
JOIN SubjectArea sa ON c.SubjectAreaId = sa.Id
JOIN Meeting m ON so.Id = m.ScheduledOfferingId
JOIN Instructor i ON so.InstructorId = i.Id
WHERE r.StudentId = @StudentId 
  AND r.Status = 'Enrolled'
ORDER BY m.DayOfWeek, m.StartTime;
```

### Get Course Enrollment Count
```sql
SELECT 
    c.Title,
    so.Section,
    COUNT(r.Id) AS EnrolledCount,
    so.Capacity,
    (so.Capacity - COUNT(r.Id)) AS SeatsAvailable
FROM ScheduledOffering so
JOIN Course c ON so.CourseId = c.Id
LEFT JOIN Registration r ON so.Id = r.ScheduledOfferingId 
    AND r.Status = 'Enrolled'
WHERE so.TermId = @TermId
GROUP BY c.Title, so.Section, so.Capacity;
```

### Get Offerings for a Term
```sql
SELECT 
    c.Number,
    sa.Code,
    c.Title,
    so.Section,
    so.Capacity,
    COUNT(r.Id) AS Enrolled,
    i.FirstName,
    i.LastName
FROM ScheduledOffering so
JOIN Course c ON so.CourseId = c.Id
JOIN SubjectArea sa ON c.SubjectAreaId = sa.Id
JOIN Instructor i ON so.InstructorId = i.Id
LEFT JOIN Registration r ON so.Id = r.ScheduledOfferingId 
    AND r.Status = 'Enrolled'
WHERE so.TermId = @TermId
GROUP BY c.Number, sa.Code, c.Title, so.Section, so.Capacity, 
         i.FirstName, i.LastName
ORDER BY sa.Code, c.Number, so.Section;
```

---

## 🔍 Normalization Analysis

### Normal Form Compliance
```
1NF (First Normal Form):     ✅ All attributes are atomic
2NF (Second Normal Form):    ✅ No partial dependencies
3NF (Third Normal Form):     ✅ No transitive dependencies
BCNF (Boyce-Codd NF):        ✅ Every determinant is a candidate key
```

### No Anomalies
```
Insert Anomalies:   ✅ None - can insert any entity independently
Update Anomalies:   ✅ None - changes are isolated to entity
Delete Anomalies:   ✅ None - deleting an entity doesn't lose data
```

---

## 📋 Summary

| Aspect | Details |
|--------|---------|
| **Total Entities** | 8 |
| **Total Relationships** | 7 (all 1:*) |
| **Primary Keys** | 8 (all INT IDENTITY) |
| **Foreign Keys** | 7 |
| **Unique Constraints** | 3 |
| **Normalization** | BCNF (fully normalized) |
| **Data Integrity** | Enforced via constraints + code validation |

---

**ERD Last Updated:** Current  
**Database:** SQLite / SQL Server compatible  
**ORM:** Entity Framework Core 8.0.0  
**Status:** ✅ Production-ready schema
