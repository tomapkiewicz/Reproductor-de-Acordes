Public Class Familia_D

    Dim FamiliaDat As New DAL.FamiliaDatos
    Public Function TraerFamilias() As List(Of BLLS.Familia_S)
        Return FamiliaDat.TraerFamilias
    End Function

    Public Function TraerFamiliasDesactivadas() As List(Of BLLS.Familia_S)
        Return FamiliaDat.TraerFamiliasDesactivadas
    End Function

    Sub registrarFamilia(Familia As String)
        FamiliaDat.registrarFamilia(Familia)
    End Sub

    Sub BajaFamilia(Familia As String)
        FamiliaDat.BajaFamilia(Familia)
    End Sub
    Sub ReactivarFamilia(Familia As String)
        FamiliaDat.ReactivarFamilia(Familia)
    End Sub

End Class
