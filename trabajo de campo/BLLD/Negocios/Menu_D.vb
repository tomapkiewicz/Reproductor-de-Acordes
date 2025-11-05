Public Class Menu_D

    Dim MenuDat As New DAL.MenuDatos

    Function TraerMenu(queidioma As String) As List(Of BLLS.Menu_S)
        Return MenuDat.TraerMenu(queidioma)
    End Function


End Class
