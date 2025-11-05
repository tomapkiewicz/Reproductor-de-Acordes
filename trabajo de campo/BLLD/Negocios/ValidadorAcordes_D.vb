Public Class ValidadorAcordes_D
    Dim mivalidador As New DAL.ValidadorAcordes

    Function validarAcorde(acorde As String) As Boolean
        Return mivalidador.ValidarAcorde(acorde)
    End Function
End Class
