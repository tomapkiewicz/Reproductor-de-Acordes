Public Class ReadMIDI

    Dim midifilename As String
    Dim TotEvents() As Byte
    Private Sub btnMidiFile_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMidiFile.Click
        '//
        '  Open file dialog control
        '\\
        Dim I, TotEvents() As Integer
        Dim buffer_out As String

        '//
        '  Clear the text box and the buffer variable
        '\\
        txtBox.Clear()
        '//
        '  Clear the buffer for text box
        '\\
        buffer_out = ""
        '//
        '  Use the common dialog to get the midi file
        '\\
        Me.CommonDialog1Open.Filter = "Midi Files *.mid |*.mid"
        Me.CommonDialog1Open.CheckFileExists = True
        Me.CommonDialog1Open.Title = "Select a MIDI file"

        If Me.CommonDialog1Open.ShowDialog = Windows.Forms.DialogResult.Cancel Then Exit Sub
        '//
        '  We have a good file name, open it 
        midifilename = Me.CommonDialog1Open.FileName

        Dim fs As New System.IO.FileStream(midifilename, IO.FileMode.Open)
        Dim f As New System.IO.BinaryReader(fs)
        Dim b As Byte
        Dim str As String

        For I = 1 To 55
            b = f.ReadByte
            str = ""
            If b >= 32 And b <= 127 Then
                str = Chr(b)
            Else
                'str = Hex(b)
                str = CStr(b)
            End If

            'txtBox.Text &= CStr(I) & " - " & CStr(b) & " " & Hex(b) & " " & str & vbCrLf
            txtBox.Text &= CStr(I) & " - " & str & vbCrLf
        Next
        f.Close()

        '//
        '  Get file name, division & format of the file
        '\\

        'buffer_out = midiFileName & " has " & sequence.NumberOfTracks & " tracks." & vbCrLf
        'buffer_out = buffer_out & "Sequence: " & sequence.Division & vbCrLf
        'buffer_out = buffer_out & "Format: " & sequence.Format & vbCrLf
        '//
        '  number of events in each track
        '\\
        'ReDim TotEvents(sequence.NumberOfTracks - 1)

    End Sub
End Class