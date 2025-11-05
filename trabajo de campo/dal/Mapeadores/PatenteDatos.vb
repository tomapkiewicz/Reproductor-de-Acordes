Imports System.Data
Imports System.Data.SqlClient

Public Class PatenteDatos
    Dim comando As New DAL_S.Comando
    Dim parametros As New List(Of SqlParameter)
    Dim tabla As New DataTable

    Dim Patentes As New List(Of BLLS.Patente_S)
    Dim Patente As BLLS.Patente_S
    Dim Patente2 As BLLS.Patente_S
    Dim Patente3 As BLLS.Patente_S


    Sub registrarFamiliaPatente(Familia As String, patente As String, esfamilia As Boolean)
        parametros = New List(Of SqlParameter)
        Dim parametro As New SqlParameter("Familia", Familia)
        parametros.Add(parametro)
        Dim parametro3 As New SqlParameter("patente", patente)
        parametros.Add(parametro3)
        Dim parametro4 As New SqlParameter("esFamilia", esfamilia)
        parametros.Add(parametro4)
        comando.EjecutarSP("Familia_Patente_Registrar", parametros)
    End Sub

    Sub BajaFamiliaPatente(Familia As String, patente As String)
        parametros = New List(Of SqlParameter)
        Dim parametro As New SqlParameter("Familia", Familia)
        parametros.Add(parametro)
        Dim parametro3 As New SqlParameter("patente", patente)
        parametros.Add(parametro3)
        comando.EjecutarSP("Familia_Patente_Baja", parametros)
    End Sub

    Function traerPatentes() As List(Of BLLS.Patente_S)
        Dim Patentes As New List(Of BLLS.Patente_S)

        tabla = comando.EjecutarSP("Familia_Patentes_SelectAll")


        For Each fila As DataRow In tabla.Rows

            Dim queFamilia As String = fila("Familia")
            Dim quePatente As String = fila("Patente")
            Dim queEsFamilia As String = fila("EsFamilia")


            Patente = New BLLS.Patente_S(queFamilia, quePatente, queEsFamilia)
            Patente2 = New BLLS.Patente_S(queFamilia, quePatente, queEsFamilia)

            If Patente.esFamilia = True Then
                Patentes.Add(Patente)

                BuscarHijos(Patente.patente)
            Else
                Patentes.Add(Patente)
                Patentes.Add(Patente2)
            End If

        Next
        Return Patentes
    End Function


    Sub BuscarHijos(familia As String)
        parametros.Clear()
        parametros.Add(New SqlClient.SqlParameter("familia", familia))
        tabla = comando.EjecutarSP("Familia_patentes_select", parametros)
        For Each fila As DataRow In tabla.Rows
            Patente = New BLLS.Patente_S(fila("Familia"), fila("Patente"), fila("esFamilia"))
            If Patente.esFamilia = True Then
                Patentes.Add(Patente)

                BuscarHijos(Patente.patente)

            Else
                Patentes.Add(Patente)

            End If

        Next
    End Sub

End Class