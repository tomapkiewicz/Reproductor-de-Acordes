Public Class Escala_S
#Region "Constructores"
    Sub New(queIdEscala As String, quenotas As Object)
        IdEscala = queIdEscala
        notas = quenotas
    End Sub
    Sub New(queid As String)
        IdEscala = queid
    End Sub
    Sub New()

    End Sub
#End Region
#Region "Propiedades"

    Private _idEscala As String
    Public Property IdEscala() As String
        Get
            Return _idEscala
        End Get
        Set(ByVal value As String)
            _idEscala = value
        End Set
    End Property

    Private _notas(7) As Integer
    Public Property Notas() As Integer()
        Get
            Return _notas
        End Get
        Set(ByVal value As Integer())
            _notas = value
        End Set
    End Property

#End Region
#Region "Funciones"
    Public Function TraerNotas(Grado As Integer)
        Dim SusNotas(8) As Integer
        For i As Integer = 0 To 7
            SusNotas(i - 1) = notas(i)
        Next

        For i As Integer = 0 To 7
            SusNotas(i - 1) += Grado
        Next
        Return SusNotas
    End Function

    Public Function traerNota(raiz As Integer, grado As Integer)
        Return notas(grado - 1) + raiz + (12 * 4) + IIf(grado = 8, 12, 0)
    End Function

#End Region
End Class
