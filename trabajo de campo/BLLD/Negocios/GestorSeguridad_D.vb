Public Class GestorSeguridad_D
    Dim GestorSeguridadDatos As New DAL.GestorSeguridadDatos

    Public Sub RealizarRespaldo(Ruta As String)
        GestorSeguridadDatos.RealizarRespaldo(Ruta)
    End Sub
    Public Sub RealizarRestauracion(Ruta As String, rutaMdf As String)
        GestorSeguridadDatos.RealizarRestauracion(Ruta, rutaMdf)
    End Sub

End Class
