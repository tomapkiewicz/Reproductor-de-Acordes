Public Class Asignar_Instrumento
    Implements IObservador
    Dim WithEvents cancion As CancionVista = CancionVista.Instancia
    Dim miidiomavista As New IdiomaVista
    
    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        TituloAcordesLbl.Text = miidiomavista.idiomaD.Traducir("Acordes", Idioma)
        TituloBajoLbl.Text = miidiomavista.idiomaD.Traducir("Bajo", Idioma)
    End Sub

    Private Sub Asignar_Instrumentos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AcordesSelector.ProgramNumber = cancion.Cancion_S.InstrumentoAcordes
        BajoSelector.ProgramNumber = cancion.Cancion_S.InstrumentoBajo
    End Sub



    Private Sub OkBtn_Click(sender As Object, e As EventArgs) Handles OkBtn.Click
        If cancion.Cancion_S.Nombre IsNot Nothing Then
            cancion.Cancion_S.InstrumentoAcordes = AcordesSelector.ProgramNumber
            cancion.Cancion_S.InstrumentoBajo = BajoSelector.ProgramNumber
            cancion.cancion_D.GuardarCancion(cancion.Cancion_S)
        End If
        Me.Hide()
    End Sub
 
End Class