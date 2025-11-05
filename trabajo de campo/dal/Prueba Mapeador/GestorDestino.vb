Imports BLLS
Imports System.Reflection
Imports System.IO
Imports System.Text

Namespace Gestores
    Public Class GestorDestino
        Public Function MostrarDestinos() As List(Of EntidadesDestino)
            Dim Comando As New DAL_S.Comando
            Dim resultado As IDataReader = Comando.EjecutarSP("select * from destino")
            Dim resultadoFinal As List(Of EntidadesDestino) = DataReadObjeto.RealizarMapeo(Of EntidadesDestino)(resultado)
            Return resultadoFinal
        End Function
    End Class
End Namespace