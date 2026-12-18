Public Class Schedules

    Public adding As Boolean = False
    Public updating As Boolean = False
    Private cid As Integer = Nothing

    ' A schedule is the row that ties the other tables together: which course,
    ' taught by which instructor, in which room, on which day and at what time.
    ' The three combo boxes below hold LookupItem objects, so what gets saved
    ' is the id of a real course, instructor and classroom.

    Private Sub Schedules_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()
        fillLookups()

        fill()
        ' Course names are the longest values here, so that column takes up
        ' whatever width the window gains.
        Ui.FillWith(schedview, 1)

        ' Keep a switched-off button's caption legible: Windows greys it out
        ' whatever ForeColor says, and grey on the filled blue cannot be read.
        Ui.TrackEnabled(btnnew, btnupdate, btndelete, btncancel, btnsave)

        btnnew.Enabled = True
        btnsave.Enabled = False
        pnlinput.Enabled = False

        ' A schedule cannot be made without all three, so say so now rather
        ' than after the user has filled in the day and time.
        If Lookup.WarnIfEmpty(cmbcourse, "courses", "Courses") Then Exit Sub
        If Lookup.WarnIfEmpty(cmbinstructor, "instructors", "Instructors") Then Exit Sub
        Lookup.WarnIfEmpty(cmbclassroom, "classrooms", "Classrooms")
    End Sub

    ' The captions are joined here rather than in SQL: SQLite joins text with
    ' || where MySQL reads || as "or", so the queries keep to plain columns
    ' and the app runs the same SQL on either database.
    Private Sub fillLookups()
        Lookup.Fill(cmbcourse, "lookup_courses",
                    "SELECT courseid, coursename FROM courses ORDER BY coursename")
        Lookup.Fill(cmbinstructor, "lookup_instructors",
                    "SELECT instrid, lname, fname FROM instructors ORDER BY lname, fname", ", ")
        Lookup.Fill(cmbclassroom, "lookup_classrooms",
                    "SELECT classid, bldgname, roomnum FROM classrooms ORDER BY bldgname, roomnum", " ")
    End Sub

    Public Sub fill()
        ' Joined so the list reads as names rather than id numbers. The names
        ' are put together below rather than in the query, so the SQL stays
        ' the same on SQLite and MySQL.
        GetQuery("SELECT s.schedid, c.coursename, i.lname, i.fname, " &
                 "       r.bldgname, r.roomnum, s.dayofweek, s.timeslot " &
                 "FROM schedules s " &
                 "JOIN courses c     ON c.courseid = s.courseid " &
                 "JOIN instructors i ON i.instrid  = s.instrid " &
                 "JOIN classrooms r  ON r.classid  = s.classid " &
                 "ORDER BY s.schedid", "schedules")

        schedview.Items.Clear()
        For i = 0 To ds.Tables("schedules").Rows.Count - 1
            Dim row As DataRow = ds.Tables("schedules").Rows(i)
            schedview.Items.Add(row.Item("schedid").ToString)
            With schedview.Items(i).SubItems
                .Add(row.Item("coursename").ToString)
                .Add(row.Item("lname").ToString & ", " & row.Item("fname").ToString)
                .Add(row.Item("bldgname").ToString & " " & row.Item("roomnum").ToString)
                .Add(row.Item("dayofweek").ToString)
                .Add(row.Item("timeslot").ToString)
            End With
        Next
    End Sub

    Public Sub enablebuttons()
        btnnew.Enabled = 0
        btnupdate.Enabled = 0
        btndelete.Enabled = 0
        btncancel.Enabled = 1
        btnsave.Enabled = 1
    End Sub

    Public Sub disablebuttons()
        btnnew.Enabled = 1
        btnupdate.Enabled = 1
        btndelete.Enabled = 1
        btncancel.Enabled = 1
        btnsave.Enabled = 0
    End Sub

    Public Sub clearfields()
        txtschedid.Text = Nothing
        cmbcourse.SelectedIndex = -1
        cmbinstructor.SelectedIndex = -1
        cmbclassroom.SelectedIndex = -1
        cmbdayofweek.SelectedIndex = -1
        dtptimeslot.Value = DateTime.Now
    End Sub

    Private Function validfields() As Boolean
        If Not Lookup.AllChosen(cmbcourse, cmbinstructor, cmbclassroom) Then Return False

        If cmbdayofweek.Text.Trim = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Missing Information")
            Return False
        End If

        Return True
    End Function


    Private Sub btnactivitylog_Click(sender As Object, e As EventArgs) Handles btnactivitylog.Click
        Using log As New ActivityLogForm()
            log.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        enablebuttons()
        clearfields()
        cid = Nothing
        pnlinput.Enabled = True
        adding = True
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If cid = Nothing Then
            MsgBox("Select a schedule to update.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        enablebuttons()
        updating = True
        pnlinput.Enabled = True
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not validfields() Then Exit Sub

        Try
            RecordsLogic.SaveSchedule(If(adding, 0, cid), Lookup.SelectedId(cmbcourse),
                                      Lookup.SelectedId(cmbinstructor), Lookup.SelectedId(cmbclassroom),
                                      cmbdayofweek.Text.Trim, dtptimeslot.Text)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Save")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not save the schedule: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Dim message As String = If(adding, "Schedule added successfully!", "Schedule updated successfully!")
        fill()
        disablebuttons()
        clearfields()
        pnlinput.Enabled = False
        adding = False
        updating = False
        cid = Nothing
        Toast.Notify(message)
    End Sub

    Private Sub schedview_DoubleClick(sender As Object, e As EventArgs) Handles schedview.DoubleClick
        If adding Or updating Or schedview.SelectedItems.Count = 0 Then Exit Sub

        cid = CInt(schedview.SelectedItems(0).SubItems(0).Text)
        GetQuery("SELECT * FROM schedules WHERE schedid = @id", "schedule", P("@id", cid))
        If ds.Tables("schedule").Rows.Count = 0 Then Exit Sub

        Dim row As DataRow = ds.Tables("schedule").Rows(0)
        txtschedid.Text = row.Item("schedid").ToString
        Lookup.SelectById(cmbcourse, CInt(row.Item("courseid")))
        Lookup.SelectById(cmbinstructor, CInt(row.Item("instrid")))
        Lookup.SelectById(cmbclassroom, CInt(row.Item("classid")))
        cmbdayofweek.Text = row.Item("dayofweek").ToString
        dtptimeslot.Text = row.Item("timeslot").ToString

        btnupdate.Enabled = True
        btndelete.Enabled = True
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If cid = Nothing Then
            MsgBox("Select a schedule to delete.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this schedule?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") <> MsgBoxResult.Yes Then Exit Sub

        Try
            RecordsLogic.DeleteSchedule(cid)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Delete")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not delete the schedule: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        fill()
        clearfields()
        cid = Nothing
        disablebuttons()
        Toast.Notify("Schedule deleted successfully!")
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        If updating Then
            If MsgBox("Are you sure you want to cancel updating schedule information?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                updating = False
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                cid = Nothing
            End If
        ElseIf adding Then
            If MsgBox("Are you sure you want to cancel adding new schedule information?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                adding = False
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                cid = Nothing
            End If
        Else
            cid = Nothing
            adding = False
            updating = False
            disablebuttons()
            clearfields()
            pnlinput.Enabled = False
        End If
    End Sub

End Class
