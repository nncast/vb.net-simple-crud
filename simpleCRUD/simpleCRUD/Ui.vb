' Small shared helpers for how the forms look and behave.
'
' Resizing: anchors in the designer already move and stretch the controls.
' What they cannot do is share out the extra width inside a ListView, so a
' maximised window would leave a band of empty grey after the last column.
' FillWith gives that leftover space to one column, chosen per form.
'
' Buttons: TrackEnabled keeps a switched-off button's caption readable.

Imports System.Drawing
Imports System.Windows.Forms

Module Ui

    ' Column index that soaks up the spare width, per list. Set by FillWith.
    Private ReadOnly fillColumn As New Dictionary(Of ListView, Integer)

    ' ------------------------------------------------------------------
    '  Buttons that stay readable when they are switched off
    ' ------------------------------------------------------------------
    ' Windows draws a disabled button's caption in grey whatever ForeColor
    ' says. On the filled blue Save button that grey was all but invisible, so
    ' a disabled button drops its fill and keeps only a grey outline: the
    ' caption then sits on white, where it reads clearly while still looking
    ' switched off.

    Private ReadOnly accent As Color = Color.FromArgb(3, 101, 140)
    Private ReadOnly disabledLine As Color = Color.FromArgb(201, 197, 192)

    ' Remembers how each button looks when it is live.
    Private ReadOnly liveFill As New Dictionary(Of Button, Color)
    Private ReadOnly liveText As New Dictionary(Of Button, Color)
    Private ReadOnly liveLine As New Dictionary(Of Button, Color)

    ' Call once from the form's Load, passing every button on it.
    Public Sub TrackEnabled(ParamArray buttons() As Button)
        For Each b As Button In buttons
            liveFill(b) = b.BackColor
            liveText(b) = b.ForeColor
            liveLine(b) = b.FlatAppearance.BorderColor
            AddHandler b.EnabledChanged, AddressOf ButtonEnabledChanged
            Repaint(b)
        Next
    End Sub

    Private Sub ButtonEnabledChanged(sender As Object, e As EventArgs)
        Repaint(DirectCast(sender, Button))
    End Sub

    Private Sub Repaint(b As Button)
        If Not liveFill.ContainsKey(b) Then Return

        If b.Enabled Then
            b.BackColor = liveFill(b)
            b.ForeColor = liveText(b)
            b.FlatAppearance.BorderColor = liveLine(b)
        Else
            ' White behind the grey caption, and an outline that no longer
            ' suggests the button can be pressed.
            b.BackColor = Color.White
            b.FlatAppearance.BorderColor = disabledLine
        End If
    End Sub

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
