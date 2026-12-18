Public Class Classrooms
    Private cid As Integer = Nothing

    Private Sub Classrooms_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

        fill()
        ' The equipment list is the longest value here, so that column takes up
        ' whatever width the window gains.
        Ui.FillWith(classview, 4)

        ' Keep a switched-off button's caption legible: Windows greys it out
        ' whatever ForeColor says.
        Ui.TrackEnabled(btnnew, btnupdate, btndelete, btnactivitylog)

        btnnew.Enabled = True
        btnupdate.Enabled = False
        btndelete.Enabled = False
    End Sub

    Public Sub fill()
        GetQuery("SELECT * FROM classrooms", "classrooms")
        classview.Items.Clear()
        For i = 0 To ds.Tables("classrooms").Rows.Count - 1
            classview.Items.Add(ds.Tables("classrooms").Rows(i).Item("classid").ToString)
            With classview.Items(i).SubItems
                .Add(ds.Tables("classrooms").Rows(i).Item("bldgname").ToString)
                .Add(ds.Tables("classrooms").Rows(i).Item("roomnum").ToString)
                .Add(ds.Tables("classrooms").Rows(i).Item("capacity").ToString)
                .Add(ds.Tables("classrooms").Rows(i).Item("equipment").ToString)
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
    Private Sub OpenClassroom(recordId As Integer)
        Using dlg As New DlgClassroom()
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
        OpenClassroom(0)
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If cid = Nothing Then
            MsgBox("Select a classroom to update.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        OpenClassroom(cid)
    End Sub

    Private Sub classview_SelectedIndexChanged(sender As Object, e As EventArgs) Handles classview.SelectedIndexChanged
        If classview.SelectedItems.Count = 0 Then
            cid = Nothing
            btnupdate.Enabled = False
            btndelete.Enabled = False
            Exit Sub
        End If

        cid = CInt(classview.SelectedItems(0).SubItems(0).Text)
        btnupdate.Enabled = True
        btndelete.Enabled = True
    End Sub

    Private Sub classview_DoubleClick(sender As Object, e As EventArgs) Handles classview.DoubleClick
        If classview.SelectedItems.Count = 0 Then Exit Sub
        OpenClassroom(CInt(classview.SelectedItems(0).SubItems(0).Text))
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If cid = Nothing Then
            MsgBox("Select a classroom to delete.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        If MsgBox("Are you sure you want to delete this classroom?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") <> MsgBoxResult.Yes Then Exit Sub

        Try
            RecordsLogic.DeleteClassroom(cid)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Delete")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not delete the classroom: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        fill()
        cid = Nothing
        btnupdate.Enabled = False
        btndelete.Enabled = False
        Toast.Notify("Classroom deleted successfully!")
    End Sub

End Class
