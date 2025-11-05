Public Class UsuarioActual_S

    Sub New(queusuario As String, queidioma As String)
        Usuario = queusuario
        Idioma = queidioma
    End Sub

    Private _usuario As String
    Public Property Usuario() As String
        Get
            Return _usuario
        End Get
        Set(ByVal value As String)
            _usuario = value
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


End Class
