<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DlgDepartment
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
        Me.lbltxtdeptname = New System.Windows.Forms.Label()
        Me.txtdeptname = New System.Windows.Forms.TextBox()
        Me.lbltxtdepthead = New System.Windows.Forms.Label()
        Me.txtdepthead = New System.Windows.Forms.TextBox()
        Me.lbltxtphonenum = New System.Windows.Forms.Label()
        Me.txtphonenum = New System.Windows.Forms.MaskedTextBox()
        Me.lblcmbofficelocation = New System.Windows.Forms.Label()
        Me.cmbofficelocation = New System.Windows.Forms.ComboBox()
        Me.lblidcaption = New System.Windows.Forms.Label()
        Me.txtdeptid = New System.Windows.Forms.Label()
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
        Me.lbltitle.Text = "New department"
        '
        'lbltxtdeptname
        '
        Me.lbltxtdeptname.AutoSize = True
        Me.lbltxtdeptname.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltxtdeptname.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbltxtdeptname.Location = New System.Drawing.Point(20, 76)
        Me.lbltxtdeptname.Name = "lbltxtdeptname"
        Me.lbltxtdeptname.TabIndex = 0
        Me.lbltxtdeptname.Text = "Department name"
        '
        'txtdeptname
        '
        Me.txtdeptname.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtdeptname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtdeptname.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdeptname.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtdeptname.Location = New System.Drawing.Point(20, 99)
        Me.txtdeptname.Name = "txtdeptname"
        Me.txtdeptname.Size = New System.Drawing.Size(328, 25)
        Me.txtdeptname.TabIndex = 2
        '
        'lbltxtdepthead
        '
        Me.lbltxtdepthead.AutoSize = True
        Me.lbltxtdepthead.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltxtdepthead.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbltxtdepthead.Location = New System.Drawing.Point(20, 138)
        Me.lbltxtdepthead.Name = "lbltxtdepthead"
        Me.lbltxtdepthead.TabIndex = 0
        Me.lbltxtdepthead.Text = "Department head"
        '
        'txtdepthead
        '
        Me.txtdepthead.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtdepthead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtdepthead.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdepthead.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtdepthead.Location = New System.Drawing.Point(20, 161)
        Me.txtdepthead.Name = "txtdepthead"
        Me.txtdepthead.Size = New System.Drawing.Size(328, 25)
        Me.txtdepthead.TabIndex = 3
        '
        'lbltxtphonenum
        '
        Me.lbltxtphonenum.AutoSize = True
        Me.lbltxtphonenum.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltxtphonenum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbltxtphonenum.Location = New System.Drawing.Point(20, 200)
        Me.lbltxtphonenum.Name = "lbltxtphonenum"
        Me.lbltxtphonenum.TabIndex = 0
        Me.lbltxtphonenum.Text = "Phone number"
        '
        'txtphonenum
        '
        Me.txtphonenum.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtphonenum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtphonenum.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtphonenum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtphonenum.Location = New System.Drawing.Point(20, 223)
        Me.txtphonenum.Mask = "000-0000"
        Me.txtphonenum.Name = "txtphonenum"
        Me.txtphonenum.Size = New System.Drawing.Size(328, 25)
        Me.txtphonenum.TabIndex = 4
        '
        'lblcmbofficelocation
        '
        Me.lblcmbofficelocation.AutoSize = True
        Me.lblcmbofficelocation.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcmbofficelocation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblcmbofficelocation.Location = New System.Drawing.Point(20, 262)
        Me.lblcmbofficelocation.Name = "lblcmbofficelocation"
        Me.lblcmbofficelocation.TabIndex = 0
        Me.lblcmbofficelocation.Text = "Office location"
        '
        'cmbofficelocation
        '
        Me.cmbofficelocation.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbofficelocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbofficelocation.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbofficelocation.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbofficelocation.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cmbofficelocation.FormattingEnabled = True
        Me.cmbofficelocation.Items.AddRange(New Object() {"Building A", "Building B", "Building C", "Building D"})
        Me.cmbofficelocation.Location = New System.Drawing.Point(20, 285)
        Me.cmbofficelocation.Name = "cmbofficelocation"
        Me.cmbofficelocation.Size = New System.Drawing.Size(328, 25)
        Me.cmbofficelocation.TabIndex = 5
        '
        'lblidcaption
        '
        Me.lblidcaption.AutoSize = True
        Me.lblidcaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblidcaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblidcaption.Location = New System.Drawing.Point(20, 336)
        Me.lblidcaption.Name = "lblidcaption"
        Me.lblidcaption.TabIndex = 0
        Me.lblidcaption.Text = "Record ID"
        '
        'txtdeptid
        '
        Me.txtdeptid.AutoSize = True
        Me.txtdeptid.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdeptid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtdeptid.Location = New System.Drawing.Point(94, 336)
        Me.txtdeptid.Name = "txtdeptid"
        Me.txtdeptid.TabIndex = 0
        Me.txtdeptid.Text = ""
        '
        ' The fields stretch with the panel, and the record id stays at its foot.
        '
        Me.txtdeptname.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtdepthead.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtphonenum.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbofficelocation.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbltxtdeptname.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lbltxtdepthead.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lbltxtphonenum.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblcmbofficelocation.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblidcaption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtdeptid.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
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
        Me.btncancel.Location = New System.Drawing.Point(128, 378)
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
        Me.btnsave.Location = New System.Drawing.Point(244, 378)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(104, 38)
        Me.btnsave.TabIndex = 92
        Me.btnsave.Text = "Save"
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'DlgDepartment
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(368, 436)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.lbltxtdeptname)
        Me.Controls.Add(Me.txtdeptname)
        Me.Controls.Add(Me.lbltxtdepthead)
        Me.Controls.Add(Me.txtdepthead)
        Me.Controls.Add(Me.lbltxtphonenum)
        Me.Controls.Add(Me.txtphonenum)
        Me.Controls.Add(Me.lblcmbofficelocation)
        Me.Controls.Add(Me.cmbofficelocation)
        Me.Controls.Add(Me.lblidcaption)
        Me.Controls.Add(Me.txtdeptid)
        Me.Controls.Add(Me.pnlheader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgDepartment"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "New department"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents btnsave As System.Windows.Forms.Button
    Friend WithEvents btncancel As System.Windows.Forms.Button
    Friend WithEvents lbltxtdeptname As System.Windows.Forms.Label
    Friend WithEvents txtdeptname As System.Windows.Forms.TextBox
    Friend WithEvents lbltxtdepthead As System.Windows.Forms.Label
    Friend WithEvents txtdepthead As System.Windows.Forms.TextBox
    Friend WithEvents lbltxtphonenum As System.Windows.Forms.Label
    Friend WithEvents txtphonenum As System.Windows.Forms.MaskedTextBox
    Friend WithEvents lblcmbofficelocation As System.Windows.Forms.Label
    Friend WithEvents cmbofficelocation As System.Windows.Forms.ComboBox
    Friend WithEvents lblidcaption As System.Windows.Forms.Label
    Friend WithEvents txtdeptid As System.Windows.Forms.Label
End Class
