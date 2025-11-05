Public Class PatenteVista
    Public PatenteS As BLLS.Patente_S
    Public PatenteD As BLLD.Patente_D

    Sub New()
        PatenteS = New BLLS.Patente_S
        PatenteD = New BLLD.Patente_D
    End Sub
End Class
