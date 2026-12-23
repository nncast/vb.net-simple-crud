<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DlgSchedule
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
        Me.btnsave = New Sash.UI.Controls.SashButton()
        Me.btncancel = New Sash.UI.Controls.SashButton()
        Me.cmbcourse = New Sash.UI.Controls.SashComboBox()
        Me.cmbinstructor = New Sash.UI.Controls.SashComboBox()
        Me.cmbclassroom = New Sash.UI.Controls.SashComboBox()
        Me.cmbdayofweek = New Sash.UI.Controls.SashComboBox()
        Me.lbldtptimeslot = New System.Windows.Forms.Label()
        Me.dtptimeslot = New System.Windows.Forms.DateTimePicker()
        Me.lblidcaption = New System.Windows.Forms.Label()
        Me.txtschedid = New System.Windows.Forms.Label()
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
        Me.pnlheader.Size = New System.Drawing.Size(368, 56)
        Me.pnlheader.TabIndex = 90
        '
        'lbltitle
        '
        Me.lbltitle.AutoSize = True
        Me.lbltitle.BackColor = System.Drawing.Color.Transparent
        Me.lbltitle.Font = New System.Drawing.Font("Segoe UI Semibold", 13.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lbltitle.Location = New System.Drawing.Point(20, 15)
        Me.lbltitle.Name = "lbltitle"
        Me.lbltitle.TabIndex = 0
        Me.lbltitle.Text = "New schedule"
        '
        'cmbcourse
        '
        Me.cmbcourse.LabelText = "Course"
        Me.cmbcourse.Location = New System.Drawing.Point(20, 72)
        Me.cmbcourse.Name = "cmbcourse"
        Me.cmbcourse.Size = New System.Drawing.Size(328, 76)
        Me.cmbcourse.TabIndex = 2
        '
        'cmbinstructor
        '
        Me.cmbinstructor.LabelText = "Instructor"
        Me.cmbinstructor.Location = New System.Drawing.Point(20, 156)
        Me.cmbinstructor.Name = "cmbinstructor"
        Me.cmbinstructor.Size = New System.Drawing.Size(328, 76)
        Me.cmbinstructor.TabIndex = 3
        '
        'cmbclassroom
        '
        Me.cmbclassroom.LabelText = "Classroom"
        Me.cmbclassroom.Location = New System.Drawing.Point(20, 240)
        Me.cmbclassroom.Name = "cmbclassroom"
        Me.cmbclassroom.Size = New System.Drawing.Size(328, 76)
        Me.cmbclassroom.TabIndex = 4
        '
        'cmbdayofweek
        '
        Me.cmbdayofweek.Items.AddRange(New Object() {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday"})
        Me.cmbdayofweek.LabelText = "Day of week"
        Me.cmbdayofweek.Location = New System.Drawing.Point(20, 324)
        Me.cmbdayofweek.Name = "cmbdayofweek"
        Me.cmbdayofweek.Size = New System.Drawing.Size(328, 76)
        Me.cmbdayofweek.TabIndex = 5
        '
        'lbldtptimeslot
        '
        Me.lbldtptimeslot.AutoSize = True
        Me.lbldtptimeslot.Location = New System.Drawing.Point(17, 408)
        Me.lbldtptimeslot.Name = "lbldtptimeslot"
        Me.lbldtptimeslot.TabIndex = 0
        Me.lbldtptimeslot.Text = "Time slot"
        '
        'dtptimeslot
        '
        Me.dtptimeslot.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtptimeslot.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtptimeslot.Location = New System.Drawing.Point(20, 431)
        Me.dtptimeslot.Name = "dtptimeslot"
        Me.dtptimeslot.ShowUpDown = True
        Me.dtptimeslot.Size = New System.Drawing.Size(328, 25)
        Me.dtptimeslot.TabIndex = 6
        '
        'lblidcaption
        '
        Me.lblidcaption.AutoSize = True
        Me.lblidcaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblidcaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblidcaption.Location = New System.Drawing.Point(17, 502)
        Me.lblidcaption.Name = "lblidcaption"
        Me.lblidcaption.TabIndex = 0
        Me.lblidcaption.Text = "Record ID"
        '
        'txtschedid
        '
        Me.txtschedid.AutoSize = True
        Me.txtschedid.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtschedid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtschedid.Location = New System.Drawing.Point(94, 502)
        Me.txtschedid.Name = "txtschedid"
        Me.txtschedid.TabIndex = 0
        Me.txtschedid.Text = ""
        '
        ' The fields stretch with the panel, and the record id stays at its foot.
        '
        Me.cmbcourse.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbinstructor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbclassroom.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbdayofweek.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtptimeslot.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbldtptimeslot.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblidcaption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtschedid.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'btncancel
        '
        Me.btncancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btncancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btncancel.Location = New System.Drawing.Point(128, 536)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(104, 38)
        Me.btncancel.TabIndex = 91
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btnsave
        '
        Me.btnsave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnsave.Location = New System.Drawing.Point(244, 536)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(104, 38)
        Me.btnsave.TabIndex = 92
        Me.btnsave.Text = "Save"
        '
        'DlgSchedule
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(368, 594)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.cmbcourse)
        Me.Controls.Add(Me.cmbinstructor)
        Me.Controls.Add(Me.cmbclassroom)
        Me.Controls.Add(Me.cmbdayofweek)
        Me.Controls.Add(Me.lbldtptimeslot)
        Me.Controls.Add(Me.dtptimeslot)
        Me.Controls.Add(Me.lblidcaption)
        Me.Controls.Add(Me.txtschedid)
        Me.Controls.Add(Me.pnlheader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgSchedule"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "New schedule"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents btnsave As Sash.UI.Controls.SashButton
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
    Friend WithEvents cmbcourse As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbinstructor As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbclassroom As Sash.UI.Controls.SashComboBox
    Friend WithEvents cmbdayofweek As Sash.UI.Controls.SashComboBox
    Friend WithEvents lbldtptimeslot As System.Windows.Forms.Label
    Friend WithEvents dtptimeslot As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblidcaption As System.Windows.Forms.Label
    Friend WithEvents txtschedid As System.Windows.Forms.Label
End Class
