<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Restablecer_integridad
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
        Me.TituloRestablecerIntegridad = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'OkBtn
        '
        Me.OkBtn.Location = New System.Drawing.Point(108, 136)
        Me.OkBtn.Name = "OkBtn"
        Me.OkBtn.Size = New System.Drawing.Size(75, 23)
        Me.OkBtn.TabIndex = 0
        Me.OkBtn.Text = "OK"
        Me.OkBtn.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(269, 136)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancel"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'TituloRestablecerIntegridad
        '
        Me.TituloRestablecerIntegridad.AutoSize = True
        Me.TituloRestablecerIntegridad.BackColor = System.Drawing.Color.Transparent
        Me.TituloRestablecerIntegridad.Location = New System.Drawing.Point(77, 44)
        Me.TituloRestablecerIntegridad.Name = "TituloRestablecerIntegridad"
        Me.TituloRestablecerIntegridad.Size = New System.Drawing.Size(261, 13)
        Me.TituloRestablecerIntegridad.TabIndex = 2
        Me.TituloRestablecerIntegridad.Text = "¿Desea restablecer la integridad de la base de datos?"
        '
        'Restablecer_integridad
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.ClientSize = New System.Drawing.Size(549, 365)
        Me.Controls.Add(Me.TituloRestablecerIntegridad)
        Me.Controls.Add(Me.CancelBtn)
        Me.Controls.Add(Me.OkBtn)
        Me.Name = "Restablecer_integridad"
        Me.Text = "Restablecer_integridad"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents OkBtn As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents TituloRestablecerIntegridad As System.Windows.Forms.Label
End Class
