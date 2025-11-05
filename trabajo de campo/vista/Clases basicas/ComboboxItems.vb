Public Class ComboboxItems
    Sub New(queTexto As String, quevalor As String)
        _texto = queTexto
        _valor = quevalor
    End Sub

    Private _texto As String
    Public Property Texto() As String
        Get
            Return _texto
        End Get
        Set(ByVal value As String)
            _texto = value
        End Set
    End Property

    Private _valor As String
    Public Property Valor() As String
        Get
            Return _valor
        End Get
        Set(ByVal value As String)
            _valor = value
        End Set
    End Property

    Shared miidioma As New IdiomaVista
    Shared obteneritemIdioma As List(Of ComboboxItems)

    Shared Sub cargarIdiomas(quecombo As ComboBox)
        obteneritemIdioma = New List(Of ComboboxItems)
        For Each idioma As BLLS.Idioma_S In miidioma.idiomaD.TraerIdiomas
            obteneritemIdioma.Add(New ComboboxItems(idioma.Nombre, idioma.Id))
        Next
        quecombo.DataSource = obteneritemIdioma
        quecombo.DisplayMember = "Texto"
        quecombo.ValueMember = "Valor"
    End Sub
End Class
