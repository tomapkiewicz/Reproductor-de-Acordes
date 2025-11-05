Imports System.Data.SqlClient
Public Class Comando
    
    Public conexion As Iconexion
    Public tabla As New DataTable
    Public comando As SqlCommand
    Private DA As SqlDataAdapter
    Private parametros As List(Of SqlParameter)

    Sub New()
        conexion = New DAL_S.Conexion
        'conexion = New DAL_S.ConexionSQLLite
    End Sub

    Sub New(ConectarAMaster As Boolean)
        If ConectarAMaster Then
            conexion = New DAL_S.ConexionMaster()
        End If
    End Sub

    Public Function EjecutarSP(selectQuery As String, parametros As List(Of SqlParameter)) As DataTable
        comando = New SqlCommand(selectQuery, conexion.conectar)
        comando.CommandType = CommandType.StoredProcedure
        For Each parametro As SqlParameter In parametros
            comando.Parameters.Add(parametro)
        Next
        Dim DA As New SqlDataAdapter(comando)
        Dim Tabla As New DataTable
        DA.Fill(Tabla)
        Return Tabla
    End Function

    Public Function EjecutarSP(selectQuery As String) As DataTable
        comando = New SqlCommand(selectQuery, conexion.conectar)
        comando.CommandType = CommandType.StoredProcedure
        DA = New SqlDataAdapter(comando)
        Dim Tabla As New DataTable
        DA.Fill(Tabla)
        Return Tabla
    End Function

End Class
