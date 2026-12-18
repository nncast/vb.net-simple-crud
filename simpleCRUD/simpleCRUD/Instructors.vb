Public Class Instructors

    Private cid As Integer = Nothing

    Private Sub Instructors_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

        fill()
        ' Email addresses are the longest values here, so that column takes up
        ' whatever width the window gains.
        Ui.FillWith(insview, 3)

        ' Keep a switched-off button's caption legible: Windows greys it out
        ' whatever ForeColor says.
        Ui.TrackEnabled(btnnew, btnupdate, btndelete, btnactivitylog)

        btnnew.Enabled = True
        btnupdate.Enabled = False
        btndelete.Enabled = False

    End Sub

    Public Sub fill()
        ' Joined so the list shows the department's name, not its id.
        GetQuery("SELECT i.instrid, i.fname, i.lname, i.email, d.deptname " &
                 "FROM instructors i " &
                 "JOIN departments d ON d.deptid = i.deptid " &
                 "ORDER BY i.instrid", "instructors")
        insview.Items.Clear()
        For i = 0 To ds.Tables("instructors").Rows.Count - 1
            insview.Items.Add(ds.Tables("instructors").Rows(i).Item("instrid").ToString)
            With insview.Items(i).SubItems
                .Add(ds.Tables("instructors").Rows(i).Item("fname").ToString)
                .Add(ds.Tables("instructors").Rows(i).Item("lname").ToString)
                .Add(ds.Tables("instructors").Rows(i).Item("email").ToString)
                .Add(ds.Tables("instructors").Rows(i).Item("deptname").ToString)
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
    Private Sub OpenInstructor(recordId As Integer)
        Using dlg As New DlgInstructor()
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
        OpenInstructor(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If cid = Nothing Then
            MsgBox("Select a instructor to update.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        OpenInstructor(cid)
    End Sub

    Private Sub insview_SelectedIndexChanged(sender As Object, e As EventArgs) Handles insview.SelectedIndexChanged
        If insview.SelectedItems.Count = 0 Then
            cid = Nothing
            btnupdate.Enabled = False
            btndelete.Enabled = False
            Exit Sub
        End If

        cid = CInt(insview.SelectedItems(0).SubItems(0).Text)
        btnupdate.Enabled = True
        btndelete.Enabled = True
    End Sub

    Private Sub insview_DoubleClick(sender As Object, e As EventArgs) Handles insview.DoubleClick
        If insview.SelectedItems.Count = 0 Then Exit Sub
        OpenInstructor(CInt(insview.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If cid = Nothing Then
            MsgBox("Select a instructor to delete.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this instructor?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") <> MsgBoxResult.Yes Then Exit Sub

        Try
            RecordsLogic.DeleteInstructor(cid)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Delete")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not delete the instructor: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        fill()
        cid = Nothing
        btnupdate.Enabled = False
        btndelete.Enabled = False
        Toast.Notify("Instructor deleted successfully!")
    End Sub

End Class
