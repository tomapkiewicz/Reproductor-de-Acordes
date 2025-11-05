Public Class MediaPlayer
    Dim mPlayer As MyMediaPlayer.MyWinPlayer
    Dim midiFileName As String

    Dim AudioFiles As String = "Audio files (*.wav, *.mpa, *.mp2, *.mp3, *.au, *.aif, *.aiff, *.snd, *.wma)|*.wav;*.mpa;*.mp2;*.mp3;*.au;*.aif;*.aiff;*.snd;*.wma|" & _
                    "MIDI Files (*.mid, *.midi, *.rmi)|*.mid;*.midi;*.rmi"
    Dim VideoFiles As String = "Video Files (*.avi, *.qt, *.mov, *.mpg, *.mpeg, *.m1v, *.wmv)|*.avi;*.qt;*.mov;*.mpq;*.mpeg;*.wmv;*.m1v"


    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        pnlMidi.Visible = False
        mPlayer = New MyMediaPlayer.MyWinPlayer()

        AddHandler mPlayer.OpenFile, AddressOf mplayer_OpenFile
        AddHandler mPlayer.PlayFile, AddressOf mplayer_PlayFile
        AddHandler mPlayer.StopFile, AddressOf mplayer_StopFile
        AddHandler mPlayer.PauseFile, AddressOf mplayer_PauseFile
    End Sub
    Private Sub btnMidiPlay_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMidiPlay.Click
        Me.CommonDialog1Open.Filter = AudioFiles
        Me.CommonDialog1Open.CheckFileExists = True
        Me.CommonDialog1Open.Title = "Select a Audio file"

        If Me.CommonDialog1Open.ShowDialog = Windows.Forms.DialogResult.Cancel Then Exit Sub

        midiFileName = Me.CommonDialog1Open.FileName
        Me.pnlMidi.Visible = True
        mPlayer.Stop()
        mPlayer.Open(midiFileName)
    End Sub

    Sub mplayer_OpenFile(ByVal sender As Object, ByVal e As MyMediaPlayer.OpenFileEventArgs)
        trackBar1.Maximum = CInt(mPlayer.AudioLength / 1000)
        Me.Text = e.FileName
        trackBar1.Value = 0
        timer1.Enabled = False
    End Sub 'mplayer_OpenFile


    Sub mplayer_StopFile(ByVal sender As Object, ByVal e As MyMediaPlayer.StopFileEventArgs)
        Me.Text = "Stopped"
        timer1.Enabled = False
        trackBar1.Value = 0
    End Sub 'mplayer_StopFile


    Sub mplayer_PauseFile(ByVal sender As Object, ByVal e As MyMediaPlayer.PauseFileEventArgs)
        Me.Text = "Paused"
        timer1.Enabled = False
    End Sub 'mplayer_PauseFile


    Private Sub trackBar1_MouseUp(ByVal sender As Object, ByVal e As MouseEventArgs)
        mPlayer.Seek(CType(trackBar1.Value * 1000, System.UInt64)) 'ToDo: Unsigned Integers not supported
    End Sub 'trackBar1_MouseUp


    Sub mplayer_PlayFile(ByVal sender As [Object], ByVal e As MyMediaPlayer.PlayFileEventArgs)

        trackBar1.Maximum = CInt(mPlayer.AudioLength / 1000)
        Me.Text = "Playing " + mPlayer.FileName
        timer1.Enabled = True

    End Sub 'mplayer_PlayFile
    Private Sub timer1_Tick(ByVal sender As Object, ByVal e As EventArgs)
        trackBar1.Value = CInt(mplayer.CurrentPosition / 1000)
    End Sub 'timer1_Tick

    Private Sub startButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles startButton.Click
        mPlayer.Play()
    End Sub

    Private Sub continueButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles continueButton.Click
        mPlayer.Pause()
    End Sub

    Private Sub stopButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles stopButton.Click
        mPlayer.Stop()
    End Sub

    Private Sub timer1_Tick_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles timer1.Tick
        trackBar1.Value = CInt(mPlayer.CurrentPosition / 1000)
    End Sub

    Private Sub trackBar1_Scroll(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles trackBar1.Scroll
        mPlayer.Seek(CType(trackBar1.Value * 1000, System.UInt64)) 'ToDo: Unsigned Integers not supported
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.CommonDialog1Open.Filter = VideoFiles
        Me.CommonDialog1Open.CheckFileExists = True
        Me.CommonDialog1Open.Title = "Select a Video file"

        If Me.CommonDialog1Open.ShowDialog = Windows.Forms.DialogResult.Cancel Then Exit Sub

        midiFileName = Me.CommonDialog1Open.FileName
        Me.pnlMidi.Visible = True
        mPlayer.Stop()
        mPlayer.Open(midiFileName)
    End Sub
End Class