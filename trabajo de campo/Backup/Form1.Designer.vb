<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.btnNewSeq = New System.Windows.Forms.Button
        Me.btnMidiFile = New System.Windows.Forms.Button
        Me.CommonDialog1Open = New System.Windows.Forms.OpenFileDialog
        Me.label7 = New System.Windows.Forms.Label
        Me.label6 = New System.Windows.Forms.Label
        Me.label4 = New System.Windows.Forms.Label
        Me.label3 = New System.Windows.Forms.Label
        Me.label2 = New System.Windows.Forms.Label
        Me.picDrum = New System.Windows.Forms.PictureBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.pnlPiano = New System.Windows.Forms.Panel
        Me._key_10 = New System.Windows.Forms.CheckBox
        Me._key_8 = New System.Windows.Forms.CheckBox
        Me._key_6 = New System.Windows.Forms.CheckBox
        Me._key_3 = New System.Windows.Forms.CheckBox
        Me._key_1 = New System.Windows.Forms.CheckBox
        Me._key_11 = New System.Windows.Forms.CheckBox
        Me._key_9 = New System.Windows.Forms.CheckBox
        Me._key_7 = New System.Windows.Forms.CheckBox
        Me._key_5 = New System.Windows.Forms.CheckBox
        Me._key_4 = New System.Windows.Forms.CheckBox
        Me._key_2 = New System.Windows.Forms.CheckBox
        Me._key_0 = New System.Windows.Forms.CheckBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtBox = New System.Windows.Forms.RichTextBox
        Me.btnMidiPlay = New System.Windows.Forms.Button
        Me.pnlMidi = New System.Windows.Forms.Panel
        Me.trackBar1 = New System.Windows.Forms.TrackBar
        Me.stopButton = New System.Windows.Forms.Button
        Me.continueButton = New System.Windows.Forms.Button
        Me.startButton = New System.Windows.Forms.Button
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.dtGrid = New System.Windows.Forms.DataGridView
        Me.GmProgramSelector1 = New Toub.Sound.Midi.GMProgramSelector
        CType(Me.picDrum, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlPiano.SuspendLayout()
        Me.pnlMidi.SuspendLayout()
        CType(Me.trackBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnNewSeq
        '
        Me.btnNewSeq.Location = New System.Drawing.Point(12, 12)
        Me.btnNewSeq.Name = "btnNewSeq"
        Me.btnNewSeq.Size = New System.Drawing.Size(107, 71)
        Me.btnNewSeq.TabIndex = 0
        Me.btnNewSeq.Text = "Create a sequence and Play it."
        Me.btnNewSeq.UseVisualStyleBackColor = True
        '
        'btnMidiFile
        '
        Me.btnMidiFile.Location = New System.Drawing.Point(12, 89)
        Me.btnMidiFile.Name = "btnMidiFile"
        Me.btnMidiFile.Size = New System.Drawing.Size(107, 68)
        Me.btnMidiFile.TabIndex = 1
        Me.btnMidiFile.Text = "Read Midi File and Display Events."
        Me.btnMidiFile.UseVisualStyleBackColor = True
        '
        'CommonDialog1Open
        '
        '
        'label7
        '
        Me.label7.BackColor = System.Drawing.Color.Transparent
        Me.label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label7.Location = New System.Drawing.Point(52, 406)
        Me.label7.Name = "label7"
        Me.label7.Size = New System.Drawing.Size(16, 16)
        Me.label7.TabIndex = 13
        Me.label7.Text = "1"
        '
        'label6
        '
        Me.label6.BackColor = System.Drawing.Color.Transparent
        Me.label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label6.Location = New System.Drawing.Point(81, 454)
        Me.label6.Name = "label6"
        Me.label6.Size = New System.Drawing.Size(16, 16)
        Me.label6.TabIndex = 12
        Me.label6.Text = "2"
        '
        'label4
        '
        Me.label4.BackColor = System.Drawing.Color.Transparent
        Me.label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label4.Location = New System.Drawing.Point(124, 417)
        Me.label4.Name = "label4"
        Me.label4.Size = New System.Drawing.Size(16, 16)
        Me.label4.TabIndex = 11
        Me.label4.Text = "3"
        '
        'label3
        '
        Me.label3.BackColor = System.Drawing.Color.Transparent
        Me.label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label3.Location = New System.Drawing.Point(292, 366)
        Me.label3.Name = "label3"
        Me.label3.Size = New System.Drawing.Size(16, 16)
        Me.label3.TabIndex = 10
        Me.label3.Text = "5"
        '
        'label2
        '
        Me.label2.BackColor = System.Drawing.Color.Transparent
        Me.label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label2.Location = New System.Drawing.Point(192, 417)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(16, 16)
        Me.label2.TabIndex = 9
        Me.label2.Text = "4"
        '
        'picDrum
        '
        Me.picDrum.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.picDrum.Image = CType(resources.GetObject("picDrum.Image"), System.Drawing.Image)
        Me.picDrum.Location = New System.Drawing.Point(12, 358)
        Me.picDrum.Name = "picDrum"
        Me.picDrum.Size = New System.Drawing.Size(328, 240)
        Me.picDrum.TabIndex = 8
        Me.picDrum.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(304, 335)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(208, 20)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Press the key or use mouse."
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pnlPiano
        '
        Me.pnlPiano.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pnlPiano.Controls.Add(Me._key_10)
        Me.pnlPiano.Controls.Add(Me._key_8)
        Me.pnlPiano.Controls.Add(Me._key_6)
        Me.pnlPiano.Controls.Add(Me._key_3)
        Me.pnlPiano.Controls.Add(Me._key_1)
        Me.pnlPiano.Controls.Add(Me._key_11)
        Me.pnlPiano.Controls.Add(Me._key_9)
        Me.pnlPiano.Controls.Add(Me._key_7)
        Me.pnlPiano.Controls.Add(Me._key_5)
        Me.pnlPiano.Controls.Add(Me._key_4)
        Me.pnlPiano.Controls.Add(Me._key_2)
        Me.pnlPiano.Controls.Add(Me._key_0)
        Me.pnlPiano.Location = New System.Drawing.Point(450, 358)
        Me.pnlPiano.Name = "pnlPiano"
        Me.pnlPiano.Size = New System.Drawing.Size(287, 240)
        Me.pnlPiano.TabIndex = 15
        '
        '_key_10
        '
        Me._key_10.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_10.BackColor = System.Drawing.SystemColors.MenuText
        Me._key_10.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_10.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_10.ForeColor = System.Drawing.SystemColors.HighlightText
        Me._key_10.Location = New System.Drawing.Point(212, 44)
        Me._key_10.Name = "_key_10"
        Me._key_10.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_10.Size = New System.Drawing.Size(17, 89)
        Me._key_10.TabIndex = 31
        Me._key_10.Text = "J"
        Me._key_10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_10.UseVisualStyleBackColor = False
        '
        '_key_8
        '
        Me._key_8.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_8.BackColor = System.Drawing.SystemColors.MenuText
        Me._key_8.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_8.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_8.ForeColor = System.Drawing.SystemColors.HighlightText
        Me._key_8.Location = New System.Drawing.Point(180, 44)
        Me._key_8.Name = "_key_8"
        Me._key_8.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_8.Size = New System.Drawing.Size(17, 89)
        Me._key_8.TabIndex = 30
        Me._key_8.Text = "H"
        Me._key_8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_8.UseVisualStyleBackColor = False
        '
        '_key_6
        '
        Me._key_6.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_6.BackColor = System.Drawing.SystemColors.MenuText
        Me._key_6.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_6.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_6.ForeColor = System.Drawing.SystemColors.HighlightText
        Me._key_6.Location = New System.Drawing.Point(147, 44)
        Me._key_6.Name = "_key_6"
        Me._key_6.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_6.Size = New System.Drawing.Size(17, 89)
        Me._key_6.TabIndex = 29
        Me._key_6.Text = "G"
        Me._key_6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_6.UseVisualStyleBackColor = False
        '
        '_key_3
        '
        Me._key_3.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_3.BackColor = System.Drawing.SystemColors.MenuText
        Me._key_3.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_3.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_3.ForeColor = System.Drawing.SystemColors.HighlightText
        Me._key_3.Location = New System.Drawing.Point(82, 44)
        Me._key_3.Name = "_key_3"
        Me._key_3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_3.Size = New System.Drawing.Size(17, 89)
        Me._key_3.TabIndex = 28
        Me._key_3.Text = "D"
        Me._key_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_3.UseVisualStyleBackColor = False
        '
        '_key_1
        '
        Me._key_1.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_1.BackColor = System.Drawing.SystemColors.MenuText
        Me._key_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_1.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_1.ForeColor = System.Drawing.SystemColors.HighlightText
        Me._key_1.Location = New System.Drawing.Point(50, 44)
        Me._key_1.Name = "_key_1"
        Me._key_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_1.Size = New System.Drawing.Size(17, 89)
        Me._key_1.TabIndex = 27
        Me._key_1.Text = "S"
        Me._key_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_1.UseVisualStyleBackColor = False
        '
        '_key_11
        '
        Me._key_11.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_11.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me._key_11.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_11.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_11.ForeColor = System.Drawing.SystemColors.ControlText
        Me._key_11.Location = New System.Drawing.Point(221, 44)
        Me._key_11.Name = "_key_11"
        Me._key_11.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_11.Size = New System.Drawing.Size(33, 145)
        Me._key_11.TabIndex = 23
        Me._key_11.Text = "M"
        Me._key_11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_11.UseVisualStyleBackColor = False
        '
        '_key_9
        '
        Me._key_9.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_9.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me._key_9.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_9.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_9.ForeColor = System.Drawing.SystemColors.ControlText
        Me._key_9.Location = New System.Drawing.Point(189, 44)
        Me._key_9.Name = "_key_9"
        Me._key_9.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_9.Size = New System.Drawing.Size(33, 145)
        Me._key_9.TabIndex = 22
        Me._key_9.Text = "N"
        Me._key_9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_9.UseVisualStyleBackColor = False
        '
        '_key_7
        '
        Me._key_7.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_7.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me._key_7.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_7.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_7.ForeColor = System.Drawing.SystemColors.ControlText
        Me._key_7.Location = New System.Drawing.Point(157, 44)
        Me._key_7.Name = "_key_7"
        Me._key_7.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_7.Size = New System.Drawing.Size(33, 145)
        Me._key_7.TabIndex = 21
        Me._key_7.Text = "B"
        Me._key_7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_7.UseVisualStyleBackColor = False
        '
        '_key_5
        '
        Me._key_5.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_5.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me._key_5.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_5.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_5.ForeColor = System.Drawing.SystemColors.ControlText
        Me._key_5.Location = New System.Drawing.Point(125, 44)
        Me._key_5.Name = "_key_5"
        Me._key_5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_5.Size = New System.Drawing.Size(33, 145)
        Me._key_5.TabIndex = 20
        Me._key_5.Text = "V"
        Me._key_5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_5.UseVisualStyleBackColor = False
        '
        '_key_4
        '
        Me._key_4.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_4.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me._key_4.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_4.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_4.ForeColor = System.Drawing.SystemColors.ControlText
        Me._key_4.Location = New System.Drawing.Point(93, 44)
        Me._key_4.Name = "_key_4"
        Me._key_4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_4.Size = New System.Drawing.Size(33, 145)
        Me._key_4.TabIndex = 19
        Me._key_4.Text = "C"
        Me._key_4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_4.UseVisualStyleBackColor = False
        '
        '_key_2
        '
        Me._key_2.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_2.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me._key_2.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_2.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_2.ForeColor = System.Drawing.SystemColors.ControlText
        Me._key_2.Location = New System.Drawing.Point(61, 44)
        Me._key_2.Name = "_key_2"
        Me._key_2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_2.Size = New System.Drawing.Size(33, 145)
        Me._key_2.TabIndex = 18
        Me._key_2.Text = "X"
        Me._key_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_2.UseVisualStyleBackColor = False
        '
        '_key_0
        '
        Me._key_0.Appearance = System.Windows.Forms.Appearance.Button
        Me._key_0.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me._key_0.Cursor = System.Windows.Forms.Cursors.Default
        Me._key_0.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me._key_0.ForeColor = System.Drawing.SystemColors.ControlText
        Me._key_0.Location = New System.Drawing.Point(29, 44)
        Me._key_0.Name = "_key_0"
        Me._key_0.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._key_0.Size = New System.Drawing.Size(33, 145)
        Me._key_0.TabIndex = 17
        Me._key_0.Text = "Z"
        Me._key_0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me._key_0.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(149, 505)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(16, 16)
        Me.Label5.TabIndex = 16
        Me.Label5.Text = "6"
        '
        'txtBox
        '
        Me.txtBox.Location = New System.Drawing.Point(146, 12)
        Me.txtBox.Name = "txtBox"
        Me.txtBox.Size = New System.Drawing.Size(345, 306)
        Me.txtBox.TabIndex = 2
        Me.txtBox.Text = ""
        '
        'btnMidiPlay
        '
        Me.btnMidiPlay.Location = New System.Drawing.Point(12, 163)
        Me.btnMidiPlay.Name = "btnMidiPlay"
        Me.btnMidiPlay.Size = New System.Drawing.Size(107, 68)
        Me.btnMidiPlay.TabIndex = 17
        Me.btnMidiPlay.Text = "Get Midi File and Play."
        Me.btnMidiPlay.UseVisualStyleBackColor = True
        '
        'pnlMidi
        '
        Me.pnlMidi.Controls.Add(Me.trackBar1)
        Me.pnlMidi.Controls.Add(Me.stopButton)
        Me.pnlMidi.Controls.Add(Me.continueButton)
        Me.pnlMidi.Controls.Add(Me.startButton)
        Me.pnlMidi.Location = New System.Drawing.Point(12, 237)
        Me.pnlMidi.Name = "pnlMidi"
        Me.pnlMidi.Size = New System.Drawing.Size(128, 81)
        Me.pnlMidi.TabIndex = 18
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
        Me.ToolTip1.SetToolTip(Me.stopButton, "Stop Midi")
        '
        'continueButton
        '
        Me.continueButton.Image = CType(resources.GetObject("continueButton.Image"), System.Drawing.Image)
        Me.continueButton.Location = New System.Drawing.Point(45, 3)
        Me.continueButton.Name = "continueButton"
        Me.continueButton.Size = New System.Drawing.Size(32, 32)
        Me.continueButton.TabIndex = 27
        Me.ToolTip1.SetToolTip(Me.continueButton, "Pause Midi")
        '
        'startButton
        '
        Me.startButton.BackColor = System.Drawing.SystemColors.ControlLight
        Me.startButton.Image = CType(resources.GetObject("startButton.Image"), System.Drawing.Image)
        Me.startButton.Location = New System.Drawing.Point(7, 3)
        Me.startButton.Name = "startButton"
        Me.startButton.Size = New System.Drawing.Size(32, 32)
        Me.startButton.TabIndex = 26
        Me.ToolTip1.SetToolTip(Me.startButton, "Play Midi")
        Me.startButton.UseVisualStyleBackColor = False
        '
        'timer1
        '
        Me.timer1.Interval = 1
        '
        'dtGrid
        '
        Me.dtGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtGrid.Location = New System.Drawing.Point(497, 12)
        Me.dtGrid.Name = "dtGrid"
        Me.dtGrid.Size = New System.Drawing.Size(329, 306)
        Me.dtGrid.TabIndex = 19
        '
        'GmProgramSelector1
        '
        Me.GmProgramSelector1.Location = New System.Drawing.Point(312, 620)
        Me.GmProgramSelector1.Name = "GmProgramSelector1"
        Me.GmProgramSelector1.ProgramNumber = 0
        Me.GmProgramSelector1.Size = New System.Drawing.Size(464, 40)
        Me.GmProgramSelector1.TabIndex = 20
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(838, 681)
        Me.Controls.Add(Me.GmProgramSelector1)
        Me.Controls.Add(Me.dtGrid)
        Me.Controls.Add(Me.pnlMidi)
        Me.Controls.Add(Me.btnMidiPlay)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.pnlPiano)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.label7)
        Me.Controls.Add(Me.label6)
        Me.Controls.Add(Me.label4)
        Me.Controls.Add(Me.label3)
        Me.Controls.Add(Me.label2)
        Me.Controls.Add(Me.picDrum)
        Me.Controls.Add(Me.txtBox)
        Me.Controls.Add(Me.btnMidiFile)
        Me.Controls.Add(Me.btnNewSeq)
        Me.KeyPreview = True
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.picDrum, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlPiano.ResumeLayout(False)
        Me.pnlMidi.ResumeLayout(False)
        CType(Me.trackBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtGrid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnNewSeq As System.Windows.Forms.Button
    Friend WithEvents btnMidiFile As System.Windows.Forms.Button
    Public WithEvents CommonDialog1Open As System.Windows.Forms.OpenFileDialog
    Private WithEvents label7 As System.Windows.Forms.Label
    Private WithEvents label6 As System.Windows.Forms.Label
    Private WithEvents label4 As System.Windows.Forms.Label
    Private WithEvents label3 As System.Windows.Forms.Label
    Private WithEvents label2 As System.Windows.Forms.Label
    Private WithEvents picDrum As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pnlPiano As System.Windows.Forms.Panel
    Public WithEvents _key_10 As System.Windows.Forms.CheckBox
    Public WithEvents _key_8 As System.Windows.Forms.CheckBox
    Public WithEvents _key_6 As System.Windows.Forms.CheckBox
    Public WithEvents _key_3 As System.Windows.Forms.CheckBox
    Public WithEvents _key_1 As System.Windows.Forms.CheckBox
    Public WithEvents _key_11 As System.Windows.Forms.CheckBox
    Public WithEvents _key_9 As System.Windows.Forms.CheckBox
    Public WithEvents _key_7 As System.Windows.Forms.CheckBox
    Public WithEvents _key_5 As System.Windows.Forms.CheckBox
    Public WithEvents _key_4 As System.Windows.Forms.CheckBox
    Public WithEvents _key_2 As System.Windows.Forms.CheckBox
    Public WithEvents _key_0 As System.Windows.Forms.CheckBox
    Private WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtBox As System.Windows.Forms.RichTextBox
    Friend WithEvents btnMidiPlay As System.Windows.Forms.Button
    Friend WithEvents pnlMidi As System.Windows.Forms.Panel
    Friend WithEvents stopButton As System.Windows.Forms.Button
    Friend WithEvents continueButton As System.Windows.Forms.Button
    Friend WithEvents startButton As System.Windows.Forms.Button
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents trackBar1 As System.Windows.Forms.TrackBar
    Friend WithEvents timer1 As System.Windows.Forms.Timer
    Friend WithEvents dtGrid As System.Windows.Forms.DataGridView
    Friend WithEvents GmProgramSelector1 As Toub.Sound.Midi.GMProgramSelector

End Class
