Imports System.Data
Imports System.Data.SqlClient

Public Class IdiomaDatos
    Dim comando As New DAL_S.Comando
    Dim parametros As New List(Of SqlParameter)
    Dim tabla As New DataTable
    Dim idiomas As New List(Of BLLS.Idioma_S)
    Public idioma As New BLLS.Idioma_S
    Public control As New BLLS.Control_S
    Dim controles As New List(Of BLLS.Control_S)
    Public traduccion As New BLLS.Traduccion_S
    Dim traducciones As New List(Of BLLS.Traduccion_S)

    Public Function TraerIdiomas() As List(Of BLLS.Idioma_S)
        parametros.Clear()
        tabla = comando.EjecutarSP("Idioma_SelectAll")
        For Each fila As DataRow In tabla.Rows
            Dim queid As Integer = fila("Idiomaid")
            Dim queNombre As String = fila("Nombre")
            idioma = New BLLS.Idioma_S(queNombre, queid)
            idiomas.Add(idioma)
        Next
        Return idiomas
    End Function

    Public Function TraerControles() As List(Of BLLS.Control_S)
        tabla.Clear()
        tabla = comando.EjecutarSP("Control_SelectAll")
        For Each fila As DataRow In tabla.Rows
            Dim queid As Integer = fila("IDControl")
            Dim queNombre As String = fila("Nombre")
            control = New BLLS.Control_S(queid, queNombre)
            controles.Add(control)
        Next
        Return controles
    End Function

    Public Function TraerTraducciones(idioma As String) As List(Of BLLS.Traduccion_S)
        traducciones.Clear()
        tabla.Clear()
        parametros.Clear()
        parametros.Add(New SqlParameter("Idioma", idioma))
        tabla = comando.EjecutarSP("traducciones_SelectAll", parametros)
        For Each fila As DataRow In tabla.Rows
            traduccion = New BLLS.Traduccion_S(fila("Idioma"), fila("Nombre"), fila("Texto"))
            traducciones.Add(traduccion)
        Next
        Return traducciones
    End Function

    Public Function Traducir(control As String, idioma As String) As String
        Dim traduccion As String
        parametros.Clear()
        parametros.Add(New SqlParameter("control", control))
        parametros.Add(New SqlParameter("idioma", idioma))
        tabla = comando.EjecutarSP("Texto_Control_SelectAll", parametros)
        If tabla IsNot Nothing Then
            traduccion = tabla.Rows(0)("Texto")
        Else
            traduccion = "Falta traducción"
            MsgBox("Falta la traducción del control: " + control + "en " + idioma)
        End If
        Return traduccion
    End Function

    Public Sub registrarTraduccion(IdControl As String, IdIdioma As Integer, Texto As String)
        parametros.Clear()
        parametros.Add(New SqlParameter("idControl", IdControl))
        parametros.Add(New SqlParameter("idIdioma", IdIdioma))
        parametros.Add(New SqlParameter("Texto", Texto))
        comando.EjecutarSP("Traduccion_Registrar", parametros)
    End Sub

    Public Sub registrarTraduccionMenu(IdControl As String, IdIdioma As Integer, Texto As String)
        parametros.Clear()
        parametros.Add(New SqlParameter("idControl", IdControl))
        parametros.Add(New SqlParameter("idIdioma", IdIdioma))
        parametros.Add(New SqlParameter("Texto", Texto))
        comando.EjecutarSP("TraduccionMenu_Registrar", parametros)
    End Sub

    Public Sub modificarTraduccion(idioma As String, nombre As String, texto As String)
        parametros.Clear()
        parametros.Add(New SqlParameter("Idioma", idioma))
        parametros.Add(New SqlParameter("Nombre", nombre))
        parametros.Add(New SqlParameter("texto", texto))
        comando.EjecutarSP("Traduccion_Modificar", parametros)
    End Sub

    Public Function RegistrarIdioma(Nombre As String) As Integer
        tabla.Clear()
        parametros.Clear()
        Dim idiomaid As Integer = comando.EjecutarSP("Idioma_ObtenerNuevoID")(0)(0)
        parametros.Add(New SqlParameter("Nombre", Nombre))
        parametros.Add(New SqlParameter("Id", idiomaid))
        tabla = comando.EjecutarSP("Idioma_registrar", parametros)
        Return idiomaid
    End Function

    Public Sub BorrarIdioma(IDIdioma As Integer)
        parametros.Clear()
        parametros.Add(New SqlParameter("IdIdioma", IDIdioma))
        comando.EjecutarSP("Idioma_Baja", parametros)
    End Sub

End Class