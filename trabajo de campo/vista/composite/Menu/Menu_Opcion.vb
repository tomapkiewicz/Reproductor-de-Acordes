Public Class Menu_Opcion
    Inherits Menu_Item

    Sub New()
        MyBase.New()
    End Sub
    Sub New(queMenu As BLLS.Menu_S)
        MyBase.New(queMenu)
    End Sub

    Public Overrides Sub mostrar(QueTool As System.Windows.Forms.ToolStripItemCollection)
        Dim unTool As New ToolStripMenuItem(Me.Menu.Texto, Nothing, New EventHandler(AddressOf SelectedChildMenu_OnClick))
        unTool.Name = Menu.Nombre
        unTool.Tag = Menu.Orden
        QueTool.Add(unTool)
    End Sub

    Public Event opcion_click(sender As Object, queTool As ToolStripMenuItem)
    Private Sub SelectedChildMenu_OnClick(ByVal sender As Object, ByVal e As EventArgs)
        Dim queForm As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)
        RaiseEvent opcion_click(Me, queForm)
    End Sub


    Public Overloads Overrides Sub mostrar(QueTreenode As TreeNodeCollection)
        Dim unNodo As New TreeNode(Menu.Texto)
        unNodo.Name = Menu.Nombre
        QueTreenode.Add(unNodo)
    End Sub
End Class
