Public Class Idioma_D

    Dim IdiomaDat As New DAL.IdiomaDatos

    Public Function TraerIdiomas() As List(Of BLLS.Idioma_S)
        Return IdiomaDat.TraerIdiomas
    End Function

    Public Function Traducir(control As String, idioma As String) As String
        Return IdiomaDat.Traducir(control, idioma)
    End Function

    Public Function TraerControles() As List(Of BLLS.Control_S)
        Return IdiomaDat.TraerControles()
    End Function

    Public Sub registrarTraduccion(IdControl As String, IdIdioma As Integer, Texto As String)
        IdiomaDat.registrarTraduccion(IdControl, IdIdioma, Texto)
    End Sub
    Public Sub registrarTraduccionMenu(IdControl As String, IdIdioma As Integer, Texto As String)
        IdiomaDat.registrarTraduccionMenu(IdControl, IdIdioma, Texto)
    End Sub

    Public Function RegistrarIdioma(Nombre As String) As Integer
        Return IdiomaDat.RegistrarIdioma(Nombre)
    End Function

    Public Sub BorrarIdioma(IdIdioma As Integer)
        IdiomaDat.BorrarIdioma(IdIdioma)
    End Sub

    Public Function traerTraducciones(idioma As String) As List(Of BLLS.Traduccion_S)
        Return IdiomaDat.TraerTraducciones(idioma)
    End Function

    Public Sub modificarTraduccion(idioma As String, nombre As String, texto As String)
        IdiomaDat.modificarTraduccion(idioma, nombre, texto)
    End Sub


End Class
