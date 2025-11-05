<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Reactivacion_de_familia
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
        Me.TituloReactivacionFamilia = New System.Windows.Forms.Label()
        Me.CancelarBtn = New System.Windows.Forms.Button()
        Me.ReactivarBtn = New System.Windows.Forms.Button()
        Me.FamiliaCmb = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'TituloReactivacionFamilia
        '
        Me.TituloReactivacionFamilia.AutoSize = True
        Me.TituloReactivacionFamilia.BackColor = System.Drawing.Color.Transparent
        Me.TituloReactivacionFamilia.Location = New System.Drawing.Point(156, 25)
        Me.TituloReactivacionFamilia.Name = "TituloReactivacionFamilia"
        Me.TituloReactivacionFamilia.Size = New System.Drawing.Size(117, 13)
        Me.TituloReactivacionFamilia.TabIndex = 21
        Me.TituloReactivacionFamilia.Text = "Reactivacion de familia"
        '
        'CancelarBtn
        '
        Me.CancelarBtn.Location = New System.Drawing.Point(159, 77)
        Me.CancelarBtn.Name = "CancelarBtn"
        Me.CancelarBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelarBtn.TabIndex = 20
        Me.CancelarBtn.Text = "Cancelar"
        Me.CancelarBtn.UseVisualStyleBackColor = True
        '
        'ReactivarBtn
        '
        Me.ReactivarBtn.Location = New System.Drawing.Point(159, 48)
        Me.ReactivarBtn.Name = "ReactivarBtn"
        Me.ReactivarBtn.Size = New System.Drawing.Size(75, 23)
        Me.ReactivarBtn.TabIndex = 19
        Me.ReactivarBtn.Text = "Reactivar"
        Me.ReactivarBtn.UseVisualStyleBackColor = True
        '
        'FamiliaCmb
        '
        Me.FamiliaCmb.FormattingEnabled = True
        Me.FamiliaCmb.Location = New System.Drawing.Point(32, 25)
        Me.FamiliaCmb.Name = "FamiliaCmb"
        Me.FamiliaCmb.Size = New System.Drawing.Size(121, 21)
        Me.FamiliaCmb.TabIndex = 18
        '
        'Reactivacion_de_familia
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(284, 262)
        Me.Controls.Add(Me.TituloReactivacionFamilia)
        Me.Controls.Add(Me.CancelarBtn)
        Me.Controls.Add(Me.ReactivarBtn)
        Me.Controls.Add(Me.FamiliaCmb)
        Me.Name = "Reactivacion_de_familia"
        Me.Text = "Reactivacion_de_familia"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TituloReactivacionFamilia As System.Windows.Forms.Label
    Friend WithEvents CancelarBtn As System.Windows.Forms.Button
    Friend WithEvents ReactivarBtn As System.Windows.Forms.Button
    Friend WithEvents FamiliaCmb As System.Windows.Forms.ComboBox
End Class
