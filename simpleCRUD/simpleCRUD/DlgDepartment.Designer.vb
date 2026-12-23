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
        Me.btnsave = New Sash.UI.Controls.SashButton()
        Me.btncancel = New Sash.UI.Controls.SashButton()
        Me.txtdeptname = New Sash.UI.Controls.SashTextBox()
        Me.txtdepthead = New Sash.UI.Controls.SashTextBox()
        Me.txtphonenum = New Sash.UI.Controls.SashTextBox()
        Me.cmbofficelocation = New Sash.UI.Controls.SashComboBox()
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
        'txtdeptname
        '
        Me.txtdeptname.LabelText = "Department name"
        Me.txtdeptname.Location = New System.Drawing.Point(20, 72)
        Me.txtdeptname.Name = "txtdeptname"
        Me.txtdeptname.Size = New System.Drawing.Size(328, 76)
        Me.txtdeptname.TabIndex = 2
        '
        'txtdepthead
        '
        Me.txtdepthead.LabelText = "Department head"
        Me.txtdepthead.Location = New System.Drawing.Point(20, 156)
        Me.txtdepthead.Name = "txtdepthead"
        Me.txtdepthead.Size = New System.Drawing.Size(328, 76)
        Me.txtdepthead.TabIndex = 3
        '
        'txtphonenum
        '
        Me.txtphonenum.HintText = "7 digits, like 123-4567"
        Me.txtphonenum.LabelText = "Phone number"
        Me.txtphonenum.Location = New System.Drawing.Point(20, 240)
        Me.txtphonenum.Name = "txtphonenum"
        Me.txtphonenum.Size = New System.Drawing.Size(328, 76)
        Me.txtphonenum.TabIndex = 4
        '
        'cmbofficelocation
        '
        Me.cmbofficelocation.Items.AddRange(New Object() {"Building A", "Building B", "Building C", "Building D"})
        Me.cmbofficelocation.LabelText = "Office location"
        Me.cmbofficelocation.Location = New System.Drawing.Point(20, 324)
        Me.cmbofficelocation.Name = "cmbofficelocation"
        Me.cmbofficelocation.Size = New System.Drawing.Size(328, 76)
        Me.cmbofficelocation.TabIndex = 5
        '
        'lblidcaption
        '
        Me.lblidcaption.AutoSize = True
        Me.lblidcaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblidcaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblidcaption.Location = New System.Drawing.Point(17, 418)
        Me.lblidcaption.Name = "lblidcaption"
        Me.lblidcaption.TabIndex = 0
        Me.lblidcaption.Text = "Record ID"
        '
        'txtdeptid
        '
        Me.txtdeptid.AutoSize = True
        Me.txtdeptid.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdeptid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtdeptid.Location = New System.Drawing.Point(94, 418)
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
        Me.lblidcaption.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtdeptid.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        '
        'btncancel
        '
        Me.btncancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btncancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btncancel.Location = New System.Drawing.Point(128, 452)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(104, 38)
        Me.btncancel.TabIndex = 91
        Me.btncancel.Text = "Cancel"
        Me.btncancel.Variant = Sash.UI.Controls.SashButtonVariant.Secondary
        '
        'btnsave
        '
        Me.btnsave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnsave.Location = New System.Drawing.Point(244, 452)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(104, 38)
        Me.btnsave.TabIndex = 92
        Me.btnsave.Text = "Save"
        '
        'DlgDepartment
        '
        Me.AcceptButton = Me.btnsave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.CancelButton = Me.btncancel
        Me.ClientSize = New System.Drawing.Size(368, 510)
        Me.Controls.Add(Me.btnsave)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.txtdeptname)
        Me.Controls.Add(Me.txtdepthead)
        Me.Controls.Add(Me.txtphonenum)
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
    Friend WithEvents btnsave As Sash.UI.Controls.SashButton
    Friend WithEvents btncancel As Sash.UI.Controls.SashButton
    Friend WithEvents txtdeptname As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtdepthead As Sash.UI.Controls.SashTextBox
    Friend WithEvents txtphonenum As Sash.UI.Controls.SashTextBox
    Friend WithEvents cmbofficelocation As Sash.UI.Controls.SashComboBox
    Friend WithEvents lblidcaption As System.Windows.Forms.Label
    Friend WithEvents txtdeptid As System.Windows.Forms.Label
End Class
