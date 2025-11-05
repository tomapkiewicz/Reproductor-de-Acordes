Public Class Nota_S
#Region "Constructores"

    Sub New()

    End Sub
    Sub New(quenombre As String, quenumero As Integer, quedescripcion As String)
        Nombre = quenombre
        Numero = quenumero
        Descripcion = quedescripcion
    End Sub
#End Region
#Region "Propiedades"

    Private _nombre As String
    Public Property Nombre() As String
        Get
            Return _nombre
        End Get
        Set(ByVal value As String)
            _nombre = value
        End Set
    End Property

    Private _numero As Integer
    Public Property Numero() As Integer
        Get
            Return _numero
        End Get
        Set(ByVal value As Integer)
            _numero = value
        End Set
    End Property

    Private _Descripcion As String
    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property


#End Region
End Class
