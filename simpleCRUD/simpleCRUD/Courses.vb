Public Class Courses

    Private cid As Integer = Nothing

    Private Sub Courses_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

        fill()
        ' The course name column takes up whatever width the window gains.
        Ui.FillWith(courseview, 1)

        ' Keep a switched-off button's caption legible: Windows greys it out
        ' whatever ForeColor says.
        Ui.TrackEnabled(btnnew, btnupdate, btndelete, btnactivitylog)

        btnnew.Enabled = True
        btnupdate.Enabled = False
        btndelete.Enabled = False

    End Sub

    Public Sub fill()
        ' Joined so the list shows the department's name, not its id.
        GetQuery("SELECT c.courseid, c.coursename, d.deptname, c.credits, c.coursetype " &
                 "FROM courses c " &
                 "JOIN departments d ON d.deptid = c.deptid " &
                 "ORDER BY c.courseid", "courses")
        courseview.Items.Clear()
        For i = 0 To ds.Tables("courses").Rows.Count - 1
            courseview.Items.Add(ds.Tables("courses").Rows(i).Item("courseid").ToString)
            With courseview.Items(i).SubItems
                .Add(ds.Tables("courses").Rows(i).Item("coursename").ToString)
                .Add(ds.Tables("courses").Rows(i).Item("deptname").ToString)
                .Add(ds.Tables("courses").Rows(i).Item("credits").ToString)
                .Add(ds.Tables("courses").Rows(i).Item("coursetype").ToString)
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
    Private Sub OpenCourse(recordId As Integer)
        Using dlg As New DlgCourse()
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
        OpenCourse(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If cid = Nothing Then
            MsgBox("Select a course to update.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        OpenCourse(cid)
    End Sub

    Private Sub courseview_SelectedIndexChanged(sender As Object, e As EventArgs) Handles courseview.SelectedIndexChanged
        If courseview.SelectedItems.Count = 0 Then
            cid = Nothing
            btnupdate.Enabled = False
            btndelete.Enabled = False
            Exit Sub
        End If

        cid = CInt(courseview.SelectedItems(0).SubItems(0).Text)
        btnupdate.Enabled = True
        btndelete.Enabled = True
    End Sub

    Private Sub courseview_DoubleClick(sender As Object, e As EventArgs) Handles courseview.DoubleClick
        If courseview.SelectedItems.Count = 0 Then Exit Sub
        OpenCourse(CInt(courseview.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If cid = Nothing Then
            MsgBox("Select a course to delete.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this course?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") <> MsgBoxResult.Yes Then Exit Sub

        Try
            RecordsLogic.DeleteCourse(cid)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Delete")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not delete the course: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        fill()
        cid = Nothing
        btnupdate.Enabled = False
        btndelete.Enabled = False
        Toast.Notify("Course deleted successfully!")
    End Sub

End Class
