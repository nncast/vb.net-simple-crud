-- ============================================================================
--  simpleCRUD — database schema (SQLite)
--  Database file: dbstudent.db, created next to simpleCRUD.exe
--
--  You do not have to run this file by hand. It is compiled into the program
--  as an embedded resource, and the app runs it automatically the first time
--  it starts, when dbstudent.db does not exist yet. There is no server to
--  install, no user account and no password: the whole database is that one
--  file, and deleting it resets the app to a fresh install.
--
--  The copy here is kept so the schema is readable in the repository, and so
--  it can be run by hand against a database file if you want one built
--  outside the app:
--      sqlite3 dbstudent.db < dbstudent.sql
--
--  Referenced from:
--    Conn.vb          -> opens dbstudent.db, runs this script on first run
--    Classrooms.vb    -> classrooms
--    Courses.vb       -> courses
--    Departments.vb   -> departments
--    Instructors.vb   -> instructors
--    Schedules.vb     -> schedules
--
--  ---------------------------------------------------------------------------
--  How the tables relate
--  ---------------------------------------------------------------------------
--
--                         departments
--                        /           \
--                  courses           instructors
--                        \     |     /
--                         schedules  --- classrooms
--
--    * A course is run by one department, and an instructor belongs to one
--      department.
--    * A schedule is the row that ties everything together: it says which
--      course, taught by which instructor, meets in which classroom, on which
--      day and at what time.
--
--  Every foreign key is ON DELETE RESTRICT (SQLite's default), so a
--  department that still has courses or instructors cannot be deleted, and
--  neither can a course, instructor or classroom still used by a schedule.
--  The forms check for this first and explain what is in the way, so the
--  user sees a sentence rather than a constraint error.
--
--  Foreign keys are only enforced when the connection asks for them, which is
--  why the connection string in App.config sets "Foreign Keys=True".
--
--  Notes on the SQLite port (the app ran on MySQL/InnoDB until v0.3.0):
--    * INTEGER PRIMARY KEY AUTOINCREMENT replaces INT UNSIGNED AUTO_INCREMENT.
--      It is the row id, so the Add forms can still leave the id out of their
--      INSERTs and let SQLite assign one.
--    * Text columns are TEXT. SQLite does not enforce a VARCHAR length, so the
--      old VARCHAR(n) limits are not written here as though they were
--      enforced; the forms are what keep values to a sensible size.
--    * CHECK constraints replace the UNSIGNED column types, and unlike
--      UNSIGNED they apply the same way whether or not strict mode is on --
--      there is no strict mode in SQLite.
--    * No CHARACTER SET / COLLATE clauses: SQLite stores text as UTF-8 always.
--    * No ENGINE= clause: there is one storage engine.
-- ============================================================================

-- Dropped children first: a parent cannot be dropped while a child still
-- references it.
DROP TABLE IF EXISTS schedules;
DROP TABLE IF EXISTS courses;
DROP TABLE IF EXISTS instructors;
DROP TABLE IF EXISTS classrooms;
DROP TABLE IF EXISTS departments;

-- ----------------------------------------------------------------------------
-- departments
--   Full CRUD in Departments.vb. officelocation values come from
--   cmbofficelocation (Building A-D). phonenum is text so leading zeros,
--   dashes and "+" survive.
--   Parent of courses and instructors.
-- ----------------------------------------------------------------------------
CREATE TABLE departments (
  deptid          INTEGER PRIMARY KEY AUTOINCREMENT,
  deptname        TEXT    NOT NULL,
  depthead        TEXT    NOT NULL,
  phonenum        TEXT    NOT NULL,
  officelocation  TEXT    NOT NULL
);

-- ----------------------------------------------------------------------------
-- classrooms
--   Full CRUD in Classrooms.vb. bldgname values come from cmbbldgname
--   (Building A-E).
--   Parent of schedules.
-- ----------------------------------------------------------------------------
CREATE TABLE classrooms (
  classid    INTEGER PRIMARY KEY AUTOINCREMENT,
  bldgname   TEXT    NOT NULL,
  roomnum    TEXT    NOT NULL,
  capacity   INTEGER NOT NULL CHECK (capacity > 0),
  equipment  TEXT    NOT NULL,

  -- Two rooms cannot share a number inside the same building.
  UNIQUE (bldgname, roomnum)
);

-- ----------------------------------------------------------------------------
-- courses
--   Full CRUD in Courses.vb. credits comes from the numcredits NumericUpDown;
--   coursetype from cmbcoursetype (Core / Elective).
--   Belongs to a department; parent of schedules.
-- ----------------------------------------------------------------------------
CREATE TABLE courses (
  courseid    INTEGER PRIMARY KEY AUTOINCREMENT,
  deptid      INTEGER NOT NULL,
  coursename  TEXT    NOT NULL,
  credits     INTEGER NOT NULL CHECK (credits > 0),
  coursetype  TEXT    NOT NULL,

  FOREIGN KEY (deptid) REFERENCES departments (deptid)
);

CREATE INDEX idx_courses_deptid ON courses (deptid);

-- ----------------------------------------------------------------------------
-- instructors
--   Full CRUD in Instructors.vb.
--   Belongs to a department; parent of schedules.
-- ----------------------------------------------------------------------------
CREATE TABLE instructors (
  instrid  INTEGER PRIMARY KEY AUTOINCREMENT,
  deptid   INTEGER NOT NULL,
  fname    TEXT    NOT NULL,
  lname    TEXT    NOT NULL,
  email    TEXT    NOT NULL,

  -- One address, one person: it is how the school reaches them.
  UNIQUE (email),

  FOREIGN KEY (deptid) REFERENCES departments (deptid)
);

CREATE INDEX idx_instructors_deptid ON instructors (deptid);

-- ----------------------------------------------------------------------------
-- schedules
--   Full CRUD in Schedules.vb. dayofweek comes from cmbdayofweek
--   (Monday-Friday). timeslot is stored as text because the form saves
--   dtptimeslot.Text verbatim (e.g. "9:30:00 AM") and reads it back into the
--   same picker -- a TIME column would reject or mangle the AM/PM suffix.
--
--   This is the table that ties the others together: which course, taught by
--   which instructor, in which room, when.
-- ----------------------------------------------------------------------------
CREATE TABLE schedules (
  schedid    INTEGER PRIMARY KEY AUTOINCREMENT,
  courseid   INTEGER NOT NULL,
  instrid    INTEGER NOT NULL,
  classid    INTEGER NOT NULL,
  dayofweek  TEXT    NOT NULL,
  timeslot   TEXT    NOT NULL,

  -- A room holds one class at a time, and an instructor cannot teach two
  -- classes at once. Both are caught here rather than left to whoever is
  -- reading the timetable.
  UNIQUE (classid, dayofweek, timeslot),
  UNIQUE (instrid, dayofweek, timeslot),

  FOREIGN KEY (courseid) REFERENCES courses (courseid),
  FOREIGN KEY (instrid)  REFERENCES instructors (instrid),
  FOREIGN KEY (classid)  REFERENCES classrooms (classid)
);

CREATE INDEX idx_schedules_courseid ON schedules (courseid);
CREATE INDEX idx_schedules_instrid  ON schedules (instrid);
CREATE INDEX idx_schedules_classid  ON schedules (classid);

-- ----------------------------------------------------------------------------
--  activitylog
--    The audit trail. Every save and delete that goes through RecordsLogic
--    writes one line here, inside that operation's transaction: a save that
--    rolls back takes its line with it. Nobody signs in to this app, so a
--    line records what happened and when, not who. Read it from the Activity
--    log button on any form.
--
--    The app creates this table itself if it is missing, so an existing
--    database keeps working without anyone running a script.
-- ----------------------------------------------------------------------------
CREATE TABLE activitylog (
  logid    INTEGER PRIMARY KEY AUTOINCREMENT,
  module   TEXT    NOT NULL,
  action   TEXT    NOT NULL,
  recordid INTEGER,
  loggedat TEXT    NOT NULL DEFAULT (datetime('now', 'localtime'))
);

CREATE INDEX idx_activitylog_loggedat ON activitylog (loggedat);

-- ============================================================================
--  Seed data -- a few sample rows so each form's list isn't empty on first
--  run. Values match the forms' combo box options. Safe to delete, as long as
--  you delete schedules before the rows they point at.
--
--  Inserted parents first so the foreign keys resolve. The ids are written
--  out rather than left to AUTOINCREMENT, so the references below are easy
--  to follow.
-- ============================================================================

INSERT INTO departments (deptid, deptname, depthead, phonenum, officelocation) VALUES
  (1, 'Computer Science', 'Maria Santos', '555-1234', 'Building A'),
  (2, 'Mathematics',      'Jose Reyes',   '555-5678', 'Building C');

INSERT INTO classrooms (classid, bldgname, roomnum, capacity, equipment) VALUES
  (1, 'Building A', '101', 40, 'Projector, Whiteboard'),
  (2, 'Building B', '205', 30, 'Computers');

INSERT INTO courses (courseid, deptid, coursename, credits, coursetype) VALUES
  (1, 1, 'Introduction to Programming', 3, 'Core'),
  (2, 1, 'Web Development',             3, 'Elective');

INSERT INTO instructors (instrid, deptid, fname, lname, email) VALUES
  (1, 1, 'Ana',  'Cruz',       'ana.cruz@example.com'),
  (2, 2, 'Mark', 'Dela Rosa',  'mark.delarosa@example.com');

-- Intro to Programming with Ana Cruz in Building A 101 on Monday morning,
-- Web Development with Mark Dela Rosa in Building B 205 on Wednesday.
INSERT INTO schedules (schedid, courseid, instrid, classid, dayofweek, timeslot) VALUES
  (1, 1, 1, 1, 'Monday',    '8:00:00 AM'),
  (2, 2, 2, 2, 'Wednesday', '1:30:00 PM');
