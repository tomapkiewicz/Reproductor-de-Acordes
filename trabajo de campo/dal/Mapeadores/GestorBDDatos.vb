Public Class GestorBdDatos
    Dim coma As New DAL_S.Comando()

    Public Sub DeshabilitarBD()
        coma.EjecutarSP("BD_Deshabilitar")
    End Sub
    Public Sub HabilitarBD()
        coma.EjecutarSP("BD_Habilitar")
    End Sub

End Class
