<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Baja_de_idioma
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
        Me.IdiomaLbl = New System.Windows.Forms.Label()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.BajaBtn = New System.Windows.Forms.Button()
        Me.idiomasCmb = New System.Windows.Forms.ComboBox()
        Me.TituloBajaIdioma = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'IdiomaLbl
        '
        Me.IdiomaLbl.AutoSize = True
        Me.IdiomaLbl.BackColor = System.Drawing.Color.Transparent
        Me.IdiomaLbl.Location = New System.Drawing.Point(12, 47)
        Me.IdiomaLbl.Name = "IdiomaLbl"
        Me.IdiomaLbl.Size = New System.Drawing.Size(38, 13)
        Me.IdiomaLbl.TabIndex = 6
        Me.IdiomaLbl.Text = "Idioma"
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(222, 76)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 5
        Me.CancelBtn.Text = "Cancelar"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'BajaBtn
        '
        Me.BajaBtn.Location = New System.Drawing.Point(222, 47)
        Me.BajaBtn.Name = "BajaBtn"
        Me.BajaBtn.Size = New System.Drawing.Size(75, 23)
        Me.BajaBtn.TabIndex = 4
        Me.BajaBtn.Text = "Baja"
        Me.BajaBtn.UseVisualStyleBackColor = True
        '
        'idiomasCmb
        '
        Me.idiomasCmb.FormattingEnabled = True
        Me.idiomasCmb.Location = New System.Drawing.Point(95, 47)
        Me.idiomasCmb.Name = "idiomasCmb"
        Me.idiomasCmb.Size = New System.Drawing.Size(121, 21)
        Me.idiomasCmb.TabIndex = 7
        '
        'TituloBajaIdioma
        '
        Me.TituloBajaIdioma.AutoSize = True
        Me.TituloBajaIdioma.BackColor = System.Drawing.Color.Transparent
        Me.TituloBajaIdioma.Location = New System.Drawing.Point(92, 9)
        Me.TituloBajaIdioma.Name = "TituloBajaIdioma"
        Me.TituloBajaIdioma.Size = New System.Drawing.Size(76, 13)
        Me.TituloBajaIdioma.TabIndex = 6
        Me.TituloBajaIdioma.Text = "Baja de idioma"
        '
        'Baja_de_idioma
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(329, 262)
        Me.Controls.Add(Me.idiomasCmb)
        Me.Controls.Add(Me.TituloBajaIdioma)
        Me.Controls.Add(Me.IdiomaLbl)
        Me.Controls.Add(Me.CancelBtn)
        Me.Controls.Add(Me.BajaBtn)
        Me.Name = "Baja_de_idioma"
        Me.Text = "Baja_de_idioma"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents IdiomaLbl As System.Windows.Forms.Label
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents BajaBtn As System.Windows.Forms.Button
    Friend WithEvents idiomasCmb As System.Windows.Forms.ComboBox
    Friend WithEvents TituloBajaIdioma As System.Windows.Forms.Label
End Class
