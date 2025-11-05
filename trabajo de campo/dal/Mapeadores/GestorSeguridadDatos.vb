Imports System.Data.SqlClient
Public Class GestorSeguridadDatos
    Dim coma As New DAL_S.Comando()
    Dim comaMaster As New DAL_S.Comando(True)

    Dim parametros As New List(Of SqlParameter)

    Public Sub RealizarRespaldo(Ruta As String)
        parametros.Clear()
        parametros.Add(New SqlParameter("Ruta", Ruta))
        coma.EjecutarSP("Backup_Campo", parametros)
    End Sub

    Public Sub RealizarRestauracion(Ruta As String, RutaMdf As String)
        parametros.Clear()
        parametros.Add(New SqlParameter("Ruta", Ruta))
        parametros.Add(New SqlParameter("RutaMdf", RutaMdf))
        comaMaster.EjecutarSP("Restaurar_Campo", parametros)
    End Sub

End Class
