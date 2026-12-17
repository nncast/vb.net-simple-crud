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
--  This file was reverse-engineered from the app's own CRUD code — every
--  table and column here exists because a SELECT/INSERT/UPDATE/DELETE in the
--  VB.NET forms actually reads or writes it. Referenced from:
--    Conn.vb          -> opens dbstudent.db, runs this script on first run
--    Classrooms.vb    -> classrooms
--    Courses.vb       -> courses
--    Departments.vb   -> departments
--    Instructors.vb   -> instructors
--    Schedules.vb     -> schedules
--
--  The five tables are independent — no form joins or looks up another
--  table, so there are no foreign keys between them.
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

-- ----------------------------------------------------------------------------
-- classrooms
--   Full CRUD in Classrooms.vb. bldgname values come from cmbbldgname
--   (Building A-E).
-- ----------------------------------------------------------------------------
DROP TABLE IF EXISTS classrooms;
CREATE TABLE classrooms (
  classid    INTEGER PRIMARY KEY AUTOINCREMENT,
  bldgname   TEXT    NOT NULL,
  roomnum    TEXT    NOT NULL,
  capacity   INTEGER NOT NULL CHECK (capacity > 0),
  equipment  TEXT    NOT NULL
);

-- ----------------------------------------------------------------------------
-- courses
--   Full CRUD in Courses.vb. credits comes from the numcredits NumericUpDown;
--   coursetype from cmbcoursetype (Core / Elective).
-- ----------------------------------------------------------------------------
DROP TABLE IF EXISTS courses;
CREATE TABLE courses (
  courseid    INTEGER PRIMARY KEY AUTOINCREMENT,
  coursename  TEXT    NOT NULL,
  credits     INTEGER NOT NULL CHECK (credits > 0),
  coursetype  TEXT    NOT NULL
);

-- ----------------------------------------------------------------------------
-- departments
--   Full CRUD in Departments.vb. officelocation values come from
--   cmbofficelocation (Building A-D). phonenum is text so leading zeros,
--   dashes and "+" survive.
-- ----------------------------------------------------------------------------
DROP TABLE IF EXISTS departments;
CREATE TABLE departments (
  deptid          INTEGER PRIMARY KEY AUTOINCREMENT,
  deptname        TEXT    NOT NULL,
  depthead        TEXT    NOT NULL,
  phonenum        TEXT    NOT NULL,
  officelocation  TEXT    NOT NULL
);

-- ----------------------------------------------------------------------------
-- instructors
--   Full CRUD in Instructors.vb.
-- ----------------------------------------------------------------------------
DROP TABLE IF EXISTS instructors;
CREATE TABLE instructors (
  instrid  INTEGER PRIMARY KEY AUTOINCREMENT,
  fname    TEXT    NOT NULL,
  lname    TEXT    NOT NULL,
  email    TEXT    NOT NULL
);

-- ----------------------------------------------------------------------------
-- schedules
--   Full CRUD in Schedules.vb. dayofweek comes from cmbdayofweek
--   (Monday-Friday). timeslot is stored as text because the form saves
--   dtptimeslot.Text verbatim (e.g. "9:30:00 AM") and reads it back into the
--   same picker -- a TIME column would reject or mangle the AM/PM suffix.
-- ----------------------------------------------------------------------------
DROP TABLE IF EXISTS schedules;
CREATE TABLE schedules (
  schedid    INTEGER PRIMARY KEY AUTOINCREMENT,
  dayofweek  TEXT    NOT NULL,
  timeslot   TEXT    NOT NULL
);

-- ============================================================================
--  Seed data -- a few sample rows so each form's list isn't empty on first
--  run. Values match the forms' combo box options. Safe to delete.
-- ============================================================================

INSERT INTO classrooms (bldgname, roomnum, capacity, equipment) VALUES
  ('Building A', '101', 40, 'Projector, Whiteboard'),
  ('Building B', '205', 30, 'Computers');

INSERT INTO courses (coursename, credits, coursetype) VALUES
  ('Introduction to Programming', 3, 'Core'),
  ('Web Development', 3, 'Elective');

INSERT INTO departments (deptname, depthead, phonenum, officelocation) VALUES
  ('Computer Science', 'Maria Santos', '555-1234', 'Building A'),
  ('Mathematics', 'Jose Reyes', '555-5678', 'Building C');

INSERT INTO instructors (fname, lname, email) VALUES
  ('Ana', 'Cruz', 'ana.cruz@example.com'),
  ('Mark', 'Dela Rosa', 'mark.delarosa@example.com');

INSERT INTO schedules (dayofweek, timeslot) VALUES
  ('Monday', '8:00:00 AM'),
  ('Wednesday', '1:30:00 PM');
