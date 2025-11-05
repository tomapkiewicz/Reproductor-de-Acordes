<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Realizar_respaldo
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
        Me.RutaTxt = New System.Windows.Forms.TextBox()
        Me.TituloRespaldo = New System.Windows.Forms.Label()
        Me.CancelarBtn = New System.Windows.Forms.Button()
        Me.RespaldarBtn = New System.Windows.Forms.Button()
        Me.ExaminarBtn = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'RutaTxt
        '
        Me.RutaTxt.Location = New System.Drawing.Point(12, 53)
        Me.RutaTxt.Name = "RutaTxt"
        Me.RutaTxt.ReadOnly = True
        Me.RutaTxt.Size = New System.Drawing.Size(699, 20)
        Me.RutaTxt.TabIndex = 23
        '
        'TituloRespaldo
        '
        Me.TituloRespaldo.AutoSize = True
        Me.TituloRespaldo.BackColor = System.Drawing.Color.Transparent
        Me.TituloRespaldo.Location = New System.Drawing.Point(9, 9)
        Me.TituloRespaldo.Name = "TituloRespaldo"
        Me.TituloRespaldo.Size = New System.Drawing.Size(88, 13)
        Me.TituloRespaldo.TabIndex = 22
        Me.TituloRespaldo.Text = "Realizar respaldo"
        '
        'CancelarBtn
        '
        Me.CancelarBtn.Location = New System.Drawing.Point(174, 79)
        Me.CancelarBtn.Name = "CancelarBtn"
        Me.CancelarBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelarBtn.TabIndex = 21
        Me.CancelarBtn.Text = "Cancelar"
        Me.CancelarBtn.UseVisualStyleBackColor = True
        '
        'RespaldarBtn
        '
        Me.RespaldarBtn.Location = New System.Drawing.Point(93, 79)
        Me.RespaldarBtn.Name = "RespaldarBtn"
        Me.RespaldarBtn.Size = New System.Drawing.Size(75, 23)
        Me.RespaldarBtn.TabIndex = 19
        Me.RespaldarBtn.Text = "Respaldar"
        Me.RespaldarBtn.UseVisualStyleBackColor = True
        '
        'ExaminarBtn
        '
        Me.ExaminarBtn.Location = New System.Drawing.Point(12, 79)
        Me.ExaminarBtn.Name = "ExaminarBtn"
        Me.ExaminarBtn.Size = New System.Drawing.Size(75, 23)
        Me.ExaminarBtn.TabIndex = 20
        Me.ExaminarBtn.Text = "Examinar"
        Me.ExaminarBtn.UseVisualStyleBackColor = True
        '
        'Realizar_respaldo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(743, 414)
        Me.Controls.Add(Me.RutaTxt)
        Me.Controls.Add(Me.TituloRespaldo)
        Me.Controls.Add(Me.CancelarBtn)
        Me.Controls.Add(Me.RespaldarBtn)
        Me.Controls.Add(Me.ExaminarBtn)
        Me.Name = "Realizar_respaldo"
        Me.Text = "Realizar_respaldo"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RutaTxt As System.Windows.Forms.TextBox
    Friend WithEvents TituloRespaldo As System.Windows.Forms.Label
    Friend WithEvents CancelarBtn As System.Windows.Forms.Button
    Friend WithEvents RespaldarBtn As System.Windows.Forms.Button
    Friend WithEvents ExaminarBtn As System.Windows.Forms.Button
End Class
