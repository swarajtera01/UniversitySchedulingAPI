# SQLite Database Files: Complete Guide

## TL;DR (Too Long; Didn't Read)

**What are these 3 files?**
- `university.db` = Your actual database (permanent)
- `university.db-shm` = Temporary memory manager (auto-cleanup)
- `university.db-wal` = Temporary transaction log (auto-cleanup)

**Why do they exist?**
- **university.db**: Stores all your data permanently
- **university.db-wal**: Makes writes safe (crash recovery)
- **university.db-shm**: Enables multiple readers while someone writes

**What should I do?**
- ✅ Back up `university.db` (your real data)
- ✅ Let SQLite manage the other two files
- ❌ Don't delete any while app is running
- ❌ Don't worry about them cluttering disk

---

## 📚 Table of Contents

1. [Quick Overview](#quick-overview)
2. [The Three Files Explained](#the-three-files-explained)
3. [How They Work Together](#how-they-work-together)
4. [Practical Scenarios](#practical-scenarios)
5. [File Management](#file-management)
6. [Data Safety & Recovery](#data-safety--recovery)
7. [For Your API](#for-your-api)
8. [FAQ](#faq)

---

## Quick Overview

### Visual Diagram

```
┌─────────────────────────────────────┐
│  SQLite Database Files              │
├─────────────────────────────────────┤
│                                     │
│  university.db ✅                   │
│  └─ Your real database              │
│     (Always here, backup this!)     │
│                                     │
│  university.db-shm ⏰                │
│  └─ Temporary helper                │
│     (Auto-created/deleted)          │
│                                     │
│  university.db-wal ⏰                │
│  └─ Temporary helper                │
│     (Auto-created/deleted)          │
│                                     │
│  They work together to:             │
│  ✅ Keep data safe                  │
│  ✅ Enable concurrent access        │
│  ✅ Recover from crashes            │
│                                     │
└─────────────────────────────────────┘
```

### Summary Table

| File | Role | Permanent? | Size | Delete Safe? |
|------|------|-----------|------|--------------|
| `university.db` | Database storage | ✅ Yes | 500KB-1MB | ❌ NO |
| `university.db-shm` | Memory manager | ❌ No (temp) | ~64KB | ✅ YES (after shutdown) |
| `university.db-wal` | Transaction log | ❌ No (temp) | 32-256KB | ✅ YES (after shutdown) |

---

## The Three Files Explained

### 1. `university.db` - Main Database File

**What it is:**
- The core SQLite database file
- Contains all actual data
- Binary format (SQLite proprietary)

**What's inside:**
```
✅ SubjectAreas (CS, ENG)
✅ Courses (CS 101, CS 201, ENG 101)
✅ Terms (Fall 2026)
✅ Instructors (Ada Lovelace)
✅ Students (Alice Smith, Bob Jones)
✅ ScheduledOfferings (course instances)
✅ Meetings (when/where classes meet)
✅ Registrations (student enrollments)
✅ All indexes and constraints
```

**Characteristics:**
- **Size:** ~500 KB - 1 MB (grows with data)
- **Permanence:** Always persisted to disk ✅
- **Deletable:** NO - Your actual data! ⚠️
- **Auto-cleanup:** Never - Keeps accumulating data
- **Importance:** CRITICAL - Back this up! 🔒

**When used:**
```
Every time you: Read or write data
Result:         Database updated (or read) ✅
```

---

### 2. `university.db-shm` - Shared Memory File

**What it is:**
- Temporary memory mapping file
- Part of Write-Ahead Logging (WAL) infrastructure
- Enables concurrent operations

**Purpose:**
```
Primary job: Manage locks and shared memory
├─ Coordinates: Who can read/write
├─ Prevents: Conflicts between operations
├─ Enables: Multiple readers while someone writes
└─ Provides: Memory-mapped cache for speed
```

**Characteristics:**
- **Size:** ~64 KB (small, fixed)
- **Permanence:** Temporary, auto-created during operations
- **Deletable:** YES - Safe after app shuts down ✅
- **Auto-cleanup:** YES - Cleaned up automatically
- **Importance:** Helpful but not required to keep

**When created:**
```
During:  Active database operations
Exists:  While app is reading/writing
Deleted: When operations complete or app shuts down
```

**What it does:**
```
Enables: Multiple readers don't block each other
├─ Readers can read while someone writes
├─ Writers wait for their turn (queued in WAL)
├─ Prevents conflicts and data corruption
└─ Provides fast memory-mapped access
```

---

### 3. `university.db-wal` - Write-Ahead Log

**What it is:**
- Transaction log file
- Records pending changes before they're committed
- Write-Ahead Logging (WAL) mechanism

**Purpose:**
```
Primary job: Keep changes safe and recoverable
├─ Records: All writes before committing
├─ Enables: Crash recovery
├─ Allows: Readers to work during writes
└─ Guarantees: ACID transaction properties
```

**How it works:**

```
Traditional write (without WAL):
Step 1: Write to main file
Step 2: Commit
⚠️  Problem: If crash during write, data corrupted!

Write with WAL (what we use):
Step 1: Write to WAL file ✅ (safe log)
Step 2: Commit in WAL ✅ (logged)
Step 3: Later, merge WAL→DB ✅ (safe)
✅ Problem solved: Crash-safe!
```

**Characteristics:**
- **Size:** 32-256 KB (varies with transaction volume)
- **Permanence:** Temporary, exists during active transactions
- **Deletable:** YES - Safe after app shuts down ✅
- **Auto-cleanup:** YES - Cleaned up via checkpointing
- **Importance:** Critical - Ensures data safety

**When created:**
```
Created:  When database write starts
Exists:   During transaction processing
Persists: Until transaction commits
Deleted:  After checkpoint (WAL merged to DB)
```

---

## How They Work Together

### Simple Analogy

Think of it like a **bank vault with a notepad:**

```
university.db = The Main Vault
├─ Contains: All the actual money (data)
├─ Kept safe: Always locked
└─ You access this for reads & writes

university.db-wal = The Transaction Notepad
├─ Purpose: Records changes before putting in vault
├─ Keeps things safe: If power fails, you can recover
├─ Temporary: Discarded after changes are in vault

university.db-shm = The Security System
├─ Purpose: Manages who can read/write
├─ Allows: Multiple people to read while someone writes
├─ Temporary: Doesn't need to persist
```

### File Lifecycle During Operation

```
T0: App starts
    ├─ university.db exists ✅
    ├─ university.db-shm (not created yet)
    └─ university.db-wal (not created yet)

T1: Database operation starts
    ├─ university.db (used) ✅
    ├─ university.db-shm created ✅ (manages locks)
    └─ university.db-wal created ✅ (logs changes)

T2: During transaction
    ├─ university.db (locked from writes, reads OK)
    ├─ university.db-shm (growing with lock info)
    └─ university.db-wal (growing with changes)

T3: Commit
    ├─ WAL merged into DB ✅
    ├─ university.db updated ✅
    └─ WAL & SHM cleaned up ✅

T4: App idle
    ├─ university.db (persists)
    ├─ university.db-shm (deleted)
    └─ university.db-wal (deleted)
```

---

## Practical Scenarios

### Scenario 1: Student Registers for Course

```
Timeline:

T0: Student clicks "Register"
    └─ HTTP request sent

T1: Registration request arrives at API
    ├─ Validation checks run
    ├─ university.db-shm created ✅
    ├─ university.db-wal created ✅
    └─ Lock acquired in SHM

T2: Transaction processes
    ├─ New registration written to WAL ✅
    ├─ Database locked from other writes
    ├─ But other students CAN still read! ✅
    └─ Data is crash-safe

T3: Commit successful
    ├─ WAL flushed to university.db ✅
    ├─ Checkpoint triggered (WAL→DB merge)
    ├─ university.db updated (new entry added)
    └─ university.db-wal removed ✅

T4: Connection closes
    ├─ university.db-shm removed ✅
    └─ Request complete ✅
```

### Scenario 2: Concurrent Operations

```
Request 1: GET /api/offerings (Student 2 browsing courses)
Request 2: POST /api/registrations/register (Student 1 registering)

Timeline:

T1: Both requests arrive
    ├─ Request 1: Reads from university.db ✅
    ├─ Request 2: Writes to university.db-wal ✅
    └─ SHM manages access ✅

T2: Executing
    ├─ Request 1: Gets current data from DB ✅
    ├─ Request 2: Logging changes to WAL ✅
    ├─ No blocking! ✅
    └─ Both happen simultaneously ✅

T3: Request 2 commits
    ├─ WAL merged to DB
    ├─ New data in university.db

T4: Request 1 completes
    ├─ Got consistent, safe data ✅
    └─ Success! ✅

Result: Both operations succeeded, no conflicts! 🎉
```

### Scenario 3: Power Failure During Write

```
Before crash:
├─ university.db (has old data)
├─ university.db-wal (has uncommitted change)
└─ university.db-shm (has lock info)

System crashes... ⚡

After restart:
├─ SQLite detects incomplete WAL ✅
├─ Replays WAL into university.db OR rolls back
├─ Either completes the transaction OR discards it
└─ Data is consistent! ✅

Result: No corruption, no data loss! ✅
```

---

## File Management

### File Status at Different Times

**App Shutdown (Expected):**
```
✅ university.db (kept)
❌ university.db-shm (removed)
❌ university.db-wal (removed)
```

**App Idle (Expected):**
```
✅ university.db (kept)
❌ university.db-shm (not needed)
❌ university.db-wal (not needed)
```

**During Read Operation:**
```
✅ university.db (actively used)
⚠️ university.db-shm (might exist)
⚠️ university.db-wal (might exist)
```

**During Write Operation:**
```
✅ university.db (locked from new writes)
✅ university.db-shm (actively managing locks)
✅ university.db-wal (actively recording changes)
```

### Automatic Cleanup

```
Situation: Database operations complete

The system automatically:
├─ Checkpoints WAL into main database ✅
├─ Removes university.db-wal file ✅
├─ Removes university.db-shm file ✅
└─ Keeps only university.db ✅

No manual action needed! ✅
```

---

## Data Safety & Recovery

### ACID Guarantees

```
With Write-Ahead Logging (WAL):

Atomicity: ✅
  ├─ Transaction all-or-nothing
  ├─ Either fully commits or fully rolls back
  └─ No partial updates

Consistency: ✅
  ├─ Database constraints maintained
  ├─ Relationships preserved
  └─ All validation checks passed

Isolation: ✅
  ├─ Readers see consistent snapshots
  ├─ Writers don't block readers
  └─ WAL provides version history

Durability: ✅
  ├─ Committed data persists
  ├─ Survives system crashes
  └─ Checkpoint ensures durability
```

### Crash Recovery Mechanism

```
How WAL enables recovery:

1. Write happens
   └─ Changes logged to WAL first ✅

2. System crashes
   └─ WAL has all the information ✅

3. On restart, SQLite:
   ├─ Detects incomplete WAL ✅
   ├─ Replays all logged changes OR rolls back
   ├─ Ensures consistency ✅
   └─ Data never corrupted ✅

Result: Safe recovery, no data loss!
```

---

## For Your API

### What Gets Stored Where

**In university.db:**
```
✅ SubjectAreas (CS, ENG)
✅ Courses (CS 101, CS 201, ENG 101)
✅ Terms (Fall 2026)
✅ Instructors (Ada Lovelace)
✅ Students (Alice Smith, Bob Jones)
✅ ScheduledOfferings (2 instances)
✅ Meetings (4 class times)
✅ Registrations (student enrollments)
```

**In temporary files during operations:**
```
✅ Pending changes
✅ Transaction logs
✅ Lock information
✅ Memory caches
```

### Typical API Workflow

```
1. GET /api/offerings
   ├─ Reads from university.db only ✅
   └─ Temporary files not used

2. POST /api/registrations/register
   ├─ Creates university.db-wal ✅
   ├─ Creates university.db-shm ✅
   ├─ Writes registration
   ├─ Commits transaction
   └─ Files cleaned up ✅

3. GET /api/registrations/student/1/schedule
   ├─ While registration from step 2 happening
   ├─ Reads from university.db ✅
   ├─ Unblocked by write operation
   └─ Works perfectly! ✅
```

---

## FAQ

### Q: Why do I see three files sometimes?
**A:** Normal! During operations, SQLite creates all three. After operations complete, it automatically cleans up the temporary ones.

### Q: Do I need to back up all three files?
**A:** No. Only back up `university.db`. The other two are temporary and auto-managed.

### Q: Can I delete these files?
**A:** 
- `university.db`: ❌ NO - Your data!
- `university.db-wal`: ✅ YES, but only after app shutdown
- `university.db-shm`: ✅ YES, but only after app shutdown

### Q: What if university.db-wal is huge?
**A:** Unusual, indicates possible issue. Restart the app to trigger cleanup.

### Q: Will my app crash if these files exist?
**A:** No, they're supposed to be there. They're not a sign of problems.

### Q: Can I move these files to different folders?
**A:** Keep them together in the same folder. Don't split them up.

### Q: Do I need to understand WAL?
**A:** Helpful for understanding, but SQLite handles it automatically. You don't need to do anything.

### Q: How do I view the database contents?
**A:** Several options:
- Visual Studio: SQL Server Object Explorer → Connect to university.db
- Command line: `sqlite3 university.db` then use SQL commands
- DB Browser: Download "DB Browser for SQLite"

### Q: What does "checkpointing" mean?
**A:** It's when SQLite merges the WAL file into the main database file. After checkpoint, the WAL file is deleted.

### Q: Why not just write directly to the main file?
**A:** Because if there's a crash during write, data gets corrupted. WAL mode first writes to a safe log, then merges, ensuring safety.

### Q: Can multiple apps access the same database?
**A:** Yes, SQLite handles concurrent access well. That's what the SHM file is for - managing locks.

---

## Do's and Don'ts

### ✅ DO:
```
✅ Let SQLite manage these files automatically
✅ Back up university.db regularly
✅ Understand they're temporary and safe
✅ Use your API normally
✅ Trust SQLite's crash recovery
```

### ❌ DON'T:
```
❌ Delete files while app is running
❌ Move files to different folders separately
❌ Edit files manually
❌ Worry about .shm and .wal cluttering disk
❌ Try to understand the binary format
❌ Manually trigger checkpoints
```

---

## Performance Benefits

### Why This Setup is Better

```
Traditional (without WAL):
Writer blocks  →  Readers wait  →  No concurrency ❌

With WAL (what we use):
Writer uses -wal  →  Readers use -db  →  Both work! ✅

Benefits:
✅ Multiple readers don't block each other
✅ Readers don't block writers
✅ Writers don't block readers (much)
✅ Faster writes (log to fast file first)
✅ Crash-safe (transaction logged)
✅ Better for concurrent access
✅ Perfect for APIs with simultaneous requests
```

---

## Summary

### The Files:

- **university.db** = Your permanent database storage
- **university.db-shm** = Temporary memory manager for concurrency
- **university.db-wal** = Temporary transaction log for safety

### They Do:

```
✅ Enable safe, fast, concurrent operations
✅ Prevent data corruption
✅ Allow crash recovery
✅ Automatically manage themselves
```

### You Do:

```
✅ Use your API normally
✅ Back up university.db (your important file)
✅ Let SQLite handle the rest
✅ Don't manually manage temporary files
```

### Bottom Line:

**These three files work together to give you a reliable, fast, and safe SQLite database that supports concurrent operations while maintaining data integrity. They're automatically managed by SQLite - just let them do their job!** 🎉

---

**Status:** ✅ Complete and Comprehensive  
**Last Updated:** Current  
**Ready to Use:** Yes! 🚀
