Public Class Formulario_S
#Region "Constructores"
    Sub New(quenombre As String, quetexto As String, queidioma As String, quetipo As String, queCategoria As String)
        idioma = queidioma
        Nombre = quenombre
        Texto = quetexto
        Tipo = quetipo
        Categoria = queCategoria
    End Sub
    Sub New()

    End Sub
#End Region
#Region "Propiedades"
    Private _categoria As String
    Public Property Categoria() As String
        Get
            Return _categoria
        End Get
        Set(ByVal value As String)
            _categoria = value
        End Set
    End Property


    Private _nombre As String
    Public Property Nombre() As String
        Get
            Return _nombre
        End Get
        Set(ByVal value As String)
            _nombre = Trim(value)
        End Set
    End Property

    Private _texto As String
    Public Property Texto() As String
        Get
            Return _texto
        End Get
        Set(ByVal value As String)
            _texto = value
        End Set
    End Property

    Private _idioma As String
    Public Property idioma() As String
        Get
            Return _idioma
        End Get
        Set(ByVal value As String)
            _idioma = value
        End Set
    End Property

    Private _tipo As String
    Public Property Tipo() As String
        Get
            Return _tipo
        End Get
        Set(ByVal value As String)
            _tipo = Trim(value)
        End Set
    End Property
#End Region
End Class
