Imports Toub.Sound.Midi

Public MustInherit Class ConstructorAbstracto

#Region "Campos"
    Protected cancion As BLLS.Cancion_S = CancionVista.Instancia.Cancion_S
    Protected sequence As New MidiSequence(2, 120)
    Protected zero As Byte = 0
    Protected Vel() As Byte = {127, 100, 115, 100, 100}
    Protected Negra As Long = 120
    Protected tempo
    Protected Instacordes As Byte
    Protected InstBajo As Byte

    Protected HastaSemicorchea As Integer
    Protected numerador As Byte
    Protected denominador As Byte
#End Region


#Region "Metodos"
    Protected Sub comenzarTrack(ByRef Track As MidiTrack, queinst As Byte, canal As Byte, nombre As String)
        tempo = cancion.Tempo
     
        HastaSemicorchea = 4 * cancion.Numerador - 1
        Dim Espacio As Long = Negra * cancion.Numerador
        Track.Events.Add(New Tempo(0, 60000000 / tempo))
        Track.Events.Add(New TimeSignature(0, numerador, denominador, 24, 8))
        Track.Events.Add(New KeySignature(0, Key.NoFlatsOrSharps, Tonality.Major))
        Track.Events.Add(New Controller(Espacio, zero, Controllers.EffectControl1Fine, 127))
        Track.Events.Add(New Controller(0, zero, Controllers.EffectControl1Fine, zero))
        Track.Events.Add(New ProgramChange(0, canal, queinst))
        Track.Events.Add(New ProgramName(0, nombre))
    End Sub

    MustOverride Function CrearTrack(quecancion As BLLS.Cancion_S) As MidiTrack

    Sub TocarNotas(track As MidiTrack, canal As Byte, Notas As List(Of BLLS.NotaMidi_s), velocidad As Byte)
        Dim semiC, d1, d9 As Long
        semiC = Negra / 4
        d9 = semiC * 0.9
        d1 = semiC * 0.1

        For Each nota As BLLS.NotaMidi_s In Notas
            If nota.Presionada = False Then
                If canal = 0 Then
                    track.Events.Add(New NoteOn(0, nota.Altura, velocidad))
                Else
                    track.Events.Add(New NoteOn(0, canal, nota.Altura, velocidad))
                End If
                nota.Presionada = True
            End If
        Next

        track.Events.Add(New NoteOff(d9, canal, "B9", 0))

        Dim borrarNotas As New List(Of BLLS.NotaMidi_s)
        For Each nota As BLLS.NotaMidi_s In Notas
            nota.Duracion -= 1
            If nota.Duracion = 0 Then

                If canal = 0 Then
                    track.Events.Add(New NoteOff(0, nota.Altura, 0))
                Else
                    track.Events.Add(New NoteOff(0, canal, nota.Altura, 0))
                End If

                borrarNotas.Add(nota)
            End If
        Next

        For Each nota As BLLS.NotaMidi_s In borrarNotas
            Notas.Remove(nota)
        Next

        track.Events.Add(New NoteOff(d1, canal, "B9", 0))

    End Sub
#End Region


End Class
