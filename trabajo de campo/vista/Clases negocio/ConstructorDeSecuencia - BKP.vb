Imports Toub.Sound.Midi

Public Class ConstructorDeSecuencia
    Dim cancion As CancionVista = CancionVista.Instancia

    Dim zero As Byte = 0
    Dim Vel() As Byte = {CByte(100), CByte(70)}
    Dim VelAux() As Byte = {CByte(100), CByte(70)}
    Dim Rel() As Long = {495, 495}

    Dim tempo
    Dim bajo As Byte
    Dim Instacordes As Byte
    Dim InstBajo As Byte

    Private Sub comenzarTrack(ByRef Track As MidiTrack, queinst As Byte, canal As Byte, nombre As String)
        Track.Events.Add(New ProgramName(0, nombre))
        Track.Events.Add(New TimeSignature(0, 4, 2, 24, 8))
        Track.Events.Add(New KeySignature(0, Key.NoFlatsOrSharps, Tonality.Major))
        Track.Events.Add(New Tempo(0, tempo * 1000))
        Track.Events.Add(New ProgramChange(0, canal, queinst))
        Track.Events.Add(New Controller(0, canal, Controllers.EffectControl1Fine, 127))
        Track.Events.Add(New Controller(0, canal, Controllers.EffectControl1Fine, zero))
        Track.Events.Add(New Controller(56, canal, Controllers.EffectControl1Fine, 127))
        Track.Events.Add(New Controller(0, canal, Controllers.EffectControl1Fine, zero))
    End Sub

   
    Public Function CrearSecuencia(quecancion As BLLS.Cancion_S) As MidiSequence
        tempo = 320 - cancion.Cancion_S.Tempo
        Instacordes = quecancion.InstrumentoAcordes
        InstBajo = quecancion.InstrumentoBajo
        OrdenarCancion()
        Dim sequence As New MidiSequence(2, 120)
        sequence.AddTrack(CrearTrackBateriaConRitmo(quecancion))
        sequence.AddTrack(CrearTrackBajoConRitmo(quecancion))
        sequence.AddTrack(CrearTrackAcordesConRitmo(quecancion))
        Return sequence
    End Function

    Private Sub OrdenarCancion()
        'Ordenar acordes por N orden y notas por altura.
        For Each Compas As BLLS.Compas_S In cancion.Cancion_S.Compases
            Compas.Acordes.Sort(Function(X, Y) X.Orden.CompareTo(Y.Orden))
            For Each acorde As BLLS.Acorde_S In Compas.Acordes
                acorde.Notas.Sort(Function(xx, yy) yy.CompareTo(xx))
            Next
        Next
    End Sub
     

    Private Function CrearTrackBateriaConRitmo(quecancion As BLLS.Cancion_S) As MidiTrack
        Dim track As New MidiTrack
        Dim canal As Byte = 0
        comenzarTrack(track, zero, canal, "Bajo")

        Dim Qacordes As Integer

        For Each Compas As BLLS.Compas_S In quecancion.Compases
            For Each Acorde As BLLS.Acorde_S In Compas.Acordes
                Qacordes += 1
            Next
        Next
        Dim aux = 1
        For Z As Integer = 1 To Qacordes
            If aux = 1 Then
                For I As Integer = 1 To 8
                    If cancion.Cancion_S.Ritmonuevo.Bombo(I) = True Then track.Events.Add(New NoteOn(0, GeneralMidiPercussion.BassDrum, 127))
                    If cancion.Cancion_S.Ritmonuevo.redo(I) = True Then track.Events.Add(New NoteOn(0, GeneralMidiPercussion.AcousticSnare, 127))
                    If cancion.Cancion_S.Ritmonuevo.hihatAbierto(I) = True Then track.Events.Add(New NoteOn(0, GeneralMidiPercussion.OpenHiHat, 127))
                    If cancion.Cancion_S.Ritmonuevo.hihatCerrado(I) = True Then track.Events.Add(New NoteOn(0, GeneralMidiPercussion.ClosedHiHat, 127))
                    track.Events.Add(New NoteOff(CInt(Rel(0) / 4), zero, "B5", zero))
                Next
                track.Events.Add(New NoteOff(0, GeneralMidiPercussion.BassDrum, 127))
                track.Events.Add(New NoteOff(0, GeneralMidiPercussion.AcousticSnare, 127))
                track.Events.Add(New NoteOff(0, GeneralMidiPercussion.OpenHiHat, 127))
                track.Events.Add(New NoteOff(0, GeneralMidiPercussion.ClosedHiHat, 127))
                aux += 1
            End If
            If aux = 3 Then
                For I As Integer = 9 To 16
                    If cancion.Cancion_S.Ritmonuevo.Bombo(I) = True Then track.Events.Add(New NoteOn(0, GeneralMidiPercussion.BassDrum, 127))
                    If cancion.Cancion_S.Ritmonuevo.redo(I) = True Then track.Events.Add(New NoteOn(0, GeneralMidiPercussion.AcousticSnare, 127))
                    If cancion.Cancion_S.Ritmonuevo.hihatAbierto(I) = True Then track.Events.Add(New NoteOn(0, GeneralMidiPercussion.OpenHiHat, 127))
                    If cancion.Cancion_S.Ritmonuevo.hihatCerrado(I) = True Then track.Events.Add(New NoteOn(0, GeneralMidiPercussion.ClosedHiHat, 127))
                    track.Events.Add(New NoteOff(CInt(Rel(0) / 4), zero, "B5", zero))
                Next
                track.Events.Add(New NoteOff(0, GeneralMidiPercussion.BassDrum, 127))
                track.Events.Add(New NoteOff(0, GeneralMidiPercussion.AcousticSnare, 127))
                track.Events.Add(New NoteOff(0, GeneralMidiPercussion.OpenHiHat, 127))
                track.Events.Add(New NoteOff(0, GeneralMidiPercussion.ClosedHiHat, 127))
                aux = 1
            Else
                aux += 1
            End If

        Next
        track.Events.Add(New EndOfTrack(10))
        Return track
    End Function
     

    Private Function CrearTrackBajoConRitmo(quecancion As BLLS.Cancion_S) As MidiTrack
        Dim track As New MidiTrack
        Dim canal As Byte = 1
        comenzarTrack(track, InstBajo, canal, "Bajo")

        Dim bajoA, BajoB, BajoC As Byte

        Dim aux = 1
        For Each Compas As BLLS.Compas_S In quecancion.Compases
            For Each Acorde As BLLS.Acorde_S In Compas.Acordes
                bajoA = Acorde.Notas(4)
                BajoB = Acorde.Notas(1) - 12
                BajoC = Acorde.Notas(2) - 12
                If aux = 1 Then
                    For I As Integer = 1 To 4
                        If cancion.Cancion_S.Ritmonuevo.bajoA(I) = True Then track.Events.Add(New NoteOn(0, canal, bajoA, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.bajoB(I) = True Then track.Events.Add(New NoteOn(0, canal, BajoB, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.bajoC(I) = True Then track.Events.Add(New NoteOn(0, canal, BajoC, VelAux(0)))
                        track.Events.Add(New NoteOff(CInt(Rel(0) / 4), canal, "B5", zero))
                    Next
                    track.Events.Add(New NoteOff(0, canal, bajoA, zero))
                    track.Events.Add(New NoteOff(0, canal, BajoB, zero))
                    track.Events.Add(New NoteOff(0, canal, BajoC, zero))
                    For I As Integer = 5 To 8
                        If cancion.Cancion_S.Ritmonuevo.bajoA(I) = True Then track.Events.Add(New NoteOn(0, canal, bajoA, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.bajoB(I) = True Then track.Events.Add(New NoteOn(0, canal, BajoB, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.bajoC(I) = True Then track.Events.Add(New NoteOn(0, canal, BajoC, VelAux(0)))
                        track.Events.Add(New NoteOff(CInt(Rel(0) / 4), canal, "B5", zero))
                    Next
                    track.Events.Add(New NoteOff(0, canal, bajoA, zero))
                    track.Events.Add(New NoteOff(0, canal, BajoB, zero))
                    track.Events.Add(New NoteOff(0, canal, BajoC, zero))
                    aux += 1
                End If
                If aux = 3 Then
                    For I As Integer = 9 To 12
                        If cancion.Cancion_S.Ritmonuevo.bajoA(I) = True Then track.Events.Add(New NoteOn(0, canal, bajoA, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.bajoB(I) = True Then track.Events.Add(New NoteOn(0, canal, BajoB, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.bajoC(I) = True Then track.Events.Add(New NoteOn(0, canal, BajoC, VelAux(0)))
                        track.Events.Add(New NoteOff(CInt(Rel(0) / 4), canal, "B5", zero))
                    Next
                    track.Events.Add(New NoteOff(0, canal, bajoA, zero))
                    track.Events.Add(New NoteOff(0, canal, BajoB, zero))
                    track.Events.Add(New NoteOff(0, canal, BajoC, zero))
                    For I As Integer = 13 To 16
                        If cancion.Cancion_S.Ritmonuevo.bajoA(I) = True Then track.Events.Add(New NoteOn(0, canal, bajoA, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.bajoB(I) = True Then track.Events.Add(New NoteOn(0, canal, BajoB, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.bajoC(I) = True Then track.Events.Add(New NoteOn(0, canal, BajoC, VelAux(0)))
                        track.Events.Add(New NoteOff(CInt(Rel(0) / 4), canal, "B5", zero))
                    Next
                    track.Events.Add(New NoteOff(0, canal, bajoA, zero))
                    track.Events.Add(New NoteOff(0, canal, BajoB, zero))
                    track.Events.Add(New NoteOff(0, canal, BajoC, zero))
                    aux = 1
                Else
                    aux += 1
                End If

            Next
        Next

        track.Events.Add(New EndOfTrack(10))
        Return track
    End Function
     
    Private Function CrearTrackAcordesConRitmo(quecancion As BLLS.Cancion_S) As MidiTrack
        Dim track As New MidiTrack
        Dim canal As Byte = 2
        comenzarTrack(track, Instacordes, canal, "Acordes")

        Dim GuitarraA, GuitarraB, GuitarraC, GuitarraD As Byte

        Dim aux = 1
        For Each Compas As BLLS.Compas_S In quecancion.Compases
            For Each Acorde As BLLS.Acorde_S In Compas.Acordes
                GuitarraA = Acorde.Notas(4)
                GuitarraB = Acorde.Notas(1)
                GuitarraC = Acorde.Notas(2)
                GuitarraD = Acorde.Notas(3)
                If aux = 1 Then
                    For I As Integer = 1 To 4
                        If cancion.Cancion_S.Ritmonuevo.GuitarraA(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraA, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraB(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraB, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraC(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraC, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraD(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraD, VelAux(0)))
                        track.Events.Add(New NoteOff(CInt(Rel(0) / 4), canal, "B5", zero))
                    Next
                    track.Events.Add(New NoteOff(0, canal, GuitarraA, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraB, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraC, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraD, zero))
                    For I As Integer = 5 To 8
                        If cancion.Cancion_S.Ritmonuevo.GuitarraA(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraA, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraB(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraB, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraC(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraC, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraD(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraD, VelAux(0)))
                        track.Events.Add(New NoteOff(CInt(Rel(0) / 4), canal, "B5", zero))
                    Next
                    track.Events.Add(New NoteOff(0, canal, GuitarraA, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraB, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraC, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraD, zero))
                    aux += 1
                End If
                If aux = 3 Then
                    For I As Integer = 9 To 12
                        If cancion.Cancion_S.Ritmonuevo.GuitarraA(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraA, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraB(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraB, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraC(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraC, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraD(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraD, VelAux(0)))
                        track.Events.Add(New NoteOff(CInt(Rel(0) / 4), canal, "B5", zero))
                    Next
                    track.Events.Add(New NoteOff(0, canal, GuitarraA, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraB, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraC, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraD, zero))
                    For I As Integer = 13 To 16
                        If cancion.Cancion_S.Ritmonuevo.GuitarraA(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraA, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraB(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraB, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraC(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraC, VelAux(0)))
                        If cancion.Cancion_S.Ritmonuevo.GuitarraD(I) = True Then track.Events.Add(New NoteOn(0, canal, GuitarraD, VelAux(0)))
                        track.Events.Add(New NoteOff(CInt(Rel(0) / 4), canal, "B5", zero))
                    Next
                    track.Events.Add(New NoteOff(0, canal, GuitarraA, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraB, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraC, zero))
                    track.Events.Add(New NoteOff(0, canal, GuitarraD, zero))
                    aux = 1
                Else
                    aux += 1
                End If

            Next
        Next

        track.Events.Add(New EndOfTrack(10))
        Return track
    End Function



End Class
