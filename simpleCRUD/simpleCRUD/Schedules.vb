Public Class Schedules

    Private cid As Integer = Nothing

    ' A schedule is the row that ties the other tables together: which course,
    ' taught by which instructor, in which room, on which day and at what time.
    ' The three combo boxes below hold LookupItem objects, so what gets saved
    ' is the id of a real course, instructor and classroom.

    Private Sub Schedules_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AppIcon.Hook()
        Connect()

        fill()
        ' Course names are the longest values here, so that column takes up
        ' whatever width the window gains.
        Ui.FillWith(schedview, 1)

        ' Keep a switched-off button's caption legible: Windows greys it out
        ' whatever ForeColor says.
        Ui.TrackEnabled(btnnew, btnupdate, btndelete, btnactivitylog)

        btnnew.Enabled = True
        btnupdate.Enabled = False
        btndelete.Enabled = False

    End Sub

    ' The captions are joined here rather than in SQL: SQLite joins text with
    ' || where MySQL reads || as "or", so the queries keep to plain columns
    ' and the app runs the same SQL on either database.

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

    Private Sub btnactivitylog_Click(sender As Object, e As EventArgs) Handles btnactivitylog.Click
        Using log As New ActivityLogForm()
            log.ShowDialog(Me)
        End Using
    End Sub

    ' Add, edit and the list's double-click all go through the same dialog:
    ' it takes the id -- 0 to add -- and answers with its DialogResult.
    Private Sub OpenSchedule(recordId As Integer)
        Using dlg As New DlgSchedule()
            dlg.RecordID = recordId
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                fill()
                cid = Nothing
                btnupdate.Enabled = False
                btndelete.Enabled = False
            End If
        End Using
    End Sub

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        OpenSchedule(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If cid = Nothing Then
            MsgBox("Select a schedule to update.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        OpenSchedule(cid)
    End Sub

    Private Sub schedview_SelectedIndexChanged(sender As Object, e As EventArgs) Handles schedview.SelectedIndexChanged
        If schedview.SelectedItems.Count = 0 Then
            cid = Nothing
            btnupdate.Enabled = False
            btndelete.Enabled = False
            Exit Sub
        End If

        cid = CInt(schedview.SelectedItems(0).SubItems(0).Text)
        btnupdate.Enabled = True
        btndelete.Enabled = True
    End Sub

    Private Sub schedview_DoubleClick(sender As Object, e As EventArgs) Handles schedview.DoubleClick
        If schedview.SelectedItems.Count = 0 Then Exit Sub
        OpenSchedule(CInt(schedview.SelectedItems(0).SubItems(0).Text))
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
        cid = Nothing
        btnupdate.Enabled = False
        btndelete.Enabled = False
        Toast.Notify("Schedule deleted successfully!")
    End Sub

End Class
