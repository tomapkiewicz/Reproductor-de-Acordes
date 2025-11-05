Public Class Login
    Dim miUsuarioVista As New UsuarioVista
    Dim MiusuarioActual As Singleton = Singleton.Instancia
    Private Sub IngresarBtn_Click() Handles IngresarBtn.Click
        miUsuarioVista.usuarioEstatico.Usuario = usutxt.Text
        miUsuarioVista.usuarioEstatico.Contraseña = conttxt.Text

        MiusuarioActual.Idioma = "español"
        MiusuarioActual.UsuarioActual = miUsuarioVista.usuarioEstatico

        Dim Valido = miUsuarioVista.usuarioDinamico.ValidarUsuario(miUsuarioVista.usuarioEstatico)
        If Valido Then
            MiusuarioActual.UsuarioActual = miUsuarioVista.usuarioDinamico.TraerUsuario(usutxt.Text)
            Principal.abrir()
            Me.Hide()
        Else

            MsgBox("Credenciales Invalidas")
        End If
    End Sub

    Private Sub OnKeyDownHandler(ByVal sender As Object, ByVal e As KeyEventArgs) Handles conttxt.KeyDown, usutxt.KeyDown, IngresarBtn.KeyDown
        If (e.KeyData = Keys.Return) Then
            IngresarBtn_Click()
        End If
        If e.KeyData = Keys.Escape Then
            If (MsgBox("¿Desea salir de la aplicación?", MsgBoxStyle.OkCancel, "SALIR")) = MsgBoxResult.Ok Then Me.Close()
        End If
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim primeraVez As Boolean = False
        If My.Settings.Instancia = "" Then
            primeraVez = True
            My.Settings.Instancia = InputBox("Escriba el nombre de la instancia del servidor SQL. Ejemplo: PC-01\SQL_Casa", My.Settings.Instancia, "Server/Instancia")
        End If
        Dim usuario As New UsuarioVista
        Dim HayConexion As Boolean = usuario.usuarioDinamico.PruebaConexion(My.Settings.Instancia)
         If HayConexion = False Then
            My.Settings.Instancia = ""
            MsgBox("Conexión fallida. Verifique el nombre de la instancia e intente nuevamente", MsgBoxStyle.Critical, "Error de conexión")
            Login_Load(sender, e)
        Else

        End If


        '' INGRESO AUTOMATICO
        miUsuarioVista.usuarioEstatico.Usuario = "tom"
        miUsuarioVista.usuarioEstatico.Contraseña = "condor"
        usutxt.Text = miUsuarioVista.usuarioEstatico.Usuario

        MiusuarioActual.Idioma = "español"
        MiusuarioActual.UsuarioActual = miUsuarioVista.usuarioEstatico

        Dim Valido = miUsuarioVista.usuarioDinamico.ValidarUsuario(miUsuarioVista.usuarioEstatico)
        If Valido Then
            MiusuarioActual.UsuarioActual = miUsuarioVista.usuarioDinamico.TraerUsuario(usutxt.Text)

            Principal.abrir()
            Me.Hide()
        Else

            MsgBox("Credenciales Invalidas")
        End If
        '' FIN DE INGRESO AUTOMATICO
    End Sub

    Private Sub RegistrarseBtn_Click(sender As Object, e As EventArgs) Handles RegistrarseBtn.Click
        Alta_de_usuario.Show()
    End Sub



 
End Class