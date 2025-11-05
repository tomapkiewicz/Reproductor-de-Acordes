Public Class FamPat_Opcion
    Inherits FamPat_Item

    Sub New()
        MyBase.New()
    End Sub
    Sub New(quePatente As BLLS.Patente_S)
        MyBase.New(quePatente)
    End Sub
    Dim unNodo As TreeNode
    Public Overloads Overrides Sub mostrar(QueTreenode As TreeNodeCollection)
        unNodo = QueTreenode.Add(MyBase.Patente.patente, MyBase.Patente.patente)
        unNodo.Tag = Patente.esFamilia
        ' unNodo.Tag = True
    End Sub
End Class
