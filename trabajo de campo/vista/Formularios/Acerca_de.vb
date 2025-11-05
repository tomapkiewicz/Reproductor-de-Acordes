Public Class Acerca_de
    Implements IObservador
    Dim miidiomavista As New IdiomaVista

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        Titulo.Text = miidiomavista.idiomaD.Traducir("TituloAcercaDe", Idioma)
        Cuerpo.Text = miidiomavista.idiomaD.Traducir("CuerpoAcercaDe", Idioma)
    End Sub
       
    Private Sub Acerca_de_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class