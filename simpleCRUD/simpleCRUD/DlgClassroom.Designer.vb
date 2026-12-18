<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DlgClassroom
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
        Me.lblcmbbldgname = New System.Windows.Forms.Label()
        Me.cmbbldgname = New System.Windows.Forms.ComboBox()
        Me.lbltxtroomnum = New System.Windows.Forms.Label()
        Me.txtroomnum = New System.Windows.Forms.TextBox()
        Me.lbltxtcapacity = New System.Windows.Forms.Label()
        Me.txtcapacity = New System.Windows.Forms.TextBox()
        Me.lbltxtequipment = New System.Windows.Forms.Label()
        Me.txtequipment = New System.Windows.Forms.TextBox()
        Me.lblidcaption = New System.Windows.Forms.Label()
        Me.txtclassid = New System.Windows.Forms.Label()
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
        Me.lbltitle.Text = "New classroom"
        '
        'lblcmbbldgname
        '
        Me.lblcmbbldgname.AutoSize = True
        Me.lblcmbbldgname.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcmbbldgname.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblcmbbldgname.Location = New System.Drawing.Point(20, 76)
        Me.lblcmbbldgname.Name = "lblcmbbldgname"
        Me.lblcmbbldgname.TabIndex = 0
        Me.lblcmbbldgname.Text = "Building"
        '
        'cmbbldgname
        '
        Me.cmbbldgname.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbbldgname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbbldgname.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbbldgname.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbbldgname.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.cmbbldgname.FormattingEnabled = True
        Me.cmbbldgname.Items.AddRange(New Object() {"Building A", "Building B", "Building C", "Building D", "Building E"})
        Me.cmbbldgname.Location = New System.Drawing.Point(20, 99)
        Me.cmbbldgname.Name = "cmbbldgname"
        Me.cmbbldgname.Size = New System.Drawing.Size(328, 25)
        Me.cmbbldgname.TabIndex = 2
        '
        'lbltxtroomnum
        '
        Me.lbltxtroomnum.AutoSize = True
        Me.lbltxtroomnum.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltxtroomnum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbltxtroomnum.Location = New System.Drawing.Point(20, 138)
        Me.lbltxtroomnum.Name = "lbltxtroomnum"
        Me.lbltxtroomnum.TabIndex = 0
        Me.lbltxtroomnum.Text = "Room number"
        '
        'txtroomnum
        '
        Me.txtroomnum.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtroomnum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtroomnum.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtroomnum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtroomnum.Location = New System.Drawing.Point(20, 161)
        Me.txtroomnum.Name = "txtroomnum"
        Me.txtroomnum.Size = New System.Drawing.Size(328, 25)
        Me.txtroomnum.TabIndex = 3
        '
        'lbltxtcapacity
        '
        Me.lbltxtcapacity.AutoSize = True
        Me.lbltxtcapacity.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltxtcapacity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbltxtcapacity.Location = New System.Drawing.Point(20, 200)
        Me.lbltxtcapacity.Name = "lbltxtcapacity"
        Me.lbltxtcapacity.TabIndex = 0
        Me.lbltxtcapacity.Text = "Capacity"
        '
        'txtcapacity
        '
        Me.txtcapacity.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtcapacity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtcapacity.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcapacity.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtcapacity.Location = New System.Drawing.Point(20, 223)
        Me.txtcapacity.Name = "txtcapacity"
        Me.txtcapacity.Size = New System.Drawing.Size(328, 25)
        Me.txtcapacity.TabIndex = 4
        '
        'lbltxtequipment
        '
        Me.lbltxtequipment.AutoSize = True
        Me.lbltxtequipment.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltxtequipment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbltxtequipment.Location = New System.Drawing.Point(20, 262)
        Me.lbltxtequipment.Name = "lbltxtequipment"
        Me.lbltxtequipment.TabIndex = 0
        Me.lbltxtequipment.Text = "Equipment"
        '
        'txtequipment
        '
        Me.txtequipment.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtequipment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtequipment.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtequipment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtequipment.Location = New System.Drawing.Point(20, 285)
        Me.txtequipment.Name = "txtequipment"
        Me.txtequipment.Size = New System.Drawing.Size(328, 25)
        Me.txtequipment.TabIndex = 5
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
        'txtclassid
        '
        Me.txtclassid.AutoSize = True
        Me.txtclassid.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtclassid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtclassid.Location = New System.Drawing.Point(94, 336)
        Me.txtclassid.Name = "txtclassid"
        Me.txtclassid.TabIndex = 0
        Me.txtclassid.Text = ""
        '
        ' The fields stretch with the panel, and the record id stays at its foot.
        '
        Me.cmbbldgname.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtroomnum.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtcapacity.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtequipment.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblcmbbldgname.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lbltxtroomnum.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lbltxtcapacity.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lbltxtequipment.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lblidcaption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtclassid.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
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
        'DlgClassroom
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(368, 436)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.lblcmbbldgname)
        Me.Controls.Add(Me.cmbbldgname)
        Me.Controls.Add(Me.lbltxtroomnum)
        Me.Controls.Add(Me.txtroomnum)
        Me.Controls.Add(Me.lbltxtcapacity)
        Me.Controls.Add(Me.txtcapacity)
        Me.Controls.Add(Me.lbltxtequipment)
        Me.Controls.Add(Me.txtequipment)
        Me.Controls.Add(Me.lblidcaption)
        Me.Controls.Add(Me.txtclassid)
        Me.Controls.Add(Me.pnlheader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "DlgClassroom"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "New classroom"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents btnsave As System.Windows.Forms.Button
    Friend WithEvents btncancel As System.Windows.Forms.Button
    Friend WithEvents lblcmbbldgname As System.Windows.Forms.Label
    Friend WithEvents cmbbldgname As System.Windows.Forms.ComboBox
    Friend WithEvents lbltxtroomnum As System.Windows.Forms.Label
    Friend WithEvents txtroomnum As System.Windows.Forms.TextBox
    Friend WithEvents lbltxtcapacity As System.Windows.Forms.Label
    Friend WithEvents txtcapacity As System.Windows.Forms.TextBox
    Friend WithEvents lbltxtequipment As System.Windows.Forms.Label
    Friend WithEvents txtequipment As System.Windows.Forms.TextBox
    Friend WithEvents lblidcaption As System.Windows.Forms.Label
    Friend WithEvents txtclassid As System.Windows.Forms.Label
End Class
