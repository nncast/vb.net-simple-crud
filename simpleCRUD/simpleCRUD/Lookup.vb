' Shared helpers for the combo boxes that pick a related record (the
' department a course belongs to, the room a class meets in, and so on) and
' for the checks that run before a record is deleted.
'
' A combo box holds LookupItem objects rather than plain text: the user reads
' the caption, the form saves the id. That is what keeps the tables in step
' with each other, instead of storing a typed-in name that nothing checks.

Imports System.Windows.Forms

' One row of a lookup list: the id that gets stored, and the text shown.
Public Class LookupItem
    Public ReadOnly Id As Integer
    Public ReadOnly Caption As String

    Public Sub New(id As Integer, caption As String)
        Me.Id = id
        Me.Caption = caption
    End Sub

    ' The combo box shows whatever ToString returns.
    Public Overrides Function ToString() As String
        Return Caption
    End Function
End Class

Module Lookup

    ' Fills a combo box from a query whose first column is the id. The columns
    ' after it make up the text shown, joined by separator -- so a caption
    ' like "Cruz, Ana" is built here from two plain columns rather than in the
    ' query, where SQLite's || means "join text" and MySQL's || means "or".
    ' Any previous contents are replaced.
    Public Sub Fill(box As ComboBox, cacheName As String, query As String, Optional separator As String = " ")
        GetQuery(query, cacheName)

        box.Items.Clear()
        For Each row As DataRow In ds.Tables(cacheName).Rows
            Dim parts As New List(Of String)
            For column As Integer = 1 To row.Table.Columns.Count - 1
                parts.Add(row.Item(column).ToString())
            Next
            box.Items.Add(New LookupItem(CInt(row.Item(0)), String.Join(separator, parts.ToArray())))
        Next
        box.SelectedIndex = -1
    End Sub

    ' The id behind the current choice, or 0 when nothing is chosen.
    Public Function SelectedId(box As ComboBox) As Integer
        Dim item As LookupItem = TryCast(box.SelectedItem, LookupItem)
        If item Is Nothing Then Return 0
        Return item.Id
    End Function

    ' Picks the entry with this id, or clears the box when the id is not in the
    ' list (the record it pointed at was deleted, say).
    Public Sub SelectById(box As ComboBox, id As Integer)
        For i As Integer = 0 To box.Items.Count - 1
            Dim item As LookupItem = TryCast(box.Items(i), LookupItem)
            If item IsNot Nothing AndAlso item.Id = id Then
                box.SelectedIndex = i
                Return
            End If
        Next
        box.SelectedIndex = -1
    End Sub

    ' True when every one of these boxes has a choice. When one does not, it
    ' says which, and puts the cursor there.
    Public Function AllChosen(ParamArray boxes() As ComboBox) As Boolean
        For Each box As ComboBox In boxes
            If SelectedId(box) = 0 Then
                MsgBox("Choose a value for every list before saving.", MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Missing Information")
                box.Focus()
                Return False
            End If
        Next
        Return True
    End Function

    ' True when a lookup has nothing to choose from, with a sentence saying
    ' what has to be created first. Used when a form opens, so the user is not
    ' left wondering why an empty list will not let them save.
    Public Function WarnIfEmpty(box As ComboBox, whatIsMissing As String, createdWhere As String) As Boolean
        If box.Items.Count > 0 Then Return False

        MsgBox("There are no " & whatIsMissing & " yet, and every record here needs one." & vbCrLf & vbCrLf &
               "Add one in the " & createdWhere & " form first, then come back.",
               MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Nothing to choose from")
        Return True
    End Function

    ' ------------------------------------------------------------------
    '  Delete checks
    ' ------------------------------------------------------------------
    ' The database refuses to delete a record another table still points at.
    ' Left alone that surfaces as a constraint error, so the forms ask these
    ' questions first and say what is in the way in a plain sentence.

    ' How many rows of childTable point at this id.
    ' The table and column names come from the forms' own code, never from
    ' anything typed in, so they are safe to put straight into the SQL; the id
    ' is passed as a parameter.
    Public Function CountReferences(childTable As String, childColumn As String, id As Integer) As Integer
        Dim value As Object = GetValue("SELECT COUNT(*) FROM " & childTable & " WHERE " & childColumn & " = @id", P("@id", id))
        If value Is Nothing Then Return 0
        Return CInt(value)
    End Function

    ' Describes the first thing standing in the way of deleting this record,
    ' or "" when nothing is. Each check reads "table|column|singular|plural",
    ' e.g. "schedules|classid|schedule|schedules".
    Public Function FirstBlocker(id As Integer, ParamArray checks() As String) As String
        For Each check As String In checks
            Dim parts() As String = check.Split("|"c)
            Dim count As Integer = CountReferences(parts(0), parts(1), id)
            If count > 0 Then
                Return count & " " & If(count = 1, parts(2), parts(3))
            End If
        Next
        Return ""
    End Function

    ' Runs the checks and, when something points at this record, explains why
    ' it cannot go. Returns True when the delete is blocked.
    Public Function BlockDelete(id As Integer, noun As String, ParamArray checks() As String) As Boolean
        Dim blocker As String = FirstBlocker(id, checks)
        If blocker = "" Then Return False

        MsgBox("This " & noun & " still has " & blocker & " attached to it." & vbCrLf & vbCrLf &
               "Delete or reassign those first, so no record is left pointing at something that no longer exists.",
               MsgBoxStyle.Information + MsgBoxStyle.OkOnly, "Still in use")
        Return True
    End Function

End Module
