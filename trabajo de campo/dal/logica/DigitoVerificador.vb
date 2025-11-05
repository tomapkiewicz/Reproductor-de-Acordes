Imports System.Reflection
Imports System.Text.ASCIIEncoding
Imports System.Text
Imports System.Data.SqlClient
Public Class DigitoVerificador
    Dim comando As New DAL_S.Comando
    Dim tabla As New DataTable
    Dim parametros As New List(Of SqlParameter)

    Private _queObjeto As Object
    Public Property queObjeto() As Object
        Get
            Return _queObjeto
        End Get
        Set(ByVal value As Object)
            _queObjeto = value
        End Set
    End Property

    Sub New(unObjeto As Object)
        _queObjeto = unObjeto
    End Sub

    Public Function CalcularDigitoHorizontal() As String
        Dim cadena As String = ""
        Dim Z As String = ""
        For Each p As PropertyInfo In _queObjeto.GetType().GetProperties()
            If p.CanRead Then
                Dim H = p.GetValue(_queObjeto, Nothing)
                Z = ""
                If H IsNot Nothing Then
                    Z = ConvertTextToAsciiDigits(H.ToString)
                    cadena += Z
                End If
            End If
        Next
        cadena = cadena.GetHashCode
        Return cadena
    End Function

    Public Function CalcularDigitoVertical(NombreTabla As String) As String
        parametros.Clear()
        Dim query = NombreTabla + "_SelectAll"
        tabla = comando.EjecutarSP(query)
        Dim cadena As Double = 0
        For Each fila As DataRow In tabla.Rows
            cadena += fila("DV")
        Next
        cadena = cadena.GetHashCode
        Return cadena
    End Function

    Private Function ConvertTextToAsciiDigits(ByVal text As String) As String
        Dim builder As New StringBuilder
        For Each b As Byte In Encoding.ASCII.GetBytes(text)
            builder.Append(b.ToString())
        Next
        Return builder.ToString()
    End Function
End Class
