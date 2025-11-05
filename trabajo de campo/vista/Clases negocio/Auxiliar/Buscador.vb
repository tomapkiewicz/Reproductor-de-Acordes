Public Class Buscador
    Shared Sub Buscar(nombretxt As String, autortxt As String, idioma As String)
        Dim busqueda As String = nombretxt.Replace(" ", "+") + IIf(autortxt <> "", "+" + autortxt.Replace(" ", "+"), "")
        Dim address1 As String = "http://acordes.lacuerda.net/busca.php?canc=0&ord=0&ini=0&exp=" + busqueda
        Dim address2 As String = "http://www.ultimate-guitar.com/search.php?search_type=title&type=300&value=" + busqueda

        Dim direccion As String = ""
        If idioma = "" Then
            direccion = address1
        ElseIf idioma = "In English" Then
            direccion = address2
        ElseIf idioma = "En Español" Then
            direccion = address1
        End If

        Process.Start(direccion)
    End Sub
End Class
