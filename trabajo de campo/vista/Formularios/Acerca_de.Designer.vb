<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Acerca_de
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
        Me.Cuerpo = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Titulo
        '
        Me.Titulo.AutoSize = True
        Me.Titulo.BackColor = System.Drawing.Color.Transparent
        Me.Titulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.25!)
        Me.Titulo.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Titulo.Location = New System.Drawing.Point(11, 11)
        Me.Titulo.Name = "Titulo"
        Me.Titulo.Size = New System.Drawing.Size(59, 20)
        Me.Titulo.TabIndex = 8
        Me.Titulo.Text = "Label1"
        '
        'Cuerpo
        '
        Me.Cuerpo.AllowDrop = True
        Me.Cuerpo.AutoEllipsis = True
        Me.Cuerpo.BackColor = System.Drawing.Color.Transparent
        Me.Cuerpo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.25!)
        Me.Cuerpo.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Cuerpo.Location = New System.Drawing.Point(12, 42)
        Me.Cuerpo.Name = "Cuerpo"
        Me.Cuerpo.Size = New System.Drawing.Size(288, 170)
        Me.Cuerpo.TabIndex = 8
        Me.Cuerpo.Text = "Label1"
        '
        'Acerca_de
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.Daft_punk_2
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(857, 448)
        Me.Controls.Add(Me.Cuerpo)
        Me.Controls.Add(Me.Titulo)
        Me.Name = "Acerca_de"
        Me.Text = "Acerca_de"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Titulo As System.Windows.Forms.Label
    Friend WithEvents Cuerpo As System.Windows.Forms.Label
End Class
