Public MustInherit Class ConstructorAcordesAbstracto
    Inherits ConstructorAbstracto

    Public Overrides Function CrearTrack(quecancion As BLLS.Cancion_S) As Toub.Sound.Midi.MidiTrack
        Return Nothing
    End Function
End Class
