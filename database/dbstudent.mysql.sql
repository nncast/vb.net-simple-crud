-- ============================================================================
--  simpleCRUD — database schema (MySQL / MariaDB)
--
--  This is the MySQL version of database/dbstudent.sqlite.sql. The two keep
--  the same tables, columns and constraints; only the dialect differs. If you
--  change one, change the other.
--
--  You only need this file if the app is set to use MySQL, which it is not by
--  default. In App.config (simpleCRUD.exe.config next to the program):
--
--      <add key="Database" value="MySQL"/>
--
--  You do not have to run this file by hand. It is compiled into the program,
--  and the app runs it the first time it starts against a database that does
--  not have its tables yet. Running it yourself works too:
--
--      mysql -u root -p dbstudent < dbstudent.mysql.sql
--
--  The app does not create the database itself, only the tables in it, so
--  make the empty database first if it is not there:
--
--      CREATE DATABASE dbstudent CHARACTER SET utf8mb4;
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
--  Every foreign key is ON DELETE RESTRICT, so a department that still has
--  courses or instructors cannot be deleted, and neither can a course,
--  instructor or classroom still used by a schedule. The forms check for this
--  first and explain what is in the way, so the user sees a sentence rather
--  than a constraint error.
--
--  Note on CHECK constraints: MySQL only enforces them from 8.0.16, and
--  MariaDB from 10.2. On an older server they are accepted and ignored, and
--  the forms' own validation is what stops a capacity of zero.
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
  deptid          INT UNSIGNED NOT NULL AUTO_INCREMENT,
  deptname        VARCHAR(100) NOT NULL,
  depthead        VARCHAR(100) NOT NULL,
  phonenum        VARCHAR(20)  NOT NULL,
  officelocation  VARCHAR(50)  NOT NULL,
  PRIMARY KEY (deptid)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ----------------------------------------------------------------------------
-- classrooms
--   Full CRUD in Classrooms.vb. bldgname values come from cmbbldgname
--   (Building A-E).
--   Parent of schedules.
-- ----------------------------------------------------------------------------
CREATE TABLE classrooms (
  classid    INT UNSIGNED NOT NULL AUTO_INCREMENT,
  bldgname   VARCHAR(50)  NOT NULL,
  roomnum    VARCHAR(20)  NOT NULL,
  capacity   INT UNSIGNED NOT NULL,
  equipment  VARCHAR(255) NOT NULL,
  PRIMARY KEY (classid),
  UNIQUE KEY uq_classrooms_room (bldgname, roomnum),
  CONSTRAINT ck_classrooms_capacity CHECK (capacity > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ----------------------------------------------------------------------------
-- courses
--   Full CRUD in Courses.vb. credits comes from the numcredits NumericUpDown;
--   coursetype from cmbcoursetype (Core / Elective).
--   Belongs to a department; parent of schedules.
-- ----------------------------------------------------------------------------
CREATE TABLE courses (
  courseid    INT UNSIGNED     NOT NULL AUTO_INCREMENT,
  deptid      INT UNSIGNED     NOT NULL,
  coursename  VARCHAR(100)     NOT NULL,
  credits     TINYINT UNSIGNED NOT NULL,
  coursetype  VARCHAR(20)      NOT NULL,
  PRIMARY KEY (courseid),
  KEY idx_courses_deptid (deptid),
  CONSTRAINT fk_courses_dept FOREIGN KEY (deptid) REFERENCES departments (deptid),
  CONSTRAINT ck_courses_credits CHECK (credits > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ----------------------------------------------------------------------------
-- instructors
--   Full CRUD in Instructors.vb.
--   Belongs to a department; parent of schedules.
-- ----------------------------------------------------------------------------
CREATE TABLE instructors (
  instrid  INT UNSIGNED NOT NULL AUTO_INCREMENT,
  deptid   INT UNSIGNED NOT NULL,
  fname    VARCHAR(50)  NOT NULL,
  lname    VARCHAR(50)  NOT NULL,
  email    VARCHAR(100) NOT NULL,
  PRIMARY KEY (instrid),
  UNIQUE KEY uq_instructors_email (email),
  KEY idx_instructors_deptid (deptid),
  CONSTRAINT fk_instructors_dept FOREIGN KEY (deptid) REFERENCES departments (deptid)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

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
  schedid    INT UNSIGNED NOT NULL AUTO_INCREMENT,
  courseid   INT UNSIGNED NOT NULL,
  instrid    INT UNSIGNED NOT NULL,
  classid    INT UNSIGNED NOT NULL,
  dayofweek  VARCHAR(10)  NOT NULL,
  timeslot   VARCHAR(20)  NOT NULL,
  PRIMARY KEY (schedid),

  -- A room holds one class at a time, and an instructor cannot teach two
  -- classes at once. Both are caught here rather than left to whoever is
  -- reading the timetable.
  UNIQUE KEY uq_schedules_room (classid, dayofweek, timeslot),
  UNIQUE KEY uq_schedules_instructor (instrid, dayofweek, timeslot),

  KEY idx_schedules_courseid (courseid),
  CONSTRAINT fk_schedules_course FOREIGN KEY (courseid) REFERENCES courses (courseid),
  CONSTRAINT fk_schedules_instructor FOREIGN KEY (instrid) REFERENCES instructors (instrid),
  CONSTRAINT fk_schedules_classroom FOREIGN KEY (classid) REFERENCES classrooms (classid)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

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
  logid    INT UNSIGNED NOT NULL AUTO_INCREMENT,
  module   VARCHAR(100) NOT NULL,
  action   VARCHAR(100) NOT NULL,
  recordid INT NULL,
  loggedat DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (logid),
  KEY idx_activitylog_loggedat (loggedat)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================================
--  Seed data -- a few sample rows so each form's list isn't empty on first
--  run. Values match the forms' combo box options. Safe to delete, as long as
--  you delete schedules before the rows they point at.
--
--  Inserted parents first so the foreign keys resolve. The ids are written
--  out rather than left to AUTO_INCREMENT, so the references below are easy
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
  (1, 1, 'Ana',  'Cruz',      'ana.cruz@example.com'),
  (2, 2, 'Mark', 'Dela Rosa', 'mark.delarosa@example.com');

-- Intro to Programming with Ana Cruz in Building A 101 on Monday morning,
-- Web Development with Mark Dela Rosa in Building B 205 on Wednesday.
INSERT INTO schedules (schedid, courseid, instrid, classid, dayofweek, timeslot) VALUES
  (1, 1, 1, 1, 'Monday',    '8:00:00 AM'),
  (2, 2, 2, 2, 'Wednesday', '1:30:00 PM');
