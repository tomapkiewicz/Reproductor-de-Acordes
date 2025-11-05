Public Class FamPatComposite
    Sub New(Quetree As TreeNodeCollection)
        Tree = Quetree
    End Sub
    Sub New()
    End Sub

    Public WithEvents FamPatopciones As New List(Of FamPat_Item)
    Public WithEvents FamPatRaices As New List(Of FamPat_Item)
    Public WithEvents FamPatcontenedores As New List(Of FamPat_Item)

    Dim MiPatenteVista As New PatenteVista
    Dim patentes As New List(Of BLLS.Patente_S)

    Private _Tree As TreeNodeCollection
    Public Property Tree() As TreeNodeCollection
        Get
            Return _Tree
        End Get
        Set(ByVal value As TreeNodeCollection)
            _Tree = value
        End Set
    End Property


    Function cargarFamiliaPatentes() As TreeNodeCollection

        If Tree Is Nothing Then Return Tree

        Tree.Clear()
        FamPatcontenedores.Clear()
        FamPatopciones.Clear()
        FamPatRaices.Clear()

        patentes = MiPatenteVista.PatenteD.TraerPatentes()

        For Each Patente As BLLS.Patente_S In patentes

            If Patente.esFamilia = True And Patente.familia = "0" Then
                FamPatRaices.Add(New FamPat_Contenedor(Patente))
            End If
            If Patente.esFamilia = True And Patente.familia <> "0" Then
                FamPatcontenedores.Add(New FamPat_Contenedor(Patente))
            End If
            If Patente.esFamilia = False Then
                FamPatopciones.Add(New FamPat_Opcion(Patente))
            End If
        Next


        Dim SuPadre As String
        Dim resultado As FamPat_Contenedor

        For Each QuePadre As FamPat_Contenedor In FamPatcontenedores
            SuPadre = QuePadre.Patente.familia
            resultado = FamPatcontenedores.Find(Function(Y) Y.Patente.patente = SuPadre)
            If resultado IsNot Nothing Then
                resultado.Items.Add(QuePadre)
            Else
                resultado = FamPatRaices.Find(Function(Y) Y.Patente.patente = SuPadre)
                If resultado IsNot Nothing Then
                    resultado.Items.Add(QuePadre)
                End If
            End If

        Next

        Dim resultado3 As New FamPat_Opcion

        For Each QueOpcion As FamPat_Opcion In FamPatopciones
            SuPadre = QueOpcion.Patente.familia
            resultado = FamPatcontenedores.Find(Function(Y) Y.Patente.patente = SuPadre)
            If resultado IsNot Nothing Then
                resultado3 = resultado.Items.Find(Function(Y) Y.Patente.patente = QueOpcion.Patente.patente)
                If resultado3 Is Nothing Then resultado.Items.Add(QueOpcion)
            Else
                resultado = FamPatRaices.Find(Function(Y) Y.Patente.patente = SuPadre)
                If resultado IsNot Nothing Then
                    resultado3 = resultado.Items.Find(Function(Y) Y.Patente.patente = QueOpcion.Patente.patente)
                    If resultado3 Is Nothing Then resultado.Items.Add(QueOpcion)
                End If
            End If

        Next

        For Each Contenedor As FamPat_Contenedor In FamPatRaices
            Contenedor.mostrar(Tree)
        Next
        Return Tree
    End Function

End Class
