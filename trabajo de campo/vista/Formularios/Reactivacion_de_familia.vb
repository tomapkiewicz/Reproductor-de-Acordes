Public Class Reactivacion_de_familia
    Implements IObservador
    Dim miidiomavista As New IdiomaVista
    Dim mifamiliavista As New FamiliaVista
    Dim familias As List(Of BLLS.Familia_S)


    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Private Sub ReactivarBtn_Click(sender As Object, e As EventArgs) Handles ReactivarBtn.Click
        Try
            If FamiliaCmb.SelectedItem.nombre = "" Then
                MsgBox("Falta ingresar el nombre de la familia")
                Return
            End If

            mifamiliavista.FamiliaD.ReactivarFamilia(FamiliaCmb.SelectedItem.nombre)
            MsgBox("Reactivación de familia " + FamiliaCmb.SelectedItem.nombre + " exitosa")

        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        TituloReactivacionFamilia.Text = miidiomavista.idiomaD.Traducir("TituloReactivacionFamilia", Idioma)
        ReactivarBtn.Text = miidiomavista.idiomaD.Traducir("Reactivar", Idioma)
        CancelarBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
    End Sub

    Private Sub CancelarBtn_Click(sender As Object, e As EventArgs) Handles CancelarBtn.Click
        Me.Hide()
    End Sub
    Private Sub Reactivacion_de_familia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
         
        familias = mifamiliavista.FamiliaD.TraerFamiliasDesactivadas()
        FamiliaCmb.DataSource = familias
        FamiliaCmb.DisplayMember = "Nombre"
        FamiliaCmb.ValueMember = "Nombre"
    End Sub
End Class