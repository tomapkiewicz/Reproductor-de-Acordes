Public Class Control_S
#Region "Constructores"
    Sub New()
    End Sub
    Sub New(queid As Integer, quenombre As String)
        Id = queid
        Nombre = quenombre
    End Sub
#End Region
#Region "Propiedades"


    Private _id As Integer
    Public Property Id() As Integer
        Get
            Return _id
        End Get
        Set(ByVal value As Integer)
            _id = value
        End Set
    End Property

    Private _nombre As String
    Public Property Nombre() As String
        Get
            Return _nombre
        End Get
        Set(ByVal value As String)
            _nombre = value
        End Set
    End Property
#End Region
End Class
