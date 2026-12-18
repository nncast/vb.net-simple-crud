' Where the rules live.
'
' Each of the five forms used to hold its own INSERT, UPDATE and DELETE, so a
' rule only held as long as every form remembered it. They now call in here:
' one place per record type, each operation in a single transaction, each rule
' violation thrown as an ApplicationException with a message that can be shown
' to the user as it is. The forms check their own controls -- that a box has
' something in it, that a number parses -- and nothing more.
Module RecordsLogic

    ' ---- Departments -------------------------------------------------------

    ' Pass 0 as departmentId to add. Returns the department id.
    Public Function SaveDepartment(departmentId As Integer, name As String, head As String,
                                   phone As String, office As String) As Integer
        Dim adding As Boolean = departmentId <= 0
        name = If(name, "").Trim()

        If name = "" Then
            Throw New ApplicationException("A department name is required.")
        End If
        If CInt(GetValue("SELECT COUNT(*) FROM departments WHERE deptname = @n AND deptid <> @id",
                         P("@n", name), P("@id", If(adding, -1, departmentId)))) > 0 Then
            Throw New ApplicationException("A department with this name already exists.")
        End If

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO departments (deptname, depthead, phonenum, officelocation) " &
                        "VALUES (@n, @h, @p, @o)",
                        P("@n", name), P("@h", If(head, "").Trim()), P("@p", If(phone, "").Trim()),
                        P("@o", If(office, "").Trim()))
                departmentId = GetLastInsertedID()
            Else
                Execute("UPDATE departments SET deptname = @n, depthead = @h, phonenum = @p, officelocation = @o " &
                        "WHERE deptid = @id",
                        P("@n", name), P("@h", If(head, "").Trim()), P("@p", If(phone, "").Trim()),
                        P("@o", If(office, "").Trim()), P("@id", departmentId))
            End If

            LogActivity("Departments", If(adding, "Added department", "Updated department"), departmentId)
            CommitTransaction()
            Return departmentId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub DeleteDepartment(departmentId As Integer)
        Dim blocker As String = Lookup.FirstBlocker(departmentId,
                                                    "courses|deptid|course|courses",
                                                    "instructors|deptid|instructor|instructors")
        If blocker <> "" Then
            Throw New ApplicationException("This department still has " & blocker & ". Move or delete them first.")
        End If

        DeleteRecord("departments", "deptid", departmentId, "Departments", "Deleted department")
    End Sub

    ' ---- Classrooms --------------------------------------------------------

    Public Function SaveClassroom(classroomId As Integer, building As String, room As String,
                                  capacity As Integer, equipment As String) As Integer
        Dim adding As Boolean = classroomId <= 0
        building = If(building, "").Trim()
        room = If(room, "").Trim()

        If building = "" OrElse room = "" Then
            Throw New ApplicationException("A building and a room number are required.")
        End If
        If capacity <= 0 Then
            Throw New ApplicationException("Capacity must be a whole number greater than zero.")
        End If
        If CInt(GetValue("SELECT COUNT(*) FROM classrooms WHERE bldgname = @b AND roomnum = @r AND classid <> @id",
                         P("@b", building), P("@r", room), P("@id", If(adding, -1, classroomId)))) > 0 Then
            Throw New ApplicationException("That building already has a room with this number.")
        End If

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO classrooms (bldgname, roomnum, capacity, equipment) VALUES (@b, @r, @c, @e)",
                        P("@b", building), P("@r", room), P("@c", capacity), P("@e", If(equipment, "").Trim()))
                classroomId = GetLastInsertedID()
            Else
                Execute("UPDATE classrooms SET bldgname = @b, roomnum = @r, capacity = @c, equipment = @e " &
                        "WHERE classid = @id",
                        P("@b", building), P("@r", room), P("@c", capacity),
                        P("@e", If(equipment, "").Trim()), P("@id", classroomId))
            End If

            LogActivity("Classrooms", If(adding, "Added classroom", "Updated classroom"), classroomId)
            CommitTransaction()
            Return classroomId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub DeleteClassroom(classroomId As Integer)
        Dim blocker As String = Lookup.FirstBlocker(classroomId, "schedules|classid|schedule|schedules")
        If blocker <> "" Then
            Throw New ApplicationException("This room is used by " & blocker & ". Delete them first.")
        End If

        DeleteRecord("classrooms", "classid", classroomId, "Classrooms", "Deleted classroom")
    End Sub

    ' ---- Courses -----------------------------------------------------------

    Public Function SaveCourse(courseId As Integer, departmentId As Integer, name As String,
                               credits As Integer, courseType As String) As Integer
        Dim adding As Boolean = courseId <= 0
        name = If(name, "").Trim()

        If name = "" Then
            Throw New ApplicationException("A course name is required.")
        End If
        If credits <= 0 Then
            Throw New ApplicationException("Credits must be greater than zero.")
        End If
        RequireDepartment(departmentId)
        If CInt(GetValue("SELECT COUNT(*) FROM courses WHERE coursename = @n AND deptid = @d AND courseid <> @id",
                         P("@n", name), P("@d", departmentId), P("@id", If(adding, -1, courseId)))) > 0 Then
            Throw New ApplicationException("This department already has a course with that name.")
        End If

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO courses (deptid, coursename, credits, coursetype) VALUES (@d, @n, @c, @t)",
                        P("@d", departmentId), P("@n", name), P("@c", credits), P("@t", If(courseType, "").Trim()))
                courseId = GetLastInsertedID()
            Else
                Execute("UPDATE courses SET deptid = @d, coursename = @n, credits = @c, coursetype = @t " &
                        "WHERE courseid = @id",
                        P("@d", departmentId), P("@n", name), P("@c", credits),
                        P("@t", If(courseType, "").Trim()), P("@id", courseId))
            End If

            LogActivity("Courses", If(adding, "Added course", "Updated course"), courseId)
            CommitTransaction()
            Return courseId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub DeleteCourse(courseId As Integer)
        Dim blocker As String = Lookup.FirstBlocker(courseId, "schedules|courseid|schedule|schedules")
        If blocker <> "" Then
            Throw New ApplicationException("This course is used by " & blocker & ". Delete them first.")
        End If

        DeleteRecord("courses", "courseid", courseId, "Courses", "Deleted course")
    End Sub

    ' ---- Instructors -------------------------------------------------------

    Public Function SaveInstructor(instructorId As Integer, departmentId As Integer, firstName As String,
                                   lastName As String, email As String) As Integer
        Dim adding As Boolean = instructorId <= 0
        firstName = If(firstName, "").Trim()
        lastName = If(lastName, "").Trim()
        email = If(email, "").Trim()

        If firstName = "" OrElse lastName = "" Then
            Throw New ApplicationException("A first and last name are required.")
        End If
        If Not IsValidEmail(email) Then
            Throw New ApplicationException("Enter a valid email address, e.g. name@example.com.")
        End If
        RequireDepartment(departmentId)
        If CInt(GetValue("SELECT COUNT(*) FROM instructors WHERE email = @e AND instrid <> @id",
                         P("@e", email), P("@id", If(adding, -1, instructorId)))) > 0 Then
            Throw New ApplicationException("Another instructor already uses this email.")
        End If

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO instructors (deptid, fname, lname, email) VALUES (@d, @f, @l, @e)",
                        P("@d", departmentId), P("@f", firstName), P("@l", lastName), P("@e", email))
                instructorId = GetLastInsertedID()
            Else
                Execute("UPDATE instructors SET deptid = @d, fname = @f, lname = @l, email = @e WHERE instrid = @id",
                        P("@d", departmentId), P("@f", firstName), P("@l", lastName), P("@e", email),
                        P("@id", instructorId))
            End If

            LogActivity("Instructors", If(adding, "Added instructor", "Updated instructor"), instructorId)
            CommitTransaction()
            Return instructorId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub DeleteInstructor(instructorId As Integer)
        Dim blocker As String = Lookup.FirstBlocker(instructorId, "schedules|instrid|schedule|schedules")
        If blocker <> "" Then
            Throw New ApplicationException("This instructor teaches " & blocker & ". Delete them first.")
        End If

        DeleteRecord("instructors", "instrid", instructorId, "Instructors", "Deleted instructor")
    End Sub

    ' ---- Schedules ---------------------------------------------------------

    ' A room holds one class at a time and an instructor cannot teach two at
    ' once. The database enforces both; they are checked here first so the
    ' user gets a sentence naming the clash instead of a constraint error.
    Public Function SaveSchedule(scheduleId As Integer, courseId As Integer, instructorId As Integer,
                                 classroomId As Integer, dayOfWeek As String, timeSlot As String) As Integer
        Dim adding As Boolean = scheduleId <= 0
        dayOfWeek = If(dayOfWeek, "").Trim()
        timeSlot = If(timeSlot, "").Trim()

        If dayOfWeek = "" OrElse timeSlot = "" Then
            Throw New ApplicationException("A day and a time are required.")
        End If
        RequireRow("courses", "courseid", courseId, "Pick a course for this schedule.")
        RequireRow("instructors", "instrid", instructorId, "Pick an instructor for this schedule.")
        RequireRow("classrooms", "classid", classroomId, "Pick a room for this schedule.")

        Dim exceptThis As Integer = If(adding, -1, scheduleId)

        If CInt(GetValue("SELECT COUNT(*) FROM schedules WHERE classid = @c AND dayofweek = @d AND timeslot = @t AND schedid <> @id",
                         P("@c", classroomId), P("@d", dayOfWeek), P("@t", timeSlot), P("@id", exceptThis))) > 0 Then
            Throw New ApplicationException("That room is already booked on " & dayOfWeek & " at " & timeSlot & ".")
        End If
        If CInt(GetValue("SELECT COUNT(*) FROM schedules WHERE instrid = @i AND dayofweek = @d AND timeslot = @t AND schedid <> @id",
                         P("@i", instructorId), P("@d", dayOfWeek), P("@t", timeSlot), P("@id", exceptThis))) > 0 Then
            Throw New ApplicationException("That instructor is already teaching on " & dayOfWeek & " at " & timeSlot & ".")
        End If

        BeginTransaction()
        Try
            If adding Then
                Execute("INSERT INTO schedules (courseid, instrid, classid, dayofweek, timeslot) " &
                        "VALUES (@c, @i, @r, @d, @t)",
                        P("@c", courseId), P("@i", instructorId), P("@r", classroomId),
                        P("@d", dayOfWeek), P("@t", timeSlot))
                scheduleId = GetLastInsertedID()
            Else
                Execute("UPDATE schedules SET courseid = @c, instrid = @i, classid = @r, dayofweek = @d, timeslot = @t " &
                        "WHERE schedid = @id",
                        P("@c", courseId), P("@i", instructorId), P("@r", classroomId),
                        P("@d", dayOfWeek), P("@t", timeSlot), P("@id", scheduleId))
            End If

            LogActivity("Schedules", If(adding, "Added schedule", "Updated schedule"), scheduleId)
            CommitTransaction()
            Return scheduleId
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Function

    Public Sub DeleteSchedule(scheduleId As Integer)
        DeleteRecord("schedules", "schedid", scheduleId, "Schedules", "Deleted schedule")
    End Sub

    ' ---- Shared ------------------------------------------------------------

    ' The table and column names come from this module's own code, never from
    ' anything typed in, so they are safe to put straight into the SQL; the id
    ' is passed as a parameter.
    Private Sub DeleteRecord(table As String, idColumn As String, id As Integer,
                             moduleName As String, action As String)
        If CInt(GetValue("SELECT COUNT(*) FROM " & table & " WHERE " & idColumn & " = @id", P("@id", id))) = 0 Then
            Throw New ApplicationException("That record is no longer there. Refresh the list.")
        End If

        BeginTransaction()
        Try
            Execute("DELETE FROM " & table & " WHERE " & idColumn & " = @id", P("@id", id))
            LogActivity(moduleName, action, id)
            CommitTransaction()
        Catch
            RollbackTransaction()
            Throw
        End Try
    End Sub

    ' True for an address like name@example.com.
    Public Function IsValidEmail(email As String) As Boolean
        If email Is Nothing OrElse email.Contains(" ") OrElse Not email.Contains("@") Then Return False
        Try
            Return New Net.Mail.MailAddress(email).Address = email
        Catch ex As FormatException
            Return False
        End Try
    End Function

    Private Sub RequireDepartment(departmentId As Integer)
        RequireRow("departments", "deptid", departmentId, "Pick a department.")
    End Sub

    Private Sub RequireRow(table As String, idColumn As String, id As Integer, message As String)
        If id <= 0 OrElse CInt(GetValue("SELECT COUNT(*) FROM " & table & " WHERE " & idColumn & " = @id",
                                        P("@id", id))) = 0 Then
            Throw New ApplicationException(message)
        End If
    End Sub

End Module
