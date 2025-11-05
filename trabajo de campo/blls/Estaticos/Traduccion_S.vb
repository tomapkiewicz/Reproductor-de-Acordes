Public Class Traduccion_S
#Region "Constructores"

    Sub New()
    End Sub
    Sub New(queidioma As String, quenombre As String, quetexto As String)
        Texto = quetexto
        Nombre = quenombre
        Idioma = queidioma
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

    Private _Idioma As String
    Public Property Idioma() As String
        Get
            Return _Idioma
        End Get
        Set(ByVal value As String)
            _Idioma = value
        End Set
    End Property

    Private _Texto As String
    Public Property Texto() As String
        Get
            Return _Texto
        End Get
        Set(ByVal value As String)
            _Texto = value
        End Set
    End Property
#End Region
End Class
