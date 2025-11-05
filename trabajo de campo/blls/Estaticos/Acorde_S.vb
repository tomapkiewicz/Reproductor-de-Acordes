Public Class Acorde_S
#Region "Constructores"
    Sub New()

    End Sub

    Sub New(quefamilia As String, queraiz As Object, quen1 As Object, quen2 As Object, quen3 As Object)
        Familia = quefamilia
        Raiz = queraiz
        Nota1 = quen1
        Nota2 = quen2
        Nota3 = quen3
    End Sub

    Sub New(quefamilia As String, queraiz As Integer, quen1 As Integer, quen2 As Integer, quen3 As Integer, queorden As Integer, _
            queidcompas As Integer, querepeticiones As Integer, quebajo As Integer)
        Familia = quefamilia
        Raiz = queraiz
        Nota1 = quen1
        Nota2 = quen2
        Nota3 = quen3
        Repeticiones = querepeticiones
        Bajo = quebajo
        Orden = queorden
        Me.Compas = New Compas_S(queidcompas, "")

    End Sub

#End Region
#Region "Propiedades"

    Private _familia As String
    Public Property Familia() As String
        Get
            Return _familia
        End Get
        Set(ByVal value As String)
            _familia = value
        End Set
    End Property

    Private _raiz As Integer
    Public Property Raiz() As Integer
        Get
            Return _raiz
        End Get
        Set(ByVal value As Integer)
            _raiz = value
        End Set
    End Property

    Private _nota As Integer
    Public Property Nota1() As Integer
        Get
            Return _nota
        End Get
        Set(ByVal value As Integer)
            _nota = value
        End Set
    End Property

    Private _nota2 As Integer
    Public Property Nota2() As Integer
        Get
            Return _nota2
        End Get
        Set(ByVal value As Integer)
            _nota2 = value
        End Set
    End Property

    Private _nota3 As Object
    Public Property Nota3() As Object
        Get
            Return _nota3
        End Get
        Set(ByVal value As Object)
            _nota3 = value
        End Set
    End Property

    Private _bajo As Integer = -1
    Public Property Bajo() As Integer
        Get
            If _bajo = -1 Then _bajo = Raiz
            Return _bajo
        End Get
        Set(ByVal value As Integer)
            _bajo = value
        End Set
    End Property

    Private _notas As New List(Of Byte)
    Public ReadOnly Property Notas() As List(Of Byte)
        Get
            Notas = (New List(Of Byte))
            Notas.Add(Raiz + (12 * 4))
            Notas.Add(Nota1 + (12 * 4))
            Notas.Add(Nota2 + (12 * 4))
            Notas.Add(Nota3 + (12 * 4))
            Notas.Add(Bajo + (12 * 3))
            Return Notas
        End Get

    End Property

    Private _orden As Integer
    Public Property Orden() As Integer
        Get
            Return _orden
        End Get
        Set(ByVal value As Integer)
            _orden = value
        End Set
    End Property

    Private _compas As New BLLS.Compas_S
    Public Property Compas() As BLLS.Compas_S
        Get
            Return _compas
        End Get
        Set(ByVal value As BLLS.Compas_S)
            _compas = value
        End Set
    End Property

    Private _idCancion As Integer
    Public Property idCancion() As Integer
        Get
            Return _idCancion
        End Get
        Set(ByVal value As Integer)
            _idCancion = value
        End Set
    End Property

    Private _repeticiones As Integer
    Public Property Repeticiones() As Integer
        Get
            Return _repeticiones
        End Get
        Set(ByVal value As Integer)
            _repeticiones = value
        End Set
    End Property

    Private _escala As New BLLS.Escala_S
    Public Property Escala() As BLLS.Escala_S
        Get
            Return _escala
        End Get
        Set(ByVal value As BLLS.Escala_S)
            _escala = value
        End Set
    End Property
    Private ReadOnly Property obtenerNota(quenota As Integer) As String
        Get
            Dim descripcion As String = ""
            Select Case quenota
                Case 0
                    descripcion = "C"
                Case 1
                    descripcion = "C#"
                Case 2
                    descripcion = "D"
                Case 3
                    descripcion = "D#"
                Case 4
                    descripcion = "E"
                Case 5
                    descripcion = "F"
                Case 6
                    descripcion = "F#"
                Case 7
                    descripcion = "G"
                Case 8
                    descripcion = "G#"
                Case 9
                    descripcion = "A"
                Case 10
                    descripcion = "A#"
                Case 11
                    descripcion = "B"
            End Select

            Return descripcion
        End Get
    End Property


    Public ReadOnly Property Nombre() As String
        Get
            Dim raizStr As String = obtenerNota(Me.Raiz)
            Dim bajoStr As String = obtenerNota(Me.Bajo)
            Dim familiaStr As String = Me.Familia
            Dim texto As String = raizStr + familiaStr + IIf(bajoStr <> raizStr, "/" + bajoStr, "")
            Return texto
        End Get
    End Property

#End Region
End Class
