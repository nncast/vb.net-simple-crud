<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Departments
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
        Me.lbldetails = New System.Windows.Forms.Label()
        Me.deptview = New System.Windows.Forms.ListView()
        Me.deptid = New System.Windows.Forms.ColumnHeader()
        Me.deptname = New System.Windows.Forms.ColumnHeader()
        Me.depthead = New System.Windows.Forms.ColumnHeader()
        Me.phonenum = New System.Windows.Forms.ColumnHeader()
        Me.officelocation = New System.Windows.Forms.ColumnHeader()
        Me.pnlinput = New System.Windows.Forms.Panel()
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
        Me.btnnew = New System.Windows.Forms.Button()
        Me.btnactivitylog = New System.Windows.Forms.Button()
        Me.btnupdate = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.btncancel = New System.Windows.Forms.Button()
        Me.btnsave = New System.Windows.Forms.Button()
        Me.pnlheader.SuspendLayout()
        Me.pnlinput.SuspendLayout()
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
        Me.lbltitle.Text = "Departments"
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
        'lbldetails
        '
        Me.lbldetails.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbldetails.AutoSize = True
        Me.lbldetails.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldetails.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbldetails.Location = New System.Drawing.Point(708, 70)
        Me.lbldetails.Name = "lbldetails"
        Me.lbldetails.TabIndex = 0
        Me.lbldetails.Text = "DETAILS"
        '
        'deptview
        '
        Me.deptview.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.deptview.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.deptview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.deptview.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.deptid, Me.deptname, Me.depthead, Me.phonenum, Me.officelocation})
        Me.deptview.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.deptview.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.deptview.FullRowSelect = True
        Me.deptview.HideSelection = False
        Me.deptview.Location = New System.Drawing.Point(24, 92)
        Me.deptview.MultiSelect = False
        Me.deptview.Name = "deptview"
        Me.deptview.Size = New System.Drawing.Size(660, 392)
        Me.deptview.TabIndex = 1
        Me.deptview.UseCompatibleStateImageBehavior = False
        Me.deptview.View = System.Windows.Forms.View.Details
        '
        'deptid
        '
        Me.deptid.Text = "ID"
        Me.deptid.Width = 46
        '
        'deptname
        '
        Me.deptname.Text = "Department"
        Me.deptname.Width = 160
        '
        'depthead
        '
        Me.depthead.Text = "Head"
        Me.depthead.Width = 140
        '
        'phonenum
        '
        Me.phonenum.Text = "Phone"
        Me.phonenum.Width = 100
        '
        'officelocation
        '
        Me.officelocation.Text = "Office"
        Me.officelocation.Width = 100
        '
        'pnlinput
        '
        Me.pnlinput.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlinput.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pnlinput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlinput.Controls.Add(Me.lbltxtdeptname)
        Me.pnlinput.Controls.Add(Me.txtdeptname)
        Me.pnlinput.Controls.Add(Me.lbltxtdepthead)
        Me.pnlinput.Controls.Add(Me.txtdepthead)
        Me.pnlinput.Controls.Add(Me.lbltxtphonenum)
        Me.pnlinput.Controls.Add(Me.txtphonenum)
        Me.pnlinput.Controls.Add(Me.lblcmbofficelocation)
        Me.pnlinput.Controls.Add(Me.cmbofficelocation)
        Me.pnlinput.Controls.Add(Me.lblidcaption)
        Me.pnlinput.Controls.Add(Me.txtdeptid)
        Me.pnlinput.Location = New System.Drawing.Point(708, 92)
        Me.pnlinput.Name = "pnlinput"
        Me.pnlinput.Size = New System.Drawing.Size(368, 392)
        Me.pnlinput.TabIndex = 2
        '
        'lbltxtdeptname
        '
        Me.lbltxtdeptname.AutoSize = True
        Me.lbltxtdeptname.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltxtdeptname.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbltxtdeptname.Location = New System.Drawing.Point(20, 20)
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
        Me.txtdeptname.Location = New System.Drawing.Point(20, 43)
        Me.txtdeptname.Name = "txtdeptname"
        Me.txtdeptname.Size = New System.Drawing.Size(328, 25)
        Me.txtdeptname.TabIndex = 2
        '
        'lbltxtdepthead
        '
        Me.lbltxtdepthead.AutoSize = True
        Me.lbltxtdepthead.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltxtdepthead.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbltxtdepthead.Location = New System.Drawing.Point(20, 82)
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
        Me.txtdepthead.Location = New System.Drawing.Point(20, 105)
        Me.txtdepthead.Name = "txtdepthead"
        Me.txtdepthead.Size = New System.Drawing.Size(328, 25)
        Me.txtdepthead.TabIndex = 3
        '
        'lbltxtphonenum
        '
        Me.lbltxtphonenum.AutoSize = True
        Me.lbltxtphonenum.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltxtphonenum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lbltxtphonenum.Location = New System.Drawing.Point(20, 144)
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
        Me.txtphonenum.Location = New System.Drawing.Point(20, 167)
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
        Me.lblcmbofficelocation.Location = New System.Drawing.Point(20, 206)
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
        Me.cmbofficelocation.Location = New System.Drawing.Point(20, 229)
        Me.cmbofficelocation.Name = "cmbofficelocation"
        Me.cmbofficelocation.Size = New System.Drawing.Size(328, 25)
        Me.cmbofficelocation.TabIndex = 5
        '
        'lblidcaption
        '
        Me.lblidcaption.AutoSize = True
        Me.lblidcaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblidcaption.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.lblidcaption.Location = New System.Drawing.Point(20, 360)
        Me.lblidcaption.Name = "lblidcaption"
        Me.lblidcaption.TabIndex = 0
        Me.lblidcaption.Text = "Record ID"
        '
        'txtdeptid
        '
        Me.txtdeptid.AutoSize = True
        Me.txtdeptid.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdeptid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.txtdeptid.Location = New System.Drawing.Point(94, 360)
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
        'btnnew
        '
        Me.btnnew.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnnew.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnnew.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnnew.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnnew.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnnew.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnnew.Location = New System.Drawing.Point(24, 502)
        Me.btnnew.Name = "btnnew"
        Me.btnnew.Size = New System.Drawing.Size(104, 38)
        Me.btnnew.TabIndex = 10
        Me.btnnew.Text = "New"
        Me.btnnew.UseVisualStyleBackColor = False
        '
        'btnupdate
        '
        Me.btnupdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnupdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnupdate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnupdate.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnupdate.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupdate.Location = New System.Drawing.Point(136, 502)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(104, 38)
        Me.btnupdate.TabIndex = 11
        Me.btnupdate.Text = "Update"
        Me.btnupdate.UseVisualStyleBackColor = False
        '
        'btndelete
        '
        Me.btndelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btndelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(164, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(26, Byte), Integer))
        Me.btndelete.ForeColor = System.Drawing.Color.FromArgb(CType(CType(164, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(26, Byte), Integer))
        Me.btndelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btndelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btndelete.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndelete.Location = New System.Drawing.Point(248, 502)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(104, 38)
        Me.btndelete.TabIndex = 12
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = False
        '
        'btncancel
        '
        Me.btncancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btncancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btncancel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(87, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(78, Byte), Integer))
        Me.btncancel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btncancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btncancel.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncancel.Location = New System.Drawing.Point(860, 502)
        Me.btncancel.Name = "btncancel"
        Me.btncancel.Size = New System.Drawing.Size(104, 38)
        Me.btncancel.TabIndex = 13
        Me.btncancel.Text = "Cancel"
        Me.btncancel.UseVisualStyleBackColor = False
        '
        'btnsave
        '
        Me.btnsave.BackColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnsave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnsave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(80, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.btnsave.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnsave.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsave.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsave.Location = New System.Drawing.Point(972, 502)
        Me.btnsave.Name = "btnsave"
        Me.btnsave.Size = New System.Drawing.Size(104, 38)
        Me.btnsave.TabIndex = 14
        Me.btnsave.Text = "Save"
        Me.btnsave.UseVisualStyleBackColor = False
        '
        'btnactivitylog
        '
        Me.btnactivitylog.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnactivitylog.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnactivitylog.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnactivitylog.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnactivitylog.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnactivitylog.ForeColor = System.Drawing.Color.FromArgb(CType(CType(3, Byte), Integer), CType(CType(101, Byte), Integer), CType(CType(140, Byte), Integer))
        Me.btnactivitylog.Location = New System.Drawing.Point(360, 502)
        Me.btnactivitylog.Name = "btnactivitylog"
        Me.btnactivitylog.Size = New System.Drawing.Size(116, 38)
        Me.btnactivitylog.TabIndex = 13
        Me.btnactivitylog.Text = "Activity log"
        Me.btnactivitylog.UseVisualStyleBackColor = False
        '
        'Departments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1100, 564)
        Me.Controls.Add(Me.pnlheader)
        Me.Controls.Add(Me.lblrecords)
        Me.Controls.Add(Me.lbldetails)
        Me.Controls.Add(Me.deptview)
        Me.Controls.Add(Me.pnlinput)
        Me.Controls.Add(Me.btnnew)
        Me.Controls.Add(Me.btnactivitylog)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btncancel)
        Me.Controls.Add(Me.btnsave)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable
        Me.MaximizeBox = True
        Me.MinimumSize = New System.Drawing.Size(920, 580)
        Me.Name = "Departments"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Departments"
        Me.pnlheader.ResumeLayout(False)
        Me.pnlheader.PerformLayout()
        Me.pnlinput.ResumeLayout(False)
        Me.pnlinput.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlheader As System.Windows.Forms.Panel
    Friend WithEvents lbltitle As System.Windows.Forms.Label
    Friend WithEvents lblrecords As System.Windows.Forms.Label
    Friend WithEvents lbldetails As System.Windows.Forms.Label
    Friend WithEvents deptview As System.Windows.Forms.ListView
    Friend WithEvents deptid As System.Windows.Forms.ColumnHeader
    Friend WithEvents deptname As System.Windows.Forms.ColumnHeader
    Friend WithEvents depthead As System.Windows.Forms.ColumnHeader
    Friend WithEvents phonenum As System.Windows.Forms.ColumnHeader
    Friend WithEvents officelocation As System.Windows.Forms.ColumnHeader
    Friend WithEvents pnlinput As System.Windows.Forms.Panel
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
    Friend WithEvents btnactivitylog As System.Windows.Forms.Button
    Friend WithEvents btnnew As System.Windows.Forms.Button
    Friend WithEvents btnupdate As System.Windows.Forms.Button
    Friend WithEvents btndelete As System.Windows.Forms.Button
    Friend WithEvents btncancel As System.Windows.Forms.Button
    Friend WithEvents btnsave As System.Windows.Forms.Button
End Class
