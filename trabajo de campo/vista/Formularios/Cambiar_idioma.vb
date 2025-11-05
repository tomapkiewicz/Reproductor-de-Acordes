Public Class Cambiar_idioma
    Implements IObservador

    Dim MiIdioma As New IdiomaVista
    Dim misingleton As Singleton = Singleton.Instancia

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Sub cargarIdiomas()
        For Each idioma As BLLS.Idioma_S In MiIdioma.idiomaD.TraerIdiomas
            ComboBox1.Items.Add(idioma.Nombre)
        Next
    End Sub

    Private Sub Cambiar_idioma_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        Me.Hide()
    End Sub
    Private Sub Cambiar_Idioma_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.cargarIdiomas()
    End Sub

    Private Sub AceptarBtn_Click(sender As Object, e As EventArgs) Handles AceptarBtn.Click
        Try
            If ComboBox1.SelectedItem Is Nothing Then
                MsgBox("Falta seleccionar un idioma a cambiar")
                Return
            End If
            misingleton.Idioma = ComboBox1.SelectedItem
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        CancelBtn.Text = MiIdioma.idiomaD.Traducir("Cancelar", misingleton.Idioma)
        Titulo.Text = MiIdioma.idiomaD.Traducir("TituloCambiarIdioma", misingleton.Idioma)
    End Sub

    Private Sub CancelBtn_Click(sender As Object, e As EventArgs) Handles CancelBtn.Click
        Me.Hide()
    End Sub
End Class