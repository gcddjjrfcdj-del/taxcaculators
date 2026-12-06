<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.tbname = New System.Windows.Forms.TextBox()
        Me.tbsal = New System.Windows.Forms.TextBox()
        Me.tbsol = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tbtax = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.tbminus = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.tbmoneyminus = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.tbcomsen = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.tbcom = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.tballmoney = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.tbsale = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'tbname
        '
        Me.tbname.Location = New System.Drawing.Point(86, 41)
        Me.tbname.Multiline = True
        Me.tbname.Name = "tbname"
        Me.tbname.Size = New System.Drawing.Size(208, 28)
        Me.tbname.TabIndex = 0
        '
        'tbsal
        '
        Me.tbsal.Location = New System.Drawing.Point(327, 41)
        Me.tbsal.Multiline = True
        Me.tbsal.Name = "tbsal"
        Me.tbsal.Size = New System.Drawing.Size(196, 28)
        Me.tbsal.TabIndex = 1
        '
        'tbsol
        '
        Me.tbsol.Location = New System.Drawing.Point(49, 52)
        Me.tbsol.Multiline = True
        Me.tbsol.Name = "tbsol"
        Me.tbsol.Size = New System.Drawing.Size(249, 27)
        Me.tbsol.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(137, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(87, 29)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "ชื่อ-สกุล"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(365, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(97, 29)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "เงินเดือน"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(44, 18)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(177, 29)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "ประกันสังคม 4%"
        '
        'tbtax
        '
        Me.tbtax.Location = New System.Drawing.Point(49, 123)
        Me.tbtax.Multiline = True
        Me.tbtax.Name = "tbtax"
        Me.tbtax.Size = New System.Drawing.Size(249, 25)
        Me.tbtax.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(44, 91)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(98, 29)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "ภาษี 7%"
        '
        'tbminus
        '
        Me.tbminus.Location = New System.Drawing.Point(49, 192)
        Me.tbminus.Multiline = True
        Me.tbminus.Name = "tbminus"
        Me.tbminus.Size = New System.Drawing.Size(249, 28)
        Me.tbminus.TabIndex = 8
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(44, 155)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(168, 29)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "รวมรายการที่หัก"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(47, 228)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(253, 29)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "เงินเดือนหลักหักค่าใช้จาย"
        '
        'tbmoneyminus
        '
        Me.tbmoneyminus.Location = New System.Drawing.Point(49, 279)
        Me.tbmoneyminus.Multiline = True
        Me.tbmoneyminus.Name = "tbmoneyminus"
        Me.tbmoneyminus.Size = New System.Drawing.Size(251, 28)
        Me.tbmoneyminus.TabIndex = 11
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(70, 18)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(242, 29)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "% ค่าคอมมิชชันที่ได้รับ "
        '
        'tbcomsen
        '
        Me.tbcomsen.Location = New System.Drawing.Point(48, 59)
        Me.tbcomsen.Multiline = True
        Me.tbcomsen.Name = "tbcomsen"
        Me.tbcomsen.Size = New System.Drawing.Size(289, 38)
        Me.tbcomsen.TabIndex = 13
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(90, 109)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(213, 29)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "ค่าคอมมิชชันที่ได้รับ "
        '
        'tbcom
        '
        Me.tbcom.Location = New System.Drawing.Point(48, 150)
        Me.tbcom.Multiline = True
        Me.tbcom.Name = "tbcom"
        Me.tbcom.Size = New System.Drawing.Size(289, 35)
        Me.tbcom.TabIndex = 15
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(90, 205)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(204, 29)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "เงินเดือนที่ได้รับสุทธิ"
        '
        'tballmoney
        '
        Me.tballmoney.Location = New System.Drawing.Point(48, 237)
        Me.tballmoney.Multiline = True
        Me.tballmoney.Name = "tballmoney"
        Me.tballmoney.Size = New System.Drawing.Size(289, 38)
        Me.tballmoney.TabIndex = 17
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.tbminus)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.tbtax)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.tbsol)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.tbmoneyminus)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 149)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(490, 332)
        Me.GroupBox1.TabIndex = 18
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "GroupBox1"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.tballmoney)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.tbcom)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.tbcomsen)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Location = New System.Drawing.Point(660, 155)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(366, 311)
        Me.GroupBox2.TabIndex = 19
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "GroupBox2"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(69, 88)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(224, 42)
        Me.Button1.TabIndex = 20
        Me.Button1.Text = "แสดงข้อมูล"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(327, 88)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(224, 42)
        Me.Button2.TabIndex = 21
        Me.Button2.Text = "เคลียรายการ"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'tbsale
        '
        Me.tbsale.Location = New System.Drawing.Point(585, 41)
        Me.tbsale.Multiline = True
        Me.tbsale.Name = "tbsale"
        Me.tbsale.Size = New System.Drawing.Size(196, 28)
        Me.tbsale.TabIndex = 22
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(634, 9)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(91, 29)
        Me.Label10.TabIndex = 23
        Me.Label10.Text = "ยอดขาย"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1038, 493)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.tbsale)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.tbsal)
        Me.Controls.Add(Me.tbname)
        Me.Name = "Form1"
        Me.Text = "อ"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents tbname As System.Windows.Forms.TextBox
    Friend WithEvents tbsal As System.Windows.Forms.TextBox
    Friend WithEvents tbsol As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents tbtax As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents tbminus As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents tbmoneyminus As System.Windows.Forms.TextBox
    Public WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents tbcomsen As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents tbcom As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents tballmoney As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents tbsale As System.Windows.Forms.TextBox
    Public WithEvents Label10 As System.Windows.Forms.Label

End Class
