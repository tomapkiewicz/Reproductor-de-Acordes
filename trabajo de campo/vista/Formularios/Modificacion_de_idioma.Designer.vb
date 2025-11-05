<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Modificacion_de_idioma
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
        Me.Grilla = New System.Windows.Forms.DataGridView()
        Me.IdiomaLbl = New System.Windows.Forms.Label()
        Me.ControlTxt = New System.Windows.Forms.TextBox()
        Me.ControlLbl = New System.Windows.Forms.Label()
        Me.TextoLbl = New System.Windows.Forms.Label()
        Me.TextoTxt = New System.Windows.Forms.TextBox()
        Me.TituloLbl = New System.Windows.Forms.Label()
        Me.ModifBtn = New System.Windows.Forms.Button()
        Me.CancelBtn = New System.Windows.Forms.Button()
        Me.idiomasCmb = New System.Windows.Forms.ComboBox()
        CType(Me.Grilla, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Grilla
        '
        Me.Grilla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Grilla.Location = New System.Drawing.Point(361, 62)
        Me.Grilla.Name = "Grilla"
        Me.Grilla.Size = New System.Drawing.Size(363, 339)
        Me.Grilla.TabIndex = 0
        '
        'IdiomaLbl
        '
        Me.IdiomaLbl.AutoSize = True
        Me.IdiomaLbl.BackColor = System.Drawing.Color.Transparent
        Me.IdiomaLbl.Location = New System.Drawing.Point(12, 62)
        Me.IdiomaLbl.Name = "IdiomaLbl"
        Me.IdiomaLbl.Size = New System.Drawing.Size(38, 13)
        Me.IdiomaLbl.TabIndex = 2
        Me.IdiomaLbl.Text = "Idioma"
        '
        'ControlTxt
        '
        Me.ControlTxt.Enabled = False
        Me.ControlTxt.Location = New System.Drawing.Point(145, 88)
        Me.ControlTxt.Name = "ControlTxt"
        Me.ControlTxt.Size = New System.Drawing.Size(210, 20)
        Me.ControlTxt.TabIndex = 1
        '
        'ControlLbl
        '
        Me.ControlLbl.AutoSize = True
        Me.ControlLbl.BackColor = System.Drawing.Color.Transparent
        Me.ControlLbl.Location = New System.Drawing.Point(12, 88)
        Me.ControlLbl.Name = "ControlLbl"
        Me.ControlLbl.Size = New System.Drawing.Size(40, 13)
        Me.ControlLbl.TabIndex = 2
        Me.ControlLbl.Text = "Control"
        '
        'TextoLbl
        '
        Me.TextoLbl.AutoSize = True
        Me.TextoLbl.BackColor = System.Drawing.Color.Transparent
        Me.TextoLbl.Location = New System.Drawing.Point(12, 114)
        Me.TextoLbl.Name = "TextoLbl"
        Me.TextoLbl.Size = New System.Drawing.Size(34, 13)
        Me.TextoLbl.TabIndex = 4
        Me.TextoLbl.Text = "Texto"
        '
        'TextoTxt
        '
        Me.TextoTxt.Location = New System.Drawing.Point(145, 114)
        Me.TextoTxt.Name = "TextoTxt"
        Me.TextoTxt.Size = New System.Drawing.Size(210, 20)
        Me.TextoTxt.TabIndex = 3
        '
        'TituloLbl
        '
        Me.TituloLbl.AutoSize = True
        Me.TituloLbl.BackColor = System.Drawing.Color.Transparent
        Me.TituloLbl.Location = New System.Drawing.Point(358, 24)
        Me.TituloLbl.Name = "TituloLbl"
        Me.TituloLbl.Size = New System.Drawing.Size(115, 13)
        Me.TituloLbl.TabIndex = 5
        Me.TituloLbl.Text = "Modificacion de idioma"
        '
        'ModifBtn
        '
        Me.ModifBtn.Location = New System.Drawing.Point(361, 407)
        Me.ModifBtn.Name = "ModifBtn"
        Me.ModifBtn.Size = New System.Drawing.Size(75, 23)
        Me.ModifBtn.TabIndex = 6
        Me.ModifBtn.Text = "Modificacion"
        Me.ModifBtn.UseVisualStyleBackColor = True
        '
        'CancelBtn
        '
        Me.CancelBtn.Location = New System.Drawing.Point(462, 407)
        Me.CancelBtn.Name = "CancelBtn"
        Me.CancelBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelBtn.TabIndex = 7
        Me.CancelBtn.Text = "Cancelar"
        Me.CancelBtn.UseVisualStyleBackColor = True
        '
        'idiomasCmb
        '
        Me.idiomasCmb.FormattingEnabled = True
        Me.idiomasCmb.Location = New System.Drawing.Point(145, 59)
        Me.idiomasCmb.Name = "idiomasCmb"
        Me.idiomasCmb.Size = New System.Drawing.Size(134, 21)
        Me.idiomasCmb.TabIndex = 8
        '
        'Modificacion_de_idioma
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(983, 464)
        Me.Controls.Add(Me.idiomasCmb)
        Me.Controls.Add(Me.CancelBtn)
        Me.Controls.Add(Me.ModifBtn)
        Me.Controls.Add(Me.TituloLbl)
        Me.Controls.Add(Me.TextoLbl)
        Me.Controls.Add(Me.TextoTxt)
        Me.Controls.Add(Me.ControlLbl)
        Me.Controls.Add(Me.IdiomaLbl)
        Me.Controls.Add(Me.ControlTxt)
        Me.Controls.Add(Me.Grilla)
        Me.Name = "Modificacion_de_idioma"
        Me.Text = "Modificacion_de_idioma"
        CType(Me.Grilla, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Grilla As System.Windows.Forms.DataGridView
    Friend WithEvents IdiomaLbl As System.Windows.Forms.Label
    Friend WithEvents ControlTxt As System.Windows.Forms.TextBox
    Friend WithEvents ControlLbl As System.Windows.Forms.Label
    Friend WithEvents TextoLbl As System.Windows.Forms.Label
    Friend WithEvents TextoTxt As System.Windows.Forms.TextBox
    Friend WithEvents TituloLbl As System.Windows.Forms.Label
    Friend WithEvents ModifBtn As System.Windows.Forms.Button
    Friend WithEvents CancelBtn As System.Windows.Forms.Button
    Friend WithEvents idiomasCmb As System.Windows.Forms.ComboBox
End Class
