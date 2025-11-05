Imports Toub.Sound.Midi
Public Class ConstructorBajoAvanzado
    Inherits ConstructorBajoAbstracto
    Public Overrides Function CrearTrack(quecancion As BLLS.Cancion_S) As Toub.Sound.Midi.MidiTrack
        Dim track As New MidiTrack
        Dim canal As Byte = 1

        comenzarTrack(track, cancion.InstrumentoBajo, canal, "Bajo")

        Dim a As Integer
        Dim notas As New List(Of BLLS.NotaMidi_s)

        Dim nota As Integer
        For Each Compas As BLLS.Compas_S In quecancion.Compases
            For Each Acorde As BLLS.Acorde_S In Compas.Acordes
                For i As Integer = 0 To 15
                    For Each cuerpo As BLLS.Cuerpo_S In Compas.PatronRitmico.RitmoBajo.Cuerpos


                        'Temporal
                        'If cuerpo.Idcuerpo = 3 Then nota = Acorde.Notas(1) - 12
                        'If cuerpo.Idcuerpo = 5 Then nota = Acorde.Notas(2) - 12
                        'If cuerpo.Idcuerpo = 7 Then nota = Acorde.Notas(3) - 12

                        nota = Acorde.Escala.traerNota(Acorde.Raiz, cuerpo.Idcuerpo) - 12
                        nota += cuerpo.Alteracion(i)

                        If cuerpo.Duracion(i) > 0 Then notas.Add(New BLLS.NotaMidi_s(nota, cuerpo.Duracion(i)))
                    Next
                    a = Math.Floor((i / 4))
                    TocarNotas(track, canal, notas, Vel(a))
                    If i = HastaSemicorchea Then Exit For
                Next
            Next
        Next

        track.Events.Add(New EndOfTrack(10))
        Return track
    End Function
End Class
