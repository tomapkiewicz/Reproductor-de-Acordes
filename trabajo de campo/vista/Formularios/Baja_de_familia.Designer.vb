<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Baja_de_familia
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
        Me.FamiliaCmb = New System.Windows.Forms.ComboBox()
        Me.BajaBtn = New System.Windows.Forms.Button()
        Me.CancelarBtn = New System.Windows.Forms.Button()
        Me.TituloBajaFamilia = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'FamiliaCmb
        '
        Me.FamiliaCmb.FormattingEnabled = True
        Me.FamiliaCmb.Location = New System.Drawing.Point(34, 26)
        Me.FamiliaCmb.Name = "FamiliaCmb"
        Me.FamiliaCmb.Size = New System.Drawing.Size(121, 21)
        Me.FamiliaCmb.TabIndex = 0
        '
        'BajaBtn
        '
        Me.BajaBtn.Location = New System.Drawing.Point(161, 49)
        Me.BajaBtn.Name = "BajaBtn"
        Me.BajaBtn.Size = New System.Drawing.Size(75, 23)
        Me.BajaBtn.TabIndex = 1
        Me.BajaBtn.Text = "Baja"
        Me.BajaBtn.UseVisualStyleBackColor = True
        '
        'CancelarBtn
        '
        Me.CancelarBtn.Location = New System.Drawing.Point(161, 78)
        Me.CancelarBtn.Name = "CancelarBtn"
        Me.CancelarBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelarBtn.TabIndex = 16
        Me.CancelarBtn.Text = "Cancelar"
        Me.CancelarBtn.UseVisualStyleBackColor = True
        '
        'TituloBajaFamilia
        '
        Me.TituloBajaFamilia.AutoSize = True
        Me.TituloBajaFamilia.BackColor = System.Drawing.Color.Transparent
        Me.TituloBajaFamilia.Location = New System.Drawing.Point(158, 26)
        Me.TituloBajaFamilia.Name = "TituloBajaFamilia"
        Me.TituloBajaFamilia.Size = New System.Drawing.Size(75, 13)
        Me.TituloBajaFamilia.TabIndex = 17
        Me.TituloBajaFamilia.Text = "Baja de familia"
        '
        'Baja_de_familia
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(291, 159)
        Me.Controls.Add(Me.TituloBajaFamilia)
        Me.Controls.Add(Me.CancelarBtn)
        Me.Controls.Add(Me.BajaBtn)
        Me.Controls.Add(Me.FamiliaCmb)
        Me.Name = "Baja_de_familia"
        Me.Text = "Baja_de_familia"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents FamiliaCmb As System.Windows.Forms.ComboBox
    Friend WithEvents BajaBtn As System.Windows.Forms.Button
    Friend WithEvents CancelarBtn As System.Windows.Forms.Button
    Friend WithEvents TituloBajaFamilia As System.Windows.Forms.Label
End Class
