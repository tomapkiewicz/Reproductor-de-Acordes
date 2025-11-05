Imports Toub.Sound.Midi
Imports Microsoft.VisualBasic.Constants

Public Class Form1

    'MidiPlayer.Play( new ProgramChange(0, 1, GeneralMidiInstruments.StringEnsemble1) );


    Dim midiFileName As String
    Dim PrevNote, NoteNum As Byte
    Dim bPlayNotes, bPlayDrum As Boolean
    Dim mPlayer As MyMediaPlayer.MyWinPlayer
    '//
    '  Data Table to hold the values for grid display
    '\\
    Dim dt As New DataTable("MyMidiTracks")

    Dim zero As Byte = 0


    Private Sub Form1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If Not bPlayNotes Then Exit Sub
        '//
        '  Keyboard handle.
        '\\
        NoteNum = 0
        bPlayDrum = False
        Select Case e.KeyCode
            '//
            '  Drum keys
            '\\
            Case Keys.D6
                NoteNum = GeneralMidiPercussion.BassDrum
                bPlayDrum = True
                'MidiPlayer.Play(New NoteOn(0, GeneralMidiPercussion.BassDrum, 127))
            Case Keys.D5
                NoteNum = GeneralMidiPercussion.CrashCymbal1
                bPlayDrum = True
                'MidiPlayer.Play(New NoteOn(0, GeneralMidiPercussion.CrashCymbal1, 127))
            Case Keys.D4
                NoteNum = GeneralMidiPercussion.HighTom
                bPlayDrum = True
                'MidiPlayer.Play(New NoteOn(0, GeneralMidiPercussion.HighTom, 127))
            Case Keys.D3
                NoteNum = GeneralMidiPercussion.LowTom
                bPlayDrum = True
                'MidiPlayer.Play(New NoteOn(0, GeneralMidiPercussion.LowTom, 127))
            Case Keys.D2
                NoteNum = GeneralMidiPercussion.AcousticSnare
                bPlayDrum = True
                'MidiPlayer.Play(New NoteOn(0, GeneralMidiPercussion.AcousticSnare, 127))
            Case Keys.D1
                NoteNum = GeneralMidiPercussion.OpenHiHat
                bPlayDrum = True
                'MidiPlayer.Play(New NoteOn(0, GeneralMidiPercussion.OpenHiHat, 127))
                '//
                '  Piano Keys
                '\\
            Case Keys.Z
                NoteNum = 60
            Case Keys.S
                NoteNum = 61
            Case Keys.X
                NoteNum = 62
            Case Keys.D
                NoteNum = 63
            Case Keys.C
                NoteNum = 64
            Case Keys.V
                NoteNum = 65
            Case Keys.G
                NoteNum = 66
            Case Keys.B
                NoteNum = 67
            Case Keys.H
                NoteNum = 68
            Case Keys.N
                NoteNum = 69
            Case Keys.J
                NoteNum = 70
            Case Keys.M
                NoteNum = 71
        End Select
        '//
        '  Did user choose a Piano key
        '\\
        If NoteNum > 0 Then PlayNote()

    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        '//
        '  Must open the midi port first
        '\\
        MidiPlayer.OpenMidi()
        '//
        '  Mouse event for the piano keys
        '\\
        AddHandler _key_0.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_1.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_2.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_3.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_4.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_5.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_6.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_7.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_8.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_9.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_10.MouseDown, AddressOf NoteOnHandler
        AddHandler _key_11.MouseDown, AddressOf NoteOnHandler

        AddHandler _key_0.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_1.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_2.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_3.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_4.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_5.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_6.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_7.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_8.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_9.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_10.MouseUp, AddressOf NoteOffHandler
        AddHandler _key_11.MouseUp, AddressOf NoteOffHandler

        '//
        '  make midi panel invisible
        '\\
        pnlMidi.Visible = False
        bPlayNotes = True

        '//
        '  The "Play (filename)" method in Toub.Sound.Midi taks over the computer
        '  and will NOT let go until it's done.
        '
        '  I am using another MCI media player.  But to use it we need
        '  to TURN OFF midi players.  That is why I am using "bPlayNotes"
        '  as a flag.
        '\\
        mPlayer = New MyMediaPlayer.MyWinPlayer()
        '//
        '  Creation of data table columns for the data grid
        '\\
        dt.Columns.Add("Track Name")
        dt.Columns.Add("Track #")
        dt.Columns.Add("Tot.Events")

        AddHandler mPlayer.OpenFile, AddressOf mplayer_OpenFile
        AddHandler mPlayer.PlayFile, AddressOf mplayer_PlayFile
        AddHandler mPlayer.StopFile, AddressOf mplayer_StopFile
        AddHandler mPlayer.PauseFile, AddressOf mplayer_PauseFile
    End Sub
    Private Sub Form1_FormClosed(ByVal eventSender As System.Object, ByVal eventArgs As System.Windows.Forms.FormClosedEventArgs) Handles Me.FormClosed
        '//
        ' Close current midi device
        '\\
        MidiPlayer.CloseMidi()
    End Sub

#Region "// Create a new sequence \\"
    Public Function CreateSequence() As MidiSequence
        '//
        '  Add a sequence and play it
        '  You can save this sequence into a midi file.
        '\\
        Dim sequence As New MidiSequence(0, 120)
        Dim track As MidiTrack = sequence.AddTrack()
        Dim d2, zero As Byte

        zero = 0
        track.Events.Add(New TimeSignature(0, 4, 2, 24, 8))
        track.Events.Add(New KeySignature(0, Key.NoFlatsOrSharps, Tonality.Major))
        track.Events.Add(New Tempo(0, 416667))
        track.Events.Add(New ProgramChange(0, zero, GeneralMidiInstruments.AcousticGrand))
        track.Events.Add(New Controller(0, zero, Controllers.EffectControl1Fine, 127))
        track.Events.Add(New Controller(0, zero, Controllers.EffectControl1Fine, zero))
        d2 = 60
        track.Events.Add(New NoteOn(11, zero, "E6", d2))
        track.Events.Add(New Controller(56, zero, Controllers.EffectControl1Fine, 127))
        d2 = 66
        track.Events.Add(New NoteOn(24, zero, "D#6", d2))
        track.Events.Add(New Controller(0, zero, Controllers.EffectControl1Fine, zero))
        track.Events.Add(New NoteOn(2, zero, "E6", zero))
        d2 = 60
        track.Events.Add(New NoteOn(75, zero, "E6", d2))
        track.Events.Add(New NoteOn(16, zero, "D#6", zero))
        d2 = 62
        track.Events.Add(New NoteOn(72, zero, "D#6", d2))
        track.Events.Add(New NoteOn(8, zero, "E6", zero))
        d2 = 72
        track.Events.Add(New NoteOn(77, zero, "E6", d2))
        track.Events.Add(New NoteOn(16, zero, "D#6", zero))
        d2 = 71
        track.Events.Add(New NoteOn(64, zero, "B5", d2))
        track.Events.Add(New NoteOn(12, zero, "E6", zero))
        d2 = 85
        track.Events.Add(New NoteOn(64, zero, "D6", d2))
        track.Events.Add(New NoteOn(19, zero, "B5", zero))
        d2 = 80
        track.Events.Add(New NoteOn(60, zero, "C6", d2))
        track.Events.Add(New NoteOn(24, zero, "D6", zero))
        d2 = 66
        track.Events.Add(New NoteOn(51, zero, "A3", d2))
        d2 = 73
        track.Events.Add(New NoteOn(5, zero, "A5", d2))
        track.Events.Add(New NoteOn(13, zero, "C6", zero))
        track.Events.Add(New Controller(24, zero, Controllers.EffectControl1Fine, 127))
        d2 = 70
        track.Events.Add(New NoteOn(35, zero, "E4", d2))
        track.Events.Add(New NoteOn(51, zero, "A5", zero))
        d2 = 75
        track.Events.Add(New NoteOn(23, zero, "A4", d2))
        track.Events.Add(New NoteOn(72, zero, "A4", zero))
        d2 = 85
        track.Events.Add(New NoteOn(0, zero, "C5", d2))
        d2 = 86
        track.Events.Add(New NoteOn(73, zero, "E5", d2))
        track.Events.Add(New NoteOn(13, zero, "A3", zero))
        track.Events.Add(New NoteOn(42, zero, "E4", zero))
        d2 = 87
        track.Events.Add(New NoteOn(17, zero, "A5", d2))
        track.Events.Add(New NoteOn(19, zero, "C5", zero))
        track.Events.Add(New NoteOn(14, zero, "E5", zero))
        d2 = 72
        track.Events.Add(New NoteOn(40, zero, "E3", d2))
        d2 = 84
        track.Events.Add(New NoteOn(1, zero, "B5", d2))
        track.Events.Add(New Controller(4, zero, Controllers.EffectControl1Fine, zero))
        track.Events.Add(New NoteOn(10, zero, "A5", zero))
        track.Events.Add(New Controller(36, zero, Controllers.EffectControl1Fine, 127))
        track.Events.Add(New NoteOn(19, zero, "E3", zero))
        d2 = 70
        track.Events.Add(New NoteOn(5, zero, "E4", d2))
        track.Events.Add(New NoteOn(47, zero, "E4", zero))
        track.Events.Add(New NoteOn(0, zero, "B5", zero))
        d2 = 85
        track.Events.Add(New NoteOn(9, zero, "G#4", d2))
        d2 = 82
        track.Events.Add(New NoteOn(62, zero, "E5", d2))
        track.Events.Add(New NoteOn(66, zero, "G#4", zero))
        d2 = 85
        track.Events.Add(New NoteOn(5, zero, "G#5", d2))
        d2 = 93
        track.Events.Add(New NoteOn(72, zero, "B5", d2))
        track.Events.Add(New NoteOn(3, zero, "E5", zero))
        track.Events.Add(New NoteOn(29, zero, "G#5", zero))
        d2 = 78
        track.Events.Add(New NoteOn(38, zero, "C6", d2))
        d2 = 66
        track.Events.Add(New NoteOn(4, zero, "A3", d2))
        track.Events.Add(New Controller(0, zero, Controllers.EffectControl1Fine, zero))
        track.Events.Add(New NoteOn(3, zero, "B5", zero))
        track.Events.Add(New Controller(38, zero, Controllers.EffectControl1Fine, 127))
        d2 = 72
        track.Events.Add(New NoteOn(27, zero, "E4", d2))
        d2 = 70
        track.Events.Add(New NoteOn(76, zero, "A4", d2))
        d2 = 75
        track.Events.Add(New NoteOn(68, zero, "E5", d2))
        track.Events.Add(New NoteOn(5, zero, "C6", zero))
        track.Events.Add(New NoteOn(46, zero, "A4", zero))
        track.Events.Add(New NoteOn(20, zero, "A3", zero))
        track.Events.Add(New NoteOn(5, zero, "E4", zero))
        track.Events.Add(New NoteOn(3, zero, "E5", zero))
        d2 = 74
        track.Events.Add(New NoteOn(1, zero, "E6", d2))
        track.Events.Add(New NoteOn(70, zero, "E6", zero))
        d2 = 82
        track.Events.Add(New NoteOn(2, zero, "D#6", d2))
        d2 = 90
        track.Events.Add(New NoteOn(76, zero, "E6", d2))
        track.Events.Add(New NoteOn(6, zero, "D#6", zero))
        track.Events.Add(New Controller(4, zero, Controllers.EffectControl1Fine, zero))
        d2 = 86
        track.Events.Add(New NoteOn(59, zero, "D#6", d2))
        track.Events.Add(New NoteOn(14, zero, "E6", zero))
        d2 = 103
        track.Events.Add(New NoteOn(57, zero, "E6", d2))
        track.Events.Add(New NoteOn(20, zero, "D#6", zero))
        d2 = 90
        track.Events.Add(New NoteOn(56, zero, "B5", d2))
        track.Events.Add(New NoteOn(11, zero, "E6", zero))
        d2 = 86
        track.Events.Add(New NoteOn(66, zero, "D6", d2))
        track.Events.Add(New NoteOn(11, zero, "B5", zero))
        d2 = 85
        track.Events.Add(New NoteOn(62, zero, "C6", d2))
        track.Events.Add(New NoteOn(8, zero, "D6", zero))
        d2 = 77
        track.Events.Add(New NoteOn(72, zero, "A5", d2))
        track.Events.Add(New NoteOn(3, zero, "C6", zero))
        d2 = 55
        track.Events.Add(New NoteOn(1, zero, "A3", d2))
        track.Events.Add(New Controller(16, zero, Controllers.EffectControl1Fine, 127))
        d2 = 60
        track.Events.Add(New NoteOn(52, zero, "E4", d2))
        track.Events.Add(New NoteOn(28, zero, "A5", zero))
        d2 = 77
        track.Events.Add(New NoteOn(50, zero, "A4", d2))
        d2 = 90
        track.Events.Add(New NoteOn(63, zero, "C5", d2))
        track.Events.Add(New NoteOn(3, zero, "A4", zero))
        track.Events.Add(New NoteOn(57, zero, "A3", zero))
        d2 = 86
        track.Events.Add(New NoteOn(14, zero, "E5", d2))
        track.Events.Add(New NoteOn(66, zero, "E4", zero))
        d2 = 82
        track.Events.Add(New NoteOn(3, zero, "A5", d2))
        track.Events.Add(New NoteOn(3, zero, "C5", zero))
        track.Events.Add(New NoteOn(12, zero, "E5", zero))
        d2 = 89
        track.Events.Add(New NoteOn(54, zero, "B5", d2))
        d2 = 79
        track.Events.Add(New NoteOn(3, zero, "E3", d2))
        track.Events.Add(New NoteOn(7, zero, "A5", zero))
        track.Events.Add(New Controller(2, zero, Controllers.EffectControl1Fine, zero))
        track.Events.Add(New Controller(45, zero, Controllers.EffectControl1Fine, 127))
        track.Events.Add(New NoteOn(14, zero, "E3", zero))
        d2 = 68
        track.Events.Add(New NoteOn(7, zero, "E4", d2))
        track.Events.Add(New NoteOn(66, zero, "E4", zero))
        d2 = 84
        track.Events.Add(New NoteOn(11, zero, "G#4", d2))
        d2 = 82
        track.Events.Add(New NoteOn(67, zero, "D5", d2))
        track.Events.Add(New NoteOn(11, zero, "B5", zero))
        track.Events.Add(New NoteOn(4, zero, "G#4", zero))
        d2 = 73
        track.Events.Add(New NoteOn(68, zero, "C6", d2))
        track.Events.Add(New NoteOn(37, zero, "D5", zero))
        d2 = 69
        track.Events.Add(New NoteOn(35, zero, "B5", d2))
        track.Events.Add(New NoteOn(69, zero, "B5", zero))
        track.Events.Add(New NoteOn(3, zero, "C6", zero))
        d2 = 60
        track.Events.Add(New NoteOn(6, zero, "A3", d2))
        d2 = 68
        track.Events.Add(New NoteOn(2, zero, "A5", d2))
        track.Events.Add(New Controller(0, zero, Controllers.EffectControl1Fine, zero))
        track.Events.Add(New Controller(49, zero, Controllers.EffectControl1Fine, 127))
        d2 = 66
        track.Events.Add(New NoteOn(29, zero, "E4", d2))
        d2 = 71
        track.Events.Add(New NoteOn(90, zero, "A4", d2))
        track.Events.Add(New NoteOn(23, zero, "A5", zero))
        track.Events.Add(New NoteOn(5, zero, "A3", zero))
        track.Events.Add(New NoteOn(16, zero, "E4", zero))
        track.Events.Add(New NoteOn(0, zero, "A4", zero))
        d2 = 80
        track.Events.Add(New NoteOn(130, zero, "E6", d2))
        track.Events.Add(New EndOfTrack(130))
        Return sequence
    End Function 'CreateSequence

    Private Sub btnNewSeq_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNewSeq.Click
        '//
        '  Create a new sequence and play it
        '\\
        '  Dim sampleSequence As MidiSequence = New Form1().CreateSequence()
        Dim sampleSequence As MidiSequence
        sampleSequence = New Form1().CreateSequence()
        MidiPlayer.Play(sampleSequence)
    End Sub
#End Region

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
        '  Clear the data table for the grid
        '  select all rows, clear the grid
        '\\
        dt.Clear()

        dtGrid.SelectAll()
        dtGrid.ClearSelection()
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
        midiFileName = Me.CommonDialog1Open.FileName
        Dim sequence As MidiSequence = MidiSequence.Import(midiFileName)
        '//
        '  Get file name, division & format of the file
        '\\

        buffer_out = midiFileName & " has " & sequence.NumberOfTracks & " tracks." & vbCrLf
        buffer_out = buffer_out & "Sequence: " & sequence.Division & vbCrLf
        buffer_out = buffer_out & "Format: " & sequence.Format & vbCrLf
        '//
        '  number of events in each track
        '\\
        ReDim TotEvents(sequence.NumberOfTracks - 1)

        For I = 0 To sequence.NumberOfTracks - 1
            buffer_out = buffer_out & "Track # " & I.ToString("00") & "   " & sequence.Item(I).Events.Count.ToString("00000") & " events " & vbCrLf
            'dt.Rows.Add(New Object() {I, sequence.Item(I).Events.Count})

            TotEvents(I) = sequence.Item(I).Events.Count
        Next I

        Dim EventSplit As String() = Nothing
        Dim s, TrackName As String
        Dim J, TotalEvents As Integer
        'Dim ev As MidiEvent
        Dim vev As NoteOn

        Dim buffer_event As String

        For I = 0 To sequence.NumberOfTracks - 1
            buffer_out = buffer_out & "( Track " & I.ToString("00") & " )----------------------------------------" & vbCrLf
            buffer_out = buffer_out & sequence.Item(I).ToString & vbCrLf

            TrackName = ""
            TotalEvents = TotEvents(I) - 1
            For J = 0 To TotalEvents
                buffer_out = buffer_out & sequence.Item(I).Events(J).ToString & vbCrLf
                '//
                '  split the even into it's parts
                '\\
                EventSplit = sequence.Item(I).Events(J).ToString.Split(vbTab)

                s = sequence.Item(I).Events(J).GetType.Name
                buffer_event = ""
                Select Case s
                    Case "SequenceTrackName"
                        TrackName = EventSplit(3).ToString
                        Exit For        'remove this if you want to go thru all events

                    Case "NoteOn"               'Play a note
                        'vev = sequence.Item(I).Events(J)        'vev is declared as a NoteOn event
                        ''
                        'buffer_event = "Delta time: " & vev.DeltaTime & vbCrLf _
                        '             & "Channel: " & vev.Channel & vbCrLf _
                        '             & "Note: " & vev.Note & vbCrLf _
                        '             & vev.GetNoteName(vev.Note) & vbCrLf _
                        '             & "velocity: " & vev.Velocity

                    Case "NoteOff"              'Stop playing a note
                        'eventsplit(1)=Delta time
                        '          (2)=Channel number
                        '          (3)=Note number
                        '          (4)=Note symbol
                        '          (5)=Velocity=0
                    Case "PolyKeyPress"
                    Case "ProgramChange"        'Select an instrument
                        'eventsplit(1)=Delta time
                        '          (2)=Channel number
                        '          (3)=Note number
                        '          (4)=Note symbol
                        '          (5)=Velocity=0
                    Case "ControllerChange"     'Modify tone with data from a pedal
                    Case "PitchWheel"
                    Case "ChannelPressure"
                        '//
                        '  Other messages
                        '\\
                    Case "Copyright"
                    Case "AfterTouch"
                    Case "KeySignature"
                    Case "TimeSignature"
                    Case "Tempo"
                    Case "MidiPort"
                    Case "Controller"
                    Case "Marker"
                    Case "EndOfTrack"
                    Case "SystemExclusiveMidiEvent"     'Equipment specific
                    Case "PitchBend"            'Modify pitch of all notes played on channel
                End Select
            Next J
            '//
            ' Controller Type messages
            '
            'BankSelect,
            'ModulationWheel,
            'BreathControl,
            'FootPedal = 4,
            'PortamentoTime,
            'DataEntrySlider,
            'Volume,
            'Balance,
            'Pan = 10,
            'Expression,
            'EffectControl1,
            'EffectControl2,
            'GeneralPurposeSlider1 = 16,
            'GeneralPurposeSlider2,
            'GeneralPurposeSlider3,
            'GeneralPurposeSlider4,
            'BankSelectFine = 32,
            'ModulationWheelFine,
            'BreathControlFine,
            'FootPedalFine = 36,
            'PortamentoTimeFine,
            'DataEntrySliderFine,
            'VolumeFine,
            'BalanceFine,
            'PanFine = 42,
            'ExpressionFine,
            'EffectControl1Fine,
            'EffectControl2Fine,
            'HoldPedal = 64,
            'Portamento,
            'SustenutoPedal,
            'SoftPedal,
            'LegatoPedal,
            'HoldPedal2,
            'SoundVariation,
            'SoundTimbre,
            'SoundReleaseTime,
            'SoundAttackTime,
            'SoundBrightness,
            'SoundControl6,
            'SoundControl7,
            'SoundControl8,
            'SoundControl9,
            'SoundControl10,
            'GeneralPurposeButton1,
            'GeneralPurposeButton2,
            'GeneralPurposeButton3,
            'GeneralPurposeButton4,
            'EffectsLevel = 91,
            'TremeloLevel,
            'ChorusLevel,
            'CelesteLevel,
            'PhaserLevel,
            'DataButtonIncrement,
            'DataButtonDecrement,
            'NonRegisteredParameterFine,
            'NonRegisteredParameterCoarse,
            'RegisteredParameterFine,
            'RegisteredParameterCoarse,
            'AllSoundOff = 120,
            'AllControllersOff,
            'LocalKeyboard,
            'AllNotesOff,
            'OmniModeOff,
            'OmniModeOn,
            'MonoOperation,
            'PolyOperation
            dt.Rows.Add(New Object() {TrackName, I, sequence.Item(I).Events.Count})
            dtGrid.DataSource = dt
        Next I
        txtBox.Text = buffer_out
        sequence = Nothing

    End Sub

    Private Sub PlayNote()
        If Not bPlayNotes Then Exit Sub

        Dim d1, d2 As Byte
        d1 = 60
        d2 = 127

        If bPlayDrum Then
            '//
            '  Play drum note
            '\\
            MidiPlayer.Play(New NoteOn(0, NoteNum, 127))
        Else
            '//
            '  Play piano note, turn last one off, turn current one on
            '\\
            MidiPlayer.Play(New NoteOff(0, zero, PrevNote, d2))
            PrevNote = NoteNum
            MidiPlayer.Play(New NoteOn(0, zero, NoteNum, d2))
        End If
    End Sub

    Private Sub PlayNoteOff()
        If Not bPlayNotes Then Exit Sub

        Dim d1, d2, zero As Byte
        d1 = 60
        d2 = 127
        zero = 0
        '//
        '  Turn off previous note, turn on the current note
        '\\
        MidiPlayer.Play(New NoteOff(0, zero, NoteNum, d2))
    End Sub

    Private Sub NoteOnHandler(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)

        Dim pb As CheckBox = CType(sender, CheckBox)
        Dim Note As Int32 = CInt(pb.Name.Substring(5))
        NoteNum = 60 + Note
        pb.CheckState = CheckState.Checked
        PlayNote()
    End Sub

    Private Sub NoteOffHandler(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs)

        Dim pb As CheckBox = CType(sender, CheckBox)
        Dim Note As Int32 = CInt(pb.Name.Substring(5))
        pb.CheckState = CheckState.Unchecked
        NoteNum = 60 + Note
        PlayNoteOff()
    End Sub

    Private Sub btnMidiPlay_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMidiPlay.Click
        If Me.pnlMidi.Visible Then
            '//
            '  A midi file is playing using the media player
            '\\
            mPlayer.Stop()
            Me.pnlMidi.Visible = False

            bPlayNotes = True
            MidiPlayer.OpenMidi()
            btnMidiPlay.Text = "Get Midi File and Play."
            Exit Sub
        End If

        btnMidiPlay.Text = "Stop Play, Reset MIDI"
        Me.CommonDialog1Open.Filter = "Midi Files *.mid |*.mid;*.midi"
        Me.CommonDialog1Open.CheckFileExists = True
        Me.CommonDialog1Open.Title = "Select a MIDI file"

        If Me.CommonDialog1Open.ShowDialog = Windows.Forms.DialogResult.Cancel Then Exit Sub

        midiFileName = Me.CommonDialog1Open.FileName
        Me.pnlMidi.Visible = True
        bPlayNotes = False

        MidiPlayer.CloseMidi()
        mPlayer.Open(midiFileName)
    End Sub

#Region "// Play midi file using MCI control \\"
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
        trackBar1.Value = CInt(mPlayer.CurrentPosition / 1000)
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
#End Region

#Region "// Program or Instrument Change \\"
    Private Sub GmProgramSelector1_SelectedProgramChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GmProgramSelector1.SelectedProgramChanged
        Dim d1 As Byte
        d1 = GmProgramSelector1.ProgramNumber
        MidiPlayer.Play(New ProgramChange(0, zero, d1))

    End Sub
#End Region

    Private Sub CommonDialog1Open_FileOk(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles CommonDialog1Open.FileOk

    End Sub
    Private Sub txtBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBox.TextChanged

    End Sub
End Class
