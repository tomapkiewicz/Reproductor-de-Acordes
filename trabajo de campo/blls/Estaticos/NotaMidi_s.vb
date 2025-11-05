Public Class NotaMidi_s
#Region "Constructores"

    Sub New(quealt As Byte, quedur As Long)
        Altura = quealt
        Duracion = quedur
        Presionada = False
    End Sub
#End Region
#Region "Propiedades"
    Private _altura As Byte
    Public Property Altura() As Byte
        Get
            Return _altura
        End Get
        Set(ByVal value As Byte)
            _altura = value
        End Set
    End Property

    Private _duracion As Long
    Public Property Duracion() As Long
        Get
            Return _duracion
        End Get
        Set(ByVal value As Long)
            _duracion = value
        End Set
    End Property

    Private _presionada As Boolean
    Public Property Presionada() As Boolean
        Get
            Return _presionada
        End Get
        Set(ByVal value As Boolean)
            _presionada = value
        End Set
    End Property
#End Region
End Class
