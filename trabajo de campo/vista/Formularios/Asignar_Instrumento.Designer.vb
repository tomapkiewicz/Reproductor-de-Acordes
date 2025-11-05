<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Asignar_Instrumento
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
        Me.TituloBajoLbl = New System.Windows.Forms.Label()
        Me.BajoSelector = New Toub.Sound.Midi.GMProgramSelector()
        Me.TituloAcordesLbl = New System.Windows.Forms.Label()
        Me.AcordesSelector = New Toub.Sound.Midi.GMProgramSelector()
        Me.OkBtn = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TituloBajoLbl
        '
        Me.TituloBajoLbl.AutoSize = True
        Me.TituloBajoLbl.BackColor = System.Drawing.Color.Transparent
        Me.TituloBajoLbl.Location = New System.Drawing.Point(12, 253)
        Me.TituloBajoLbl.Name = "TituloBajoLbl"
        Me.TituloBajoLbl.Size = New System.Drawing.Size(28, 13)
        Me.TituloBajoLbl.TabIndex = 28
        Me.TituloBajoLbl.Text = "Bajo"
        '
        'BajoSelector
        '
        Me.BajoSelector.BackColor = System.Drawing.Color.White
        Me.BajoSelector.Location = New System.Drawing.Point(249, 239)
        Me.BajoSelector.Name = "BajoSelector"
        Me.BajoSelector.ProgramNumber = 0
        Me.BajoSelector.Size = New System.Drawing.Size(464, 40)
        Me.BajoSelector.TabIndex = 27
        '
        'TituloAcordesLbl
        '
        Me.TituloAcordesLbl.AutoSize = True
        Me.TituloAcordesLbl.BackColor = System.Drawing.Color.Transparent
        Me.TituloAcordesLbl.Location = New System.Drawing.Point(12, 82)
        Me.TituloAcordesLbl.Name = "TituloAcordesLbl"
        Me.TituloAcordesLbl.Size = New System.Drawing.Size(46, 13)
        Me.TituloAcordesLbl.TabIndex = 26
        Me.TituloAcordesLbl.Text = "Acordes"
        '
        'AcordesSelector
        '
        Me.AcordesSelector.BackColor = System.Drawing.Color.White
        Me.AcordesSelector.Location = New System.Drawing.Point(249, 85)
        Me.AcordesSelector.Name = "AcordesSelector"
        Me.AcordesSelector.ProgramNumber = 0
        Me.AcordesSelector.Size = New System.Drawing.Size(464, 40)
        Me.AcordesSelector.TabIndex = 25
        '
        'OkBtn
        '
        Me.OkBtn.Location = New System.Drawing.Point(12, 353)
        Me.OkBtn.Name = "OkBtn"
        Me.OkBtn.Size = New System.Drawing.Size(57, 35)
        Me.OkBtn.TabIndex = 29
        Me.OkBtn.Text = "Ok"
        Me.OkBtn.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.Clave_de_sol
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(133, 53)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(110, 107)
        Me.PictureBox1.TabIndex = 30
        Me.PictureBox1.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.Clave_de_Fa
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(158, 224)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(55, 64)
        Me.PictureBox2.TabIndex = 30
        Me.PictureBox2.TabStop = False
        '
        'Asignar_Instrumento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1014, 592)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.OkBtn)
        Me.Controls.Add(Me.TituloBajoLbl)
        Me.Controls.Add(Me.BajoSelector)
        Me.Controls.Add(Me.TituloAcordesLbl)
        Me.Controls.Add(Me.AcordesSelector)
        Me.Name = "Asignar_Instrumento"
        Me.Text = "Asignar_Instrumentos"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TituloBajoLbl As System.Windows.Forms.Label
    Friend WithEvents BajoSelector As Toub.Sound.Midi.GMProgramSelector
    Friend WithEvents TituloAcordesLbl As System.Windows.Forms.Label
    Friend WithEvents AcordesSelector As Toub.Sound.Midi.GMProgramSelector
    Friend WithEvents OkBtn As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
End Class
