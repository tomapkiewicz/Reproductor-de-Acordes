<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Login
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Login))
        Me.IngresarBtn = New System.Windows.Forms.Button()
        Me.UsuLbl = New System.Windows.Forms.Label()
        Me.ContLbl = New System.Windows.Forms.Label()
        Me.usutxt = New System.Windows.Forms.TextBox()
        Me.conttxt = New System.Windows.Forms.TextBox()
        Me.TituloLbl = New System.Windows.Forms.Label()
        Me.RegistrarseBtn = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'IngresarBtn
        '
        Me.IngresarBtn.BackColor = System.Drawing.Color.Transparent
        Me.IngresarBtn.Location = New System.Drawing.Point(81, 117)
        Me.IngresarBtn.Name = "IngresarBtn"
        Me.IngresarBtn.Size = New System.Drawing.Size(137, 23)
        Me.IngresarBtn.TabIndex = 3
        Me.IngresarBtn.Text = "Ingresar"
        Me.IngresarBtn.UseVisualStyleBackColor = True
        '
        'UsuLbl
        '
        Me.UsuLbl.AutoSize = True
        Me.UsuLbl.BackColor = System.Drawing.Color.Transparent
        Me.UsuLbl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UsuLbl.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.UsuLbl.Location = New System.Drawing.Point(12, 52)
        Me.UsuLbl.Name = "UsuLbl"
        Me.UsuLbl.Size = New System.Drawing.Size(43, 13)
        Me.UsuLbl.TabIndex = 1
        Me.UsuLbl.Text = "Usuario"
        '
        'ContLbl
        '
        Me.ContLbl.AutoSize = True
        Me.ContLbl.BackColor = System.Drawing.Color.Transparent
        Me.ContLbl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ContLbl.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.ContLbl.Location = New System.Drawing.Point(12, 90)
        Me.ContLbl.Name = "ContLbl"
        Me.ContLbl.Size = New System.Drawing.Size(61, 13)
        Me.ContLbl.TabIndex = 2
        Me.ContLbl.Text = "Contraseña"
        '
        'usutxt
        '
        Me.usutxt.Location = New System.Drawing.Point(81, 49)
        Me.usutxt.Name = "usutxt"
        Me.usutxt.Size = New System.Drawing.Size(137, 20)
        Me.usutxt.TabIndex = 1
        '
        'conttxt
        '
        Me.conttxt.Location = New System.Drawing.Point(81, 83)
        Me.conttxt.Name = "conttxt"
        Me.conttxt.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.conttxt.Size = New System.Drawing.Size(137, 20)
        Me.conttxt.TabIndex = 2
        '
        'TituloLbl
        '
        Me.TituloLbl.AutoSize = True
        Me.TituloLbl.BackColor = System.Drawing.Color.Transparent
        Me.TituloLbl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloLbl.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.TituloLbl.Location = New System.Drawing.Point(12, 9)
        Me.TituloLbl.Name = "TituloLbl"
        Me.TituloLbl.Size = New System.Drawing.Size(235, 13)
        Me.TituloLbl.TabIndex = 1
        Me.TituloLbl.Text = "Por favor ingrese sus credenciales de validación"
        '
        'RegistrarseBtn
        '
        Me.RegistrarseBtn.BackColor = System.Drawing.Color.Transparent
        Me.RegistrarseBtn.Location = New System.Drawing.Point(81, 154)
        Me.RegistrarseBtn.Name = "RegistrarseBtn"
        Me.RegistrarseBtn.Size = New System.Drawing.Size(137, 23)
        Me.RegistrarseBtn.TabIndex = 3
        Me.RegistrarseBtn.Text = "Registrarse"
        Me.RegistrarseBtn.UseVisualStyleBackColor = True
        '
        'Login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(527, 322)
        Me.Controls.Add(Me.conttxt)
        Me.Controls.Add(Me.usutxt)
        Me.Controls.Add(Me.ContLbl)
        Me.Controls.Add(Me.TituloLbl)
        Me.Controls.Add(Me.UsuLbl)
        Me.Controls.Add(Me.RegistrarseBtn)
        Me.Controls.Add(Me.IngresarBtn)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Login"
        Me.Text = "Validación de Usuario"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents IngresarBtn As System.Windows.Forms.Button
    Friend WithEvents UsuLbl As System.Windows.Forms.Label
    Friend WithEvents ContLbl As System.Windows.Forms.Label
    Friend WithEvents usutxt As System.Windows.Forms.TextBox
    Friend WithEvents conttxt As System.Windows.Forms.TextBox
    Friend WithEvents TituloLbl As System.Windows.Forms.Label
    Friend WithEvents RegistrarseBtn As System.Windows.Forms.Button
End Class
