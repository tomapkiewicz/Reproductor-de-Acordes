Public Class Alta_de_idioma
    Implements IObservador

    Dim miidiomavista As New IdiomaVista
    Dim mimenuvista As New menuVista
    Dim controles As New List(Of BLLS.Control_S)
    Dim opciones As New List(Of BLLS.Menu_S)


    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        IdiomaLbl.Text = miidiomavista.idiomaD.Traducir("idioma", Idioma)
        TituloAltaIdioma.Text = miidiomavista.idiomaD.Traducir("TituloAltaIdioma", Idioma)
        TraducirBtn.Text = miidiomavista.idiomaD.Traducir("Traducir", Idioma)
        CancelBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
    End Sub

    Private Sub CancelBtn_Click(sender As Object, e As EventArgs) Handles CancelBtn.Click
        Me.Hide()
    End Sub

    Private Sub TraducirBtn_Click(sender As Object, e As EventArgs) Handles TraducirBtn.Click
        Try
            If idiomaTxt.Text = "" Then
                MsgBox("Falta ingresar el nombre del idioma")
                Return
            End If
            Dim ididioma As Integer = miidiomavista.idiomaD.RegistrarIdioma(idiomaTxt.Text)
            For Each f As DataGridViewRow In DataGridView1.Rows
                miidiomavista.idiomaD.registrarTraduccion(f.Cells("nombre").Value, ididioma, f.Cells("Texto").Value)
            Next
            MsgBox("Alta de idioma " + idiomaTxt.Text + " exitosa")
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
     
    
    Private Sub Alta_de_idioma_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        DataGridView1.DataSource = miidiomavista.idiomaD.traerTraducciones(Singleton.Instancia.Idioma)
        DataGridView1.Columns("Idioma").Visible = False
        DataGridView1.Height = Me.Height - 50

        

    End Sub
End Class