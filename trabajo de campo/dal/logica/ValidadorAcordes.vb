Imports System.Text.RegularExpressions
Public Class ValidadorAcordes

    Private _queAcorde As String
    Public Property queAcorde() As String
        Get
            Return _queAcorde
        End Get
        Set(ByVal value As String)
            _queAcorde = value
        End Set
    End Property

    Private _valido As Boolean

    Public ReadOnly Property valido() As Boolean
        Get
            Return _valido
        End Get
    End Property

    Private notas = "^[cCdDeEfFgGaAbB]"
    Private accidentales = "(#|##|b|bb)?"
    Private mayores = "(M|Maj)?"
    Private menores = "(m|min|Min|MIN)?"
    Private maymen = "(maj|Maj|MAJ)?"
    Private aumentados = "(aum|Aum|AUM|[+])?"
    Private disminuidos = "(dim|Dim|DIM|º|°)?"
    Private ornamentales = "(3|4|5|6|7|9|10|11|13)?"
    Private suspendidos = "(sus|sus2|SUS2|sus4|SUS4|Sus4)?"
    Private bajo = "([\|/][cCdDeEfFgGaAbB](#|##|b|bb)?)?"

    Private acordesReg = mayores + menores + maymen + disminuidos + aumentados + suspendidos + ornamentales + suspendidos + bajo + ornamentales + ornamentales
    Private regex = notas + accidentales + acordesReg + "$"
    Private acordeRegEx As New Regex(regex)

    Public Function ValidarAcorde(Acorde As String) As Boolean
        'If Acorde Is Nothing Then Return False
        '_valido = acordeRegEx.IsMatch(Acorde)
        'Return valido

        Dim acordevi As New DAL.AcordeDatos
        Dim acorde_S As BLLS.Acorde_S = acordevi.Convertir(Acorde)
        If acorde_S IsNot Nothing Then
            Return True
        Else
            Return False
        End If
        Return True

    End Function

End Class
