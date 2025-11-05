Imports System.Data
Imports System.Data.SqlClient
Public Class FormularioDatos

    Dim comando As New DAL_S.Comando
    Dim parametros As List(Of SqlParameter)
    Dim tabla As New DataTable
    Dim controles As List(Of BLLS.Formulario_S)
    Function traercontroles(queform As String, queidioma As String) As List(Of BLLS.Formulario_S)
        parametros = New List(Of SqlParameter)
        parametros.Add(New SqlParameter("idioma", queidioma))
        parametros.Add(New SqlParameter("formNombre", queform))
        tabla = comando.EjecutarSP("Texto_Control_SelectAll", parametros)

        controles = New List(Of BLLS.Formulario_S)
        For Each fila As DataRow In tabla.Rows
            controles.Add(New BLLS.Formulario_S(fila("control_nombre"), fila("texto"), fila("idioma"), fila("Tipo"), fila("Categoria")))
        Next

        Return controles
    End Function


End Class
