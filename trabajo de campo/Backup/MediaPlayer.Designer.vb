<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MediaPlayer
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MediaPlayer))
        Me.pnlMidi = New System.Windows.Forms.Panel
        Me.trackBar1 = New System.Windows.Forms.TrackBar
        Me.stopButton = New System.Windows.Forms.Button
        Me.continueButton = New System.Windows.Forms.Button
        Me.startButton = New System.Windows.Forms.Button
        Me.btnMidiPlay = New System.Windows.Forms.Button
        Me.CommonDialog1Open = New System.Windows.Forms.OpenFileDialog
        Me.timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Button1 = New System.Windows.Forms.Button
        Me.pnlMidi.SuspendLayout()
        CType(Me.trackBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlMidi
        '
        Me.pnlMidi.Controls.Add(Me.trackBar1)
        Me.pnlMidi.Controls.Add(Me.stopButton)
        Me.pnlMidi.Controls.Add(Me.continueButton)
        Me.pnlMidi.Controls.Add(Me.startButton)
        Me.pnlMidi.Location = New System.Drawing.Point(98, 100)
        Me.pnlMidi.Name = "pnlMidi"
        Me.pnlMidi.Size = New System.Drawing.Size(161, 81)
        Me.pnlMidi.TabIndex = 20
        '
        'trackBar1
        '
        Me.trackBar1.AutoSize = False
        Me.trackBar1.BackColor = System.Drawing.Color.LightGray
        Me.trackBar1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.trackBar1.Location = New System.Drawing.Point(8, 41)
        Me.trackBar1.Name = "trackBar1"
        Me.trackBar1.Size = New System.Drawing.Size(143, 24)
        Me.trackBar1.TabIndex = 19
        Me.trackBar1.TickStyle = System.Windows.Forms.TickStyle.None
        '
        'stopButton
        '
        Me.stopButton.Image = CType(resources.GetObject("stopButton.Image"), System.Drawing.Image)
        Me.stopButton.Location = New System.Drawing.Point(98, 3)
        Me.stopButton.Name = "stopButton"
        Me.stopButton.Size = New System.Drawing.Size(32, 32)
        Me.stopButton.TabIndex = 28
        '
        'continueButton
        '
        Me.continueButton.Image = CType(resources.GetObject("continueButton.Image"), System.Drawing.Image)
        Me.continueButton.Location = New System.Drawing.Point(60, 3)
        Me.continueButton.Name = "continueButton"
        Me.continueButton.Size = New System.Drawing.Size(32, 32)
        Me.continueButton.TabIndex = 27
        '
        'startButton
        '
        Me.startButton.BackColor = System.Drawing.SystemColors.ControlLight
        Me.startButton.Image = CType(resources.GetObject("startButton.Image"), System.Drawing.Image)
        Me.startButton.Location = New System.Drawing.Point(24, 3)
        Me.startButton.Name = "startButton"
        Me.startButton.Size = New System.Drawing.Size(32, 32)
        Me.startButton.TabIndex = 26
        Me.startButton.UseVisualStyleBackColor = False
        '
        'btnMidiPlay
        '
        Me.btnMidiPlay.Location = New System.Drawing.Point(22, 12)
        Me.btnMidiPlay.Name = "btnMidiPlay"
        Me.btnMidiPlay.Size = New System.Drawing.Size(107, 68)
        Me.btnMidiPlay.TabIndex = 19
        Me.btnMidiPlay.Text = "Play Audio File"
        Me.btnMidiPlay.UseVisualStyleBackColor = True
        '
        'timer1
        '
        Me.timer1.Interval = 1
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(181, 12)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(107, 68)
        Me.Button1.TabIndex = 21
        Me.Button1.Text = "Play Video File"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'MediaPlayer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(338, 209)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.pnlMidi)
        Me.Controls.Add(Me.btnMidiPlay)
        Me.Name = "MediaPlayer"
        Me.Text = "Form2"
        Me.pnlMidi.ResumeLayout(False)
        CType(Me.trackBar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnlMidi As System.Windows.Forms.Panel
    Friend WithEvents trackBar1 As System.Windows.Forms.TrackBar
    Friend WithEvents stopButton As System.Windows.Forms.Button
    Friend WithEvents continueButton As System.Windows.Forms.Button
    Friend WithEvents startButton As System.Windows.Forms.Button
    Friend WithEvents btnMidiPlay As System.Windows.Forms.Button
    Public WithEvents CommonDialog1Open As System.Windows.Forms.OpenFileDialog
    Friend WithEvents timer1 As System.Windows.Forms.Timer
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class
