<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Classrooms
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnlheader = New System.Windows.Forms.Panel()
        Me.lbltitle = New System.Windows.Forms.Label()
        Me.lblrecords = New System.Windows.Forms.Label()
        Me.classview = New System.Windows.Forms.ListView()
        Me.classid = New System.Windows.Forms.ColumnHeader()
        Me.bldgname = New System.Windows.Forms.ColumnHeader()
        Me.roomnum = New System.Windows.Forms.ColumnHeader()
        Me.capacity = New System.Windows.Forms.ColumnHeader()
        Me.equipment = New System.Windows.Forms.ColumnHeader()
        Me.btnnew = New Sash.UI.Controls.SashButton()
        Me.btnactivitylog = New Sash.UI.Controls.SashButton()
        Me.btnupdate = New Sash.UI.Controls.SashButton()
        Me.btndelete = New Sash.UI.Controls.SashButton()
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
        Me.pnlheader.Size = New System.Drawing.Size(1100, 56)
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
        Me.lbltitle.Text = "Classrooms"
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
        'classview
        '
        Me.classview.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.classview.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.classview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.classview.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.classid, Me.bldgname, Me.roomnum, Me.capacity, Me.equipment})
        Me.classview.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.classview.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.classview.FullRowSelect = True
        Me.classview.HideSelection = False
        Me.classview.Location = New System.Drawing.Point(24, 92)
        Me.classview.MultiSelect = False
        Me.classview.Name = "classview"
        Me.classview.Size = New System.Drawing.Size(1052, 392)
        Me.classview.TabIndex = 1
        Me.classview.UseCompatibleStateImageBehavior = False
        Me.classview.View = System.Windows.Forms.View.Details
        '
        'classid
        '
        Me.classid.Text = "ID"
        Me.classid.Width = 46
        '
        'bldgname
        '
        Me.bldgname.Text = "Building"
        Me.bldgname.Width = 110
        '
        'roomnum
        '
        Me.roomnum.Text = "Room"
        Me.roomnum.Width = 80
        '
        'capacity
        '
        Me.capacity.Text = "Capacity"
        Me.capacity.Width = 80
        '
        'equipment
        '
        Me.equipment.Text = "Equipment"
        Me.equipment.Width = 196
        '
        'btnnew
        '
        Me.btnnew.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnnew.Location = New System.Drawing.Point(24, 502)
        Me.btnnew.Name = "btnnew"
        Me.btnnew.Size = New System.Drawing.Size(104, 38)
        Me.btnnew.TabIndex = 10
        Me.btnnew.Text = "New"
        Me.btnnew.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btnupdate
        '
        Me.btnupdate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnupdate.Location = New System.Drawing.Point(136, 502)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(104, 38)
        Me.btnupdate.TabIndex = 11
        Me.btnupdate.Text = "Update"
        Me.btnupdate.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btndelete
        '
        Me.btndelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btndelete.Location = New System.Drawing.Point(248, 502)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(104, 38)
        Me.btndelete.TabIndex = 12
        Me.btndelete.Text = "Delete"
        Me.btndelete.Variant = Sash.UI.Controls.SashButtonVariant.Destructive
        '
        'btnactivitylog
        '
        Me.btnactivitylog.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnactivitylog.Location = New System.Drawing.Point(360, 502)
        Me.btnactivitylog.Name = "btnactivitylog"
        Me.btnactivitylog.Size = New System.Drawing.Size(116, 38)
        Me.btnactivitylog.TabIndex = 13
        Me.btnactivitylog.Text = "Activity log"
        Me.btnactivitylog.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'Classrooms
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1100, 564)
        Me.Controls.Add(Me.pnlheader)
        Me.Controls.Add(Me.lblrecords)
        Me.Controls.Add(Me.classview)
        Me.Controls.Add(Me.btnnew)
        Me.Controls.Add(Me.btnactivitylog)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btndelete)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.MinimumSize = New System.Drawing.Size(920, 580)
        Me.Name = "Classrooms"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Classrooms"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents lblrecords As System.Windows.Forms.Label
    Friend WithEvents classview As System.Windows.Forms.ListView
    Friend WithEvents classid As System.Windows.Forms.ColumnHeader
    Friend WithEvents bldgname As System.Windows.Forms.ColumnHeader
    Friend WithEvents roomnum As System.Windows.Forms.ColumnHeader
    Friend WithEvents capacity As System.Windows.Forms.ColumnHeader
    Friend WithEvents equipment As System.Windows.Forms.ColumnHeader
    Friend WithEvents btnactivitylog As Sash.UI.Controls.SashButton
    Friend WithEvents btnnew As Sash.UI.Controls.SashButton
    Friend WithEvents btnupdate As Sash.UI.Controls.SashButton
    Friend WithEvents btndelete As Sash.UI.Controls.SashButton
End Class
