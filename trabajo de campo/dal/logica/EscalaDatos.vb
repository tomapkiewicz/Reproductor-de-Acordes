Imports System.Data
Imports System.Data.SqlClient
Public Class EscalaDatos
    Dim comando As New DAL_S.Comando

    Dim parametros As New List(Of SqlParameter)
    Dim dt As New DataTable


    Sub CargarEscala(queAcorde As BLLS.Acorde_S)
        dt.Clear()
        parametros.Clear()
        parametros.Add(New SqlParameter("IdEscala", queAcorde.Familia))
        dt = comando.EjecutarSP("Escala_Traer", parametros)
        Dim notas(8) As Integer
        For Each f As DataRow In dt.Rows
            notas(f("orden") - 1) = f("nota")
        Next
        queAcorde.Escala = New BLLS.Escala_S(queAcorde.Familia, notas)
    End Sub
End Class
