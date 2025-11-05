Public Class Generador
    Dim cancion As CancionVista = CancionVista.Instancia
    Sub New(quepanel As Panel, quetexto As RichTextBox, quecompas As Compas)
        Panel1 = quepanel
        RichTextbox1 = quetexto
        Compas = quecompas
    End Sub

    Private _panel1 As Panel
    Public Property Panel1() As Panel
        Get
            Return _panel1
        End Get
        Set(ByVal value As Panel)
            _panel1 = value
        End Set
    End Property

    Private _richTextbox As RichTextBox
    Public Property RichTextbox1() As RichTextBox
        Get
            Return _richTextbox
        End Get
        Set(ByVal value As RichTextBox)
            _richTextbox = value
        End Set
    End Property

    Private _compas As Compas
    Public Property Compas() As Compas
        Get
            Return _compas
        End Get
        Set(ByVal value As Compas)
            _compas = value
        End Set
    End Property


    Sub Generar()
        Panel1.Controls.Clear()
        cancion.Cancion_S.Compases.Clear()
        cancion.Compases.Clear()


        Dim i As Integer = 1
        Dim sonacordes As Boolean = True
        Dim palabras As String()

        Dim acordes As New List(Of Acorde)
        Dim acordesX As List(Of Acorde)
        Dim mivalidador As New BLLD.ValidadorAcordes_D

        For Each linea In RichTextBox1.Lines

            sonacordes = True
            palabras = linea.Split(" ")
            For Each palabra As String In palabras
                palabra = Replace(palabra, "-", "", 1, -1, CompareMethod.Text)
                If mivalidador.validarAcorde(palabra) = False And palabra <> "" Then
                    sonacordes = False
                End If
            Next
            For Each palabra As String In palabras
                If sonacordes And mivalidador.validarAcorde(palabra) Then
                    acordes.Add(New Acorde(palabra))
                End If
            Next
            acordesX = acordes
            If sonacordes = False Then
                If acordesX IsNot Nothing Then
                    Compas = New Compas(linea, acordesX, i)
                    acordes.Clear()
                Else
                    Compas = New Compas(linea, i)
                End If
                AddHandler Compas.MouseDown, AddressOf Editar_cancion.Editar_cancion_MouseDown
                AddHandler Compas.MouseUp, AddressOf Editar_cancion.Editar_cancion_MouseUp
                AddHandler Compas.MouseMove, AddressOf Editar_cancion.Editar_cancion_MouseMove
                Compas.Patron = cancion.Patrones(0)
                cancion.Compases.Add(Compas)
                i += 1
            End If
        Next
        cancion.CargarEstaticoDeControles()
        Editar_cancion.CargarPanel()
    End Sub

End Class
