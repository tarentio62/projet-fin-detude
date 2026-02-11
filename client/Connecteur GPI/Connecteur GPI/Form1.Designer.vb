<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.statut = New System.Windows.Forms.TextBox()
        Me.lblstatut = New System.Windows.Forms.Label()
        Me.refreshinfo = New System.Windows.Forms.Timer(Me.components)
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.ip = New System.Windows.Forms.TextBox()
        Me.lblip = New System.Windows.Forms.Label()
        Me.systeme = New System.Windows.Forms.TextBox()
        Me.lblsystem = New System.Windows.Forms.Label()
        Me.session = New System.Windows.Forms.TextBox()
        Me.lbsession = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.poste = New System.Windows.Forms.TextBox()
        Me.NotifyIcon1 = New System.Windows.Forms.NotifyIcon(Me.components)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(113, 11)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(20, 21)
        Me.PictureBox1.TabIndex = 23
        Me.PictureBox1.TabStop = False
        '
        'statut
        '
        Me.statut.Location = New System.Drawing.Point(12, 343)
        Me.statut.Name = "statut"
        Me.statut.ReadOnly = True
        Me.statut.Size = New System.Drawing.Size(95, 20)
        Me.statut.TabIndex = 22
        '
        'lblstatut
        '
        Me.lblstatut.AutoSize = True
        Me.lblstatut.Location = New System.Drawing.Point(9, 312)
        Me.lblstatut.Name = "lblstatut"
        Me.lblstatut.Size = New System.Drawing.Size(35, 13)
        Me.lblstatut.TabIndex = 21
        Me.lblstatut.Text = "Statut"
        '
        'refreshinfo
        '
        Me.refreshinfo.Enabled = True
        Me.refreshinfo.Interval = 60000
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 11)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(98, 13)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "Adresse du serveur"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(12, 38)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(163, 20)
        Me.TextBox1.TabIndex = 24
        Me.TextBox1.Text = "C:\Users\Formateur\Desktop\text"
        Me.TextBox1.Visible = False
        '
        'ip
        '
        Me.ip.Location = New System.Drawing.Point(12, 278)
        Me.ip.Name = "ip"
        Me.ip.ReadOnly = True
        Me.ip.Size = New System.Drawing.Size(163, 20)
        Me.ip.TabIndex = 20
        '
        'lblip
        '
        Me.lblip.AutoSize = True
        Me.lblip.Location = New System.Drawing.Point(9, 250)
        Me.lblip.Name = "lblip"
        Me.lblip.Size = New System.Drawing.Size(56, 13)
        Me.lblip.TabIndex = 19
        Me.lblip.Text = "Adresse ip"
        '
        'systeme
        '
        Me.systeme.Location = New System.Drawing.Point(12, 214)
        Me.systeme.Name = "systeme"
        Me.systeme.ReadOnly = True
        Me.systeme.Size = New System.Drawing.Size(163, 20)
        Me.systeme.TabIndex = 18
        '
        'lblsystem
        '
        Me.lblsystem.AutoSize = True
        Me.lblsystem.Location = New System.Drawing.Point(9, 183)
        Me.lblsystem.Name = "lblsystem"
        Me.lblsystem.Size = New System.Drawing.Size(111, 13)
        Me.lblsystem.TabIndex = 17
        Me.lblsystem.Text = "Systeme d'exploitation"
        '
        'session
        '
        Me.session.Location = New System.Drawing.Point(12, 146)
        Me.session.Name = "session"
        Me.session.ReadOnly = True
        Me.session.Size = New System.Drawing.Size(163, 20)
        Me.session.TabIndex = 16
        '
        'lbsession
        '
        Me.lbsession.AutoSize = True
        Me.lbsession.Location = New System.Drawing.Point(9, 121)
        Me.lbsession.Name = "lbsession"
        Me.lbsession.Size = New System.Drawing.Size(82, 13)
        Me.lbsession.TabIndex = 15
        Me.lbsession.Text = "Nom de session"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 67)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(73, 13)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Nom de poste"
        '
        'poste
        '
        Me.poste.Location = New System.Drawing.Point(12, 83)
        Me.poste.Name = "poste"
        Me.poste.ReadOnly = True
        Me.poste.Size = New System.Drawing.Size(163, 20)
        Me.poste.TabIndex = 13
        '
        'NotifyIcon1
        '
        Me.NotifyIcon1.Icon = CType(resources.GetObject("NotifyIcon1.Icon"), System.Drawing.Icon)
        Me.NotifyIcon1.Text = "Connecteur GPI " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Connécté " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.NotifyIcon1.Visible = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(219, 387)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.statut)
        Me.Controls.Add(Me.lblstatut)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.ip)
        Me.Controls.Add(Me.lblip)
        Me.Controls.Add(Me.systeme)
        Me.Controls.Add(Me.lblsystem)
        Me.Controls.Add(Me.session)
        Me.Controls.Add(Me.lbsession)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.poste)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "Connecteur GPI"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents statut As System.Windows.Forms.TextBox
    Friend WithEvents lblstatut As System.Windows.Forms.Label
    Friend WithEvents refreshinfo As System.Windows.Forms.Timer
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents ip As System.Windows.Forms.TextBox
    Friend WithEvents lblip As System.Windows.Forms.Label
    Friend WithEvents systeme As System.Windows.Forms.TextBox
    Friend WithEvents lblsystem As System.Windows.Forms.Label
    Friend WithEvents session As System.Windows.Forms.TextBox
    Friend WithEvents lbsession As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Public WithEvents poste As System.Windows.Forms.TextBox
    Friend WithEvents NotifyIcon1 As System.Windows.Forms.NotifyIcon

End Class
