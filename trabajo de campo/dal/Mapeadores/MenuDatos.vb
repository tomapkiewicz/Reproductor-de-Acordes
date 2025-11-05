Imports System.Data
Imports System.Data.SqlClient

Public Class MenuDatos
    Dim comando As New DAL_S.Comando
    Dim parametros As List(Of SqlParameter)
    Dim tabla As New DataTable
    Dim Patente As BLLS.Patente_S
    Dim Patentes As New List(Of BLLS.Patente_S)

    Public ListaMenu As List(Of BLLS.Menu_S)
    Public menu As BLLS.Menu_S

    Function TraerMenu(queIdioma As String) As List(Of BLLS.Menu_S)
        ListaMenu = New List(Of BLLS.Menu_S)
        parametros = New List(Of SqlParameter)
        Dim parametro As New SqlParameter("idioma", queIdioma)
        parametros.Add(parametro)
        tabla = comando.EjecutarSP("texto_menu_SelectAll", parametros)

        Dim Nombre As String
        Dim Texto As String
        Dim Padre As String
        Dim esHoja As Boolean
        Dim orden As Integer
        For Each fila As DataRow In tabla.Rows
            Nombre = fila("nombre")
            Texto = fila("texto")
            Padre = fila("Padre")
            esHoja = fila("eshoja")
            orden = fila("Orden")
            menu = New BLLS.Menu_S(esHoja, queIdioma, Nombre, Padre, Texto, orden)
            ListaMenu.Add(menu)
        Next
        Return ListaMenu
    End Function


End Class
 