Public Class Menu_Contenedor
    Inherits Menu_Item
    Implements IDisposable

    Sub New(queMenu As BLLS.Menu_S)
        MyBase.New(queMenu)
    End Sub

    Public Items As New List(Of Menu_Item)

    Dim nodo As New ToolStripMenuItem
    Public Overrides Sub mostrar(QueTool As System.Windows.Forms.ToolStripItemCollection)
        nodo = QueTool.Add(MyBase.Menu.Texto)
        nodo.Name = Me.Menu.Nombre
        For Each Item As Menu_Item In Items
            Item.mostrar(nodo.DropDownItems)
        Next
    End Sub

    Dim Otronodo As New TreeNode
    Public Overrides Sub mostrar(QuetreeView As TreeNodeCollection)
        Otronodo = QuetreeView.Add(MyBase.Menu.Texto)
        Otronodo.Name = MyBase.Menu.Nombre

        For Each Patente As Menu_Item In Items
            Patente.mostrar(Otronodo.Nodes)
        Next
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' To detect redundant calls

    ' IDisposable
    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: dispose managed state (managed objects).
                Me.nodo.Dispose()
            End If

            ' TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
            ' TODO: set large fields to null.
        End If
        Me.disposedValue = True
    End Sub

    ' TODO: override Finalize() only if Dispose(ByVal disposing As Boolean) above has code to free unmanaged resources.
    'Protected Overrides Sub Finalize()
    '    ' Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
    '    Dispose(False)
    '    MyBase.Finalize()
    'End Sub

    ' This code added by Visual Basic to correctly implement the disposable pattern.
    Public Sub Dispose() Implements IDisposable.Dispose
        ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

End Class
