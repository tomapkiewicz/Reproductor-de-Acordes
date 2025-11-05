Public Class Alta_de_usuario
    Implements IObservador


    Dim miUsuarioVista As New UsuarioVista
    Dim miValidador As ValidadorForms
    Dim MiFamilia As New FamiliaVista
    Dim ObtenerItemFamilia As List(Of ComboboxItems)
    Dim miidiomavista As New IdiomaVista

    Private Sub ABMUsuarioFrm_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        FechaNacPick.Format = DateTimePickerFormat.Custom
        FechaNacPick.CustomFormat = "dd/MM/yyyy"

        miUsuarioVista.usuarioDinamico.verificarIntegridad()
        cargarFamilias()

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



    Function validarFormulario() As Boolean
        miValidador = New ValidadorForms(Me)
        Return miValidador.validar()
    End Function

    Private Sub AltaBtn_Click(sender As System.Object, e As System.EventArgs) Handles AltaBtn.Click
        Try
            If validarFormulario() = False Then
                MsgBox(miValidador.Motivo)
                Return
            End If

            miUsuarioVista.usuarioEstatico.Apellido = ApellidoTxt.Text
            miUsuarioVista.usuarioEstatico.Nombre = nombreTxt.Text
            miUsuarioVista.usuarioEstatico.Usuario = UsuTxt.Text
            miUsuarioVista.usuarioEstatico.Contraseña = ContraseñaTxt.Text
            miUsuarioVista.usuarioEstatico.Mail = MailTxt.Text
            miUsuarioVista.usuarioEstatico.Fecha_nacimiento = CDate(FechaNacPick.Value.Date).ToString
            miUsuarioVista.usuarioEstatico.familia = FamiliaCmb.SelectedItem.valor

            Dim exito As Boolean = miUsuarioVista.usuarioDinamico.alta(miUsuarioVista.usuarioEstatico)

            miUsuarioVista.usuarioDinamico.verificarIntegridad()
            If exito Then
                MsgBox("Alta de usuario " + UsuTxt.Text + " exitosa")
            Else
                MsgBox("Alta de usuario fallida. Verifique los datos, por favor", MsgBoxStyle.Critical, "Alta fallida")
            End If

        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub






    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir

        nombreLbl.Text = miidiomavista.idiomaD.Traducir("Nombre", Idioma)
        ApellidoLbl.Text = miidiomavista.idiomaD.Traducir("Apellido", Idioma)
        ContraseñaLbl.Text = miidiomavista.idiomaD.Traducir("Contraseña", Idioma)
        MailLbl.Text = miidiomavista.idiomaD.Traducir("Mail", Idioma)
        AltaBtn.Text = miidiomavista.idiomaD.Traducir("Alta", Idioma)
        TituloAltaUsuario.Text = miidiomavista.idiomaD.Traducir("TituloAltaUsuario", Idioma)
        ContraseñaLbl.Text = miidiomavista.idiomaD.Traducir("Contraseña", Idioma)
        UsuLbl.Text = miidiomavista.idiomaD.Traducir("Usuario", Idioma)
        FechaNacLbl.Text = miidiomavista.idiomaD.Traducir("FechaNac", Idioma)
        FamiliaLbl.Text = miidiomavista.idiomaD.Traducir("Familia", Idioma)
        CancelarBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
    End Sub

    Private Sub CancelarBtn_Click(sender As Object, e As EventArgs) Handles CancelarBtn.Click
        Me.Hide()
    End Sub

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
End Class