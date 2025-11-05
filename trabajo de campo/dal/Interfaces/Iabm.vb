Public Interface Iabmc
    Function alta(queObjeto As Object) As Boolean
  Sub baja(queObjeto As Object)
  Sub modificacion(queObjeto As Object)
    Function consultarTodos() As List(Of Object)
End Interface

