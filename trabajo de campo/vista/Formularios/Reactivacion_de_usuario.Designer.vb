<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Reactivacion_de_usuario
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
        Me.CancelarBtn = New System.Windows.Forms.Button()
        Me.FamiliaCmb = New System.Windows.Forms.ComboBox()
        Me.FechaNacPick = New System.Windows.Forms.DateTimePicker()
        Me.Titulo = New System.Windows.Forms.Label()
        Me.ReactivarBtn = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.FechaNacLbl = New System.Windows.Forms.Label()
        Me.MailLbl = New System.Windows.Forms.Label()
        Me.FamiliaLbl = New System.Windows.Forms.Label()
        Me.ContraseñaLbl = New System.Windows.Forms.Label()
        Me.UsuLbl = New System.Windows.Forms.Label()
        Me.ApellidoLbl = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.nombreLbl = New System.Windows.Forms.Label()
        Me.MailTxt = New System.Windows.Forms.TextBox()
        Me.ContraseñaTxt = New System.Windows.Forms.TextBox()
        Me.UsuTxt = New System.Windows.Forms.TextBox()
        Me.ApellidoTxt = New System.Windows.Forms.TextBox()
        Me.Codigo_Hdn = New System.Windows.Forms.TextBox()
        Me.nombreTxt = New System.Windows.Forms.TextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CancelarBtn
        '
        Me.CancelarBtn.Location = New System.Drawing.Point(482, 346)
        Me.CancelarBtn.Name = "CancelarBtn"
        Me.CancelarBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelarBtn.TabIndex = 34
        Me.CancelarBtn.Text = "Cancelar"
        Me.CancelarBtn.UseVisualStyleBackColor = True
        '
        'FamiliaCmb
        '
        Me.FamiliaCmb.Enabled = False
        Me.FamiliaCmb.FormattingEnabled = True
        Me.FamiliaCmb.Location = New System.Drawing.Point(158, 264)
        Me.FamiliaCmb.Name = "FamiliaCmb"
        Me.FamiliaCmb.Size = New System.Drawing.Size(121, 21)
        Me.FamiliaCmb.TabIndex = 33
        '
        'FechaNacPick
        '
        Me.FechaNacPick.Enabled = False
        Me.FechaNacPick.Location = New System.Drawing.Point(158, 307)
        Me.FechaNacPick.Name = "FechaNacPick"
        Me.FechaNacPick.Size = New System.Drawing.Size(204, 20)
        Me.FechaNacPick.TabIndex = 21
        '
        'Titulo
        '
        Me.Titulo.AutoSize = True
        Me.Titulo.BackColor = System.Drawing.Color.Transparent
        Me.Titulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Titulo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Titulo.Location = New System.Drawing.Point(384, 32)
        Me.Titulo.Name = "Titulo"
        Me.Titulo.Size = New System.Drawing.Size(234, 24)
        Me.Titulo.TabIndex = 32
        Me.Titulo.Text = "Reactivacion de usuario"
        '
        'ReactivarBtn
        '
        Me.ReactivarBtn.Location = New System.Drawing.Point(388, 346)
        Me.ReactivarBtn.Name = "ReactivarBtn"
        Me.ReactivarBtn.Size = New System.Drawing.Size(88, 23)
        Me.ReactivarBtn.TabIndex = 31
        Me.ReactivarBtn.Text = "Reactivar"
        Me.ReactivarBtn.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(388, 74)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(425, 266)
        Me.DataGridView1.TabIndex = 30
        '
        'FechaNacLbl
        '
        Me.FechaNacLbl.AutoSize = True
        Me.FechaNacLbl.BackColor = System.Drawing.Color.Transparent
        Me.FechaNacLbl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.FechaNacLbl.Location = New System.Drawing.Point(36, 307)
        Me.FechaNacLbl.Name = "FechaNacLbl"
        Me.FechaNacLbl.Size = New System.Drawing.Size(106, 13)
        Me.FechaNacLbl.TabIndex = 28
        Me.FechaNacLbl.Text = "Fecha de nacimiento"
        '
        'MailLbl
        '
        Me.MailLbl.AutoSize = True
        Me.MailLbl.BackColor = System.Drawing.Color.Transparent
        Me.MailLbl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.MailLbl.Location = New System.Drawing.Point(36, 205)
        Me.MailLbl.Name = "MailLbl"
        Me.MailLbl.Size = New System.Drawing.Size(26, 13)
        Me.MailLbl.TabIndex = 27
        Me.MailLbl.Text = "Mail"
        '
        'FamiliaLbl
        '
        Me.FamiliaLbl.AutoSize = True
        Me.FamiliaLbl.BackColor = System.Drawing.Color.Transparent
        Me.FamiliaLbl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.FamiliaLbl.Location = New System.Drawing.Point(37, 272)
        Me.FamiliaLbl.Name = "FamiliaLbl"
        Me.FamiliaLbl.Size = New System.Drawing.Size(39, 13)
        Me.FamiliaLbl.TabIndex = 26
        Me.FamiliaLbl.Text = "Familia"
        '
        'ContraseñaLbl
        '
        Me.ContraseñaLbl.AutoSize = True
        Me.ContraseñaLbl.BackColor = System.Drawing.Color.Transparent
        Me.ContraseñaLbl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ContraseñaLbl.Location = New System.Drawing.Point(36, 238)
        Me.ContraseñaLbl.Name = "ContraseñaLbl"
        Me.ContraseñaLbl.Size = New System.Drawing.Size(61, 13)
        Me.ContraseñaLbl.TabIndex = 25
        Me.ContraseñaLbl.Text = "Contraseña"
        '
        'UsuLbl
        '
        Me.UsuLbl.AutoSize = True
        Me.UsuLbl.BackColor = System.Drawing.Color.Transparent
        Me.UsuLbl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.UsuLbl.Location = New System.Drawing.Point(36, 175)
        Me.UsuLbl.Name = "UsuLbl"
        Me.UsuLbl.Size = New System.Drawing.Size(43, 13)
        Me.UsuLbl.TabIndex = 29
        Me.UsuLbl.Text = "Usuario"
        '
        'ApellidoLbl
        '
        Me.ApellidoLbl.AutoSize = True
        Me.ApellidoLbl.BackColor = System.Drawing.Color.Transparent
        Me.ApellidoLbl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ApellidoLbl.Location = New System.Drawing.Point(36, 142)
        Me.ApellidoLbl.Name = "ApellidoLbl"
        Me.ApellidoLbl.Size = New System.Drawing.Size(44, 13)
        Me.ApellidoLbl.TabIndex = 24
        Me.ApellidoLbl.Text = "Apellido"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(36, 74)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 13)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Codigo"
        Me.Label1.Visible = False
        '
        'nombreLbl
        '
        Me.nombreLbl.AutoSize = True
        Me.nombreLbl.BackColor = System.Drawing.Color.Transparent
        Me.nombreLbl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.nombreLbl.Location = New System.Drawing.Point(36, 109)
        Me.nombreLbl.Name = "nombreLbl"
        Me.nombreLbl.Size = New System.Drawing.Size(44, 13)
        Me.nombreLbl.TabIndex = 22
        Me.nombreLbl.Text = "Nombre"
        '
        'MailTxt
        '
        Me.MailTxt.Location = New System.Drawing.Point(158, 197)
        Me.MailTxt.Name = "MailTxt"
        Me.MailTxt.ReadOnly = True
        Me.MailTxt.Size = New System.Drawing.Size(142, 20)
        Me.MailTxt.TabIndex = 19
        '
        'ContraseñaTxt
        '
        Me.ContraseñaTxt.Location = New System.Drawing.Point(158, 230)
        Me.ContraseñaTxt.Name = "ContraseñaTxt"
        Me.ContraseñaTxt.ReadOnly = True
        Me.ContraseñaTxt.Size = New System.Drawing.Size(142, 20)
        Me.ContraseñaTxt.TabIndex = 20
        Me.ContraseñaTxt.UseSystemPasswordChar = True
        '
        'UsuTxt
        '
        Me.UsuTxt.Location = New System.Drawing.Point(158, 167)
        Me.UsuTxt.Name = "UsuTxt"
        Me.UsuTxt.ReadOnly = True
        Me.UsuTxt.Size = New System.Drawing.Size(142, 20)
        Me.UsuTxt.TabIndex = 18
        '
        'ApellidoTxt
        '
        Me.ApellidoTxt.Location = New System.Drawing.Point(158, 134)
        Me.ApellidoTxt.Name = "ApellidoTxt"
        Me.ApellidoTxt.ReadOnly = True
        Me.ApellidoTxt.Size = New System.Drawing.Size(142, 20)
        Me.ApellidoTxt.TabIndex = 17
        '
        'Codigo_Hdn
        '
        Me.Codigo_Hdn.Location = New System.Drawing.Point(158, 66)
        Me.Codigo_Hdn.Name = "Codigo_Hdn"
        Me.Codigo_Hdn.ReadOnly = True
        Me.Codigo_Hdn.Size = New System.Drawing.Size(142, 20)
        Me.Codigo_Hdn.TabIndex = 16
        Me.Codigo_Hdn.Visible = False
        '
        'nombreTxt
        '
        Me.nombreTxt.Location = New System.Drawing.Point(158, 98)
        Me.nombreTxt.Name = "nombreTxt"
        Me.nombreTxt.ReadOnly = True
        Me.nombreTxt.Size = New System.Drawing.Size(142, 20)
        Me.nombreTxt.TabIndex = 15
        '
        'Reactivacion_de_usuario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(876, 488)
        Me.Controls.Add(Me.CancelarBtn)
        Me.Controls.Add(Me.FamiliaCmb)
        Me.Controls.Add(Me.FechaNacPick)
        Me.Controls.Add(Me.Titulo)
        Me.Controls.Add(Me.ReactivarBtn)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.FechaNacLbl)
        Me.Controls.Add(Me.MailLbl)
        Me.Controls.Add(Me.FamiliaLbl)
        Me.Controls.Add(Me.ContraseñaLbl)
        Me.Controls.Add(Me.UsuLbl)
        Me.Controls.Add(Me.ApellidoLbl)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.nombreLbl)
        Me.Controls.Add(Me.MailTxt)
        Me.Controls.Add(Me.ContraseñaTxt)
        Me.Controls.Add(Me.UsuTxt)
        Me.Controls.Add(Me.ApellidoTxt)
        Me.Controls.Add(Me.Codigo_Hdn)
        Me.Controls.Add(Me.nombreTxt)
        Me.Name = "Reactivacion_de_usuario"
        Me.Text = "Reactivacion_de_usuario"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents CancelarBtn As System.Windows.Forms.Button
    Friend WithEvents FamiliaCmb As System.Windows.Forms.ComboBox
    Friend WithEvents FechaNacPick As System.Windows.Forms.DateTimePicker
    Friend WithEvents Titulo As System.Windows.Forms.Label
    Friend WithEvents ReactivarBtn As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents FechaNacLbl As System.Windows.Forms.Label
    Friend WithEvents MailLbl As System.Windows.Forms.Label
    Friend WithEvents FamiliaLbl As System.Windows.Forms.Label
    Friend WithEvents ContraseñaLbl As System.Windows.Forms.Label
    Friend WithEvents UsuLbl As System.Windows.Forms.Label
    Friend WithEvents ApellidoLbl As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents nombreLbl As System.Windows.Forms.Label
    Friend WithEvents MailTxt As System.Windows.Forms.TextBox
    Friend WithEvents ContraseñaTxt As System.Windows.Forms.TextBox
    Friend WithEvents UsuTxt As System.Windows.Forms.TextBox
    Friend WithEvents ApellidoTxt As System.Windows.Forms.TextBox
    Friend WithEvents Codigo_Hdn As System.Windows.Forms.TextBox
    Friend WithEvents nombreTxt As System.Windows.Forms.TextBox
End Class
