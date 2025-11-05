<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Cambiar_idioma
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
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.AceptarBtn = New System.Windows.Forms.Button()
        Me.Titulo = New System.Windows.Forms.Label()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(28, 12)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(156, 21)
        Me.ComboBox1.TabIndex = 0
        '
        'AceptarBtn
        '
        Me.AceptarBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.AceptarBtn.Location = New System.Drawing.Point(189, 39)
        Me.AceptarBtn.Name = "AceptarBtn"
        Me.AceptarBtn.Size = New System.Drawing.Size(75, 23)
        Me.AceptarBtn.TabIndex = 1
        Me.AceptarBtn.Text = "Ok"
        Me.AceptarBtn.UseVisualStyleBackColor = True
        '
        'Titulo
        '
        Me.Titulo.AutoSize = True
        Me.Titulo.BackColor = System.Drawing.Color.Transparent
        Me.Titulo.Location = New System.Drawing.Point(190, 15)
        Me.Titulo.Name = "Titulo"
        Me.Titulo.Size = New System.Drawing.Size(74, 13)
        Me.Titulo.TabIndex = 2
        Me.Titulo.Text = "Elija un idioma"
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(189, 77)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 3
        Me.CancelBtn.Text = "Cancelar"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'Cambiar_idioma
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(386, 132)
        Me.ControlBox = False
        Me.Controls.Add(Me.CancelBtn)
        Me.Controls.Add(Me.Titulo)
        Me.Controls.Add(Me.AceptarBtn)
        Me.Controls.Add(Me.ComboBox1)
        Me.Name = "Cambiar_idioma"
        Me.Text = "Cambiar idioma"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ComboBox1 As System.Windows.Forms.ComboBox
    Friend WithEvents AceptarBtn As System.Windows.Forms.Button
    Friend WithEvents Titulo As System.Windows.Forms.Label
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
End Class
