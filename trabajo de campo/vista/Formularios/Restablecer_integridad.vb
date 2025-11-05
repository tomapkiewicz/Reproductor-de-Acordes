Public Class Restablecer_integridad
    Implements IObservador

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        Dim miidiomavista As New IdiomaVista
        TituloRestablecerIntegridad.Text = miidiomavista.idiomaD.Traducir("TituloRestablecerIntegridad", Idioma)
    End Sub
    Private Sub Restablecer_integridad_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


    Private Sub OK_Click(sender As Object, e As EventArgs) Handles OkBtn.Click
        Dim usu As New UsuarioVista
        usu.usuarioDinamico.CorregirDigitoVerificador()
    End Sub
    Private Sub Cancel_Click(sender As Object, e As EventArgs) Handles CancelBtn.Click
        Me.Close()
    End Sub
End Class