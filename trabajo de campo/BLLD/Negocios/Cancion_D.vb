Public Class Cancion_D
    Private miCancion As New DAL.CancionDatos

    Sub GuardarCancion(quecancion As BLLS.Cancion_S)
        miCancion.GuardarCancion(quecancion)
    End Sub

    Function TraerCanciones(queUsuario As BLLS.Usuario_S) As List(Of BLLS.Cancion_S)
        Return miCancion.TraerCanciones(queUsuario)
    End Function
    Sub LlenarAcordes(quecancion As BLLS.Cancion_S)
        miCancion.LlenarAcordes(quecancion)
    End Sub
    Sub eliminarCancion(quecancion As BLLS.Cancion_S)
        miCancion.EliminarCancion(quecancion)
    End Sub

End Class
