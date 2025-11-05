Public Class Patente_S
#Region "Constructores"
    Sub New()
    End Sub
    Sub New(queFamilia As String, quepatente As String, queesFamilia As Boolean)
        familia = queFamilia
        patente = quepatente
        esFamilia = queesFamilia
    End Sub
#End Region
#Region "Propiedades"


    Private _familia As String
    Public Property familia() As String
        Get
            Return _familia
        End Get
        Set(ByVal value As String)
            _familia = value
        End Set
    End Property

    Private _patente As String
    Public Property patente() As String
        Get
            Return _patente
        End Get
        Set(ByVal value As String)
            _patente = value
        End Set
    End Property

    Private _esFamilia As Boolean
    Public Property esFamilia() As Boolean
        Get
            Return _esFamilia
        End Get
        Set(ByVal value As Boolean)
            _esFamilia = value
        End Set
    End Property

#End Region
#Region "Funciones"
    Overrides Function tostring() As String
        Return Me.patente
    End Function
#End Region
End Class
