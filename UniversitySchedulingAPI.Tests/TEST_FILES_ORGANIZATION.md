# Test Files Organization

This document outlines the reorganized test structure for the University Scheduling API.

## Test Files by Endpoint

### 1. **OfferingsControllerTests.cs**
**Class:** `OfferingsControllerTests`  
**Endpoints Tested:**
- `GET /api/offerings` - GetOfferings()
- `GET /api/offerings/{id}` - GetOffering(id)
- `GET /api/offerings/admin/{id}` - GetOfferingAdmin(id)

**Test Cases (6 tests):**
| Test | Purpose |
|------|---------|
| `GetOfferings_Returns_All_Offerings_With_Valid_Data` | Verify all offerings returned with proper structure |
| `GetOfferings_Returns_Correct_Enrollment_Count` | Confirm enrollment counts are accurate |
| `GetOffering_Returns_Single_Offering_Details` | Verify single offering retrieval with details |
| `GetOffering_Returns_404_For_Invalid_Id` | Validate 404 handling for invalid ID |
| `GetOfferingAdmin_Returns_Offering_With_All_Registrations` | Confirm admin endpoint returns all registrations |
| `GetOfferingAdmin_Returns_Correct_Seats_Available` | Verify seat availability calculation |

---

### 2. **RegistrationsRegisterControllerTests.cs**
**Class:** `RegistrationsRegisterControllerTests`  
**Endpoint Tested:**
- `POST /api/registrations/register` - Register(request)

**Test Cases (8 tests):**

#### Success Scenarios (1 test):
| Test | Purpose |
|------|---------|
| `Register_Succeeds_With_Valid_Request` | Successful registration scenario |

#### Error Scenarios - Not Found (404) (2 tests):
| Test | Purpose |
|------|---------|
| `Register_Returns_404_For_Invalid_Student` | Validates student not found error |
| `Register_Returns_404_For_Invalid_Offering` | Validates offering not found error |

#### Error Scenarios - Bad Request (400) (3 tests):
| Test | Purpose |
|------|---------|
| `Register_Returns_BadRequest_When_Offering_Closed` | Validates offering status check |
| `Register_Returns_BadRequest_When_Registration_Period_Closed` | Validates term registration period (past) |
| `Register_Returns_BadRequest_When_Registration_Not_Yet_Open` | Validates term registration period (future) |

#### Error Scenarios - Conflict (409) (2 tests):
| Test | Purpose |
|------|---------|
| `Register_Returns_Conflict_When_Capacity_Reached` | Validates capacity constraint |
| `Register_Returns_Conflict_For_Duplicate_Registration` | Validates duplicate prevention |

---

### 3. **RegistrationsDropControllerTests.cs**
**Class:** `RegistrationsDropControllerTests`  
**Endpoint Tested:**
- `POST /api/registrations/drop` - Drop(request)

**Test Cases (4 tests):**

#### Success Scenarios (1 test):
| Test | Purpose |
|------|---------|
| `Drop_Succeeds_With_Valid_Request` | Successful drop scenario |

#### Error Scenarios - Not Found (404) (2 tests):
| Test | Purpose |
|------|---------|
| `Drop_Returns_404_For_Invalid_Registration` | Validates registration not found |
| `Drop_Returns_404_When_Student_Mismatch` | Validates student authorization check |

#### Error Scenarios - Bad Request (400) (1 test):
| Test | Purpose |
|------|---------|
| `Drop_Returns_BadRequest_When_Already_Dropped` | Validates already-dropped prevention |

---

### 4. **RegistrationsScheduleControllerTests.cs**
**Class:** `RegistrationsScheduleControllerTests`  
**Endpoint Tested:**
- `GET /api/registrations/student/{studentId}/schedule` - GetSchedule(studentId)

**Test Cases (4 tests):**

#### Empty Scenarios (1 test):
| Test | Purpose |
|------|---------|
| `GetSchedule_Returns_Empty_For_Student_With_No_Enrollments` | Validates empty schedule handling |

#### Filter Scenarios (1 test):
| Test | Purpose |
|------|---------|
| `GetSchedule_Returns_Enrolled_Courses_Only` | Verifies only enrolled courses returned (not dropped) |

#### Data Completeness Scenarios (2 tests):
| Test | Purpose |
|------|---------|
| `GetSchedule_Returns_Complete_Course_Details` | Confirms full course details included |
| `GetSchedule_Includes_Meeting_Times` | Verifies meeting information included |

---

### 5. **RegistrationsGetControllerTests.cs**
**Class:** `RegistrationsGetControllerTests`  
**Endpoint Tested:**
- `GET /api/registrations/student/{studentId}/registrations` - GetRegistrations(studentId)

**Test Cases (3 tests):**

#### All Registrations Scenarios (1 test):
| Test | Purpose |
|------|---------|
| `GetRegistrations_Returns_All_Student_Registrations` | Verifies all registrations returned (enrolled and dropped) |

#### Data Completeness Scenarios (1 test):
| Test | Purpose |
|------|---------|
| `GetRegistrations_Includes_Enrollment_Status` | Confirms status field and related data included |

#### Empty Scenarios (1 test):
| Test | Purpose |
|------|---------|
| `GetRegistrations_Returns_Empty_For_Student_With_No_Registrations` | Validates empty result handling |

---

## Test Summary

- **Total Test Files:** 5 + 1 legacy (RegistrationTests.cs)
- **Total Test Cases:** 36
- **Pass Rate:** 100% ✅

### Organization by HTTP Status Code

| Status | Count | Tests |
|--------|-------|-------|
| 200 OK | 16 | Success scenarios |
| 404 Not Found | 8 | Missing resource/auth checks |
| 400 Bad Request | 7 | Business rule violations |
| 409 Conflict | 3 | Duplicate/capacity violations |
| Empty Results | 2 | No data scenarios |

### Coverage Areas

✅ **Offerings Management**
- List all offerings
- Get single offering details
- Admin offering view with registrations

✅ **Student Registration**
- Register for courses
- Validate student existence
- Validate offering availability
- Check registration periods
- Enforce capacity limits
- Prevent duplicates

✅ **Course Drop**
- Drop enrolled courses
- Validate registration ownership
- Prevent double drops

✅ **Schedule Retrieval**
- Get student's active schedule
- Filter by enrollment status
- Include meeting times

✅ **Registration History**
- Retrieve all registrations (enrolled and dropped)
- Include enrollment status
- Handle empty histories
