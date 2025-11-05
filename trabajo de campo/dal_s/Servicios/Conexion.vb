Imports System.Data.SqlClient
Public Class Conexion
    Implements Iconexion

    Public objconexion As SqlConnection
    Public Function Conectar() As SqlConnection Implements Iconexion.conectar
        objconexion = New SqlConnection("integrated security=true;initial catalog=BSQ;data Source=TOM\SSD")
        ' objconexion = New SqlConnection(My.Settings.StringConexion)
        Return objconexion
    End Function

    Public Function PruebaConexion(Queservidor) As Boolean
        Dim stringconexion = "Data Source=" + Queservidor + ";Initial Catalog=BSQ;Integrated Security=True"
        objconexion = New SqlConnection(stringconexion)
        Try
            objconexion.Open()
            My.Settings.StringConexion = stringconexion
            My.Settings.Server = Queservidor
            objconexion.Close()
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
     
End Class
