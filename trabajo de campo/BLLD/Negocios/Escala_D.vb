Public Class Escala_D
    Dim Escaladat As New DAL.EscalaDatos
    Public Sub cargarEscala(queacorde As BLLS.Acorde_S)
        Escaladat.CargarEscala(queacorde)
    End Sub
End Class
