<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Realizar_restauracion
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
        Me.ExaminarBackupBtn = New System.Windows.Forms.Button()
        Me.CancelarBtn = New System.Windows.Forms.Button()
        Me.TituloRestauracion = New System.Windows.Forms.Label()
        Me.RestaurarBtn = New System.Windows.Forms.Button()
        Me.RutaBackupTxt = New System.Windows.Forms.TextBox()
        Me.RutaMdfTxt = New System.Windows.Forms.TextBox()
        Me.RutaRestoreLbl = New System.Windows.Forms.Label()
        Me.MdfLbl = New System.Windows.Forms.Label()
        Me.MdfBtn = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ExaminarBackupBtn
        '
        Me.ExaminarBackupBtn.Location = New System.Drawing.Point(12, 67)
        Me.ExaminarBackupBtn.Name = "ExaminarBackupBtn"
        Me.ExaminarBackupBtn.Size = New System.Drawing.Size(75, 23)
        Me.ExaminarBackupBtn.TabIndex = 0
        Me.ExaminarBackupBtn.Text = "Examinar"
        Me.ExaminarBackupBtn.UseVisualStyleBackColor = True
        '
        'CancelarBtn
        '
        Me.CancelarBtn.Location = New System.Drawing.Point(108, 270)
        Me.CancelarBtn.Name = "CancelarBtn"
        Me.CancelarBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelarBtn.TabIndex = 16
        Me.CancelarBtn.Text = "Cancelar"
        Me.CancelarBtn.UseVisualStyleBackColor = True
        '
        'TituloRestauracion
        '
        Me.TituloRestauracion.AutoSize = True
        Me.TituloRestauracion.BackColor = System.Drawing.Color.Transparent
        Me.TituloRestauracion.Location = New System.Drawing.Point(12, 9)
        Me.TituloRestauracion.Name = "TituloRestauracion"
        Me.TituloRestauracion.Size = New System.Drawing.Size(106, 13)
        Me.TituloRestauracion.TabIndex = 17
        Me.TituloRestauracion.Text = "Realizar restauracion"
        '
        'RestaurarBtn
        '
        Me.RestaurarBtn.Location = New System.Drawing.Point(12, 270)
        Me.RestaurarBtn.Name = "RestaurarBtn"
        Me.RestaurarBtn.Size = New System.Drawing.Size(75, 23)
        Me.RestaurarBtn.TabIndex = 0
        Me.RestaurarBtn.Text = "Restaurar"
        Me.RestaurarBtn.UseVisualStyleBackColor = True
        '
        'RutaBackupTxt
        '
        Me.RutaBackupTxt.Location = New System.Drawing.Point(111, 67)
        Me.RutaBackupTxt.Name = "RutaBackupTxt"
        Me.RutaBackupTxt.ReadOnly = True
        Me.RutaBackupTxt.Size = New System.Drawing.Size(697, 20)
        Me.RutaBackupTxt.TabIndex = 18
        '
        'RutaMdfTxt
        '
        Me.RutaMdfTxt.Location = New System.Drawing.Point(111, 154)
        Me.RutaMdfTxt.Name = "RutaMdfTxt"
        Me.RutaMdfTxt.ReadOnly = True
        Me.RutaMdfTxt.Size = New System.Drawing.Size(697, 20)
        Me.RutaMdfTxt.TabIndex = 18
        '
        'RutaRestoreLbl
        '
        Me.RutaRestoreLbl.AutoSize = True
        Me.RutaRestoreLbl.BackColor = System.Drawing.Color.Transparent
        Me.RutaRestoreLbl.Location = New System.Drawing.Point(13, 41)
        Me.RutaRestoreLbl.Name = "RutaRestoreLbl"
        Me.RutaRestoreLbl.Size = New System.Drawing.Size(148, 13)
        Me.RutaRestoreLbl.TabIndex = 19
        Me.RutaRestoreLbl.Text = "Seleccione la ruta del backup"
        '
        'MdfLbl
        '
        Me.MdfLbl.AutoSize = True
        Me.MdfLbl.BackColor = System.Drawing.Color.Transparent
        Me.MdfLbl.Location = New System.Drawing.Point(13, 129)
        Me.MdfLbl.Name = "MdfLbl"
        Me.MdfLbl.Size = New System.Drawing.Size(119, 13)
        Me.MdfLbl.TabIndex = 19
        Me.MdfLbl.Text = "Ubique el archivo .MDF"
        '
        'MdfBtn
        '
        Me.MdfBtn.Location = New System.Drawing.Point(12, 154)
        Me.MdfBtn.Name = "MdfBtn"
        Me.MdfBtn.Size = New System.Drawing.Size(75, 23)
        Me.MdfBtn.TabIndex = 0
        Me.MdfBtn.Text = "Examinar"
        Me.MdfBtn.UseVisualStyleBackColor = True
        '
        'Realizar_restauracion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1021, 422)
        Me.Controls.Add(Me.MdfLbl)
        Me.Controls.Add(Me.RutaRestoreLbl)
        Me.Controls.Add(Me.RutaMdfTxt)
        Me.Controls.Add(Me.RutaBackupTxt)
        Me.Controls.Add(Me.TituloRestauracion)
        Me.Controls.Add(Me.CancelarBtn)
        Me.Controls.Add(Me.RestaurarBtn)
        Me.Controls.Add(Me.MdfBtn)
        Me.Controls.Add(Me.ExaminarBackupBtn)
        Me.Name = "Realizar_restauracion"
        Me.Text = "Realizar_restauracion"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ExaminarBackupBtn As System.Windows.Forms.Button
    Friend WithEvents CancelarBtn As System.Windows.Forms.Button
    Friend WithEvents TituloRestauracion As System.Windows.Forms.Label
    Friend WithEvents RestaurarBtn As System.Windows.Forms.Button
    Friend WithEvents RutaBackupTxt As System.Windows.Forms.TextBox
    Friend WithEvents RutaMdfTxt As System.Windows.Forms.TextBox
    Friend WithEvents RutaRestoreLbl As System.Windows.Forms.Label
    Friend WithEvents MdfLbl As System.Windows.Forms.Label
    Friend WithEvents MdfBtn As System.Windows.Forms.Button
End Class
