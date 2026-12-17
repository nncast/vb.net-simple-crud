Public Class Instructors

    Public adding As Boolean = False
    Public updating As Boolean = False
    Private cid As Integer = Nothing

    Private Sub Instructors_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

        ' Every instructor belongs to a department, so the choices come from
        ' the departments table rather than being typed in.
        Lookup.Fill(cmbdept, "lookup_departments",
                    "SELECT deptid, deptname FROM departments ORDER BY deptname")

        fill()
        ' Email addresses are the longest values here, so that column takes up
        ' whatever width the window gains.
        Ui.FillWith(insview, 3)

        ' Keep a switched-off button's caption legible: Windows greys it out
        ' whatever ForeColor says, and grey on the filled blue cannot be read.
        Ui.TrackEnabled(btnnew, btnupdate, btndelete, btncancel, btnsave)

        btnnew.Enabled = True
        btnsave.Enabled = False
        pnlinput.Enabled = False

        Lookup.WarnIfEmpty(cmbdept, "departments", "Departments")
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
        txtinstrid.Text = Nothing
        txtfname.Text = Nothing
        txtlname.Text = Nothing
        txtemail.Text = Nothing
        cmbdept.SelectedIndex = -1
    End Sub

    Private Function validfields() As Boolean
        If txtfname.Text.Trim = "" Or txtlname.Text.Trim = "" Or txtemail.Text.Trim = "" Then
            MsgBox("All fields are required!", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Missing Information")
            Return False
        End If

        If Not Lookup.AllChosen(cmbdept) Then Return False

        If Not IsValidEmail(txtemail.Text.Trim) Then
            MsgBox("Enter a valid email address, e.g. name@example.com.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Validation Error")
            Return False
        End If

        Return True
    End Function

    ' True for an address like name@example.com.
    Private Function IsValidEmail(email As String) As Boolean
        If email.Contains(" ") OrElse Not email.Contains("@") Then Return False
        Try
            Return New Net.Mail.MailAddress(email).Address = email
        Catch ex As FormatException
            Return False
        End Try
    End Function

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        enablebuttons()
        clearfields()
        cid = Nothing
        pnlinput.Enabled = True
        adding = True
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If cid = Nothing Then
            MsgBox("Select an instructor to update.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        enablebuttons()
        updating = True
        pnlinput.Enabled = True
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not validfields() Then Exit Sub

        If adding Then
            If SetQuery("INSERT INTO instructors (deptid, fname, lname, email) VALUES (@deptid, @fname, @lname, @email)",
                        P("@deptid", Lookup.SelectedId(cmbdept)), P("@fname", txtfname.Text.Trim),
                        P("@lname", txtlname.Text.Trim), P("@email", txtemail.Text.Trim)) Then
                fill()
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                adding = False
                updating = False
                Toast.Notify("Instructor added successfully!")
            End If
        ElseIf updating Then
            If SetQuery("UPDATE instructors SET deptid = @deptid, fname = @fname, lname = @lname, email = @email WHERE instrid = @id",
                        P("@deptid", Lookup.SelectedId(cmbdept)),
                        P("@fname", txtfname.Text.Trim), P("@lname", txtlname.Text.Trim), P("@email", txtemail.Text.Trim), P("@id", cid)) Then
                fill()
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                adding = False
                updating = False
                cid = Nothing
                Toast.Notify("Instructor updated successfully!")
            End If
        End If
    End Sub

    Private Sub insview_DoubleClick(sender As Object, e As EventArgs) Handles insview.DoubleClick
        If adding Or updating Or insview.SelectedItems.Count = 0 Then Exit Sub

        cid = CInt(insview.SelectedItems(0).SubItems(0).Text)
        GetQuery("SELECT * FROM instructors WHERE instrid = @id", "instructor", P("@id", cid))
        If ds.Tables("instructor").Rows.Count = 0 Then Exit Sub

        Dim row As DataRow = ds.Tables("instructor").Rows(0)
        txtinstrid.Text = row.Item("instrid").ToString
        txtfname.Text = row.Item("fname").ToString
        txtlname.Text = row.Item("lname").ToString
        txtemail.Text = row.Item("email").ToString
        Lookup.SelectById(cmbdept, CInt(row.Item("deptid")))

        btnupdate.Enabled = True
        btndelete.Enabled = True
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If cid = Nothing Then
            MsgBox("Select an instructor to delete.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
        ElseIf Lookup.BlockDelete(cid, "instructor", "schedules|instrid|scheduled class|scheduled classes") Then
            ' A scheduled class points at this instructor, so it has to stay.
        Else
            If MsgBox("Are you sure you want to delete this instructor?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
                If SetQuery("DELETE FROM instructors WHERE instrid = @id", P("@id", cid)) Then
                    fill()
                    clearfields()
                    cid = Nothing
                    disablebuttons()
                    Toast.Notify("Instructor deleted successfully!")
                End If
            End If
        End If
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        If updating Then
            If MsgBox("Are you sure you want to cancel updating instructor information?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                updating = False
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                cid = Nothing
            End If
        ElseIf adding Then
            If MsgBox("Are you sure you want to cancel adding new instructor information?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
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
