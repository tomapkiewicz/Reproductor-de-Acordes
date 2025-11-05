Public Class Ver_ayuda
    Implements IObservador
    Dim miidiomavista As New IdiomaVista

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub

    
    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        Titulo.Text = miidiomavista.idiomaD.Traducir("TituloVerAyuda", Idioma)
        Cuerpo.Text = miidiomavista.idiomaD.Traducir("CuerpoVerAyuda", Idioma)
    End Sub
      
End Class