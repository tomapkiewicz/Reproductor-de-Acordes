<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Alta_de_idioma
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
        Me.TraducirBtn = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.IdiomaLbl = New System.Windows.Forms.Label()
        Me.idiomaTxt = New System.Windows.Forms.TextBox()
        Me.TituloAltaIdioma = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TraducirBtn
        '
        Me.TraducirBtn.Location = New System.Drawing.Point(12, 85)
        Me.TraducirBtn.Name = "TraducirBtn"
        Me.TraducirBtn.Size = New System.Drawing.Size(75, 23)
        Me.TraducirBtn.TabIndex = 0
        Me.TraducirBtn.Text = "Traducir"
        Me.TraducirBtn.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(12, 118)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 1
        Me.CancelBtn.Text = "Cancelar"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'IdiomaLbl
        '
        Me.IdiomaLbl.AutoSize = True
        Me.IdiomaLbl.BackColor = System.Drawing.Color.Transparent
        Me.IdiomaLbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.IdiomaLbl.Location = New System.Drawing.Point(12, 32)
        Me.IdiomaLbl.Name = "IdiomaLbl"
        Me.IdiomaLbl.Size = New System.Drawing.Size(38, 13)
        Me.IdiomaLbl.TabIndex = 2
        Me.IdiomaLbl.Text = "Idioma"
        '
        'idiomaTxt
        '
        Me.idiomaTxt.Location = New System.Drawing.Point(12, 55)
        Me.idiomaTxt.Name = "idiomaTxt"
        Me.idiomaTxt.Size = New System.Drawing.Size(100, 20)
        Me.idiomaTxt.TabIndex = 3
        '
        'TituloAltaIdioma
        '
        Me.TituloAltaIdioma.AutoSize = True
        Me.TituloAltaIdioma.BackColor = System.Drawing.Color.Transparent
        Me.TituloAltaIdioma.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.TituloAltaIdioma.Location = New System.Drawing.Point(12, 9)
        Me.TituloAltaIdioma.Name = "TituloAltaIdioma"
        Me.TituloAltaIdioma.Size = New System.Drawing.Size(73, 13)
        Me.TituloAltaIdioma.TabIndex = 2
        Me.TituloAltaIdioma.Text = "Alta de idioma"
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(176, 32)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(425, 313)
        Me.DataGridView1.TabIndex = 4
        '
        'Alta_de_idioma
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1134, 360)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.idiomaTxt)
        Me.Controls.Add(Me.TituloAltaIdioma)
        Me.Controls.Add(Me.IdiomaLbl)
        Me.Controls.Add(Me.CancelBtn)
        Me.Controls.Add(Me.TraducirBtn)
        Me.Name = "Alta_de_idioma"
        Me.Text = "Alta de Idioma"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TraducirBtn As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents IdiomaLbl As System.Windows.Forms.Label
    Friend WithEvents idiomaTxt As System.Windows.Forms.TextBox
    Friend WithEvents TituloAltaIdioma As System.Windows.Forms.Label
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
End Class
