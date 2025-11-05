Public Class Ritmo_S
#Region "Constructores"
    Sub New()
        Me.New(0)
    End Sub

    Sub New(queidritmoinstrumento As Integer)
        IdRitmoInstrumento = queidritmoinstrumento

        For i As Integer = 1 To 8
            Cuerpos(i - 1) = New BLLS.Cuerpo_S(i, {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, _
                                               {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0})
        Next
    End Sub
    Sub New(queidritmoinstrumento As Integer, quecuerpos As Object)
        IdRitmoInstrumento = queidritmoinstrumento
        Cuerpos = quecuerpos
    End Sub
#End Region
#Region "Propiedades"
    Private _cuerpos(7) As BLLS.Cuerpo_S
    Public Property Cuerpos() As BLLS.Cuerpo_S()
        Get
            Return _cuerpos
        End Get
        Set(ByVal value As BLLS.Cuerpo_S())
            _cuerpos = value
        End Set
    End Property

    Private _idRitmoinsturmento As Integer
    Public Property IdRitmoInstrumento() As Integer
        Get
            Return _idRitmoinsturmento
        End Get
        Set(ByVal value As Integer)
            _idRitmoinsturmento = value
        End Set
    End Property


#End Region
End Class
