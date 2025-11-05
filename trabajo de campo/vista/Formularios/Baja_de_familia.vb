Public Class Baja_de_familia
    Implements IObservador
    Dim miidiomavista As New IdiomaVista
    Dim mifamiliavista As New FamiliaVista
    Dim familias As List(Of BLLS.Familia_S)

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Private Sub Baja_de_familia_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        familias = mifamiliavista.FamiliaD.TraerFamilias()
        FamiliaCmb.DataSource = familias
        FamiliaCmb.DisplayMember = "Nombre"
        FamiliaCmb.ValueMember = "Nombre"
    End Sub

    Private Sub BajaBtn_Click(sender As Object, e As EventArgs) Handles BajaBtn.Click
        Try
            If FamiliaCmb.SelectedItem.nombre = "" Then
                MsgBox("Falta ingresar el nombre de la familia")
                Return
            End If

            mifamiliavista.FamiliaD.BajaFamilia(FamiliaCmb.SelectedItem.nombre)
            MsgBox("Baja de familia " + FamiliaCmb.SelectedItem.nombre + " exitosa")

        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        TituloBajaFamilia.Text = miidiomavista.idiomaD.Traducir("TituloBajaFamilia", Idioma)
        BajaBtn.Text = miidiomavista.idiomaD.Traducir("Baja", Idioma)
        CancelarBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
    End Sub

    Private Sub CancelarBtn_Click(sender As Object, e As EventArgs) Handles CancelarBtn.Click
        Me.Hide()
    End Sub
End Class