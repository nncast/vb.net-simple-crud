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
        Me.btnsave = New System.Windows.Forms.Button()
        Me.btncancel = New System.Windows.Forms.Button()
        Me.lblcmbcourse = New System.Windows.Forms.Label()
        Me.cmbcourse = New System.Windows.Forms.ComboBox()
        Me.lblcmbinstructor = New System.Windows.Forms.Label()
        Me.cmbinstructor = New System.Windows.Forms.ComboBox()
        Me.lblcmbclassroom = New System.Windows.Forms.Label()
        Me.cmbclassroom = New System.Windows.Forms.ComboBox()
        Me.lblcmbdayofweek = New System.Windows.Forms.Label()
        Me.cmbdayofweek = New System.Windows.Forms.ComboBox()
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
        'lblcmbcourse
        '
        Me.lblcmbcourse.AutoSize = True
        Me.lblcmbcourse.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcmbcourse.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblcmbcourse.Location = New System.Drawing.Point(20, 76)
        Me.lblcmbcourse.Name = "lblcmbcourse"
        Me.lblcmbcourse.TabIndex = 0
        Me.lblcmbcourse.Text = "Course"
        '
        'cmbcourse
        '
        Me.cmbcourse.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbcourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbcourse.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbcourse.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbcourse.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cmbcourse.FormattingEnabled = True
        Me.cmbcourse.Location = New System.Drawing.Point(20, 99)
        Me.cmbcourse.Name = "cmbcourse"
        Me.cmbcourse.Size = New System.Drawing.Size(328, 25)
        Me.cmbcourse.TabIndex = 2
        '
        'lblcmbinstructor
        '
        Me.lblcmbinstructor.AutoSize = True
        Me.lblcmbinstructor.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcmbinstructor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblcmbinstructor.Location = New System.Drawing.Point(20, 138)
        Me.lblcmbinstructor.Name = "lblcmbinstructor"
        Me.lblcmbinstructor.TabIndex = 0
        Me.lblcmbinstructor.Text = "Instructor"
        '
        'cmbinstructor
        '
        Me.cmbinstructor.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbinstructor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbinstructor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbinstructor.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbinstructor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cmbinstructor.FormattingEnabled = True
        Me.cmbinstructor.Location = New System.Drawing.Point(20, 161)
        Me.cmbinstructor.Name = "cmbinstructor"
        Me.cmbinstructor.Size = New System.Drawing.Size(328, 25)
        Me.cmbinstructor.TabIndex = 3
        '
        'lblcmbclassroom
        '
        Me.lblcmbclassroom.AutoSize = True
        Me.lblcmbclassroom.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcmbclassroom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblcmbclassroom.Location = New System.Drawing.Point(20, 200)
        Me.lblcmbclassroom.Name = "lblcmbclassroom"
        Me.lblcmbclassroom.TabIndex = 0
        Me.lblcmbclassroom.Text = "Classroom"
        '
        'cmbclassroom
        '
        Me.cmbclassroom.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbclassroom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbclassroom.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbclassroom.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbclassroom.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cmbclassroom.FormattingEnabled = True
        Me.cmbclassroom.Location = New System.Drawing.Point(20, 223)
        Me.cmbclassroom.Name = "cmbclassroom"
        Me.cmbclassroom.Size = New System.Drawing.Size(328, 25)
        Me.cmbclassroom.TabIndex = 4
        '
        'lblcmbdayofweek
        '
        Me.lblcmbdayofweek.AutoSize = True
        Me.lblcmbdayofweek.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcmbdayofweek.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblcmbdayofweek.Location = New System.Drawing.Point(20, 262)
        Me.lblcmbdayofweek.Name = "lblcmbdayofweek"
        Me.lblcmbdayofweek.TabIndex = 0
        Me.lblcmbdayofweek.Text = "Day of week"
        '
        'cmbdayofweek
        '
        Me.cmbdayofweek.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbdayofweek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbdayofweek.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbdayofweek.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbdayofweek.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cmbdayofweek.FormattingEnabled = True
        Me.cmbdayofweek.Items.AddRange(New Object() {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday"})
        Me.cmbdayofweek.Location = New System.Drawing.Point(20, 285)
        Me.cmbdayofweek.Name = "cmbdayofweek"
        Me.cmbdayofweek.Size = New System.Drawing.Size(328, 25)
        Me.cmbdayofweek.TabIndex = 5
        '
        'lbldtptimeslot
        '
        Me.lbldtptimeslot.AutoSize = True
        Me.lbldtptimeslot.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldtptimeslot.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbldtptimeslot.Location = New System.Drawing.Point(20, 324)
        Me.lbldtptimeslot.Name = "lbldtptimeslot"
        Me.lbldtptimeslot.TabIndex = 0
        Me.lbldtptimeslot.Text = "Time slot"
        '
        'dtptimeslot
        '
        Me.dtptimeslot.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtptimeslot.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtptimeslot.Location = New System.Drawing.Point(20, 347)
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
        Me.lblidcaption.Location = New System.Drawing.Point(20, 398)
        Me.lblidcaption.Name = "lblidcaption"
        Me.lblidcaption.TabIndex = 0
        Me.lblidcaption.Text = "Record ID"
        '
        'txtschedid
        '
        Me.txtschedid.AutoSize = True
        Me.txtschedid.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtschedid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtschedid.Location = New System.Drawing.Point(94, 398)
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
        Me.lblcmbcourse.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblcmbinstructor.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblcmbclassroom.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblcmbdayofweek.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lbldtptimeslot.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblidcaption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtschedid.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'btncancel
        '
        Me.btncancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btncancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btncancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btncancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btncancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btncancel.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncancel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btncancel.Location = New System.Drawing.Point(128, 440)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(104, 38)
        Me.btncancel.TabIndex = 91
        Me.btncancel.Text = "Cancel"
        Me.btncancel.UseVisualStyleBackColor = False
        '
        'btnsave
        '
        Me.btnsave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnsave.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnsave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsave.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsave.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnsave.Location = New System.Drawing.Point(244, 440)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(104, 38)
        Me.btnsave.TabIndex = 92
        Me.btnsave.Text = "Save"
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'DlgSchedule
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(368, 498)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.lblcmbcourse)
        Me.Controls.Add(Me.cmbcourse)
        Me.Controls.Add(Me.lblcmbinstructor)
        Me.Controls.Add(Me.cmbinstructor)
        Me.Controls.Add(Me.lblcmbclassroom)
        Me.Controls.Add(Me.cmbclassroom)
        Me.Controls.Add(Me.lblcmbdayofweek)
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
    Friend WithEvents btnsave As System.Windows.Forms.Button
    Friend WithEvents btncancel As System.Windows.Forms.Button
    Friend WithEvents lblcmbcourse As System.Windows.Forms.Label
    Friend WithEvents cmbcourse As System.Windows.Forms.ComboBox
    Friend WithEvents lblcmbinstructor As System.Windows.Forms.Label
    Friend WithEvents cmbinstructor As System.Windows.Forms.ComboBox
    Friend WithEvents lblcmbclassroom As System.Windows.Forms.Label
    Friend WithEvents cmbclassroom As System.Windows.Forms.ComboBox
    Friend WithEvents lblcmbdayofweek As System.Windows.Forms.Label
    Friend WithEvents cmbdayofweek As System.Windows.Forms.ComboBox
    Friend WithEvents lbldtptimeslot As System.Windows.Forms.Label
    Friend WithEvents dtptimeslot As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblidcaption As System.Windows.Forms.Label
    Friend WithEvents txtschedid As System.Windows.Forms.Label
End Class
