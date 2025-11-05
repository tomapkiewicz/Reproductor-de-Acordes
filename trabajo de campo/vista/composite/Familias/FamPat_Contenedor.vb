Public Class FamPat_Contenedor
    Inherits FamPat_Item

    Sub New(quePatente As BLLS.Patente_S)
        MyBase.New(quePatente)
    End Sub

    Public Items As New List(Of FamPat_Item)

    Dim Otronodo As New TreeNode
    Public Overrides Sub mostrar(QuetreeView As TreeNodeCollection)
        Otronodo = QuetreeView.Add(MyBase.Patente.patente, MyBase.Patente.patente)
        Otronodo.Tag = MyBase.Patente.esFamilia
        '   Otronodo.Tag = True
        For Each Patente As FamPat_Item In Items
            Patente.mostrar(Otronodo.Nodes)
        Next
    End Sub

End Class
