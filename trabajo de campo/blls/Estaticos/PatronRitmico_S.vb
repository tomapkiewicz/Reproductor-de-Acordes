Public Class PatronRitmico_S
#Region "Constructores"

    Sub New()

    End Sub


    Sub New(queidpatron As Integer, Rpercusion As Ritmo_S, RBajo As Ritmo_S, Racordes As Ritmo_S)
        IdPatron = queidpatron
        RitmoAcordes = Racordes
        RitmoBajo = RBajo
        RitmoPercusion = Rpercusion
    End Sub

    Sub New(queidPatron As Integer)
        IdPatron = queidPatron
    End Sub

#End Region
#Region "Propiedades"
    Private _ritmoAcordes As New BLLS.Ritmo_S(3)
    Public Property RitmoAcordes() As BLLS.Ritmo_S
        Get
            Return _ritmoAcordes
        End Get
        Set(ByVal value As BLLS.Ritmo_S)
            _ritmoAcordes = value
        End Set
    End Property

    Private _ritmoBajo As New BLLS.Ritmo_S(2)
    Public Property RitmoBajo() As BLLS.Ritmo_S
        Get
            Return _ritmoBajo
        End Get
        Set(ByVal value As BLLS.Ritmo_S)
            _ritmoBajo = value
        End Set
    End Property

    Private _ritmoPercusion As New BLLS.Ritmo_S(1)
    Public Property RitmoPercusion() As BLLS.Ritmo_S
        Get
            Return _ritmoPercusion
        End Get
        Set(ByVal value As BLLS.Ritmo_S)
            _ritmoPercusion = value
        End Set
    End Property

    Private _idPatron As Integer
    Public Property IdPatron() As Integer
        Get
            Return _idPatron
        End Get
        Set(ByVal value As Integer)
            _idPatron = value
        End Set
    End Property

    Public ReadOnly Property Ritmos() As List(Of BLLS.Ritmo_S)
        Get
            Dim ritm As New List(Of BLLS.Ritmo_S)
            ritm.AddRange({RitmoPercusion, RitmoBajo, RitmoAcordes})
            Return ritm
        End Get
    End Property


#End Region
End Class
