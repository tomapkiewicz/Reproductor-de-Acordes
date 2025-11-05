Public Class Salir
    Implements IObservador
    Dim miidiomavista As New IdiomaVista

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub

    Private Sub OkBtn_Click(sender As Object, e As EventArgs) Handles OkBtn.Click
        Application.Exit()
    End Sub

    Private Sub CancelBtn_Click(sender As Object, e As EventArgs) Handles CancelBtn.Click
        Principal.Show()
        Me.Hide()
    End Sub

    Private Sub Salir_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        TituloSalir.Text = miidiomavista.idiomaD.Traducir("TituloSalir", Singleton.Instancia.Idioma)
        CancelBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Singleton.Instancia.Idioma)
    End Sub
End Class