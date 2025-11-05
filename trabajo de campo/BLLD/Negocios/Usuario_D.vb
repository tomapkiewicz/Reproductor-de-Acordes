Public Class Usuario_D
    Implements DAL.Iabmc


    Dim MiUsuarioDatos As New DAL.UsuarioDatos
     

    Public Sub baja(queObjeto As Object) Implements DAL.Iabmc.baja
        MiUsuarioDatos.baja(queObjeto)
    End Sub
    Public Sub Reactivar(Queusuario As BLLS.Usuario_S)
        MiUsuarioDatos.Reactivar(Queusuario)
    End Sub
    Public Sub CambiarContraseña(Queusuario As BLLS.Usuario_S)
        MiUsuarioDatos.CambiarContraseña(Queusuario)
    End Sub

    Public Function consultarTodos() As List(Of Object) Implements DAL.Iabmc.consultarTodos
        Return MiUsuarioDatos.ConsultarTodos
    End Function

    Public Function consultarDesactivados() As List(Of BLLS.Usuario_S)
        Return MiUsuarioDatos.ConsultarDesactivados
    End Function


    Public Sub modificacion(queObjeto As Object) Implements DAL.Iabmc.modificacion
        MiUsuarioDatos.modificacion(queObjeto)
    End Sub

    Public Function ValidarUsuario(queObjeto As Object) As Boolean
        Return MiUsuarioDatos.ValidarUsuario(queObjeto)
    End Function

    Public Function verificarIntegridad()
        Return MiUsuarioDatos.VerificarIntegridad()
    End Function

    Public Sub CorregirDigitoVerificador()
        MiUsuarioDatos.CorregirDigitoVerificador()
    End Sub

    Sub CargarPatentes(queusuario As BLLS.Usuario_S)
        MiUsuarioDatos.CargarPatentes(queusuario)
    End Sub

    Function PruebaConexion(QueServidor As String) As Boolean
        Return MiUsuarioDatos.PruebaConexion(QueServidor)
    End Function

    Public Function alta(queObjeto As Object) As Boolean Implements DAL.Iabmc.alta
        Return MiUsuarioDatos.alta(queObjeto)
    End Function

    Public Function TraerUsuario(queUsuario As String) As BLLS.Usuario_S
        Return MiUsuarioDatos.TraerUsuario(queUsuario)
    End Function
End Class
