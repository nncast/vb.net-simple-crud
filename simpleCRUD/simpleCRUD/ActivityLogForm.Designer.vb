<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ActivityLogForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlheader = New System.Windows.Forms.Panel()
        Me.lbltitle = New System.Windows.Forms.Label()
        Me.lblrecords = New System.Windows.Forms.Label()
        Me.logview = New System.Windows.Forms.ListView()
        Me.collogid = New System.Windows.Forms.ColumnHeader()
        Me.colmodule = New System.Windows.Forms.ColumnHeader()
        Me.colaction = New System.Windows.Forms.ColumnHeader()
        Me.colrecord = New System.Windows.Forms.ColumnHeader()
        Me.colwhen = New System.Windows.Forms.ColumnHeader()
        Me.lblsearch = New System.Windows.Forms.Label()
        Me.txtsearch = New System.Windows.Forms.TextBox()
        Me.btnclose = New System.Windows.Forms.Button()
        Me.pnlheader.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlheader
        '
        Me.pnlheader.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.pnlheader.Controls.Add(Me.lbltitle)
        Me.pnlheader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlheader.Location = New System.Drawing.Point(0, 0)
        Me.pnlheader.Name = "pnlheader"
        Me.pnlheader.Size = New System.Drawing.Size(900, 56)
        Me.pnlheader.TabIndex = 0
        '
        'lbltitle
        '
        Me.lbltitle.AutoSize = True
        Me.lbltitle.BackColor = System.Drawing.Color.Transparent
        Me.lbltitle.Font = New System.Drawing.Font("Segoe UI Semibold", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbltitle.Location = New System.Drawing.Point(22, 13)
        Me.lbltitle.Name = "lbltitle"
        Me.lbltitle.TabIndex = 0
        Me.lbltitle.Text = "Activity log"
        '
        'lblrecords
        '
        Me.lblrecords.AutoSize = True
        Me.lblrecords.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblrecords.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblrecords.Location = New System.Drawing.Point(24, 70)
        Me.lblrecords.Name = "lblrecords"
        Me.lblrecords.TabIndex = 0
        Me.lblrecords.Text = "RECORDS"
        '
        'lblsearch
        '
        Me.lblsearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblsearch.AutoSize = True
        Me.lblsearch.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblsearch.Location = New System.Drawing.Point(528, 69)
        Me.lblsearch.Name = "lblsearch"
        Me.lblsearch.TabIndex = 0
        Me.lblsearch.Text = "Search"
        '
        'txtsearch
        '
        Me.txtsearch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtsearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtsearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsearch.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtsearch.Location = New System.Drawing.Point(580, 66)
        Me.txtsearch.Name = "txtsearch"
        Me.txtsearch.Size = New System.Drawing.Size(296, 25)
        Me.txtsearch.TabIndex = 0
        '
        'logview
        '
        Me.logview.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.logview.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.logview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.logview.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.collogid, Me.colmodule, Me.colaction, Me.colrecord, Me.colwhen})
        Me.logview.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.logview.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.logview.FullRowSelect = True
        Me.logview.HideSelection = False
        Me.logview.Location = New System.Drawing.Point(24, 100)
        Me.logview.MultiSelect = False
        Me.logview.Name = "logview"
        Me.logview.Size = New System.Drawing.Size(852, 340)
        Me.logview.TabIndex = 1
        Me.logview.UseCompatibleStateImageBehavior = False
        Me.logview.View = System.Windows.Forms.View.Details
        '
        'collogid
        '
        Me.collogid.Text = "ID"
        Me.collogid.Width = 60
        '
        'colmodule
        '
        Me.colmodule.Text = "Screen"
        Me.colmodule.Width = 140
        '
        'colaction
        '
        Me.colaction.Text = "What happened"
        Me.colaction.Width = 280
        '
        'colrecord
        '
        Me.colrecord.Text = "Record"
        Me.colrecord.Width = 90
        '
        'colwhen
        '
        Me.colwhen.Text = "When"
        Me.colwhen.Width = 180
        '
        'btnclose
        '
        Me.btnclose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnclose.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnclose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclose.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclose.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnclose.Location = New System.Drawing.Point(772, 456)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(104, 38)
        Me.btnclose.TabIndex = 2
        Me.btnclose.Text = "Close"
        Me.btnclose.UseVisualStyleBackColor = False
        '
        'ActivityLogForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(900, 516)
        Me.Controls.Add(Me.pnlheader)
        Me.Controls.Add(Me.lblrecords)
        Me.Controls.Add(Me.lblsearch)
        Me.Controls.Add(Me.txtsearch)
        Me.Controls.Add(Me.logview)
        Me.Controls.Add(Me.btnclose)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.MinimumSize = New System.Drawing.Size(760, 460)
        Me.Name = "ActivityLogForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Activity log"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents lblrecords As System.Windows.Forms.Label
    Friend WithEvents logview As System.Windows.Forms.ListView
    Friend WithEvents collogid As System.Windows.Forms.ColumnHeader
    Friend WithEvents colmodule As System.Windows.Forms.ColumnHeader
    Friend WithEvents colaction As System.Windows.Forms.ColumnHeader
    Friend WithEvents colrecord As System.Windows.Forms.ColumnHeader
    Friend WithEvents colwhen As System.Windows.Forms.ColumnHeader
    Friend WithEvents lblsearch As System.Windows.Forms.Label
    Friend WithEvents txtsearch As System.Windows.Forms.TextBox
    Friend WithEvents btnclose As System.Windows.Forms.Button
End Class
