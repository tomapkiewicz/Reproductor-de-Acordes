Imports System.Data
Imports System.Data.SqlClient

Public Class AcordeDatos
    Dim comando As New DAL_S.Comando
    Dim tabla As New DataTable
    Dim acorde_S As New BLLS.Acorde_S
    Dim Acordes As New List(Of BLLS.Acorde_S)
    Dim notas As New List(Of BLLS.Nota_S)
    Dim nota_s As New BLLS.Nota_S
    Dim validador As New ValidadorAcordes
    Function ObtenerEstructuras() As List(Of BLLS.Acorde_S)
        Acordes.Clear()
        tabla = comando.EjecutarSP("Formas_SelectAll")
        For Each fila As DataRow In tabla.Rows
            Dim quefamilia As String = fila("familia")
            Dim queraiz As String = fila("Raiz")
            Dim quen1 = IIf(IsDBNull(fila("n1")), Nothing, fila("n1"))
            Dim quen2 = IIf(IsDBNull(fila("n2")), Nothing, fila("n2"))
            Dim quen3 = IIf(IsDBNull(fila("n3")), Nothing, fila("n3"))

            acorde_S = New BLLS.Acorde_S(quefamilia, queraiz, quen1, quen2, quen3)
            Acordes.Add(acorde_S)
        Next
        Return Acordes
    End Function

    Function ObtenerNotas() As List(Of BLLS.Nota_S)
        notas.Clear()
        tabla = comando.EjecutarSP("Notas_SelectAll")
        For Each fila As DataRow In tabla.Rows
            Dim quenombre As String = fila("nota")
            Dim quenumero As Integer = fila("numero")
            Dim quedescripcion As String = fila("descripcion")

            nota_s = New BLLS.Nota_S(quenombre, quenumero, quedescripcion)
            notas.Add(nota_s)
        Next
        Return notas
    End Function

    Function Convertir(Acorde As String) As BLLS.Acorde_S
        '     If Acorde.Substring(0, 1).Contains() Then

        Acordes.Clear()
        notas.Clear()
        If Acorde = "" Then Return Nothing

        Acordes = Me.ObtenerEstructuras
        notas = Me.ObtenerNotas

        Dim longitudnota As Integer = 1
        If Acorde.Length > 1 Then
            If Acorde.Substring(1, 1) = "b" Or Acorde.Substring(1, 1) = "#" Then longitudnota = 2
        End If
        Dim acordeAUX() As String = Acorde.Split("/")
        Dim bajo As Integer = -1
        If acordeAUX.Count > 1 Then
            nota_s = notas.Find(Function(Y) Y.Nombre.ToUpper = acordeAUX(1).ToUpper)
            If nota_s IsNot Nothing Then
                bajo = nota_s.Numero
                Acorde = acordeAUX(0)
            Else
                Acorde = Acorde.Replace("/", "")
            End If


        End If
        Dim longitudFamilia As Integer
        If Acorde.Contains("/") Then
            longitudFamilia = Acorde.Substring(longitudnota)
        End If

        acorde_S = Acordes.Find(Function(Y) Y.Familia.ToUpper = Acorde.Substring(longitudnota).ToUpper)
        If acorde_S Is Nothing Then Return Nothing

        nota_s = notas.Find(Function(Y) Y.Nombre.ToUpper = Acorde.Substring(0, longitudnota).ToUpper)
        If nota_s Is Nothing Then Return Nothing
        acorde_S.Raiz += nota_s.Numero
        acorde_S.Nota1 += nota_s.Numero
        acorde_S.Nota2 += nota_s.Numero
        acorde_S.Nota3 += nota_s.Numero
        If bajo = -1 Then bajo = acorde_S.Raiz
        acorde_S.Bajo = bajo


        Return acorde_S
    End Function



End Class
