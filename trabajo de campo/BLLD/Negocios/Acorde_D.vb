Public Class Acorde_D 
    Private miAcorde As New DAL.AcordeDatos
     
    Function Convertir(acorde As String) As BLLS.Acorde_S
        Return miAcorde.Convertir(acorde)
    End Function

  
End Class
 