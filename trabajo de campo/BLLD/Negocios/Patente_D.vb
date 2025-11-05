Public Class Patente_D

    Dim PatenteDat As New DAL.PatenteDatos

    Function TraerPatentes() As List(Of BLLS.Patente_S)
        Return PatenteDat.traerPatentes()
    End Function

    Sub registrarFamiliaPatente(Familia As String, patente As String, esFamilia As Boolean)
        PatenteDat.registrarFamiliaPatente(Familia, patente, esFamilia)
    End Sub

    Sub BajaFamiliaPatente(Familia As String, patente As String)
        PatenteDat.BajaFamiliaPatente(Familia, patente)
    End Sub

End Class
