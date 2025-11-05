Public Class Baja_de_idioma
    Implements IObservador
    Dim miidiomavista As New IdiomaVista

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Private Sub CancelBtn_Click(sender As Object, e As EventArgs) Handles CancelBtn.Click
        Me.Hide()
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        TituloBajaIdioma.Text = miidiomavista.idiomaD.Traducir("TituloBajaIdioma", Idioma)
        BajaBtn.Text = miidiomavista.idiomaD.Traducir("Baja", Idioma)
        CancelBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
        IdiomaLbl.Text = miidiomavista.idiomaD.Traducir("Idioma", Idioma)
    End Sub


    Private Sub Baja_de_idioma_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        idiomasCmb.DataSource = miidiomavista.idiomaD.TraerIdiomas
        idiomasCmb.ValueMember = "Id"
        idiomasCmb.DisplayMember = "Nombre"
    End Sub

    Private Sub BajaBtn_Click(sender As Object, e As EventArgs) Handles BajaBtn.Click
        Try
            If idiomasCmb.SelectedIndex = -1 Then
                MsgBox("Falta seleccionar un idioma a dar de baja")
                Return
            End If

            miidiomavista.idiomaD.BorrarIdioma(idiomasCmb.SelectedValue)
            MsgBox("Baja del idioma exitosa")
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub
End Class