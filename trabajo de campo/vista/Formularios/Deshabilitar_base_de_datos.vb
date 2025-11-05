Public Class Deshabilitar_base_de_datos
    Implements IObservador
        Dim miidiomavista As New IdiomaVista
        Dim migestor As New GestorBDVista
        Public Sub abrir() Implements IObservador.abrir
            Me.Show()
            Singleton.Instancia.Observadores.Add(Me)
            Me.Traducir(Singleton.Instancia.Idioma)
    End Sub

    Private Sub OkBtn_Click(sender As Object, e As EventArgs) Handles BtnOk.Click
        Try
            migestor.Metodos.DeshabilitarBD()
            MsgBox("La base de datos fue deshabilitada correctamente")
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try

    End Sub

    Private Sub CancelBtn_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        Principal.Show()
        Me.Hide()
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        Titulo.Text = miidiomavista.idiomaD.Traducir("TituloDeshabilitarBD", Singleton.Instancia.Idioma)
        BtnCancel.Text = miidiomavista.idiomaD.Traducir("Cancelar", Singleton.Instancia.Idioma)
    End Sub

End Class

      