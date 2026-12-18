' Add or edit one instructor.
'
' The caller sets RecordID -- 0 to add, an id to edit -- and reads the
' DialogResult: OK means the list behind should be refilled. The rules
' themselves are RecordsLogic's; this form only checks its own controls.
Public Class DlgInstructor

    ' 0 means a new instructor.
    Public Property RecordID As Integer

    Private Sub DlgInstructor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Every instructor belongs to a department, so the choices come from
        ' the departments table rather than being typed in.
        Lookup.Fill(cmbdept, "lookup_departments",
                    "SELECT deptid, deptname FROM departments ORDER BY deptname")

        If RecordID > 0 Then
            Me.Text = "Edit instructor"
            lbltitle.Text = "Edit instructor"
            txtinstrid.Text = RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New instructor"
            lbltitle.Text = "New instructor"
            txtinstrid.Text = "(new)"
        End If
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT * FROM instructors WHERE instrid = @id", "dlg_instructor", P("@id", RecordID))
        If ds.Tables("dlg_instructor").Rows.Count = 0 Then
            MsgBox("That instructor is no longer there.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Gone")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Return
        End If

        Dim row As DataRow = ds.Tables("dlg_instructor").Rows(0)
        txtfname.Text = row.Item("fname").ToString
        txtlname.Text = row.Item("lname").ToString
        txtemail.Text = row.Item("email").ToString
        Lookup.SelectById(cmbdept, CInt(row.Item("deptid")))
    End Sub

    ' Only what this form can see. Everything else is RecordsLogic's to refuse.
    Private Function validfields() As Boolean
        If txtfname.Text.Trim = "" Or txtlname.Text.Trim = "" Or txtemail.Text.Trim = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Missing Information")
            Return False
        End If

        If Not Lookup.AllChosen(cmbdept) Then Return False

        Return True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not validfields() Then Exit Sub

        Try
        RecordsLogic.SaveInstructor(RecordID, Lookup.SelectedId(cmbdept), txtfname.Text.Trim,
                                    txtlname.Text.Trim, txtemail.Text.Trim)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Save")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not save the instructor: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Instructor updated successfully!", "Instructor added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
