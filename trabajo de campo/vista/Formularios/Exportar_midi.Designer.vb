<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Exportar_midi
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
        Me.TituloExportar = New System.Windows.Forms.Label()
        Me.CancelarBtn = New System.Windows.Forms.Button()
        Me.ExportarBtn = New System.Windows.Forms.Button()
        Me.ExaminarBtn = New System.Windows.Forms.Button()
        Me.CancionesCmb = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'RutaTxt
        '
        Me.RutaTxt.Location = New System.Drawing.Point(12, 79)
        Me.RutaTxt.Name = "RutaTxt"
        Me.RutaTxt.ReadOnly = True
        Me.RutaTxt.Size = New System.Drawing.Size(699, 20)
        Me.RutaTxt.TabIndex = 28
        '
        'TituloExportar
        '
        Me.TituloExportar.AutoSize = True
        Me.TituloExportar.BackColor = System.Drawing.Color.Transparent
        Me.TituloExportar.Location = New System.Drawing.Point(9, 35)
        Me.TituloExportar.Name = "TituloExportar"
        Me.TituloExportar.Size = New System.Drawing.Size(68, 13)
        Me.TituloExportar.TabIndex = 27
        Me.TituloExportar.Text = "Exportar Midi"
        '
        'CancelarBtn
        '
        Me.CancelarBtn.Location = New System.Drawing.Point(174, 105)
        Me.CancelarBtn.Name = "CancelarBtn"
        Me.CancelarBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelarBtn.TabIndex = 26
        Me.CancelarBtn.Text = "Cancelar"
        Me.CancelarBtn.UseVisualStyleBackColor = True
        '
        'ExportarBtn
        '
        Me.ExportarBtn.Location = New System.Drawing.Point(93, 105)
        Me.ExportarBtn.Name = "ExportarBtn"
        Me.ExportarBtn.Size = New System.Drawing.Size(75, 23)
        Me.ExportarBtn.TabIndex = 24
        Me.ExportarBtn.Text = "Exportar"
        Me.ExportarBtn.UseVisualStyleBackColor = True
        '
        'ExaminarBtn
        '
        Me.ExaminarBtn.Location = New System.Drawing.Point(12, 105)
        Me.ExaminarBtn.Name = "ExaminarBtn"
        Me.ExaminarBtn.Size = New System.Drawing.Size(75, 23)
        Me.ExaminarBtn.TabIndex = 25
        Me.ExaminarBtn.Text = "Examinar"
        Me.ExaminarBtn.UseVisualStyleBackColor = True
        '
        'CancionesCmb
        '
        Me.CancionesCmb.FormattingEnabled = True
        Me.CancionesCmb.Location = New System.Drawing.Point(12, 148)
        Me.CancionesCmb.Name = "CancionesCmb"
        Me.CancionesCmb.Size = New System.Drawing.Size(306, 21)
        Me.CancionesCmb.TabIndex = 73
        '
        'Exportar_midi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.ClientSize = New System.Drawing.Size(783, 455)
        Me.Controls.Add(Me.CancionesCmb)
        Me.Controls.Add(Me.RutaTxt)
        Me.Controls.Add(Me.TituloExportar)
        Me.Controls.Add(Me.CancelarBtn)
        Me.Controls.Add(Me.ExportarBtn)
        Me.Controls.Add(Me.ExaminarBtn)
        Me.Name = "Exportar_midi"
        Me.Text = "Exportar_midi"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RutaTxt As System.Windows.Forms.TextBox
    Friend WithEvents TituloExportar As System.Windows.Forms.Label
    Friend WithEvents CancelarBtn As System.Windows.Forms.Button
    Friend WithEvents ExportarBtn As System.Windows.Forms.Button
    Friend WithEvents ExaminarBtn As System.Windows.Forms.Button
    Friend WithEvents CancionesCmb As System.Windows.Forms.ComboBox
End Class
