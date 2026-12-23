<h1 align="center">simpleCRUD</h1>

<p align="center">
  <img src="https://img.shields.io/badge/version-0.6.0-03658C?style=flat-square" alt="version">
  <img src="https://img.shields.io/badge/status-complete-1A7F37?style=flat-square" alt="status">
  <img src="https://img.shields.io/badge/VB.NET-Windows_Forms-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="VB.NET">
  <img src="https://img.shields.io/badge/.NET_Framework-4.8.1-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt=".NET Framework">
  <img src="https://img.shields.io/badge/SQLite-no_setup-003B57?style=flat-square&logo=sqlite&logoColor=white" alt="SQLite">
  <img src="https://img.shields.io/badge/or_MySQL-optional-4479A1?style=flat-square&logo=mysql&logoColor=white" alt="MySQL optional">
</p>

<p align="center">
  <b>Download v0.6.0:</b>
  <a href="https://github.com/nncast/vb.net-simple-crud/releases/download/v0.6.0/simpleCRUD-v0.6.0-Windows.zip">Windows (.zip)</a> ·
  <a href="https://github.com/nncast/vb.net-simple-crud/archive/refs/tags/v0.6.0.zip">Source (.zip)</a> ·
  <a href="https://www.youtube.com/watch?v=6MIb-sQymHw">Preview Video</a> |
  <a href="https://github.com/nncast/vb.net-simple-crud/releases">All releases</a>
</p>

**simpleCRUD** is a lightweight desktop application built with VB.NET, demonstrating basic Create, Read, Update, and Delete (CRUD) operations using either a SQLite or a MySQL database. Out of the box there is no database server to install and nothing to configure: the app creates its own database file the first time it runs. One setting switches it to MySQL for anyone who wants a server. It manages basic school records — **Classrooms, Courses, Departments, Instructors and Schedules** — each in its own form.
It is intended as a learning resource or starter template for developers building Windows Forms applications with database integration.

> **Current version: v0.6.0**. New fields and buttons that explain missing and wrong values right under the field. See [Releases](https://github.com/nncast/vb.net-simple-crud/releases) for what changed in each version.

<p align="center">
  <img src="assets/screenshots/classrooms.png" width="400" alt="Classrooms form"/>
  <img src="assets/screenshots/courses.png" width="400" alt="Courses form"/>
  <img src="assets/screenshots/instructors.png" width="400" alt="Instructors form"/>
  <img src="assets/screenshots/schedules.png" width="400" alt="Schedules form"/>
    <img src="assets/screenshots/departments.png" width="400" alt="Departments form"/>
  <br/>
  <img src="assets/screenshots/dialog-department.png" width="260" alt="The dialog that adds or edits a department"/>
  <img src="assets/screenshots/dialog-schedule.png" width="260" alt="The dialog that adds or edits a schedule"/>
</p>

## Features

| Module | Fields | Notes |
| --- | --- | --- |
| **Classrooms** | Building name, room number, capacity, equipment | Building picked from Building A–E |
| **Courses** | Course name, credits, course type | Credits with minus and plus buttons; type is Core / Elective |
| **Departments** | Department name, department head, phone number, office location | Office picked from Building A–D |
| **Instructors** | First name, last name, email | |
| **Schedules** | Day of week, time slot | Monday–Friday; time typed, or picked from a list |

Every form works the same way:

- The form itself is the list of records, and nothing else
- **New** opens a dialog with the fields blank → **Save** adds the record
- **Update**, or a **double-click** on a row, opens the same dialog on that record
- **Cancel**, Esc, or closing the dialog discards the edit and changes nothing
- Missing and wrong values are explained right under their field, and what you typed stays
- **Delete** asks first, and says what is in the way when something still points at the record
- **Activity log** shows every save and delete, newest first

## Development environment

| Category | Details |
| --- | --- |
| Language | Visual Basic .NET |
| UI | Windows Forms, with [Sash.UI](https://github.com/nncast/sash/tree/main/ui) fields and buttons |
| Framework | .NET Framework 4.8.1 |
| Database | SQLite (one file, no server) by default, or MySQL / MariaDB |
| Driver | System.Data.SQLite, MySql.Data |
| IDE | Visual Studio 2012 or later |

## Project structure

```
database/
  dbstudent.sqlite.sql      SQLite schema + sample data (compiled into the exe)
  dbstudent.mysql.sql       The same schema for MySQL (compiled into the exe)
simpleCRUD/
  simpleCRUD.sln            Visual Studio solution
  lib/System.Data.SQLite.dll  SQLite driver used by the project
  lib/MySql.Data.dll        MySQL driver, used only when MySQL is chosen
  lib/Sash.UI.dll           Themed fields and buttons
  lib/x86, lib/x64          Native SQLite engine, picked automatically at run time
  simpleCRUD/
    App.config              Which database to use, and the connection string for each
    Conn.vb                 Shared DB module: opens whichever database is chosen and builds it on first run; parameterized GetQuery (SELECT) / SetQuery (INSERT/UPDATE/DELETE)
    Classrooms.vb           Classrooms CRUD form
    Courses.vb              Courses CRUD form
    Departments.vb          Departments CRUD form
    Instructors.vb          Instructors CRUD form
    Schedules.vb            Schedules CRUD form (startup form)
    RecordsLogic.vb         Where the rules live: every save and delete, one transaction each, refusals as plain sentences
    Dlg*.vb                 One dialog per record type: takes an id (0 to add) and answers with its DialogResult
    ActivityLog.vb          Writes the audit trail; creates its table on first use
    ActivityLogForm.vb      Read-only view of the trail, opened from any form
    *.Designer.vb / *.resx  Form layouts
    Resources/              Images
    My Project/             App settings, startup form, assembly info
```

## Database

### Choosing SQLite or MySQL

The app runs on either. Open `simpleCRUD.exe.config` next to the program (or `App.config` when building) and change one word:

```xml
<add key="Database" value="SQLite"/>   <!-- the default -->
<add key="Database" value="MySQL"/>
```

**SQLite** is the default and needs nothing installed. The whole database is a single file, `dbstudent.db`, created next to `simpleCRUD.exe` the first time the app starts. Deleting that file resets the app to a fresh install; copying it is a backup.

**MySQL** (or MariaDB, such as the one in XAMPP) needs a server and an empty database to put the tables in:

```sql
CREATE DATABASE dbstudent CHARACTER SET utf8mb4;
```

Then point the `MySQL` connection string in the same file at it. The app creates its tables there the first time it starts; it does not create the database itself.

### Tables

| Table | Columns |
| --- | --- |
| `departments` | `deptid` (PK), `deptname`, `depthead`, `phonenum`, `officelocation` |
| `classrooms` | `classid` (PK), `bldgname`, `roomnum`, `capacity`, `equipment` |
| `courses` | `courseid` (PK), `deptid` → `departments`, `coursename`, `credits`, `coursetype` |
| `instructors` | `instrid` (PK), `deptid` → `departments`, `fname`, `lname`, `email` |
| `schedules` | `schedid` (PK), `courseid` → `courses`, `instrid` → `instructors`, `classid` → `classrooms`, `dayofweek`, `timeslot` |

```
                departments
               /           \
         courses           instructors
               \     |     /
                schedules  --- classrooms
```

A course is run by one department and an instructor belongs to one department. A schedule ties the rest together: which course, taught by whom, in which room, when.

Every foreign key is `ON DELETE RESTRICT`, so a department that still has courses or instructors cannot be deleted, and neither can a course, instructor or classroom still used by a schedule. The forms check first and say what is in the way. A room cannot be booked twice in one slot and an instructor cannot teach two classes at once.

Because a department is required, a fresh install needs one department before a course or instructor can be added. The forms say so when they open.

### Schema files

One schema per dialect, both compiled into the exe so the app can build either database itself:

| File | Used when |
| --- | --- |
| `database/dbstudent.sqlite.sql` | `Database` is `SQLite` |
| `database/dbstudent.mysql.sql` | `Database` is `MySQL` |

They describe the same tables and constraints. If you change one, change the other. You can also run them by hand:

```bash
sqlite3 dbstudent.db < database/dbstudent.sqlite.sql
mysql -u root -p dbstudent < database/dbstudent.mysql.sql
```

## Requirements

| Tool | Download |
| --- | --- |
| Visual Studio 2012 or later | [visualstudio.microsoft.com](https://visualstudio.microsoft.com/downloads/) |
| .NET Framework 4.8.1 or later | [dotnet.microsoft.com](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481) |
| SQLite driver (`System.Data.SQLite.dll`) | Included in `lib/` (from [system.data.sqlite.org](https://system.data.sqlite.org/)) |
| MySQL driver (`MySql.Data.dll`) | Included in `lib/` (from [Connector/NET](https://dev.mysql.com/downloads/connector/net/)) |
| Sash.UI (`Sash.UI.dll`) | Included in `lib/` (from [Sash](https://github.com/nncast/sash/releases)) |

No database server is required unless you choose MySQL.

## Setup and run instructions

**Windows build (no Visual Studio needed)**

1. Download [`simpleCRUD-v0.6.0-Windows.zip`](https://github.com/nncast/vb.net-simple-crud/releases/download/v0.6.0/simpleCRUD-v0.6.0-Windows.zip) from the [v0.6.0 release](https://github.com/nncast/vb.net-simple-crud/releases/tag/v0.6.0) and extract it.
2. Run `simpleCRUD.exe`.

That is the whole setup. On the first run the app creates `dbstudent.db` next to the exe, with the tables and a couple of sample rows already in it. To keep the database somewhere else, such as a shared folder, open `simpleCRUD.exe.config` in Notepad and put a full path in the `SQLite` connection string's `Data Source`. To use a MySQL server instead, see [Choosing SQLite or MySQL](#choosing-sqlite-or-mysql).

**From source**

1. Clone the repository, or download the [source .zip](https://github.com/nncast/vb.net-simple-crud/archive/refs/tags/v0.6.0.zip).
   ```bash
   git clone https://github.com/nncast/vb.net-simple-crud.git
   ```
2. Open `simpleCRUD/simpleCRUD.sln` in Visual Studio.
3. Build and run the project. The driver ships in the repository's `lib` folder, so nothing has to be installed for the reference to resolve.

The app opens the **Schedules** form by default, and there is no main menu linking the forms. To open another module, go to **Project → simpleCRUD Properties → Application → Startup form** and pick `Classrooms`, `Courses`, `Departments`, or `Instructors`.

## Troubleshooting

- **"Could not open the database".** The app could not create or open `dbstudent.db`. This usually means the folder it is running from is read-only, which happens when the exe is left inside the downloaded `.zip` or placed somewhere like `C:\Program Files`. Extract it to a normal folder, such as your Desktop or Documents, and run it from there.
- **The app starts with empty lists after it worked before.** `dbstudent.db` holds all the data. If it was deleted or the exe was moved to another folder, the app makes a fresh database and starts over. Look for the old file in the previous folder.
- **`Unable to load DLL 'SQLite.Interop.dll'`.** The `x86` and `x64` folders next to the exe are part of the program. Keep them when copying it somewhere else.
- **"Could not open the MySQL database".** The server is not running, or the `MySQL` connection string does not match it. Start it (in XAMPP, from the Control Panel) and check the server, port, user and password. The database named in the connection string has to exist already; the app creates only the tables inside it. To go back to the built-in database, set `Database` to `SQLite`.
- **"There are no departments yet".** Every course and instructor belongs to a department, so add one in the Departments form first.

---

*simpleCRUD · 2024 · VB.NET · Windows Forms · .NET Framework 4.8.1 · SQLite or MySQL*
