Imports System.Text.RegularExpressions
Public Class Ver_bitacora
    Implements IObservador
    Dim miidiomavista As New IdiomaVista
    Dim mibitacoravista As New BitacoraVista

    Dim bitacora As New BLLS.Bitacora_S()
    Dim bitacoras As New List(Of BLLS.Bitacora_S)
    Dim BindingSource1 As New BindingSource

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        TituloBitacoraLbl.Text = miidiomavista.idiomaD.Traducir("TituloBitacora", Idioma)
        RefinarPorLbl.Text = miidiomavista.idiomaD.Traducir("RefinarPorBitacora", Idioma)
        UsuarioLbl.Text = miidiomavista.idiomaD.Traducir("UsuarioBitacora", Idioma)
        AccionLbl.Text = miidiomavista.idiomaD.Traducir("AccionBitacora", Idioma)
        FechaAccionLbl.Text = miidiomavista.idiomaD.Traducir("FechaAccionBitacora", Idioma)
        DesdeLbl.Text = miidiomavista.idiomaD.Traducir("DesdeBitacora", Idioma)
        HastaLbl.Text = miidiomavista.idiomaD.Traducir("HastaBitacora", Idioma)

    End Sub

    Private Sub Ver_bitacora_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        bitacora.usuario = ""
        bitacora.FechaDesde = "01-01-1900"
        bitacora.FechaHasta = Now
        bitacora.Accion = ""

        DesdeDate.Format = DateTimePickerFormat.Custom
        DesdeDate.CustomFormat = "dd/MM/yyyy"
        HastaDate.Format = DateTimePickerFormat.Custom
        HastaDate.CustomFormat = "dd/MM/yyyy"

        Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells


        bitacoras = mibitacoravista.Bitacora_D.verHistorial
        If bitacoras.Count = 0 Then Return
        BindingSource1.DataSource = bitacoras
        DataGridView1.DataSource = bitacoras
        Me.DataGridView1.Columns("Idtabla").Visible = False
        Me.DataGridView1.Columns("idUsuario").Visible = False
        Me.DataGridView1.Columns("ValorNuevo").Visible = False
        Me.DataGridView1.Columns("Fechadesde").Visible = False
        Me.DataGridView1.Columns("FechaHasta").Visible = False
    End Sub

    Private Sub DataGridView1_Click(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Try
            If e.RowIndex < 0 Then Return
            If e.RowIndex >= DataGridView1.RowCount Then Return
            DetalleTxt.Text = DataGridView1("ValorNuevo", e.RowIndex).Value.ToString
        Catch ex As Exception
        End Try
    End Sub


    Private Sub UsuTxt_TextChanged(sender As Object, e As EventArgs) Handles UsuTxt.TextChanged
        bitacora.usuario = UsuTxt.Text
        Buscar()
    End Sub

    Sub Buscar()
        Dim bitacoras As New List(Of BLLS.Bitacora_S)
        Dim BindingSource1 As New BindingSource

        bitacoras = mibitacoravista.Bitacora_D.verHistorial(bitacora)

        BindingSource1.DataSource = bitacoras
        DataGridView1.DataSource = BindingSource1
    End Sub

    Private Sub AccionTxt_TextChanged(sender As Object, e As EventArgs) Handles AccionTxt.TextChanged
        bitacora.Accion = AccionTxt.Text
        Buscar()
    End Sub

    Private Sub DesdeDate_ValueChanged(sender As Object, e As EventArgs) Handles DesdeDate.ValueChanged
        bitacora.FechaDesde = DesdeDate.Value
        Buscar()
    End Sub

    Private Sub HastaDate_ValueChanged(sender As Object, e As EventArgs) Handles HastaDate.ValueChanged
        bitacora.FechaHasta = HastaDate.Value
        Buscar()
    End Sub
End Class