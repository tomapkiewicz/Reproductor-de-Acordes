Imports Toub.Sound.Midi
Public Class ConstructorBateriaAvanzado
    Inherits ConstructorBateriaAbstracto
    Public Overrides Function CrearTrack(quecancion As BLLS.Cancion_S) As Toub.Sound.Midi.MidiTrack
        Dim track As New MidiTrack
        Dim canal As Byte = 0

        comenzarTrack(track, zero, canal, "Bateria")

        Dim golpes As New List(Of Byte)
        Dim a As Integer

        Dim Qacordes As Integer
        For Each Compas As BLLS.Compas_S In quecancion.Compases
            For Each Acorde As BLLS.Acorde_S In Compas.Acordes
                Qacordes += 1
            Next
        Next


        Dim timbres() As Integer = {36, 38, 42, 46, 47, 48, 49, 53}
        Dim notas As New List(Of BLLS.NotaMidi_s)
        For Each Compas As BLLS.Compas_S In quecancion.Compases
            For Each Acorde As BLLS.Acorde_S In Compas.Acordes

                golpes.Clear()

                For i As Integer = 0 To 15

                    For Each cuerpo As BLLS.Cuerpo_S In Compas.PatronRitmico.RitmoPercusion.Cuerpos
                        If cuerpo.Duracion(i) > 0 Then notas.Add(New BLLS.NotaMidi_s(timbres(cuerpo.Idcuerpo - 1), cuerpo.Duracion(i)))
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
