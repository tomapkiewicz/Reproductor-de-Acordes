Public Class Cambiar_contraseña
    Implements IObservador

    Dim miidiomavista As New IdiomaVista
    Dim miusuario As New UsuarioVista
    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        Titulo.Text = miidiomavista.idiomaD.Traducir("TituloCambiarContraseña", Idioma)
        NuevaContraseña.Text = miidiomavista.idiomaD.Traducir("ContraseñaNueva", Idioma)
        RepeticionContraseña.Text = miidiomavista.idiomaD.Traducir("ContraseñaRepetida", Idioma)
        Cancel.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
    End Sub

    Private Sub Cambiar_contraseña_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Cancel_Click(sender As Object, e As EventArgs) Handles Cancel.Click
        Me.Hide()
    End Sub

    Private Sub Ok_Click(sender As Object, e As EventArgs) Handles Ok.Click

        Try

            If NuevaTxt.Text = RepeticionTxt.Text Then

                miusuario.usuarioEstatico = Singleton.Instancia.UsuarioActual
                miusuario.usuarioEstatico.Contraseña = NuevaTxt.Text

                miusuario.usuarioDinamico.CambiarContraseña(miusuario.usuarioEstatico)
                MsgBox("La contraseña se ha cambiado correctamente")
            Else
                MsgBox("Las contraseñas deben ser identicas")
            End If
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try


    End Sub
End Class