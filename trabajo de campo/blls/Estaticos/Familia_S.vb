Public Class Familia_S
#Region "Constructores"
    Sub New()

    End Sub
    Sub New(quenombre As String)

        _nombre = quenombre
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
#End Region
End Class
