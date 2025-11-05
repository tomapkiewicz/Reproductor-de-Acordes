Public Class Modificacion_de_familia
    Implements IObservador
    Dim miidiomavista As New IdiomaVista
    Dim miFamPatComposite As FamPatComposite
    Dim miusuariovista As New UsuarioVista
    Dim miFamiliavista As New FamiliaVista
    Dim miPatenteVista As New PatenteVista
    Dim misingleton As Singleton = Singleton.Instancia
    Dim familias As New List(Of BLLS.Familia_S)
    Dim quefamilia As String
    Dim esFamilia As Boolean


    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Private Sub Modificacion_de_familia_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        miFamPatComposite = New FamPatComposite(Arbol.Nodes)
        miFamPatComposite.cargarFamiliaPatentes()

        familias = miFamiliavista.FamiliaD.TraerFamilias()
        For Each familia As BLLS.Familia_S In familias
            FamiliasCmb.Items.Add(familia.Nombre)
        Next

        ChekearPatentes(misingleton.UsuarioActual)

        Arbol.Height = Me.Height - 100
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles ModificacionBtn.Click
        Try
            ModificarPatentes()
            MsgBox("Se ha modificado la familia: " + FamiliasCmb.SelectedItem)
            miFamPatComposite.cargarFamiliaPatentes()
            ChekearPatentes(misingleton.UsuarioActual)
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub FamiliasCmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles FamiliasCmb.SelectedIndexChanged
        misingleton.UsuarioActual.familia = FamiliasCmb.SelectedItem
        miusuariovista.usuarioDinamico.CargarPatentes(misingleton.UsuarioActual)
        ChekearPatentes(misingleton.UsuarioActual)
    End Sub

    Sub ChekearPatentes(queusuario As BLLS.Usuario_S)
        LimpiarChecks()

        Dim quenodos() As TreeNode
        For Each patente As BLLS.Patente_S In queusuario.patentes
            quenodos = Arbol.Nodes.Find(patente.patente, True)

            For Each nodo As TreeNode In quenodos
                nodo.Checked = True
            Next
        Next
        FamiliasCmb.SelectedItem = queusuario.familia
        Arbol.ExpandAll()
    End Sub

    Sub ModificarPatentes()
        quefamilia = FamiliasCmb.SelectedItem
        ModificarPatentesR()
        Arbol.ExpandAll()
        miusuariovista.usuarioDinamico.CargarPatentes(misingleton.UsuarioActual)
        ChekearPatentes(misingleton.UsuarioActual)
    End Sub

    Private Sub ModificarPatentesR()
        Dim nodes As TreeNodeCollection = Arbol.Nodes
        Dim eraPatente As Boolean
        For Each n As TreeNode In nodes
            eraPatente = IIf(misingleton.UsuarioActual.patentes.Find(Function(Y) Y.patente = n.Text) IsNot Nothing, True, False)
            esFamilia = IIf(n.Nodes IsNot Nothing, True, False)
            If eraPatente = False And n.Checked = True Then
                miPatenteVista.PatenteD.registrarFamiliaPatente(quefamilia, n.Text, esFamilia)
            End If
            If eraPatente = True And n.Checked = False Then
                miPatenteVista.PatenteD.BajaFamiliaPatente(quefamilia, n.Text)
            End If

            ModificarPatentesRecursivamente(n)
        Next
    End Sub

    Private Sub ModificarPatentesRecursivamente(ByVal tNode As TreeNode)
        Dim nodes As TreeNodeCollection = tNode.Nodes
        Dim eraPatente As Boolean
        For Each n As TreeNode In nodes
            eraPatente = IIf(misingleton.UsuarioActual.patentes.Find(Function(Y) Y.patente = n.Text) IsNot Nothing, True, False)
            esFamilia = IIf(n.Nodes IsNot Nothing, True, False)
            If eraPatente = False And n.Checked = True Then
                miPatenteVista.PatenteD.registrarFamiliaPatente(quefamilia, n.Text, esFamilia)
            End If
            If eraPatente = True And n.Checked = False Then
                miPatenteVista.PatenteD.BajaFamiliaPatente(quefamilia, n.Text)
            End If

            ModificarPatentesRecursivamente(n)
        Next
    End Sub



    Private Sub LimpiarChecks()

        Dim nodes As TreeNodeCollection
        nodes = Arbol.Nodes
        Dim n As TreeNode

        For Each n In nodes
            LimpiarChecksRecursivo(n)
        Next

    End Sub

    Private Sub LimpiarChecksRecursivo(ByVal treeNode As TreeNode)
        Dim tn As TreeNode
        For Each tn In treeNode.Nodes
            tn.BackColor = Color.White
            tn.Checked = False
            LimpiarChecksRecursivo(tn)
        Next
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        TituloModificacionFamilia.Text = miidiomavista.idiomaD.Traducir("TituloModificacionFamilia", Idioma)
        ModificacionBtn.Text = miidiomavista.idiomaD.Traducir("Modificacion", Idioma)
        CancelarBtn.Text = miidiomavista.idiomaD.Traducir("Cancelar", Idioma)
    End Sub

    Private Sub CancelarBtn_Click(sender As Object, e As EventArgs) Handles CancelarBtn.Click
        Me.Hide()
    End Sub
End Class

