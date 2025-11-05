<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Reproducir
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Reproducir))
        Me.TituloGuardadasLbl = New System.Windows.Forms.Label()
        Me.CancionesCmb = New System.Windows.Forms.ComboBox()
        Me.ReproducirBtn = New System.Windows.Forms.Button()
        Me.pnlMidi = New System.Windows.Forms.Panel()
        Me.trackBar1 = New System.Windows.Forms.TrackBar()
        Me.stopButton = New System.Windows.Forms.Button()
        Me.continueButton = New System.Windows.Forms.Button()
        Me.startButton = New System.Windows.Forms.Button()
        Me.btnMidiPlay = New System.Windows.Forms.Button()
        Me.pnlMidi.SuspendLayout()
        CType(Me.trackBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TituloGuardadasLbl
        '
        Me.TituloGuardadasLbl.AutoSize = True
        Me.TituloGuardadasLbl.BackColor = System.Drawing.Color.Transparent
        Me.TituloGuardadasLbl.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.TituloGuardadasLbl.Location = New System.Drawing.Point(54, 278)
        Me.TituloGuardadasLbl.Name = "TituloGuardadasLbl"
        Me.TituloGuardadasLbl.Size = New System.Drawing.Size(59, 13)
        Me.TituloGuardadasLbl.TabIndex = 13
        Me.TituloGuardadasLbl.Text = "Guardadas"
        '
        'CancionesCmb
        '
        Me.CancionesCmb.FormattingEnabled = True
        Me.CancionesCmb.Location = New System.Drawing.Point(52, 303)
        Me.CancionesCmb.Name = "CancionesCmb"
        Me.CancionesCmb.Size = New System.Drawing.Size(306, 21)
        Me.CancionesCmb.TabIndex = 12
        '
        'ReproducirBtn
        '
        Me.ReproducirBtn.Font = New System.Drawing.Font("Wingdings 3", 11.25!)
        Me.ReproducirBtn.Location = New System.Drawing.Point(19, 299)
        Me.ReproducirBtn.Name = "ReproducirBtn"
        Me.ReproducirBtn.Size = New System.Drawing.Size(26, 25)
        Me.ReproducirBtn.TabIndex = 14
        Me.ReproducirBtn.Text = "u"
        Me.ReproducirBtn.UseVisualStyleBackColor = True
        '
        'pnlMidi
        '
        Me.pnlMidi.Controls.Add(Me.trackBar1)
        Me.pnlMidi.Controls.Add(Me.stopButton)
        Me.pnlMidi.Controls.Add(Me.continueButton)
        Me.pnlMidi.Controls.Add(Me.startButton)
        Me.pnlMidi.Location = New System.Drawing.Point(12, 134)
        Me.pnlMidi.Name = "pnlMidi"
        Me.pnlMidi.Size = New System.Drawing.Size(128, 81)
        Me.pnlMidi.TabIndex = 19
        '
        'trackBar1
        '
        Me.trackBar1.AutoSize = False
        Me.trackBar1.BackColor = System.Drawing.Color.LightGray
        Me.trackBar1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.trackBar1.Location = New System.Drawing.Point(7, 41)
        Me.trackBar1.Name = "trackBar1"
        Me.trackBar1.Size = New System.Drawing.Size(108, 24)
        Me.trackBar1.TabIndex = 19
        Me.trackBar1.TickStyle = System.Windows.Forms.TickStyle.None
        '
        'stopButton
        '
        Me.stopButton.Image = CType(resources.GetObject("stopButton.Image"), System.Drawing.Image)
        Me.stopButton.Location = New System.Drawing.Point(83, 3)
        Me.stopButton.Name = "stopButton"
        Me.stopButton.Size = New System.Drawing.Size(32, 32)
        Me.stopButton.TabIndex = 28
        '
        'continueButton
        '
        Me.continueButton.Image = CType(resources.GetObject("continueButton.Image"), System.Drawing.Image)
        Me.continueButton.Location = New System.Drawing.Point(45, 3)
        Me.continueButton.Name = "continueButton"
        Me.continueButton.Size = New System.Drawing.Size(32, 32)
        Me.continueButton.TabIndex = 27
        '
        'startButton
        '
        Me.startButton.BackColor = System.Drawing.SystemColors.ControlLight
        Me.startButton.Image = CType(resources.GetObject("startButton.Image"), System.Drawing.Image)
        Me.startButton.Location = New System.Drawing.Point(7, 3)
        Me.startButton.Name = "startButton"
        Me.startButton.Size = New System.Drawing.Size(32, 32)
        Me.startButton.TabIndex = 26
        Me.startButton.UseVisualStyleBackColor = False
        '
        'btnMidiPlay
        '
        Me.btnMidiPlay.Location = New System.Drawing.Point(12, 50)
        Me.btnMidiPlay.Name = "btnMidiPlay"
        Me.btnMidiPlay.Size = New System.Drawing.Size(128, 78)
        Me.btnMidiPlay.TabIndex = 20
        Me.btnMidiPlay.Text = "Abrir archivo MIDI y reproducir"
        Me.btnMidiPlay.UseVisualStyleBackColor = True
        '
        'Reproducir
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(964, 611)
        Me.Controls.Add(Me.btnMidiPlay)
        Me.Controls.Add(Me.pnlMidi)
        Me.Controls.Add(Me.ReproducirBtn)
        Me.Controls.Add(Me.TituloGuardadasLbl)
        Me.Controls.Add(Me.CancionesCmb)
        Me.Name = "Reproducir"
        Me.Text = "Reproducir"
        Me.pnlMidi.ResumeLayout(False)
        CType(Me.trackBar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TituloGuardadasLbl As System.Windows.Forms.Label
    Friend WithEvents CancionesCmb As System.Windows.Forms.ComboBox
    Friend WithEvents ReproducirBtn As System.Windows.Forms.Button
    Friend WithEvents pnlMidi As System.Windows.Forms.Panel
    Friend WithEvents trackBar1 As System.Windows.Forms.TrackBar
    Friend WithEvents stopButton As System.Windows.Forms.Button
    Friend WithEvents continueButton As System.Windows.Forms.Button
    Friend WithEvents startButton As System.Windows.Forms.Button
    Friend WithEvents btnMidiPlay As System.Windows.Forms.Button
End Class
