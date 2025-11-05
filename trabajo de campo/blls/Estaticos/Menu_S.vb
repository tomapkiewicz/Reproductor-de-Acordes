Public Class Menu_S
#Region "Constructores"
    Sub New()

    End Sub
    Sub New(Sieshoja As Boolean, queidioma As String, queNombre As String, quePadre As String, queTexto As String, queorden As Integer)
        Idioma = queidioma
        Nombre = queNombre
        Padre = quePadre
        Texto = queTexto
        EsHoja = Sieshoja
        Orden = queorden
    End Sub
#End Region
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


    Private _idioma As String
    Public Property Idioma() As String
        Get
            Return _idioma
        End Get
        Set(ByVal value As String)
            _idioma = value
        End Set
    End Property


    Private _Nombre As String
    Public Property Nombre() As String
        Get
            Return _Nombre
        End Get
        Set(ByVal value As String)
            _Nombre = value
        End Set
    End Property

    Private _Padre As String
    Public Property Padre() As String
        Get
            Return _Padre
        End Get
        Set(ByVal value As String)
            _Padre = value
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

    Private _esHoja As Boolean
    Public Property EsHoja() As Boolean
        Get
            Return _esHoja
        End Get
        Set(ByVal value As Boolean)
            _esHoja = value
        End Set
    End Property

#End Region
End Class
