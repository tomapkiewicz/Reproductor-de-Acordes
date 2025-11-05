Public Class Alta_de_familia
    Implements IObservador


    Dim miFamPatComposite As FamPatComposite
    Dim miFamiliavista As New FamiliaVista
    Dim miPatenteVista As New PatenteVista
    Dim miidiomavista As New IdiomaVista

    Private Sub Alta_de_familia_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        miFamPatComposite = New FamPatComposite(Arbol.Nodes)
        Arbol.CheckBoxes = True
        miFamPatComposite.cargarFamiliaPatentes()
        Me.AutoSize = True
        Arbol.Height = Me.Height - 100
    End Sub


    Private Sub AltaBtn_Click(sender As Object, e As EventArgs) Handles AltaBtn.Click
        Try
            If FamiliaTxt.Text = "" Then
                MsgBox("Falta ingresar el nombre de la familia")
                Return
            End If

            Dim Familia = FamiliaTxt.Text
            Dim Patentes As String = ""
            miFamiliavista.FamiliaD.registrarFamilia(Familia)
            miPatenteVista.PatenteD.registrarFamiliaPatente("0", Familia, True)

            For Each nodo As TreeNode In Arbol.Nodes

                If nodo.Checked = True Then
                    miPatenteVista.PatenteD.registrarFamiliaPatente(Familia, nodo.Text, nodo.Tag)
                    Patentes += nodo.Text + vbCrLf
                End If

                For Each nodo2 As TreeNode In nodo.Nodes
                    If nodo2.Checked = True Then
                        miPatenteVista.PatenteD.registrarFamiliaPatente(Familia, nodo2.Text, nodo2.Tag)
                        Patentes += nodo2.Text + vbCrLf
                    End If

                    For Each nodo3 As TreeNode In nodo2.Nodes
                        If nodo3.Checked = True Then
                            miPatenteVista.PatenteD.registrarFamiliaPatente(Familia, nodo3.Text, nodo3.Tag)
                            Patentes += nodo3.Text + vbCrLf
                        End If
                    Next

                Next
            Next
            MsgBox("Alta de familia " + Familia + " exitosa. Se han asignado las patentes:" + vbCrLf + Patentes)
            miFamPatComposite.cargarFamiliaPatentes()
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try

    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        TituloAltaFamilia.Text = miidiomavista.idiomaD.Traducir("TituloAltaFamilia", Idioma)
        AltaBtn.Text = miidiomavista.idiomaD.Traducir("Alta", Idioma)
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