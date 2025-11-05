Public Class BItacora_D

    Private mibitacora As New DAL.Bitacora

    Sub EscribirHistorial(queBitacora As BLLS.Bitacora_S)
        mibitacora.EscribirHistorial(queBitacora)
    End Sub

    Function verHistorial() As List(Of BLLS.Bitacora_S)
        Return mibitacora.VerHistorial
    End Function

    Function VerHistorial(quebitacora As BLLS.Bitacora_S) As List(Of BLLS.Bitacora_S)
        Return mibitacora.VerHistorial(quebitacora)
    End Function


End Class
