<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Baja_de_usuario
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms. 
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.nombreTxt = New System.Windows.Forms.TextBox()
        Me.ApellidoTxt = New System.Windows.Forms.TextBox()
        Me.UsuTxt = New System.Windows.Forms.TextBox()
        Me.ContraseñaTxt = New System.Windows.Forms.TextBox()
        Me.MailTxt = New System.Windows.Forms.TextBox()
        Me.nombreLbl = New System.Windows.Forms.Label()
        Me.ApellidoLbl = New System.Windows.Forms.Label()
        Me.UsuLbl = New System.Windows.Forms.Label()
        Me.ContraseñaLbl = New System.Windows.Forms.Label()
        Me.MailLbl = New System.Windows.Forms.Label()
        Me.FechaNacLbl = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.BajaBtn = New System.Windows.Forms.Button()
        Me.Titulo = New System.Windows.Forms.Label()
        Me.Codigo_Hdn = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.FechaNacPick = New System.Windows.Forms.DateTimePicker()
        Me.FamiliaLbl = New System.Windows.Forms.Label()
        Me.FamiliaCmb = New System.Windows.Forms.ComboBox()
        Me.CancelarBtn = New System.Windows.Forms.Button()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'nombreTxt
        '
        Me.nombreTxt.Location = New System.Drawing.Point(134, 90)
        Me.nombreTxt.Name = "nombreTxt"
        Me.nombreTxt.ReadOnly = True
        Me.nombreTxt.Size = New System.Drawing.Size(142, 20)
        Me.nombreTxt.TabIndex = 0
        '
        'ApellidoTxt
        '
        Me.ApellidoTxt.Location = New System.Drawing.Point(134, 126)
        Me.ApellidoTxt.Name = "ApellidoTxt"
        Me.ApellidoTxt.ReadOnly = True
        Me.ApellidoTxt.Size = New System.Drawing.Size(142, 20)
        Me.ApellidoTxt.TabIndex = 1
        '
        'UsuTxt
        '
        Me.UsuTxt.Location = New System.Drawing.Point(134, 159)
        Me.UsuTxt.Name = "UsuTxt"
        Me.UsuTxt.ReadOnly = True
        Me.UsuTxt.Size = New System.Drawing.Size(142, 20)
        Me.UsuTxt.TabIndex = 2
        '
        'ContraseñaTxt
        '
        Me.ContraseñaTxt.Location = New System.Drawing.Point(134, 222)
        Me.ContraseñaTxt.Name = "ContraseñaTxt"
        Me.ContraseñaTxt.ReadOnly = True
        Me.ContraseñaTxt.Size = New System.Drawing.Size(142, 20)
        Me.ContraseñaTxt.TabIndex = 4
        Me.ContraseñaTxt.UseSystemPasswordChar = True
        '
        'MailTxt
        '
        Me.MailTxt.Location = New System.Drawing.Point(134, 189)
        Me.MailTxt.Name = "MailTxt"
        Me.MailTxt.ReadOnly = True
        Me.MailTxt.Size = New System.Drawing.Size(142, 20)
        Me.MailTxt.TabIndex = 3
        '
        'nombreLbl
        '
        Me.nombreLbl.AutoSize = True
        Me.nombreLbl.BackColor = System.Drawing.Color.Transparent
        Me.nombreLbl.Location = New System.Drawing.Point(12, 101)
        Me.nombreLbl.Name = "nombreLbl"
        Me.nombreLbl.Size = New System.Drawing.Size(44, 13)
        Me.nombreLbl.TabIndex = 6
        Me.nombreLbl.Text = "Nombre"
        '
        'ApellidoLbl
        '
        Me.ApellidoLbl.AutoSize = True
        Me.ApellidoLbl.BackColor = System.Drawing.Color.Transparent
        Me.ApellidoLbl.Location = New System.Drawing.Point(12, 134)
        Me.ApellidoLbl.Name = "ApellidoLbl"
        Me.ApellidoLbl.Size = New System.Drawing.Size(44, 13)
        Me.ApellidoLbl.TabIndex = 6
        Me.ApellidoLbl.Text = "Apellido"
        '
        'UsuLbl
        '
        Me.UsuLbl.AutoSize = True
        Me.UsuLbl.BackColor = System.Drawing.Color.Transparent
        Me.UsuLbl.Location = New System.Drawing.Point(12, 167)
        Me.UsuLbl.Name = "UsuLbl"
        Me.UsuLbl.Size = New System.Drawing.Size(43, 13)
        Me.UsuLbl.TabIndex = 6
        Me.UsuLbl.Text = "Usuario"
        '
        'ContraseñaLbl
        '
        Me.ContraseñaLbl.AutoSize = True
        Me.ContraseñaLbl.BackColor = System.Drawing.Color.Transparent
        Me.ContraseñaLbl.Location = New System.Drawing.Point(12, 230)
        Me.ContraseñaLbl.Name = "ContraseñaLbl"
        Me.ContraseñaLbl.Size = New System.Drawing.Size(61, 13)
        Me.ContraseñaLbl.TabIndex = 6
        Me.ContraseñaLbl.Text = "Contraseña"
        '
        'MailLbl
        '
        Me.MailLbl.AutoSize = True
        Me.MailLbl.BackColor = System.Drawing.Color.Transparent
        Me.MailLbl.Location = New System.Drawing.Point(12, 197)
        Me.MailLbl.Name = "MailLbl"
        Me.MailLbl.Size = New System.Drawing.Size(26, 13)
        Me.MailLbl.TabIndex = 6
        Me.MailLbl.Text = "Mail"
        '
        'FechaNacLbl
        '
        Me.FechaNacLbl.AutoSize = True
        Me.FechaNacLbl.BackColor = System.Drawing.Color.Transparent
        Me.FechaNacLbl.Location = New System.Drawing.Point(12, 299)
        Me.FechaNacLbl.Name = "FechaNacLbl"
        Me.FechaNacLbl.Size = New System.Drawing.Size(106, 13)
        Me.FechaNacLbl.TabIndex = 6
        Me.FechaNacLbl.Text = "Fecha de nacimiento"
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(364, 66)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(425, 266)
        Me.DataGridView1.TabIndex = 7
        '
        'BajaBtn
        '
        Me.BajaBtn.Location = New System.Drawing.Point(364, 338)
        Me.BajaBtn.Name = "BajaBtn"
        Me.BajaBtn.Size = New System.Drawing.Size(75, 23)
        Me.BajaBtn.TabIndex = 10
        Me.BajaBtn.Text = "Baja"
        Me.BajaBtn.UseVisualStyleBackColor = True
        '
        'Titulo
        '
        Me.Titulo.AutoSize = True
        Me.Titulo.BackColor = System.Drawing.Color.Transparent
        Me.Titulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Titulo.Location = New System.Drawing.Point(360, 24)
        Me.Titulo.Name = "Titulo"
        Me.Titulo.Size = New System.Drawing.Size(155, 24)
        Me.Titulo.TabIndex = 12
        Me.Titulo.Text = "Baja de usuario"
        '
        'Codigo_Hdn
        '
        Me.Codigo_Hdn.Location = New System.Drawing.Point(134, 58)
        Me.Codigo_Hdn.Name = "Codigo_Hdn"
        Me.Codigo_Hdn.ReadOnly = True
        Me.Codigo_Hdn.Size = New System.Drawing.Size(142, 20)
        Me.Codigo_Hdn.TabIndex = 0
        Me.Codigo_Hdn.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(12, 66)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Codigo"
        Me.Label1.Visible = False
        '
        'FechaNacPick
        '
        Me.FechaNacPick.Enabled = False
        Me.FechaNacPick.Location = New System.Drawing.Point(134, 299)
        Me.FechaNacPick.Name = "FechaNacPick"
        Me.FechaNacPick.Size = New System.Drawing.Size(204, 20)
        Me.FechaNacPick.TabIndex = 5
        '
        'FamiliaLbl
        '
        Me.FamiliaLbl.AutoSize = True
        Me.FamiliaLbl.BackColor = System.Drawing.Color.Transparent
        Me.FamiliaLbl.Location = New System.Drawing.Point(13, 264)
        Me.FamiliaLbl.Name = "FamiliaLbl"
        Me.FamiliaLbl.Size = New System.Drawing.Size(39, 13)
        Me.FamiliaLbl.TabIndex = 6
        Me.FamiliaLbl.Text = "Familia"
        '
        'FamiliaCmb
        '
        Me.FamiliaCmb.Enabled = False
        Me.FamiliaCmb.FormattingEnabled = True
        Me.FamiliaCmb.Location = New System.Drawing.Point(134, 256)
        Me.FamiliaCmb.Name = "FamiliaCmb"
        Me.FamiliaCmb.Size = New System.Drawing.Size(121, 21)
        Me.FamiliaCmb.TabIndex = 13
        '
        'CancelarBtn
        '
        Me.CancelarBtn.Location = New System.Drawing.Point(446, 338)
        Me.CancelarBtn.Name = "CancelarBtn"
        Me.CancelarBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelarBtn.TabIndex = 14
        Me.CancelarBtn.Text = "Cancelar"
        Me.CancelarBtn.UseVisualStyleBackColor = True
        '
        'Baja_de_usuario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(895, 409)
        Me.Controls.Add(Me.CancelarBtn)
        Me.Controls.Add(Me.FamiliaCmb)
        Me.Controls.Add(Me.FechaNacPick)
        Me.Controls.Add(Me.Titulo)
        Me.Controls.Add(Me.BajaBtn)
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
        Me.Name = "Baja_de_usuario"
        Me.Text = "ABMUsuarioFrm"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents nombreTxt As System.Windows.Forms.TextBox
    Friend WithEvents ApellidoTxt As System.Windows.Forms.TextBox
    Friend WithEvents UsuTxt As System.Windows.Forms.TextBox
    Friend WithEvents ContraseñaTxt As System.Windows.Forms.TextBox
    Friend WithEvents MailTxt As System.Windows.Forms.TextBox
    Friend WithEvents nombreLbl As System.Windows.Forms.Label
    Friend WithEvents ApellidoLbl As System.Windows.Forms.Label
    Friend WithEvents UsuLbl As System.Windows.Forms.Label
    Friend WithEvents ContraseñaLbl As System.Windows.Forms.Label
    Friend WithEvents MailLbl As System.Windows.Forms.Label
    Friend WithEvents FechaNacLbl As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents BajaBtn As System.Windows.Forms.Button
    Friend WithEvents Titulo As System.Windows.Forms.Label
    Friend WithEvents Codigo_Hdn As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents FechaNacPick As System.Windows.Forms.DateTimePicker
    Friend WithEvents FamiliaLbl As System.Windows.Forms.Label
    Friend WithEvents FamiliaCmb As System.Windows.Forms.ComboBox
    Friend WithEvents CancelarBtn As System.Windows.Forms.Button
End Class
