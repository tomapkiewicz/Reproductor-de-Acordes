<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Generar_ritmo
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
        Me.mp = New System.Windows.Forms.Label()
        Me.mb = New System.Windows.Forms.Label()
        Me.mg = New System.Windows.Forms.Label()
        Me.PatronCmb = New System.Windows.Forms.ComboBox()
        Me.LimpiarTextoBtn = New System.Windows.Forms.Button()
        Me.GuardarBtn = New System.Windows.Forms.Button()
        Me.ReproducirBtn = New System.Windows.Forms.Button()
        Me.CancionesCmb = New System.Windows.Forms.ComboBox()
        Me.sostenidobtn = New System.Windows.Forms.Button()
        Me.bemolbtn = New System.Windows.Forms.Button()
        Me.borrarbtn = New System.Windows.Forms.Button()
        Me.dibujarbtn = New System.Windows.Forms.Button()
        Me.mute3 = New System.Windows.Forms.PictureBox()
        Me.mute2 = New System.Windows.Forms.PictureBox()
        Me.mute1 = New System.Windows.Forms.PictureBox()
        CType(Me.mute3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mute2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mute1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'mp
        '
        Me.mp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.mp.Location = New System.Drawing.Point(637, 49)
        Me.mp.Name = "mp"
        Me.mp.Size = New System.Drawing.Size(20, 20)
        Me.mp.TabIndex = 78
        Me.mp.Tag = "16"
        '
        'mb
        '
        Me.mb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.mb.Location = New System.Drawing.Point(637, 83)
        Me.mb.Name = "mb"
        Me.mb.Size = New System.Drawing.Size(20, 20)
        Me.mb.TabIndex = 79
        Me.mb.Tag = "16"
        '
        'mg
        '
        Me.mg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.mg.Location = New System.Drawing.Point(637, 113)
        Me.mg.Name = "mg"
        Me.mg.Size = New System.Drawing.Size(20, 20)
        Me.mg.TabIndex = 80
        Me.mg.Tag = "16"
        '
        'PatronCmb
        '
        Me.PatronCmb.FormattingEnabled = True
        Me.PatronCmb.Items.AddRange(New Object() {"A", "B", "C"})
        Me.PatronCmb.Location = New System.Drawing.Point(479, 617)
        Me.PatronCmb.Name = "PatronCmb"
        Me.PatronCmb.Size = New System.Drawing.Size(121, 21)
        Me.PatronCmb.TabIndex = 88
        '
        'LimpiarTextoBtn
        '
        Me.LimpiarTextoBtn.Font = New System.Drawing.Font("Wingdings 2", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(2, Byte))
        Me.LimpiarTextoBtn.Location = New System.Drawing.Point(25, 613)
        Me.LimpiarTextoBtn.Name = "LimpiarTextoBtn"
        Me.LimpiarTextoBtn.Size = New System.Drawing.Size(24, 25)
        Me.LimpiarTextoBtn.TabIndex = 87
        Me.LimpiarTextoBtn.Text = "/"
        Me.LimpiarTextoBtn.UseVisualStyleBackColor = True
        '
        'GuardarBtn
        '
        Me.GuardarBtn.Font = New System.Drawing.Font("Wingdings", 11.25!)
        Me.GuardarBtn.Location = New System.Drawing.Point(55, 615)
        Me.GuardarBtn.Name = "GuardarBtn"
        Me.GuardarBtn.Size = New System.Drawing.Size(26, 23)
        Me.GuardarBtn.TabIndex = 86
        Me.GuardarBtn.Text = "="
        Me.GuardarBtn.UseVisualStyleBackColor = True
        '
        'ReproducirBtn
        '
        Me.ReproducirBtn.Font = New System.Drawing.Font("Wingdings 3", 11.25!)
        Me.ReproducirBtn.Location = New System.Drawing.Point(87, 613)
        Me.ReproducirBtn.Name = "ReproducirBtn"
        Me.ReproducirBtn.Size = New System.Drawing.Size(26, 25)
        Me.ReproducirBtn.TabIndex = 85
        Me.ReproducirBtn.Text = "u"
        Me.ReproducirBtn.UseVisualStyleBackColor = True
        '
        'CancionesCmb
        '
        Me.CancionesCmb.FormattingEnabled = True
        Me.CancionesCmb.Location = New System.Drawing.Point(123, 617)
        Me.CancionesCmb.Name = "CancionesCmb"
        Me.CancionesCmb.Size = New System.Drawing.Size(306, 21)
        Me.CancionesCmb.TabIndex = 84
        '
        'sostenidobtn
        '
        Me.sostenidobtn.Location = New System.Drawing.Point(637, 156)
        Me.sostenidobtn.Name = "sostenidobtn"
        Me.sostenidobtn.Size = New System.Drawing.Size(21, 26)
        Me.sostenidobtn.TabIndex = 90
        Me.sostenidobtn.Tag = "sostenido"
        Me.sostenidobtn.Text = "#"
        Me.sostenidobtn.UseVisualStyleBackColor = True
        '
        'bemolbtn
        '
        Me.bemolbtn.Location = New System.Drawing.Point(637, 188)
        Me.bemolbtn.Name = "bemolbtn"
        Me.bemolbtn.Size = New System.Drawing.Size(21, 26)
        Me.bemolbtn.TabIndex = 90
        Me.bemolbtn.Tag = "bemol"
        Me.bemolbtn.Text = "b"
        Me.bemolbtn.UseVisualStyleBackColor = True
        '
        'borrarbtn
        '
        Me.borrarbtn.BackColor = System.Drawing.Color.Transparent
        Me.borrarbtn.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources._erase
        Me.borrarbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.borrarbtn.Location = New System.Drawing.Point(668, 188)
        Me.borrarbtn.Name = "borrarbtn"
        Me.borrarbtn.Size = New System.Drawing.Size(21, 26)
        Me.borrarbtn.TabIndex = 90
        Me.borrarbtn.Tag = "borrar"
        Me.borrarbtn.UseVisualStyleBackColor = False
        '
        'dibujarbtn
        '
        Me.dibujarbtn.BackColor = System.Drawing.Color.Transparent
        Me.dibujarbtn.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.pencil_by_barretr
        Me.dibujarbtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.dibujarbtn.Location = New System.Drawing.Point(669, 156)
        Me.dibujarbtn.Name = "dibujarbtn"
        Me.dibujarbtn.Size = New System.Drawing.Size(20, 25)
        Me.dibujarbtn.TabIndex = 90
        Me.dibujarbtn.Tag = "dibujar"
        Me.dibujarbtn.UseVisualStyleBackColor = False
        '
        'mute3
        '
        Me.mute3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.mute3.Image = Global.ReproductorDeAcordes.My.Resources.Resources.Mute
        Me.mute3.Location = New System.Drawing.Point(669, 113)
        Me.mute3.Name = "mute3"
        Me.mute3.Size = New System.Drawing.Size(20, 20)
        Me.mute3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.mute3.TabIndex = 81
        Me.mute3.TabStop = False
        '
        'mute2
        '
        Me.mute2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.mute2.Image = Global.ReproductorDeAcordes.My.Resources.Resources.Mute
        Me.mute2.Location = New System.Drawing.Point(669, 83)
        Me.mute2.Name = "mute2"
        Me.mute2.Size = New System.Drawing.Size(20, 20)
        Me.mute2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.mute2.TabIndex = 82
        Me.mute2.TabStop = False
        '
        'mute1
        '
        Me.mute1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.mute1.Image = Global.ReproductorDeAcordes.My.Resources.Resources.Mute
        Me.mute1.Location = New System.Drawing.Point(669, 49)
        Me.mute1.Name = "mute1"
        Me.mute1.Size = New System.Drawing.Size(20, 20)
        Me.mute1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.mute1.TabIndex = 83
        Me.mute1.TabStop = False
        '
        'Generar_ritmo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(986, 751)
        Me.Controls.Add(Me.borrarbtn)
        Me.Controls.Add(Me.dibujarbtn)
        Me.Controls.Add(Me.bemolbtn)
        Me.Controls.Add(Me.sostenidobtn)
        Me.Controls.Add(Me.PatronCmb)
        Me.Controls.Add(Me.LimpiarTextoBtn)
        Me.Controls.Add(Me.GuardarBtn)
        Me.Controls.Add(Me.ReproducirBtn)
        Me.Controls.Add(Me.CancionesCmb)
        Me.Controls.Add(Me.mute3)
        Me.Controls.Add(Me.mute2)
        Me.Controls.Add(Me.mute1)
        Me.Controls.Add(Me.mp)
        Me.Controls.Add(Me.mb)
        Me.Controls.Add(Me.mg)
        Me.Name = "Generar_ritmo"
        Me.Text = "Generar_ritmo"
        CType(Me.mute3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mute2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mute1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents mute3 As System.Windows.Forms.PictureBox
    Friend WithEvents mute2 As System.Windows.Forms.PictureBox
    Friend WithEvents mute1 As System.Windows.Forms.PictureBox
    Friend WithEvents mp As System.Windows.Forms.Label
    Friend WithEvents mb As System.Windows.Forms.Label
    Friend WithEvents mg As System.Windows.Forms.Label
    Friend WithEvents PatronCmb As System.Windows.Forms.ComboBox
    Friend WithEvents LimpiarTextoBtn As System.Windows.Forms.Button
    Friend WithEvents GuardarBtn As System.Windows.Forms.Button
    Friend WithEvents ReproducirBtn As System.Windows.Forms.Button
    Friend WithEvents CancionesCmb As System.Windows.Forms.ComboBox
    Friend WithEvents sostenidobtn As System.Windows.Forms.Button
    Friend WithEvents bemolbtn As System.Windows.Forms.Button
    Friend WithEvents dibujarbtn As System.Windows.Forms.Button
    Friend WithEvents borrarbtn As System.Windows.Forms.Button
End Class
