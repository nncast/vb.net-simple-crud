Public Class Departments

    Private cid As Integer = Nothing

    Private Sub Departments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

        fill()
        ' Department names are the longest values here, so that column takes
        ' up whatever width the window gains.
        Ui.FillWith(deptview, 1)

        ' Keep a switched-off button's caption legible: Windows greys it out
        ' whatever ForeColor says.
        Ui.TrackEnabled(btnnew, btnupdate, btndelete, btnactivitylog)

        btnnew.Enabled = True
        btnupdate.Enabled = False
        btndelete.Enabled = False
    End Sub

    Public Sub fill()
        GetQuery("SELECT * FROM departments", "departments")
        deptview.Items.Clear()
        For i = 0 To ds.Tables("departments").Rows.Count - 1
            deptview.Items.Add(ds.Tables("departments").Rows(i).Item("deptid").ToString)
            With deptview.Items(i).SubItems
                .Add(ds.Tables("departments").Rows(i).Item("deptname").ToString)
                .Add(ds.Tables("departments").Rows(i).Item("depthead").ToString)
                .Add(ds.Tables("departments").Rows(i).Item("phonenum").ToString)
                .Add(ds.Tables("departments").Rows(i).Item("officelocation").ToString)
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
    Private Sub OpenDepartment(recordId As Integer)
        Using dlg As New DlgDepartment()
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
        OpenDepartment(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If cid = Nothing Then
            MsgBox("Select a department to update.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        OpenDepartment(cid)
    End Sub

    Private Sub deptview_SelectedIndexChanged(sender As Object, e As EventArgs) Handles deptview.SelectedIndexChanged
        If deptview.SelectedItems.Count = 0 Then
            cid = Nothing
            btnupdate.Enabled = False
            btndelete.Enabled = False
            Exit Sub
        End If

        cid = CInt(deptview.SelectedItems(0).SubItems(0).Text)
        btnupdate.Enabled = True
        btndelete.Enabled = True
    End Sub

    Private Sub deptview_DoubleClick(sender As Object, e As EventArgs) Handles deptview.DoubleClick
        If deptview.SelectedItems.Count = 0 Then Exit Sub
        OpenDepartment(CInt(deptview.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click_1(sender As Object, e As EventArgs) Handles btndelete.Click
        If cid = Nothing Then
            MsgBox("Select a department to delete.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this department?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") <> MsgBoxResult.Yes Then Exit Sub

        Try
            RecordsLogic.DeleteDepartment(cid)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Delete")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not delete the department: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        fill()
        cid = Nothing
        btnupdate.Enabled = False
        btndelete.Enabled = False
        Toast.Notify("Department deleted successfully!")
    End Sub

End Class
