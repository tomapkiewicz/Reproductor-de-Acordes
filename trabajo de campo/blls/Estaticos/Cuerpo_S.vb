Public Class Cuerpo_S
#Region "Constructores"
    Sub New(quecuerpo As Integer, queduracion As Object, queAlteracion As Object)
        Idcuerpo = quecuerpo
        duracion = queduracion
        Alteracion = queAlteracion
    End Sub
    Sub New()

    End Sub
#End Region
#Region "Propiedades"
    Private _idCuerpo As Integer
    Public Property Idcuerpo() As Integer
        Get
            Return _idCuerpo
        End Get
        Set(ByVal value As Integer)
            _idCuerpo = value
        End Set
    End Property

    Private _duracion(15) As Integer
    Public Property Duracion() As Integer()
        Get
            Return _duracion
        End Get
        Set(ByVal value As Integer())
            _duracion = value
        End Set
    End Property

    Private _alteracion(15) As Integer
    Public Property Alteracion() As Integer()
        Get
            Return _alteracion
        End Get
        Set(ByVal value As Integer())
            _alteracion = value
        End Set
    End Property

#End Region
End Class
