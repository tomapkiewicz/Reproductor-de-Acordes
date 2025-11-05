Public Class Bitacora_S
#Region "Constructores"
    Sub New()

    End Sub
    Sub New(queusu As String, queaccion As String, quetabla As String, quefecha As Date, quevalorNuevo As String)
        usuario = queusu
        Accion = queaccion
        Tabla = quetabla
        FechaAccion = quefecha
        ValorNuevo = quevalorNuevo
    End Sub

#End Region
#Region "Propiedades"

    Private _idUsuario As Integer
    Public Property IdUsuario() As Integer
        Get
            Return _idUsuario
        End Get
        Set(ByVal value As Integer)
            _idUsuario = value
        End Set
    End Property

    Private _usuario As String
    Public Property usuario() As String
        Get
            Return _usuario
        End Get
        Set(ByVal value As String)
            _usuario = value
        End Set
    End Property


    Private _idtabla As Integer
    Public Property idTabla() As Integer
        Get
            Return _idtabla
        End Get
        Set(ByVal value As Integer)
            _idtabla = value
        End Set
    End Property

    Private _tabla As String
    Public Property Tabla() As String
        Get
            Return _tabla
        End Get
        Set(ByVal value As String)
            _tabla = value
        End Set
    End Property


    Private _accion As String
    Public Property Accion() As String
        Get
            Return _accion
        End Get
        Set(ByVal value As String)
            _accion = value
        End Set
    End Property

    Private _fechaAccion As Date
    Public Property FechaAccion() As Date
        Get
            Return _fechaAccion
        End Get
        Set(ByVal value As Date)
            _fechaAccion = value
        End Set
    End Property

    Private _fechaDesde As Date
    Public Property FechaDesde() As Date
        Get
            Return _fechaDesde
        End Get
        Set(ByVal value As Date)
            _fechaDesde = value
        End Set
    End Property

    Private _fechaHasta As Date
    Public Property FechaHasta() As Date
        Get
            Return _fechaHasta
        End Get
        Set(ByVal value As Date)
            _fechaHasta = value
        End Set
    End Property

    Private _valorNuevo As String
    Public Property ValorNuevo() As String
        Get
            Return _valorNuevo
        End Get
        Set(ByVal value As String)
            _valorNuevo = value
        End Set
    End Property
#End Region
End Class
