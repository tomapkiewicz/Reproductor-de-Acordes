Imports System.Data
Imports System.Data.SqlClient

Public Class FamiliaDatos
    Dim comando As New DAL_S.Comando
    Dim parametros As New List(Of SqlParameter)
    Dim tabla As New DataTable
    Dim Familias As New List(Of BLLS.Familia_S)
    Dim Familia As New BLLS.Familia_S
    Dim Patentes As New List(Of BLLS.Patente_S)
    Dim Patente As New BLLS.Patente_S
    Dim miencriptador As New Encriptador
    Dim MiDV As DigitoVerificador

    Public Familia_S As New BLLS.Familia_S
    Public Function TraerFamilias() As List(Of BLLS.Familia_S)
        tabla = comando.EjecutarSP("Familia_SelectAll")

        For Each fila As DataRow In tabla.Rows
            Dim quenombre As String = fila("Familia")
            Familia = New BLLS.Familia_S(quenombre)
            Familias.Add(Familia)
        Next

        Return Familias
    End Function

    Public Function TraerFamiliasDesactivadas() As List(Of BLLS.Familia_S)
        tabla = comando.EjecutarSP("Familia_SelectDesactivadas")

        For Each fila As DataRow In tabla.Rows
            Dim quenombre As String = fila("Familia")
            Familia = New BLLS.Familia_S(quenombre)
            Familias.Add(Familia)
        Next

        Return Familias
    End Function

    Sub registrarFamilia(Familia As String)
        parametros = New List(Of SqlParameter)
        Dim parametro As New SqlParameter("Familia", Familia)
        parametros.Add(parametro)
        comando.EjecutarSP("Familia_Registrar", parametros)
    End Sub

    Sub BajaFamilia(Familia As String)
        parametros = New List(Of SqlParameter)
        Dim parametro As New SqlParameter("Familia", Familia)
        parametros.Add(parametro)
        comando.EjecutarSP("Familia_Baja", parametros)
    End Sub
    Sub ReactivarFamilia(Familia As String)
        parametros = New List(Of SqlParameter)
        Dim parametro As New SqlParameter("Familia", Familia)
        parametros.Add(parametro)
        comando.EjecutarSP("Familia_Reactivar", parametros)
    End Sub


End Class