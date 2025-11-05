Public Class Realizar_respaldo
    Implements IObservador
    Dim miidiomavista As New IdiomaVista
    Dim migestor As New GestorSeguridadVista
    Dim apppath As String
    Private Sub CancelarBtn_Click(sender As Object, e As EventArgs) Handles CancelarBtn.Click
        Me.Hide()
    End Sub

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        CancelarBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
        RespaldarBtn.Text = miidiomavista.idiomaD.Traducir("Respaldar", Idioma)
        ExaminarBtn.Text = miidiomavista.idiomaD.Traducir("Examinar", Idioma)
        TituloRespaldo.Text = miidiomavista.idiomaD.Traducir("TituloRespaldo", Idioma)
    End Sub

    Private Sub ExaminarBtn_Click(sender As Object, e As EventArgs) Handles ExaminarBtn.Click
        Dim dialog As New FolderBrowserDialog()
        dialog.RootFolder = Environment.SpecialFolder.Desktop
        dialog.SelectedPath = "C:\"
        dialog.Description = "Seleccione la ruta deseada"
        If dialog.ShowDialog() = Windows.Forms.DialogResult.OK Then apppath = dialog.SelectedPath
        RutaTxt.Text = apppath
    End Sub

    Private Sub RespaldarBtn_Click(sender As Object, e As EventArgs) Handles RespaldarBtn.Click
        Try
            If apppath = "" Then
                MsgBox("Debe seleccionar una ruta antes.")
                Return
            Else
                apppath = IIf(apppath.Last = "\", apppath, apppath + "\")
                migestor.Metodos.RealizarRespaldo(apppath + "BD.BAK")
                MsgBox("Se ha realizado el respaldo correctamente")
            End If
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub Realizar_respaldo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
         
    End Sub
End Class