Public Class Singleton
    Implements IObservable

    Sub New()
        Idioma = "Español"
        UsuarioActual = New BLLS.Usuario_S
        UsuarioActual.Usuario = "tom"
        UsuarioActual.familia = "admin"
    End Sub

    Private _idioma As String
    Public Property Idioma() As String
        Get
            Return _idioma
        End Get
        Set(value As String)
            _idioma = value
            notificar()
        End Set
    End Property

    Private _usuarioActual As BLLS.Usuario_S
    Public Property UsuarioActual() As BLLS.Usuario_S
        Get
            Return _usuarioActual
        End Get
        Set(ByVal value As BLLS.Usuario_S)
            _usuarioActual = value
        End Set
    End Property

    Private Shared _instancia As New Singleton
    Public Shared ReadOnly Property Instancia As Singleton
        Get
            If _instancia Is Nothing Then
                _instancia = New Singleton()
            End If

            Return _instancia
        End Get
    End Property

    Private _Observadores As New List(Of IObservador)
    Public Property Observadores() As List(Of IObservador)
        Get
            Return _Observadores
        End Get
        Set(ByVal value As List(Of IObservador))
            _Observadores = value
        End Set
    End Property

    Sub notificar() Implements IObservable.notificar
        For Each observador As IObservador In Observadores
            observador.Traducir(Me.Idioma)
        Next
    End Sub

    Public ReadOnly Property Fuente() As Font
        Get
            Return New Font("Microsoft Sans Serif", 12, FontStyle.Bold)
        End Get
    End Property

End Class
