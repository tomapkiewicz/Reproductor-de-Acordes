Public MustInherit Class FamPat_Item
    Sub New()
    End Sub
    Sub New(quePAtente As BLLS.Patente_S)
        Patente = quePAtente
    End Sub

    Private _patente As BLLS.Patente_S
    Public Property Patente() As BLLS.Patente_S
        Get
            Return _patente
        End Get
        Set(ByVal value As BLLS.Patente_S)
            _patente = value
        End Set
    End Property


    Public MustOverride Sub mostrar(ByVal QueTreeView As TreeNodeCollection)

End Class
