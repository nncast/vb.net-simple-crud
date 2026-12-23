' Add or edit one schedule.
'
' The caller sets RecordID -- 0 to add, an id to edit -- and reads the
' DialogResult: OK means the list behind should be refilled. The rules
' themselves are RecordsLogic's; this form only checks its own controls.
Public Class DlgSchedule

    ' 0 means a new schedule.
    Public Property RecordID As Integer

    Private Sub DlgSchedule_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbdayofweek.DropDownStyle = ComboBoxStyle.DropDownList

        Lookup.Fill(cmbcourse, "lookup_courses",
                    "SELECT courseid, coursename FROM courses ORDER BY coursename")
        Lookup.Fill(cmbinstructor, "lookup_instructors",
                    "SELECT instrid, lname, fname FROM instructors ORDER BY lname, fname", ", ")
        Lookup.Fill(cmbclassroom, "lookup_classrooms",
                    "SELECT classid, bldgname, roomnum FROM classrooms ORDER BY bldgname, roomnum", " ")

        If RecordID > 0 Then
            Me.Text = "Edit schedule"
            lbltitle.Text = "Edit schedule"
            txtschedid.Text = RecordID.ToString()
            LoadRecord()
        Else
            Me.Text = "New schedule"
            lbltitle.Text = "New schedule"
            txtschedid.Text = "(new)"
        End If
    End Sub

    Private Sub LoadRecord()
        GetQuery("SELECT * FROM schedules WHERE schedid = @id", "dlg_schedule", P("@id", RecordID))
        If ds.Tables("dlg_schedule").Rows.Count = 0 Then
            MsgBox("That schedule is no longer there.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Gone")
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Return
        End If

        Dim row As DataRow = ds.Tables("dlg_schedule").Rows(0)
        Lookup.SelectById(cmbcourse, CInt(row.Item("courseid")))
        Lookup.SelectById(cmbinstructor, CInt(row.Item("instrid")))
        Lookup.SelectById(cmbclassroom, CInt(row.Item("classid")))
        cmbdayofweek.Text = row.Item("dayofweek").ToString
        dtptimeslot.Text = row.Item("timeslot").ToString
    End Sub

    ' Only what this form can see. Everything else is RecordsLogic's to refuse.
    Private Function validfields() As Boolean
        If Not Ui.AllFilled(cmbcourse, cmbinstructor, cmbclassroom, cmbdayofweek, dtptimeslot) Then Return False

        ' The field says itself what is wrong with a time it cannot read.
        If Not dtptimeslot.IsValid Then
            dtptimeslot.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnsave_Click(sender As Object, e As EventArgs) Handles btnsave.Click
        If Not validfields() Then Exit Sub

        Try
        RecordsLogic.SaveSchedule(RecordID, Lookup.SelectedId(cmbcourse),
                                  Lookup.SelectedId(cmbinstructor), Lookup.SelectedId(cmbclassroom),
                                  cmbdayofweek.Text.Trim, dtptimeslot.Text)
        Catch ex As ApplicationException
            MsgBox(ex.Message, MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Cannot Save")
            Exit Sub
        Catch ex As Exception
            MsgBox("Could not save the schedule: " & ex.Message, MsgBoxStyle.Critical, "Error")
            Exit Sub
        End Try

        Toast.Notify(If(RecordID > 0, "Schedule updated successfully!", "Schedule added successfully!"))
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btncancel_Click(sender As Object, e As EventArgs) Handles btncancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
