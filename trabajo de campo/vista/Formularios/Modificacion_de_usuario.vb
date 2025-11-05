Public Class Modificacion_de_usuario
    Implements IObservador


    Dim miUsuarioVista As New UsuarioVista
    Dim miValidador As ValidadorForms
    Dim MiFamilia As New FamiliaVista
    Dim ObtenerItemFamilia As List(Of ComboboxItems)
    Dim miidiomavista As New IdiomaVista


    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Sub Actualizar()
        Me.DataGridView1.Width = 10
        Me.DataGridView1.AutoSize = True
        Dim BindingSource1 As New BindingSource
        Dim usuarios As New List(Of Object)
        usuarios = miUsuarioVista.usuarioDinamico.consultarTodos()
        If usuarios.Count = 0 Then Return
        BindingSource1.DataSource = usuarios
        DataGridView1.DataSource = BindingSource1
        Me.DataGridView1.Columns("DV").Visible = False
        Me.DataGridView1.Columns("Contraseña").Visible = False
        Me.DataGridView1.Columns("Codigo").Visible = False
        Me.DataGridView1.Columns("Intentos").Visible = False
        Me.DataGridView1.Columns("Estado").Visible = False
    End Sub

    Private Sub ABMUsuarioFrm_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        FechaNacPick.Format = DateTimePickerFormat.Custom
        FechaNacPick.CustomFormat = "dd/MM/yyyy"

        miUsuarioVista.usuarioDinamico.verificarIntegridad()
        cargarFamilias()
        Me.Actualizar()
        DataGridView1.ReadOnly = True

    End Sub

    Sub cargarFamilias()
        ObtenerItemFamilia = New List(Of ComboboxItems)
        For Each Familia As BLLS.Familia_S In MiFamilia.FamiliaD.TraerFamilias
            ObtenerItemFamilia.Add(New ComboboxItems(Familia.Nombre, Familia.Nombre))
        Next
        FamiliaCmb.DataSource = ObtenerItemFamilia
        FamiliaCmb.DisplayMember = "Texto"
        FamiliaCmb.ValueMember = "Valor"
    End Sub



    Private Sub ModifBtn_Click(sender As System.Object, e As System.EventArgs) Handles ModifBtn.Click
        Try
            miValidador = New ValidadorForms(Me)
            If miValidador.validar = False Then
                MsgBox(miValidador.Motivo)
                Return
            End If
            miUsuarioVista.usuarioEstatico.Apellido = ApellidoTxt.Text
            miUsuarioVista.usuarioEstatico.Nombre = nombreTxt.Text
            miUsuarioVista.usuarioEstatico.Usuario = UsuTxt.Text
            miUsuarioVista.usuarioEstatico.Contraseña = ContraseñaTxt.Text
            miUsuarioVista.usuarioEstatico.Mail = MailTxt.Text
            miUsuarioVista.usuarioEstatico.Fecha_nacimiento = FechaNacPick.Value
            miUsuarioVista.usuarioEstatico.familia = FamiliaCmb.SelectedItem.valor
            miUsuarioVista.usuarioDinamico.modificacion(miUsuarioVista.usuarioEstatico)
            Me.Actualizar()
            miUsuarioVista.usuarioDinamico.verificarIntegridad()
            MsgBox("Modificacion de usuario exitosa")
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Try
            If DataGridView1("Codigo", e.RowIndex).Value Is Nothing Then Return
            If e.RowIndex < 0 Then Return
            If e.RowIndex >= DataGridView1.RowCount Then Return

            miUsuarioVista.usuarioEstatico.Codigo = DataGridView1("Codigo", e.RowIndex).Value
            Codigo_Hdn.Text = DataGridView1("Codigo", e.RowIndex).Value
            nombreTxt.Text = DataGridView1("Nombre", e.RowIndex).Value
            ApellidoTxt.Text = DataGridView1("Apellido", e.RowIndex).Value
            UsuTxt.Text = DataGridView1("Usuario", e.RowIndex).Value
            ContraseñaTxt.Text = DataGridView1("Contraseña", e.RowIndex).Value
            MailTxt.Text = DataGridView1("Mail", e.RowIndex).Value
            FechaNacPick.Value = DataGridView1("Fecha_Nacimiento", e.RowIndex).Value
            FamiliaCmb.SelectedItem = FamiliaCmb.SelectedItem

        Catch ex As Exception

        End Try

    End Sub



    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir

        nombreLbl.Text = miidiomavista.idiomaD.Traducir("Nombre", Idioma)
        ApellidoLbl.Text = miidiomavista.idiomaD.Traducir("Apellido", Idioma)
        ContraseñaLbl.Text = miidiomavista.idiomaD.Traducir("Contraseña", Idioma)
        MailLbl.Text = miidiomavista.idiomaD.Traducir("Mail", Idioma)
        ModifBtn.Text = miidiomavista.idiomaD.Traducir("Modificacion", Idioma)
        Titulo.Text = miidiomavista.idiomaD.Traducir("TituloModificacionUsuario", Idioma)
        ContraseñaLbl.Text = miidiomavista.idiomaD.Traducir("Contraseña", Idioma)
        UsuLbl.Text = miidiomavista.idiomaD.Traducir("Usuario", Idioma)
        FechaNacLbl.Text = miidiomavista.idiomaD.Traducir("FechaNac", Idioma)
        FamiliaLbl.Text = miidiomavista.idiomaD.Traducir("Familia", Idioma)
        CancelarBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)

    End Sub

    Private Sub CancelarBtn_Click(sender As Object, e As EventArgs) Handles CancelarBtn.Click
        Me.Hide()
    End Sub 
     

End Class