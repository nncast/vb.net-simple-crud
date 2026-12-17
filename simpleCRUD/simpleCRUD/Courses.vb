Public Class Courses

    Public adding As Boolean = False
    Public updating As Boolean = False
    Private cid As Integer = Nothing

    Private Sub Courses_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Connect()

        ' Every course is run by a department, so the choices come from the
        ' departments table rather than being typed in.
        Lookup.Fill(cmbdept, "lookup_departments",
                    "SELECT deptid, deptname FROM departments ORDER BY deptname")

        fill()
        ' The course name column takes up whatever width the window gains.
        Ui.FillWith(courseview, 1)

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
        txtcourseid.Text = Nothing
        txtcoursename.Text = Nothing
        cmbdept.SelectedIndex = -1
        numcredits.Value = numcredits.Minimum
        cmbcoursetype.SelectedIndex = -1
    End Sub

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

    Private Sub btnnew_Click(sender As Object, e As EventArgs) Handles btnnew.Click
        enablebuttons()
        clearfields()
        cid = Nothing
        adding = True
        pnlinput.Enabled = True
    End Sub

    Private Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        If cid = Nothing Then
            MsgBox("Select a course to update.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
            Exit Sub
        End If

        enablebuttons()
        updating = True
        pnlinput.Enabled = True
    End Sub

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not validfields() Then Exit Sub

        If adding Then
            If SetQuery("INSERT INTO courses (deptid, coursename, credits, coursetype) VALUES (@deptid, @coursename, @credits, @coursetype)",
                        P("@deptid", Lookup.SelectedId(cmbdept)), P("@coursename", txtcoursename.Text.Trim),
                        P("@credits", CInt(numcredits.Value)), P("@coursetype", cmbcoursetype.Text.Trim)) Then
                fill()
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                adding = False
                updating = False
                Toast.Notify("Course added successfully!")
            End If
        ElseIf updating Then
            If SetQuery("UPDATE courses SET deptid = @deptid, coursename = @coursename, credits = @credits, coursetype = @coursetype WHERE courseid = @id",
                        P("@deptid", Lookup.SelectedId(cmbdept)), P("@coursename", txtcoursename.Text.Trim),
                        P("@credits", CInt(numcredits.Value)), P("@coursetype", cmbcoursetype.Text.Trim), P("@id", cid)) Then
                fill()
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                adding = False
                updating = False
                cid = Nothing
                Toast.Notify("Course updated successfully!")
            End If
        End If
    End Sub

    Private Sub courseview_DoubleClick(sender As Object, e As EventArgs) Handles courseview.DoubleClick
        If adding Or updating Or courseview.SelectedItems.Count = 0 Then Exit Sub

        cid = CInt(courseview.SelectedItems(0).SubItems(0).Text)
        GetQuery("SELECT * FROM courses WHERE courseid = @id", "course", P("@id", cid))
        If ds.Tables("course").Rows.Count = 0 Then Exit Sub

        Dim row As DataRow = ds.Tables("course").Rows(0)
        txtcourseid.Text = row.Item("courseid").ToString
        txtcoursename.Text = row.Item("coursename").ToString
        Lookup.SelectById(cmbdept, CInt(row.Item("deptid")))
        numcredits.Text = row.Item("credits").ToString
        cmbcoursetype.Text = row.Item("coursetype").ToString

        btnupdate.Enabled = True
        btndelete.Enabled = True
    End Sub

    Private Sub btndelete_Click(sender As Object, e As EventArgs) Handles btndelete.Click
        If cid = Nothing Then
            MsgBox("Select a course to delete.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "No Selection")
        ElseIf Lookup.BlockDelete(cid, "course", "schedules|courseid|scheduled class|scheduled classes") Then
            ' A scheduled class points at this course, so it has to stay.
        Else
            If MsgBox("Are you sure you want to delete this course?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirm Delete") = MsgBoxResult.Yes Then
                If SetQuery("DELETE FROM courses WHERE courseid = @id", P("@id", cid)) Then
                    fill()
                    clearfields()
                    cid = Nothing
                    disablebuttons()
                    Toast.Notify("Course deleted successfully!")
                End If
            End If
        End If
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        If updating Then
            If MsgBox("Are you sure you want to cancel updating course information?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
                updating = False
                disablebuttons()
                clearfields()
                pnlinput.Enabled = False
                cid = Nothing
            End If
        ElseIf adding Then
            If MsgBox("Are you sure you want to cancel adding new course information?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Cancel") = MsgBoxResult.Yes Then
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
