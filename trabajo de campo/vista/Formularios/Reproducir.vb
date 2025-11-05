Imports Microsoft.VisualBasic.Constants
Imports Toub.Sound.Midi
Public Class Reproducir
    Implements IObservador

    Dim miidiomavista As New IdiomaVista
    Dim aux = -2
    Dim cancionseleccionada As String
    Dim cancion As CancionVista = CancionVista.Instancia
    Dim commondialog1open As New System.Windows.Forms.OpenFileDialog

    Dim midiFileName As String
    Dim PrevNote, NoteNum As Byte
    Dim bPlayNotes, bPlayDrum As Boolean
    Dim mPlayer As New MyMediaPlayer.MyWinPlayer


    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Sub actualizarCancionesCombo()
        Dim BindingSource1 As New BindingSource
        BindingSource1.DataSource = cancion.cancion_D.TraerCanciones(Singleton.Instancia.UsuarioActual)
        CancionesCmb.DataSource = BindingSource1
        CancionesCmb.DisplayMember = "NombreAutor"
    End Sub
    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        TituloGuardadasLbl.Text = miidiomavista.idiomaD.Traducir("GuardadasCancion", Idioma)
    End Sub
    Private Sub CancionesCmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CancionesCmb.SelectedIndexChanged
        If aux < 0 Then
            aux += 1
            Return
        End If
        Try
            If CancionesCmb.SelectedValue IsNot Nothing Then cancionseleccionada = CancionesCmb.SelectedValue.nombre
            cargarCanciondeCombo()
            cancion.LlenarCancion(cancion.Cancion_S)
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub ReproducirBtn_Click(sender As Object, e As EventArgs) Handles ReproducirBtn.Click
        Try
            CancionVista.Instancia.Reproducir()
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try

      
    End Sub
    Sub cargarCanciondeCombo()
        If CancionesCmb.SelectedIndex = -1 Then Return
        Dim bs As BindingSource = CancionesCmb.DataSource
        Dim canciones As List(Of BLLS.Cancion_S) = bs.DataSource
        cancion.Cancion_S = canciones(CancionesCmb.SelectedIndex)
    End Sub
   
    Private Sub Reproducir_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        actualizarCancionesCombo()
        Me.pnlMidi.Visible = False
    End Sub

    Private Sub btnMidiPlay_Click(sender As Object, e As EventArgs) Handles btnMidiPlay.Click
        If Me.pnlMidi.Visible Then
            '//
            '  A midi file is playing using the media player
            '\\
            mPlayer.Stop()
            Me.pnlMidi.Visible = False

            bPlayNotes = True
            MidiPlayer.OpenMidi()
            btnMidiPlay.Text = "Abrir y reproducir archivo midi"
            Exit Sub
        End If

        btnMidiPlay.Text = "Parar, reproducir y pausar MIDI"
        Me.commondialog1open.Filter = "Archivos Midi *.mid |*.mid;*.midi"
        Me.CommonDialog1Open.CheckFileExists = True
        Me.commondialog1open.Title = "Seleccione un archivo midi"

        If Me.CommonDialog1Open.ShowDialog = Windows.Forms.DialogResult.Cancel Then Exit Sub

        midiFileName = Me.CommonDialog1Open.FileName
        Me.pnlMidi.Visible = True
        bPlayNotes = False

        MidiPlayer.CloseMidi()
        mPlayer.Open(midiFileName)
    End Sub

    Private Sub startButton_Click(sender As Object, e As EventArgs) Handles startButton.Click
        mPlayer.Play()
    End Sub

    Private Sub continueButton_Click(sender As Object, e As EventArgs) Handles continueButton.Click
        mPlayer.Pause()
    End Sub

    Private Sub stopButton_Click(sender As Object, e As EventArgs) Handles stopButton.Click
        mPlayer.Stop()
    End Sub

    Private Sub trackBar1_Scroll(sender As Object, e As EventArgs) Handles trackBar1.Scroll
        mPlayer.Seek(CType(trackBar1.Value * 1000, System.UInt64)) 'ToDo: Unsigned Integers not supported
    End Sub
End Class