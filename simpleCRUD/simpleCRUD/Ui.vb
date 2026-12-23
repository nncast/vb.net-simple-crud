' Small shared helpers for how the forms look and behave.
'
' Resizing: anchors in the designer already move and stretch the controls.
' What they cannot do is share out the extra width inside a ListView, so a
' maximised window would leave a band of empty grey after the last column.
' FillWith gives that leftover space to one column, chosen per form.
'
' Colours: UseTheme gives the Sash.UI controls this app's palette.
'
' Checking: AllFilled and Refuse show what is wrong under the field itself.

Imports System.Drawing
Imports System.Windows.Forms
Imports Sash.UI.Controls
Imports Sash.UI.Theming

Module Ui

    ' ------------------------------------------------------------------
    '  Colours
    ' ------------------------------------------------------------------
    ' The app's own palette, handed to the Sash.UI controls. They read it as they
    ' are created, so this runs before the first form does (ApplicationEvents.vb).
    ' SashTheme.Validate lists any pair here that is too faint to read.
    Public Sub UseTheme()
        SashTheme.Current = New SashTheme() With {
            .Page = Color.FromArgb(247, 246, 244),
            .Surface = Color.White,
            .SurfaceBorder = Color.FromArgb(224, 220, 214),
            .Ink = Color.FromArgb(42, 40, 38),
            .InkMuted = Color.FromArgb(87, 83, 78),
            .Accent = Color.FromArgb(3, 101, 140),
            .AccentHover = Color.FromArgb(2, 84, 117),
            .AccentPressed = Color.FromArgb(2, 66, 92),
            .AccentSubtle = Color.FromArgb(231, 242, 247),
            .OnAccent = Color.White,
            .Danger = Color.FromArgb(164, 35, 26),
            .DangerHover = Color.FromArgb(139, 29, 21),
            .DangerPressed = Color.FromArgb(113, 23, 17),
            .Outline = Color.FromArgb(124, 119, 113),
            .OutlineFocus = Color.FromArgb(3, 101, 140),
            .Disabled = Color.FromArgb(236, 234, 230),
            .DisabledInk = Color.FromArgb(95, 91, 86)}
    End Sub

    ' ------------------------------------------------------------------
    '  Checking a dialog's fields
    ' ------------------------------------------------------------------

    ' True when every one of these fields has something in it. Each one that does
    ' not says so underneath itself, and the cursor goes to the first.
    Public Function AllFilled(ParamArray fields() As SashField) As Boolean
        Dim first As SashField = Nothing
        For Each field As SashField In fields
            If field.Text.Trim() = "" Then
                Mark(field, "This is required.")
                If first Is Nothing Then first = field
            Else
                field.ErrorText = ""
            End If
        Next
        If first IsNot Nothing Then first.Focus()
        Return first Is Nothing
    End Function

    ' Says what is wrong under one field and puts the cursor there. Always False,
    ' so a check can end with "Return Ui.Refuse(...)".
    Public Function Refuse(field As SashField, message As String) As Boolean
        Mark(field, message)
        field.Focus()
        Return False
    End Function

    ' The message goes away as soon as the field is changed. A list needs its own
    ' event: picking an entry does not raise TextChanged.
    Private Sub Mark(field As SashField, message As String)
        field.ErrorText = message
        RemoveHandler field.TextChanged, AddressOf ClearMark
        AddHandler field.TextChanged, AddressOf ClearMark

        Dim list As SashComboBox = TryCast(field, SashComboBox)
        If list Is Nothing Then Return
        RemoveHandler list.SelectedIndexChanged, AddressOf ClearMark
        AddHandler list.SelectedIndexChanged, AddressOf ClearMark
    End Sub

    Private Sub ClearMark(sender As Object, e As EventArgs)
        DirectCast(sender, SashField).ErrorText = ""
    End Sub

    ' ------------------------------------------------------------------
    '  Lists that fill their width
    ' ------------------------------------------------------------------

    ' Column index that soaks up the spare width, per list. Set by FillWith.
    Private ReadOnly fillColumn As New Dictionary(Of ListView, Integer)

    ' Makes columnIndex of this list grow and shrink with the list, so the
    ' columns always span its full width. Call once, from the form's Load.
    Public Sub FillWith(list As ListView, columnIndex As Integer)
        fillColumn(list) = columnIndex
        AddHandler list.Resize, AddressOf ListResized
        Stretch(list)
    End Sub

    Private Sub ListResized(sender As Object, e As EventArgs)
        Stretch(DirectCast(sender, ListView))
    End Sub

    Private Sub Stretch(list As ListView)
        Dim target As Integer
        If Not fillColumn.TryGetValue(list, target) Then Return
        If target < 0 OrElse target >= list.Columns.Count Then Return

        ' Width the other columns already take.
        Dim used As Integer = 0
        For i As Integer = 0 To list.Columns.Count - 1
            If i <> target Then used += list.Columns(i).Width
        Next

        ' ClientSize already excludes the border; take off a little more so a
        ' vertical scrollbar appearing does not push the last column out of
        ' view and bring a horizontal scrollbar with it.
        Dim available As Integer = list.ClientSize.Width - used - SystemInformation.VerticalScrollBarWidth - 4

        ' Never collapse the column to nothing: below this the list keeps its
        ' natural width and scrolls sideways, which is the honest result when
        ' the window is genuinely too narrow.
        Const minimum As Integer = 80
        If available < minimum Then available = minimum

        If list.Columns(target).Width <> available Then list.Columns(target).Width = available
    End Sub

End Module
