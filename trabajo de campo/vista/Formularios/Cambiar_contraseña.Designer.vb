<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Cambiar_contraseña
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
        Me.Titulo = New System.Windows.Forms.Label()
        Me.Ok = New System.Windows.Forms.Button()
        Me.NuevaContraseña = New System.Windows.Forms.Label()
        Me.RepeticionContraseña = New System.Windows.Forms.Label()
        Me.NuevaTxt = New System.Windows.Forms.TextBox()
        Me.RepeticionTxt = New System.Windows.Forms.TextBox()
        Me.Cancel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Titulo
        '
        Me.Titulo.AutoSize = True
        Me.Titulo.BackColor = System.Drawing.Color.Transparent
        Me.Titulo.Location = New System.Drawing.Point(13, 13)
        Me.Titulo.Name = "Titulo"
        Me.Titulo.Size = New System.Drawing.Size(39, 13)
        Me.Titulo.TabIndex = 0
        Me.Titulo.Text = "Label1"
        '
        'Ok
        '
        Me.Ok.Location = New System.Drawing.Point(219, 159)
        Me.Ok.Name = "Ok"
        Me.Ok.Size = New System.Drawing.Size(75, 23)
        Me.Ok.TabIndex = 3
        Me.Ok.Text = "Ok"
        Me.Ok.UseVisualStyleBackColor = True
        '
        'NuevaContraseña
        '
        Me.NuevaContraseña.AutoSize = True
        Me.NuevaContraseña.BackColor = System.Drawing.Color.Transparent
        Me.NuevaContraseña.Location = New System.Drawing.Point(12, 99)
        Me.NuevaContraseña.Name = "NuevaContraseña"
        Me.NuevaContraseña.Size = New System.Drawing.Size(39, 13)
        Me.NuevaContraseña.TabIndex = 2
        Me.NuevaContraseña.Text = "Label2"
        '
        'RepeticionContraseña
        '
        Me.RepeticionContraseña.AutoSize = True
        Me.RepeticionContraseña.BackColor = System.Drawing.Color.Transparent
        Me.RepeticionContraseña.Location = New System.Drawing.Point(12, 127)
        Me.RepeticionContraseña.Name = "RepeticionContraseña"
        Me.RepeticionContraseña.Size = New System.Drawing.Size(39, 13)
        Me.RepeticionContraseña.TabIndex = 2
        Me.RepeticionContraseña.Text = "Label2"
        '
        'NuevaTxt
        '
        Me.NuevaTxt.Location = New System.Drawing.Point(219, 94)
        Me.NuevaTxt.Name = "NuevaTxt"
        Me.NuevaTxt.Size = New System.Drawing.Size(177, 20)
        Me.NuevaTxt.TabIndex = 1
        Me.NuevaTxt.UseSystemPasswordChar = True
        '
        'RepeticionTxt
        '
        Me.RepeticionTxt.Location = New System.Drawing.Point(220, 120)
        Me.RepeticionTxt.Name = "RepeticionTxt"
        Me.RepeticionTxt.Size = New System.Drawing.Size(177, 20)
        Me.RepeticionTxt.TabIndex = 2
        Me.RepeticionTxt.UseSystemPasswordChar = True
        '
        'Cancel
        '
        Me.Cancel.Location = New System.Drawing.Point(321, 159)
        Me.Cancel.Name = "Cancel"
        Me.Cancel.Size = New System.Drawing.Size(75, 23)
        Me.Cancel.TabIndex = 4
        Me.Cancel.Text = "Cancel"
        Me.Cancel.UseVisualStyleBackColor = True
        '
        'Cambiar_contraseña
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(494, 262)
        Me.Controls.Add(Me.RepeticionTxt)
        Me.Controls.Add(Me.NuevaTxt)
        Me.Controls.Add(Me.RepeticionContraseña)
        Me.Controls.Add(Me.NuevaContraseña)
        Me.Controls.Add(Me.Cancel)
        Me.Controls.Add(Me.Ok)
        Me.Controls.Add(Me.Titulo)
        Me.Name = "Cambiar_contraseña"
        Me.Text = "Cambiar_contraseña"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Titulo As System.Windows.Forms.Label
    Friend WithEvents Ok As System.Windows.Forms.Button
    Friend WithEvents NuevaContraseña As System.Windows.Forms.Label
    Friend WithEvents RepeticionContraseña As System.Windows.Forms.Label
    Friend WithEvents NuevaTxt As System.Windows.Forms.TextBox
    Friend WithEvents RepeticionTxt As System.Windows.Forms.TextBox
    Friend WithEvents Cancel As System.Windows.Forms.Button
End Class
