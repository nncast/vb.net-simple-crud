' Add or edit one course.
'
' The caller sets RecordID -- 0 to add, an id to edit -- and reads the
' DialogResult: OK means the list behind should be refilled. The rules
' themselves are RecordsLogic's; this form only checks its own controls.
Public Class DlgCourse

    ' 0 means a new course.
    Public Property RecordID As Integer

    Private Sub DlgCourse_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbcoursetype.DropDownStyle = ComboBoxStyle.DropDownList

        ' Every course is run by a department, so the choices come from the
        ' departments table rather than being typed in.
        Lookup.Fill(cmbdept, "lookup_departments",
                    "SELECT deptid, deptname FROM departments ORDER BY deptname")

        If RecordID > 0 Then
            Me.Text = "Edit course"
            lbltitle.Text = "Edit course"
            txtcourseid.Text = RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New course"
            lbltitle.Text = "New course"
            txtcourseid.Text = "(new)"
        End If
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT * FROM courses WHERE courseid = @id", "dlg_course", P("@id", RecordID))
        If ds.Tables("dlg_course").Rows.Count = 0 Then
            MsgBox("That course is no longer there.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Gone")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Return
        End If

        Dim row As DataRow = ds.Tables("dlg_course").Rows(0)
        txtcoursename.Text = row.Item("coursename").ToString
        Lookup.SelectById(cmbdept, CInt(row.Item("deptid")))
        numcredits.Value = CInt(row.Item("credits"))
        cmbcoursetype.Text = row.Item("coursetype").ToString
    End Sub

    ' Only what this form can see. Everything else is RecordsLogic's to refuse.
    Private Function validfields() As Boolean
        If txtcoursename.Text.Trim = "" Or cmbcoursetype.Text.Trim = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Missing Information")
            Return False
        End If

        If Not Lookup.AllChosen(cmbdept) Then Return False

        If numcredits.Value <= 0 Then
            MsgBox("Credits must be greater than zero.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Validation Error")
            Return False
        End If

        Return True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not validfields() Then Exit Sub

        Try
        RecordsLogic.SaveCourse(RecordID, Lookup.SelectedId(cmbdept), txtcoursename.Text.Trim,
                                CInt(numcredits.Value), cmbcoursetype.Text.Trim)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Save")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not save the course: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Course updated successfully!", "Course added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
