Imports System.Reflection
Public Class UsuarioVista
    Public usuarioEstatico As New BLLS.Usuario_S
    Public usuarioDinamico As New BLLD.Usuario_D
    Public MiusuarioActual As Singleton
    Sub New()
        usuarioEstatico = New BLLS.Usuario_S
        usuarioDinamico = New BLLD.Usuario_D
        MiusuarioActual = Singleton.Instancia
    End Sub

End Class
