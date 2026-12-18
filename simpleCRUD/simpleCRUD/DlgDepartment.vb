' Add or edit one department.
'
' The caller sets RecordID -- 0 to add, an id to edit -- and reads the
' DialogResult: OK means the list behind should be refilled. The rules
' themselves are RecordsLogic's; this form only checks its own controls.
Public Class DlgDepartment

    ' 0 means a new department.
    Public Property RecordID As Integer

    Private Sub DlgDepartment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbofficelocation.DropDownStyle = ComboBoxStyle.DropDownList

        If RecordID > 0 Then
            Me.Text = "Edit department"
            lbltitle.Text = "Edit department"
            txtdeptid.Text = RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New department"
            lbltitle.Text = "New department"
            txtdeptid.Text = "(new)"
        End If
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT * FROM departments WHERE deptid = @id", "dlg_department", P("@id", RecordID))
        If ds.Tables("dlg_department").Rows.Count = 0 Then
            MsgBox("That department is no longer there.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Gone")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Return
        End If

        Dim row As DataRow = ds.Tables("dlg_department").Rows(0)
        txtdeptname.Text = row.Item("deptname").ToString
        txtdepthead.Text = row.Item("depthead").ToString
        txtphonenum.Text = row.Item("phonenum").ToString
        cmbofficelocation.Text = row.Item("officelocation").ToString
    End Sub

    ' Only what this form can see. Everything else is RecordsLogic's to refuse.
    Private Function validfields() As Boolean
        ' An empty masked box still returns its "-" literal, so check MaskCompleted.
        If txtdeptname.Text.Trim = "" Or txtdepthead.Text.Trim = "" Or cmbofficelocation.Text.Trim = "" Or Not txtphonenum.MaskCompleted Then
            MsgBox("All fields are required!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Missing Information")
            Return False
        End If

        Return True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not validfields() Then Exit Sub

        Try
        RecordsLogic.SaveDepartment(RecordID, txtdeptname.Text.Trim, txtdepthead.Text.Trim,
                                    txtphonenum.Text.Trim, cmbofficelocation.Text.Trim)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Save")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not save the department: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Department updated successfully!", "Department added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
