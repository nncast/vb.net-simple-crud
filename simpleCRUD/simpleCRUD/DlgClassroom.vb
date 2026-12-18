' Add or edit one classroom.
'
' The caller sets RecordID -- 0 to add, an id to edit -- and reads the
' DialogResult: OK means the list behind should be refilled. The rules
' themselves are RecordsLogic's; this form only checks its own controls.
Public Class DlgClassroom

    ' 0 means a new classroom.
    Public Property RecordID As Integer

    Private Sub DlgClassroom_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbbldgname.DropDownStyle = ComboBoxStyle.DropDownList

        If RecordID > 0 Then
            Me.Text = "Edit classroom"
            lbltitle.Text = "Edit classroom"
            txtclassid.Text = RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New classroom"
            lbltitle.Text = "New classroom"
            txtclassid.Text = "(new)"
        End If
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT * FROM classrooms WHERE classid = @id", "dlg_classroom", P("@id", RecordID))
        If ds.Tables("dlg_classroom").Rows.Count = 0 Then
            MsgBox("That classroom is no longer there.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Gone")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Return
        End If

        Dim row As DataRow = ds.Tables("dlg_classroom").Rows(0)
        cmbbldgname.Text = row.Item("bldgname").ToString
        txtroomnum.Text = row.Item("roomnum").ToString
        txtcapacity.Text = row.Item("capacity").ToString
        txtequipment.Text = row.Item("equipment").ToString
    End Sub

    ' Only what this form can see. Everything else is RecordsLogic's to refuse.
    Private Function validfields() As Boolean
        If cmbbldgname.Text.Trim = "" Or txtroomnum.Text.Trim = "" Or txtcapacity.Text.Trim = "" Or txtequipment.Text.Trim = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Missing Information")
            Return False
        End If

        Dim capacity As Integer
        If Not Integer.TryParse(txtcapacity.Text.Trim, capacity) OrElse capacity <= 0 Then
            MsgBox("Capacity must be a whole number greater than zero.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Validation Error")
            Return False
        End If

        Return True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not validfields() Then Exit Sub

        Try
        RecordsLogic.SaveClassroom(RecordID, cmbbldgname.Text.Trim, txtroomnum.Text.Trim,
                                   CInt(txtcapacity.Text.Trim), txtequipment.Text.Trim)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Save")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not save the classroom: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Classroom updated successfully!", "Classroom added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
