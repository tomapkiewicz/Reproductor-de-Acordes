<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReadMIDI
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
        Me.txtBox = New System.Windows.Forms.RichTextBox
        Me.CommonDialog1Open = New System.Windows.Forms.OpenFileDialog
        Me.btnMidiFile = New System.Windows.Forms.Button
        Me.SuspendLayout()
        '
        'txtBox
        '
        Me.txtBox.Location = New System.Drawing.Point(225, 35)
        Me.txtBox.Name = "txtBox"
        Me.txtBox.Size = New System.Drawing.Size(465, 615)
        Me.txtBox.TabIndex = 4
        Me.txtBox.Text = ""
        '
        'btnMidiFile
        '
        Me.btnMidiFile.Location = New System.Drawing.Point(26, 35)
        Me.btnMidiFile.Name = "btnMidiFile"
        Me.btnMidiFile.Size = New System.Drawing.Size(107, 68)
        Me.btnMidiFile.TabIndex = 3
        Me.btnMidiFile.Text = "Read Midi File and Display Events."
        Me.btnMidiFile.UseVisualStyleBackColor = True
        '
        'ReadMIDI
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(727, 666)
        Me.Controls.Add(Me.txtBox)
        Me.Controls.Add(Me.btnMidiFile)
        Me.Name = "ReadMIDI"
        Me.Text = "ReadMIDI"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtBox As System.Windows.Forms.RichTextBox
    Public WithEvents CommonDialog1Open As System.Windows.Forms.OpenFileDialog
    Friend WithEvents btnMidiFile As System.Windows.Forms.Button
End Class
