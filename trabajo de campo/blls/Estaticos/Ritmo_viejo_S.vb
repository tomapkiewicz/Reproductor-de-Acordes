Public Class Ritmo_viejo_S
#Region "Constructores"

    Sub New(quebombo As Object, queredo As Object, QuehihatAbierto As Object, quehihatCerrado As Object, _
            queBajoA As Object, quebajoB As Object, quebajoC As Object, _
            queguitarraA As Object, queguitarraB As Object, queguitarraC As Object, queguitarraD As Object, quenumerador As Integer, quedenominador As Integer)
        Bombo = quebombo
        redo = queredo
        hihatAbierto = QuehihatAbierto
        hihatCerrado = quehihatCerrado
        bajoA = queBajoA
        bajoB = quebajoB
        bajoC = quebajoC

        GuitarraA = queguitarraA
        GuitarraB = queguitarraB
        GuitarraC = queguitarraC
        GuitarraD = queguitarraD

        numerador = quenumerador
        denominador = quedenominador

    End Sub
    Sub New()

    End Sub
#End Region
#Region "Propiedades"
    Public Bombo(16) As Boolean
    Public redo(16) As Boolean
    Public hihatAbierto(16) As Boolean
    Public hihatCerrado(16) As Boolean
    Public bajoA(16) As Boolean
    Public bajoB(16) As Boolean
    Public bajoC(16) As Boolean

    Public GuitarraA(16) As Boolean
    Public GuitarraB(16) As Boolean
    Public GuitarraC(16) As Boolean
    Public GuitarraD(16) As Boolean

    Public numerador As Integer
    Public denominador As Integer
#End Region
End Class
