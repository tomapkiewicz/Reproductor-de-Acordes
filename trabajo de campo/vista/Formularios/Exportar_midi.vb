Imports Toub.Sound.Midi
Public Class Exportar_midi
    Implements IObservador
    Dim miidiomavista As New IdiomaVista
    Dim cancion As CancionVista = CancionVista.Instancia
    Dim apppath As String
    Dim aux = -2
    Dim cancionSeleccionada As String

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
        ExportarBtn.Text = miidiomavista.idiomaD.Traducir("TituloExportar", Idioma)
        ExaminarBtn.Text = miidiomavista.idiomaD.Traducir("Examinar", Idioma)
        TituloExportar.Text = miidiomavista.idiomaD.Traducir("TituloExportar", Idioma)
    End Sub

    Private Sub ExaminarBtn_Click(sender As Object, e As EventArgs) Handles ExaminarBtn.Click
        Dim dialog As New FolderBrowserDialog()
        dialog.RootFolder = Environment.SpecialFolder.Desktop
        dialog.SelectedPath = "C:\"
        dialog.Description = "Seleccione la ruta deseada"
        If dialog.ShowDialog() = Windows.Forms.DialogResult.OK Then apppath = dialog.SelectedPath
        RutaTxt.Text = apppath
        My.Settings.RutaExportar = apppath
    End Sub

    Private Sub ExportarBtn_Click(sender As Object, e As EventArgs) Handles ExportarBtn.Click
        Try
            If apppath = "" Then
                MsgBox("Debe seleccionar una ruta antes.")
                Return
            Else
                apppath = IIf(apppath.Last = "\", apppath, apppath + "\")



                CancionVista.Instancia.ExportarMidi(apppath + CancionVista.Instancia.Cancion_S.NombreAutor + ".Mid")


                MsgBox("Se ha exportado correctamente")
            End If
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub


    Private Sub Exportar_midi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RutaTxt.Text = My.Settings.RutaExportar
        apppath = RutaTxt.Text
        actualizarCancionesCombo()
    End Sub
    Sub actualizarCancionesCombo()
        Dim BindingSource1 As New BindingSource
        BindingSource1.DataSource = cancion.cancion_D.TraerCanciones(Singleton.Instancia.UsuarioActual)
        CancionesCmb.DataSource = BindingSource1
        CancionesCmb.DisplayMember = "NombreAutor"
    End Sub
    Private Sub CancionesCmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CancionesCmb.SelectedIndexChanged
        If aux < 0 Then
            aux += 1
            Return
        End If
        Try

            If CancionesCmb.SelectedValue IsNot Nothing Then cancionseleccionada = CancionesCmb.SelectedValue.nombre

            cargarCanciondeCombo()
            cancion.LlenarCancion(cancion.Cancion_S)

        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub
    Sub cargarCanciondeCombo()
        If CancionesCmb.SelectedIndex = -1 Then Return
        Dim bs As BindingSource = CancionesCmb.DataSource
        Dim canciones As List(Of BLLS.Cancion_S) = bs.DataSource
        CancionesCmb.SelectedItem = canciones.Find(Function(Y) Y.Nombre = cancionseleccionada)
        cancion.Cancion_S = canciones(CancionesCmb.SelectedIndex)
    End Sub
End Class