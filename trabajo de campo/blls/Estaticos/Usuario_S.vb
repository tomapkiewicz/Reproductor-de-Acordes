Public Class Usuario_S
#Region "Constructores"

    Sub New()

    End Sub
    Sub New(usuario As String, contraseña As String, nombre As String, apellido As String, _
            mail As String, codigo As String, fecha_Nacimiento As Date, familia As String, intentos As Integer, estado As Integer, dv As String)
        _usuario = usuario
        _contraseña = contraseña
        _nombre = nombre
        _apellido = apellido
        _mail = mail
        _codigo = codigo
        _fecha_nacimiento = fecha_Nacimiento
        _familia = familia
        _intentos = intentos
        _estado = estado
        _DV = dv
    End Sub
#End Region
#Region "Propiedades"
    Private _patentes As New List(Of BLLS.Patente_S)
    Public Property Patentes() As List(Of BLLS.Patente_S)
        Get
            Return _patentes
        End Get
        Set(ByVal value As List(Of BLLS.Patente_S))
            _patentes = value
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

    Private _apellido As String
    Public Property Apellido() As String
        Get
            Return _apellido
        End Get
        Set(ByVal value As String)
            _apellido = value
        End Set
    End Property

    Private _fecha_nacimiento As Date
    Public Property Fecha_nacimiento() As Date
        Get
            Return _fecha_nacimiento
        End Get
        Set(ByVal value As Date)
            _fecha_nacimiento = value
        End Set
    End Property

    Private _mail As String
    Public Property Mail() As String
        Get
            Return _mail
        End Get
        Set(ByVal value As String)
            _mail = value
        End Set
    End Property

    Private _usuario As String
    Public Property Usuario() As String
        Get
            Return _usuario
        End Get
        Set(ByVal value As String)
            _usuario = value
        End Set
    End Property

    Private _contraseña As String
    Public Property Contraseña() As String
        Get
            Return _contraseña
        End Get
        Set(ByVal value As String)
            _contraseña = value
        End Set
    End Property

    Private _codigo As String
    Public Property Codigo() As String
        Get
            Return _codigo
        End Get
        Set(ByVal value As String)
            _codigo = value
        End Set
    End Property

    Private _familia As String
    Public Property familia() As String
        Get
            Return _familia
        End Get
        Set(ByVal value As String)
            _familia = value
        End Set
    End Property

    Private _intentos As Integer
    Public Property Intentos() As Integer
        Get
            Return _intentos
        End Get
        Set(ByVal value As Integer)
            _intentos = value
        End Set
    End Property

    Private _estado As Integer
    Public Property Estado() As Integer
        Get
            Return _estado
        End Get
        Set(ByVal value As Integer)
            _estado = value
        End Set
    End Property

    Private _DV As String
    Public Property DV() As String
        Get
            Return _DV
        End Get
        Set(ByVal value As String)
            _DV = value
        End Set
    End Property

#End Region
End Class
