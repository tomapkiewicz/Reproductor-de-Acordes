<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Salir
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
        Me.OkBtn = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.TituloSalir = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'OkBtn
        '
        Me.OkBtn.Location = New System.Drawing.Point(12, 69)
        Me.OkBtn.Name = "OkBtn"
        Me.OkBtn.Size = New System.Drawing.Size(75, 23)
        Me.OkBtn.TabIndex = 0
        Me.OkBtn.Text = "Ok"
        Me.OkBtn.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(99, 69)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancelar"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'TituloSalir
        '
        Me.TituloSalir.AutoSize = True
        Me.TituloSalir.BackColor = System.Drawing.Color.Transparent
        Me.TituloSalir.ForeColor = System.Drawing.SystemColors.Control
        Me.TituloSalir.Location = New System.Drawing.Point(9, 22)
        Me.TituloSalir.Name = "TituloSalir"
        Me.TituloSalir.Size = New System.Drawing.Size(117, 13)
        Me.TituloSalir.TabIndex = 2
        Me.TituloSalir.Text = "Realmente desea salir?"
        '
        'Salir
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.Daft_punk_abstract
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(186, 160)
        Me.Controls.Add(Me.TituloSalir)
        Me.Controls.Add(Me.CancelBtn)
        Me.Controls.Add(Me.OkBtn)
        Me.Name = "Salir"
        Me.Text = "Salir"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents OkBtn As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents TituloSalir As System.Windows.Forms.Label
End Class
