Public Class Modificacion_de_idioma
    Implements IObservador
    Dim miidiomavista As New IdiomaVista
    Private Sub CancelBtn_Click(sender As Object, e As EventArgs) Handles CancelBtn.Click
        Me.Hide()
    End Sub

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        IdiomaLbl.Text = miidiomavista.idiomaD.Traducir("Idioma", Idioma)
        ControlLbl.Text = miidiomavista.idiomaD.Traducir("Control", Idioma)
        TextoLbl.Text = miidiomavista.idiomaD.Traducir("Texto", Idioma)
        TituloLbl.Text = miidiomavista.idiomaD.Traducir("TituloModificacionIdioma", Idioma)
        ModifBtn.Text = miidiomavista.idiomaD.Traducir("Modificacion", Idioma)
        CancelBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
    End Sub

    Private Sub Modificacion_de_idioma_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        idiomasCmb.DataSource = miidiomavista.idiomaD.TraerIdiomas
        idiomasCmb.ValueMember = "Nombre"
        Grilla.DataSource = miidiomavista.idiomaD.traerTraducciones(Singleton.Instancia.Idioma)
        Me.Grilla.Columns("Idioma").Visible = False
    End Sub

    Private Sub Grilla_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grilla.CellClick
        If Grilla("Nombre", e.RowIndex).Value Is Nothing Then Return
        ControlTxt.Text = Grilla("Nombre", e.RowIndex).Value
        TextoTxt.Text = Grilla("Texto", e.RowIndex).Value
    End Sub

    Private Sub ModifBtn_Click(sender As Object, e As EventArgs) Handles ModifBtn.Click
        Try
            miidiomavista.idiomaD.modificarTraduccion(idiomasCmb.SelectedValue, ControlTxt.Text, TextoTxt.Text)
            MsgBox("Traduccion modificada")
            Actualizar()
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub idiomasCmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles idiomasCmb.SelectedIndexChanged
        If idiomasCmb.ValueMember <> "Nombre" Then Return
        Actualizar()
    End Sub

    Sub Actualizar()
       
        Dim BindingSource1 As New BindingSource
        Dim usuarios As New List(Of Object)
        BindingSource1.DataSource = miidiomavista.idiomaD.traerTraducciones(idiomasCmb.SelectedValue)
        Grilla.DataSource = BindingSource1
        Me.Grilla.Columns("Idioma").Visible = False
    End Sub
End Class