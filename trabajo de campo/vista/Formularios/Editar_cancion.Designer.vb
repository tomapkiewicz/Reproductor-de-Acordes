<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Editar_cancion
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
        Me.components = New System.ComponentModel.Container()
        Me.RichTextBox1 = New System.Windows.Forms.RichTextBox()
        Me.EliminarBtn = New System.Windows.Forms.Button()
        Me.GuardarBtn = New System.Windows.Forms.Button()
        Me.GenerarBtn = New System.Windows.Forms.Button()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.TempoLbl = New System.Windows.Forms.Label()
        Me.CancionesCmb = New System.Windows.Forms.ComboBox()
        Me.Nombretxt = New System.Windows.Forms.TextBox()
        Me.AutorTxt = New System.Windows.Forms.TextBox()
        Me.nombreLbl = New System.Windows.Forms.Label()
        Me.AutorLbl = New System.Windows.Forms.Label()
        Me.GuardadasLbl = New System.Windows.Forms.Label()
        Me.ReproducirBtn = New System.Windows.Forms.Button()
        Me.IncrementarBtn = New System.Windows.Forms.Button()
        Me.TonalidadLbl = New System.Windows.Forms.Label()
        Me.DecrementarBtn = New System.Windows.Forms.Button()
        Me.LimpiarTextoBtn = New System.Windows.Forms.Button()
        Me.HScrollBar1 = New System.Windows.Forms.HScrollBar()
        Me.ValorTempoLbl = New System.Windows.Forms.Label()
        Me.buscarBtn = New System.Windows.Forms.Button()
        Me.IdiomaCancion = New System.Windows.Forms.ComboBox()
        Me.compasCmb = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Abtn = New System.Windows.Forms.Button()
        Me.Bbtn = New System.Windows.Forms.Button()
        Me.Cbtn = New System.Windows.Forms.Button()
        Me.ImanBtn = New System.Windows.Forms.Button()
        Me.PanelVisibleBtn = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.menosBtn = New System.Windows.Forms.Button()
        Me.MasBtn = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'RichTextBox1
        '
        Me.RichTextBox1.Location = New System.Drawing.Point(720, 39)
        Me.RichTextBox1.Name = "RichTextBox1"
        Me.RichTextBox1.Size = New System.Drawing.Size(362, 526)
        Me.RichTextBox1.TabIndex = 13
        Me.RichTextBox1.Text = ""
        '
        'EliminarBtn
        '
        Me.EliminarBtn.Font = New System.Drawing.Font("Wingdings 2", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.EliminarBtn.Location = New System.Drawing.Point(13, 256)
        Me.EliminarBtn.Name = "EliminarBtn"
        Me.EliminarBtn.Size = New System.Drawing.Size(25, 23)
        Me.EliminarBtn.TabIndex = 6
        Me.EliminarBtn.Text = "O"
        Me.EliminarBtn.UseVisualStyleBackColor = True
        '
        'GuardarBtn
        '
        Me.GuardarBtn.Font = New System.Drawing.Font("Wingdings", 11.25!)
        Me.GuardarBtn.Location = New System.Drawing.Point(12, 227)
        Me.GuardarBtn.Name = "GuardarBtn"
        Me.GuardarBtn.Size = New System.Drawing.Size(26, 23)
        Me.GuardarBtn.TabIndex = 5
        Me.GuardarBtn.Text = "="
        Me.GuardarBtn.UseVisualStyleBackColor = True
        '
        'GenerarBtn
        '
        Me.GenerarBtn.Font = New System.Drawing.Font("Wingdings 2", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.GenerarBtn.Location = New System.Drawing.Point(767, 10)
        Me.GenerarBtn.Name = "GenerarBtn"
        Me.GenerarBtn.Size = New System.Drawing.Size(19, 23)
        Me.GenerarBtn.TabIndex = 11
        Me.GenerarBtn.Text = "P"
        Me.GenerarBtn.UseVisualStyleBackColor = True
        '
        'TempoLbl
        '
        Me.TempoLbl.AutoSize = True
        Me.TempoLbl.Location = New System.Drawing.Point(12, 151)
        Me.TempoLbl.Name = "TempoLbl"
        Me.TempoLbl.Size = New System.Drawing.Size(40, 13)
        Me.TempoLbl.TabIndex = 7
        Me.TempoLbl.Text = "Tempo"
        '
        'CancionesCmb
        '
        Me.CancionesCmb.FormattingEnabled = True
        Me.CancionesCmb.Location = New System.Drawing.Point(9, 29)
        Me.CancionesCmb.Name = "CancionesCmb"
        Me.CancionesCmb.Size = New System.Drawing.Size(192, 21)
        Me.CancionesCmb.TabIndex = 14
        '
        'Nombretxt
        '
        Me.Nombretxt.Location = New System.Drawing.Point(9, 81)
        Me.Nombretxt.Name = "Nombretxt"
        Me.Nombretxt.Size = New System.Drawing.Size(192, 20)
        Me.Nombretxt.TabIndex = 1
        '
        'AutorTxt
        '
        Me.AutorTxt.Location = New System.Drawing.Point(12, 124)
        Me.AutorTxt.Name = "AutorTxt"
        Me.AutorTxt.Size = New System.Drawing.Size(192, 20)
        Me.AutorTxt.TabIndex = 2
        '
        'nombreLbl
        '
        Me.nombreLbl.AutoSize = True
        Me.nombreLbl.Location = New System.Drawing.Point(9, 61)
        Me.nombreLbl.Name = "nombreLbl"
        Me.nombreLbl.Size = New System.Drawing.Size(44, 13)
        Me.nombreLbl.TabIndex = 11
        Me.nombreLbl.Text = "Nombre"
        '
        'AutorLbl
        '
        Me.AutorLbl.AutoSize = True
        Me.AutorLbl.Location = New System.Drawing.Point(12, 104)
        Me.AutorLbl.Name = "AutorLbl"
        Me.AutorLbl.Size = New System.Drawing.Size(32, 13)
        Me.AutorLbl.TabIndex = 11
        Me.AutorLbl.Text = "Autor"
        '
        'GuardadasLbl
        '
        Me.GuardadasLbl.AutoSize = True
        Me.GuardadasLbl.Location = New System.Drawing.Point(9, 9)
        Me.GuardadasLbl.Name = "GuardadasLbl"
        Me.GuardadasLbl.Size = New System.Drawing.Size(59, 13)
        Me.GuardadasLbl.TabIndex = 11
        Me.GuardadasLbl.Text = "Guardadas"
        '
        'ReproducirBtn
        '
        Me.ReproducirBtn.Font = New System.Drawing.Font("Wingdings 3", 11.25!)
        Me.ReproducirBtn.Location = New System.Drawing.Point(12, 195)
        Me.ReproducirBtn.Name = "ReproducirBtn"
        Me.ReproducirBtn.Size = New System.Drawing.Size(26, 25)
        Me.ReproducirBtn.TabIndex = 4
        Me.ReproducirBtn.Text = "u"
        Me.ReproducirBtn.UseVisualStyleBackColor = True
        '
        'IncrementarBtn
        '
        Me.IncrementarBtn.Font = New System.Drawing.Font("Wingdings", 11.25!)
        Me.IncrementarBtn.Location = New System.Drawing.Point(15, 287)
        Me.IncrementarBtn.Name = "IncrementarBtn"
        Me.IncrementarBtn.Size = New System.Drawing.Size(23, 23)
        Me.IncrementarBtn.TabIndex = 9
        Me.IncrementarBtn.Text = "Ù"
        Me.IncrementarBtn.UseVisualStyleBackColor = True
        '
        'TonalidadLbl
        '
        Me.TonalidadLbl.AllowDrop = True
        Me.TonalidadLbl.AutoSize = True
        Me.TonalidadLbl.Location = New System.Drawing.Point(44, 311)
        Me.TonalidadLbl.Name = "TonalidadLbl"
        Me.TonalidadLbl.Size = New System.Drawing.Size(54, 13)
        Me.TonalidadLbl.TabIndex = 16
        Me.TonalidadLbl.Text = "Tonalidad"
        '
        'DecrementarBtn
        '
        Me.DecrementarBtn.Font = New System.Drawing.Font("Wingdings", 11.25!)
        Me.DecrementarBtn.Location = New System.Drawing.Point(15, 317)
        Me.DecrementarBtn.Name = "DecrementarBtn"
        Me.DecrementarBtn.Size = New System.Drawing.Size(23, 23)
        Me.DecrementarBtn.TabIndex = 10
        Me.DecrementarBtn.Text = "Ú"
        Me.DecrementarBtn.UseVisualStyleBackColor = True
        '
        'LimpiarTextoBtn
        '
        Me.LimpiarTextoBtn.Font = New System.Drawing.Font("Wingdings 2", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.LimpiarTextoBtn.Location = New System.Drawing.Point(792, 10)
        Me.LimpiarTextoBtn.Name = "LimpiarTextoBtn"
        Me.LimpiarTextoBtn.Size = New System.Drawing.Size(18, 23)
        Me.LimpiarTextoBtn.TabIndex = 12
        Me.LimpiarTextoBtn.Text = "/"
        Me.LimpiarTextoBtn.UseVisualStyleBackColor = True
        '
        'HScrollBar1
        '
        Me.HScrollBar1.Location = New System.Drawing.Point(12, 171)
        Me.HScrollBar1.Maximum = 165
        Me.HScrollBar1.Name = "HScrollBar1"
        Me.HScrollBar1.Size = New System.Drawing.Size(189, 17)
        Me.HScrollBar1.TabIndex = 3
        '
        'ValorTempoLbl
        '
        Me.ValorTempoLbl.AutoSize = True
        Me.ValorTempoLbl.Location = New System.Drawing.Point(58, 152)
        Me.ValorTempoLbl.Name = "ValorTempoLbl"
        Me.ValorTempoLbl.Size = New System.Drawing.Size(13, 13)
        Me.ValorTempoLbl.TabIndex = 19
        Me.ValorTempoLbl.Text = "0"
        '
        'buscarBtn
        '
        Me.buscarBtn.Location = New System.Drawing.Point(9, 357)
        Me.buscarBtn.Name = "buscarBtn"
        Me.buscarBtn.Size = New System.Drawing.Size(105, 23)
        Me.buscarBtn.TabIndex = 20
        Me.buscarBtn.Text = "Buscar en Web"
        Me.buscarBtn.UseVisualStyleBackColor = True
        '
        'IdiomaCancion
        '
        Me.IdiomaCancion.FormattingEnabled = True
        Me.IdiomaCancion.Items.AddRange(New Object() {"En Español", "In English"})
        Me.IdiomaCancion.Location = New System.Drawing.Point(9, 386)
        Me.IdiomaCancion.Name = "IdiomaCancion"
        Me.IdiomaCancion.Size = New System.Drawing.Size(121, 21)
        Me.IdiomaCancion.TabIndex = 21
        '
        'compasCmb
        '
        Me.compasCmb.FormattingEnabled = True
        Me.compasCmb.Items.AddRange(New Object() {"2/4", "3/4", "4/4"})
        Me.compasCmb.Location = New System.Drawing.Point(15, 487)
        Me.compasCmb.Name = "compasCmb"
        Me.compasCmb.Size = New System.Drawing.Size(121, 21)
        Me.compasCmb.TabIndex = 22
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 460)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 13)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Compas"
        '
        'Abtn
        '
        Me.Abtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Abtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Abtn.Location = New System.Drawing.Point(225, 4)
        Me.Abtn.Name = "Abtn"
        Me.Abtn.Size = New System.Drawing.Size(26, 23)
        Me.Abtn.TabIndex = 24
        Me.Abtn.Tag = "1"
        Me.Abtn.Text = "A"
        Me.Abtn.UseVisualStyleBackColor = True
        '
        'Bbtn
        '
        Me.Bbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Bbtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Bbtn.Location = New System.Drawing.Point(257, 4)
        Me.Bbtn.Name = "Bbtn"
        Me.Bbtn.Size = New System.Drawing.Size(26, 23)
        Me.Bbtn.TabIndex = 24
        Me.Bbtn.Tag = "2"
        Me.Bbtn.Text = "B"
        Me.Bbtn.UseVisualStyleBackColor = True
        '
        'Cbtn
        '
        Me.Cbtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cbtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Cbtn.Location = New System.Drawing.Point(289, 4)
        Me.Cbtn.Name = "Cbtn"
        Me.Cbtn.Size = New System.Drawing.Size(26, 23)
        Me.Cbtn.TabIndex = 24
        Me.Cbtn.Tag = "3"
        Me.Cbtn.Text = "C"
        Me.Cbtn.UseVisualStyleBackColor = True
        '
        'ImanBtn
        '
        Me.ImanBtn.BackColor = System.Drawing.Color.Transparent
        Me.ImanBtn.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.Magnet
        Me.ImanBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ImanBtn.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ImanBtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ImanBtn.Location = New System.Drawing.Point(321, 4)
        Me.ImanBtn.Name = "ImanBtn"
        Me.ImanBtn.Size = New System.Drawing.Size(26, 23)
        Me.ImanBtn.TabIndex = 24
        Me.ImanBtn.Tag = "3"
        Me.ImanBtn.UseVisualStyleBackColor = False
        '
        'PanelVisibleBtn
        '
        Me.PanelVisibleBtn.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.view_01_128
        Me.PanelVisibleBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PanelVisibleBtn.Font = New System.Drawing.Font("Wingdings 2", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.PanelVisibleBtn.Location = New System.Drawing.Point(816, 10)
        Me.PanelVisibleBtn.Name = "PanelVisibleBtn"
        Me.PanelVisibleBtn.Size = New System.Drawing.Size(21, 23)
        Me.PanelVisibleBtn.TabIndex = 12
        Me.PanelVisibleBtn.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.PanelVisibleBtn.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        '
        'menosBtn
        '
        Me.menosBtn.Location = New System.Drawing.Point(411, 4)
        Me.menosBtn.Name = "menosBtn"
        Me.menosBtn.Size = New System.Drawing.Size(17, 23)
        Me.menosBtn.TabIndex = 25
        Me.menosBtn.Text = "-"
        Me.menosBtn.UseVisualStyleBackColor = True
        '
        'MasBtn
        '
        Me.MasBtn.Location = New System.Drawing.Point(434, 4)
        Me.MasBtn.Name = "MasBtn"
        Me.MasBtn.Size = New System.Drawing.Size(17, 23)
        Me.MasBtn.TabIndex = 25
        Me.MasBtn.Text = "+"
        Me.MasBtn.UseVisualStyleBackColor = True
        '
        'Editar_cancion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.ClientSize = New System.Drawing.Size(1094, 656)
        Me.Controls.Add(Me.MasBtn)
        Me.Controls.Add(Me.menosBtn)
        Me.Controls.Add(Me.ImanBtn)
        Me.Controls.Add(Me.Cbtn)
        Me.Controls.Add(Me.Bbtn)
        Me.Controls.Add(Me.Abtn)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.compasCmb)
        Me.Controls.Add(Me.IdiomaCancion)
        Me.Controls.Add(Me.buscarBtn)
        Me.Controls.Add(Me.ValorTempoLbl)
        Me.Controls.Add(Me.HScrollBar1)
        Me.Controls.Add(Me.PanelVisibleBtn)
        Me.Controls.Add(Me.LimpiarTextoBtn)
        Me.Controls.Add(Me.TonalidadLbl)
        Me.Controls.Add(Me.DecrementarBtn)
        Me.Controls.Add(Me.IncrementarBtn)
        Me.Controls.Add(Me.AutorLbl)
        Me.Controls.Add(Me.GuardadasLbl)
        Me.Controls.Add(Me.nombreLbl)
        Me.Controls.Add(Me.AutorTxt)
        Me.Controls.Add(Me.Nombretxt)
        Me.Controls.Add(Me.CancionesCmb)
        Me.Controls.Add(Me.TempoLbl)
        Me.Controls.Add(Me.GenerarBtn)
        Me.Controls.Add(Me.GuardarBtn)
        Me.Controls.Add(Me.ReproducirBtn)
        Me.Controls.Add(Me.EliminarBtn)
        Me.Controls.Add(Me.RichTextBox1)
        Me.Name = "Editar_cancion"
        Me.Text = "Escribir cancion"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RichTextBox1 As System.Windows.Forms.RichTextBox
    Friend WithEvents EliminarBtn As System.Windows.Forms.Button
    Friend WithEvents GuardarBtn As System.Windows.Forms.Button
    Friend WithEvents GenerarBtn As System.Windows.Forms.Button
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents TempoLbl As System.Windows.Forms.Label
    Friend WithEvents CancionesCmb As System.Windows.Forms.ComboBox
    Friend WithEvents Nombretxt As System.Windows.Forms.TextBox
    Friend WithEvents AutorTxt As System.Windows.Forms.TextBox
    Friend WithEvents nombreLbl As System.Windows.Forms.Label
    Friend WithEvents AutorLbl As System.Windows.Forms.Label
    Friend WithEvents GuardadasLbl As System.Windows.Forms.Label
    Friend WithEvents ReproducirBtn As System.Windows.Forms.Button
    Friend WithEvents IncrementarBtn As System.Windows.Forms.Button
    Friend WithEvents TonalidadLbl As System.Windows.Forms.Label
    Friend WithEvents DecrementarBtn As System.Windows.Forms.Button
    Friend WithEvents LimpiarTextoBtn As System.Windows.Forms.Button
    Friend WithEvents HScrollBar1 As System.Windows.Forms.HScrollBar
    Friend WithEvents ValorTempoLbl As System.Windows.Forms.Label
    Friend WithEvents buscarBtn As System.Windows.Forms.Button
    Friend WithEvents IdiomaCancion As System.Windows.Forms.ComboBox
    Friend WithEvents compasCmb As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Abtn As System.Windows.Forms.Button
    Friend WithEvents Bbtn As System.Windows.Forms.Button
    Friend WithEvents Cbtn As System.Windows.Forms.Button
    Friend WithEvents ImanBtn As System.Windows.Forms.Button
    Friend WithEvents PanelVisibleBtn As System.Windows.Forms.Button
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents menosBtn As System.Windows.Forms.Button
    Friend WithEvents MasBtn As System.Windows.Forms.Button
End Class
