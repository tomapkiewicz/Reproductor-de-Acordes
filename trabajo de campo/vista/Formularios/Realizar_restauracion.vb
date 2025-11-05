Public Class Realizar_restauracion
    Implements IObservador

    Dim miidiomavista As New IdiomaVista
    Dim miGestor As New GestorSeguridadVista
  
    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub

    Private Sub ExaminarBtn_click(sender As Object, e As EventArgs) Handles ExaminarBackupBtn.Click
        Dim dialog As New FolderBrowserDialog()
        dialog.RootFolder = Environment.SpecialFolder.Desktop
        dialog.SelectedPath = "C:\"
        dialog.Description = "Seleccione la carpeta donde se ubica el backup"
        If dialog.ShowDialog() = Windows.Forms.DialogResult.OK Then RutaBackupTxt.Text = dialog.SelectedPath
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        CancelarBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
        RestaurarBtn.Text = miidiomavista.idiomaD.Traducir("Restaurar", Idioma)
        ExaminarBackupBtn.Text = miidiomavista.idiomaD.Traducir("Examinar", Idioma)
        TituloRestauracion.Text = miidiomavista.idiomaD.Traducir("TituloRestauracion", Idioma)
        MdfLbl.Text = miidiomavista.idiomaD.Traducir("MdfRestauracion", Idioma)
        RutaRestoreLbl.Text = miidiomavista.idiomaD.Traducir("BackupRestauracion", Idioma)
    End Sub

    Private Sub RestaurarBtn_Click(sender As Object, e As EventArgs) Handles RestaurarBtn.Click
        Try
            If RutaBackupTxt.Text = "" Then
                MsgBox("Debe seleccionar una ruta antes.")
                Return
            Else
                RutaBackupTxt.Text = IIf(RutaBackupTxt.Text.Last = "\", RutaBackupTxt.Text, RutaBackupTxt.Text + "\")
                RutaMdfTxt.Text = IIf(RutaMdfTxt.Text.Last = "\", RutaMdfTxt.Text, RutaMdfTxt.Text + "\")
                Try
                    miGestor.Metodos.RealizarRestauracion(RutaBackupTxt.Text + "BD.BAK", RutaMdfTxt.Text)
                    MsgBox("Se ha realizado la restauracion correctamente")
                Catch ex As Exception
                    ErrorFrm.mostrar(ex.Message)
                End Try
            End If
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub CancelarBtn_Click(sender As Object, e As EventArgs) Handles CancelarBtn.Click
        Me.Hide()
    End Sub

    Private Sub MDFBtn_Click(sender As Object, e As EventArgs) Handles MdfBtn.Click
        Dim dialog As New FolderBrowserDialog()
        dialog.RootFolder = Environment.SpecialFolder.Desktop
        dialog.SelectedPath = "C:\"
        dialog.Description = "Ubique el archivo .MDF"
        If dialog.ShowDialog() = Windows.Forms.DialogResult.OK Then RutaMdfTxt.Text = dialog.SelectedPath

    End Sub

    Private Sub Realizar_restauracion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RutaBackupTxt.Text = My.Settings.RutaBackup
        RutaMdfTxt.Text = My.Settings.RutaMdf
    End Sub
End Class