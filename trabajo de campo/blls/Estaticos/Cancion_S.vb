Public Class Cancion_S
#Region "Constructores"
    Sub New()
    End Sub

    Sub New(quecancion As BLLS.Cancion_S)
        InstrumentoAcordes = quecancion.InstrumentoAcordes
        InstrumentoBajo = quecancion.InstrumentoBajo
        Tempo = quecancion.Tempo
        Numerador = quecancion.Numerador
        Denominador = quecancion.Denominador
    End Sub

    Sub New(queusu As String)
        Usuario = queusu
        Nombre = "Nueva cancion"
        Autor = "Autor"
        Tempo = 100

        InstrumentoAcordes = 25
        InstrumentoBajo = 32
    End Sub

    Sub New(queusu As String, quenombre As String, queautor As String, queidCancion As Integer, _
            quetempo As Integer, queinstAcordes As Byte, queinstBajo As Byte, quenumerador As Integer, quedenominador As Integer)
        Usuario = queusu
        Nombre = quenombre
        Autor = queautor
        IdCancion = queidCancion
        Tempo = quetempo

        InstrumentoAcordes = queinstAcordes
        InstrumentoBajo = queinstBajo

        Denominador = quedenominador
        Numerador = quenumerador
    End Sub

#End Region
#Region "Propiedades"
    Private _instrumentoAcordes As Integer
    Public Property InstrumentoAcordes As Integer
        Get
            Return _instrumentoAcordes
        End Get
        Set(ByVal value As Integer)
            _instrumentoAcordes = value
        End Set
    End Property

    Private _instrumentoBajo As Integer
    Public Property InstrumentoBajo As Integer
        Get
            Return _instrumentoBajo
        End Get
        Set(ByVal value As Integer)
            _instrumentoBajo = value
        End Set
    End Property

    Private _Usuario As String
    Public Property Usuario() As String
        Get
            Return _Usuario
        End Get
        Set(ByVal value As String)
            _Usuario = value
        End Set
    End Property

    Private _nombre As String
    Public Property Nombre() As String
        Get
            Return _nombre
        End Get
        Set(ByVal value As String)
            _nombre = value
        End Set
    End Property

    Private _autor As String
    Public Property Autor() As String
        Get
            Return _autor
        End Get
        Set(ByVal value As String)
            _autor = value
        End Set
    End Property

    Private _idCancion As Integer
    Public Property IdCancion() As Integer
        Get
            Return _idCancion
        End Get
        Set(ByVal value As Integer)
            _idCancion = value
        End Set
    End Property

    Private _tempo As Integer
    Public Property Tempo() As Integer
        Get
            Return _tempo
        End Get
        Set(ByVal value As Integer)
            _tempo = value
        End Set
    End Property

    Private _numerador As Integer
    Public Property Numerador() As Integer
        Get
            Return _numerador
        End Get
        Set(ByVal value As Integer)
            _numerador = value
        End Set
    End Property

    Private _denominador As Integer
    Public Property Denominador() As Integer
        Get
            Return _denominador
        End Get
        Set(ByVal value As Integer)
            _denominador = value
        End Set
    End Property

    Public ReadOnly Property NombreAutor() As String
        Get
            Return Me.Autor + " - " + Me.Nombre
        End Get
    End Property

    Private _compases As New List(Of BLLS.Compas_S)
    Public Property Compases() As List(Of BLLS.Compas_S)
        Get
            Return _compases
        End Get
        Set(ByVal value As List(Of BLLS.Compas_S))
            _compases = value
        End Set
    End Property

#End Region
End Class
