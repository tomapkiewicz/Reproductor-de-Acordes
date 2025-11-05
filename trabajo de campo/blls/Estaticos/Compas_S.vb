Public Class Compas_S
#Region "Propiedades"
    Private _orden As Integer
    Public Property Orden() As Integer
        Get
            Return _orden
        End Get
        Set(ByVal value As Integer)
            _orden = value
        End Set
    End Property

    Private _acordes As New List(Of Acorde_S)
    Public Property Acordes() As List(Of Acorde_S)
        Get
            Return _acordes
        End Get
        Set(ByVal value As List(Of Acorde_S))
            _acordes = value
        End Set
    End Property

    Private _verso As String
    Public Property Verso() As String
        Get
            Return _verso
        End Get
        Set(ByVal value As String)
            _verso = value
        End Set
    End Property


    Private _patronRitmico As New BLLS.PatronRitmico_S
    Public Property PatronRitmico() As BLLS.PatronRitmico_S
        Get
            Return _patronRitmico
        End Get
        Set(ByVal value As BLLS.PatronRitmico_S)
            _patronRitmico = value
        End Set
    End Property
#End Region
#Region "Constructores"

    Sub New()

    End Sub
    Sub New(queorden As Integer, queacordes As List(Of BLLS.Acorde_S))
        Orden = queorden
        Acordes.AddRange(queacordes)
    End Sub
    Sub New(queorden As Integer, queverso As String)
        Orden = queorden
        Verso = queverso
    End Sub

    Sub New(queorden As Integer, queverso As String, queacordes As List(Of BLLS.Acorde_S))
        Orden = queorden
        Verso = queverso
        Acordes = queacordes
    End Sub

    Sub New(queorden As Integer, queverso As String, queacordes As List(Of BLLS.Acorde_S), quepatron As BLLS.PatronRitmico_S)
        Orden = queorden
        Verso = queverso
        Acordes = queacordes
        PatronRitmico = quepatron
    End Sub
#End Region
End Class
