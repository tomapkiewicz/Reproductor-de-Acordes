Public MustInherit Class Menu_Item
    Sub New()
    End Sub
    Sub New(queMenu As BLLS.Menu_S)
        Menu = quemenu
    End Sub

    Private _menu As BLLS.Menu_S
    Public Property Menu() As BLLS.Menu_S
        Get
            Return _menu
        End Get
        Set(ByVal value As BLLS.Menu_S)
            _menu = value
        End Set
    End Property


    Public MustOverride Sub mostrar(ByVal QueTool As ToolStripItemCollection)
    Public MustOverride Sub mostrar(ByVal QueTreeView As TreeNodeCollection)
     
End Class
