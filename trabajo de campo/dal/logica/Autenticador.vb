Imports System.Data.SqlClient
Public Class Autenticador
    Dim miEncriptador As New Encriptador
    Dim miComando As New DAL_S.Comando
    Dim mitabla As New DataTable
    Dim parametros As New List(Of SqlParameter)

    Private _validez As Boolean = False
    Public Property Validez() As Boolean
        Get
            Return _validez
        End Get
        Set(ByVal value As Boolean)
            _validez = value
        End Set
    End Property

    Private _usuario As BLLS.Usuario_S
    Public Property Usuario() As BLLS.Usuario_S
        Get
            Return _usuario
        End Get
        Set(ByVal value As BLLS.Usuario_S)
            Try
                _usuario = CType(value, BLLS.Usuario_S)
            Catch ex As NullReferenceException

            End Try
            _usuario = value
        End Set
    End Property

    Sub New(queUsuario As BLLS.Usuario_S)
        Usuario = queUsuario
    End Sub

    Function validarUsuario(queUsuario As BLLS.Usuario_S) As Boolean
        Usuario = CType(queUsuario, BLLS.Usuario_S)
        Return validarUsuario()
    End Function

    Function validarUsuario() As Boolean
        parametros.Clear()
        parametros.Add(New SqlParameter("usuario", Usuario.Usuario))
        mitabla = miComando.EjecutarSP("Usuario_selectAll", parametros)
        If mitabla.Rows.Count = 0 Then Return False

        Dim FamiliaBD As String = mitabla(0)("Familia")
        Usuario.familia = FamiliaBD

        Dim ContraseñaBD As String = mitabla(0)("contraseña")

        Dim intentos = mitabla(0)("intentos")
        Dim Estado = mitabla(0)("estado")

        If Estado = 2 Then Return False
        Dim ContraseñaEncriptada = miEncriptador.Encriptar(Usuario.Contraseña)
        If ContraseñaBD = ContraseñaEncriptada Then
            _validez = True

       
        End If
       
        intentos = IIf(Validez, 0, intentos + 1)

        parametros.Clear()
        parametros.Add(New SqlParameter("intentos", intentos))
        parametros.Add(New SqlParameter("usuario", Usuario.Usuario))
        miComando.EjecutarSP("Usuario_Intento_Login", parametros)

        If intentos > 3 Then
            MsgBox("Su cuenta se encuentra suspendida por demasiados intentos fallidos. Para reactivar acceda al menú de opciones")

            parametros.Clear()
            parametros.Add(New SqlParameter("usuario", Usuario.Usuario))
            miComando.EjecutarSP("Usuario_Deshabilitar", parametros)
        End If
        Return Validez
    End Function

End Class
