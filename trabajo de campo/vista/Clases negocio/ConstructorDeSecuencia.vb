Imports Toub.Sound.Midi

Public Class ConstructorDeSecuencia

#Region "Campos"
    Dim cancion As CancionVista = CancionVista.Instancia
    Dim sequence As New MidiSequence(2, 120)
#End Region

    Sub New()
        ConstructorAcordes = New ConstructorAcordesAvanzado
        ConstructorBajo = New ConstructorBajoAvanzado
        ConstructorBateria = New ConstructorBateriaAvanzado
    End Sub

#Region "Procedimientos"


    Public Function CrearSecuencia(quecancion As BLLS.Cancion_S) As MidiSequence
        OrdenarCancion()
        sequence.AddTrack(ConstructorBateria.CrearTrack(quecancion))
        sequence.AddTrack(ConstructorBajo.CrearTrack(quecancion))
        sequence.AddTrack(ConstructorAcordes.CrearTrack(quecancion))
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


#End Region

#Region "Propiedades"
    Private _construtorBajo As ConstructorBajoAbstracto
    Public Property ConstructorBajo() As ConstructorBajoAbstracto
        Get
            Return _construtorBajo
        End Get
        Set(ByVal value As ConstructorBajoAbstracto)
            _construtorBajo = value
        End Set
    End Property

    Private _constructorAcordes As ConstructorAcordesAbstracto
    Public Property ConstructorAcordes() As ConstructorAcordesAbstracto
        Get
            Return _constructorAcordes
        End Get
        Set(ByVal value As ConstructorAcordesAbstracto)
            _constructorAcordes = value
        End Set
    End Property

    Private _constructorBateria As ConstructorBateriaAbstracto
    Public Property ConstructorBateria() As ConstructorBateriaAbstracto
        Get
            Return _constructorBateria
        End Get
        Set(ByVal value As ConstructorBateriaAbstracto)
            _constructorBateria = value
        End Set
    End Property
#End Region

End Class
