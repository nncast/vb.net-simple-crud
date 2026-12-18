' Read-only view of the activity log. Nobody signs in to this app, so a line
' says what happened and when, not who. Reachable from every form, since
' there is no main menu.
Public Class ActivityLogForm

    Private Sub ActivityLogForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.FillWith(logview, 2)
        fill()
    End Sub

    Public Sub fill()
        If Not EnsureActivityLogTable() Then
            logview.Items.Clear()
            Return
        End If

        Dim search As String = txtsearch.Text.Trim()
        Dim query As String = "SELECT logid, module, action, recordid, loggedat FROM activitylog "
        If search <> "" Then
            query &= "WHERE module LIKE @s OR action LIKE @s OR loggedat LIKE @s "
        End If
        query &= "ORDER BY loggedat DESC, logid DESC"

        GetQuery(query, "activitylog", P("@s", "%" & search & "%"))
        logview.Items.Clear()

        For Each row As DataRow In ds.Tables("activitylog").Rows
            Dim item = logview.Items.Add(row("logid").ToString())
            With item.SubItems
                .Add(row("module").ToString())
                .Add(row("action").ToString())
                .Add(If(IsDBNull(row("recordid")), "N/A", "#" & row("recordid").ToString()))
                .Add(Stamp(row("loggedat")))
            End With
        Next
    End Sub

    ' SQLite hands back the timestamp as text and MySQL as a date, so both are
    ' shown the same way here rather than however each one spells it.
    Private Function Stamp(value As Object) As String
        If IsDBNull(value) Then Return ""
        Dim moment As Date
        If Date.TryParse(value.ToString(), moment) Then
            Return moment.ToString("yyyy-MM-dd HH:mm:ss")
        End If
        Return value.ToString()
    End Function

    Private Sub txtsearch_TextChanged(sender As Object, e As EventArgs) Handles txtsearch.TextChanged
        fill()
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

End Class
