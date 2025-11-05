Imports Toub.Sound.Midi

Public Class CancionVista

#Region "Campos"
    Dim CompasSeleccionado As Compas
    Public cancionSeleccionada As BLLS.Cancion_S
    Public Cancion_S As BLLS.Cancion_S
    Public cancion_D As BLLD.Cancion_D
    Dim constructor As ConstructorDeSecuencia
    Dim A As New BLLS.PatronRitmico_S(1)
    Dim B As New BLLS.PatronRitmico_S(2)
    Dim C As New BLLS.PatronRitmico_S(3)

    Public Patrones() As BLLS.PatronRitmico_S = {A, B, C}
    Public PatronSeleccionado As BLLS.PatronRitmico_S = A
    Public colores() As Color = {Color.LightCyan, Color.White, Color.LightCyan}
    Public coloresAux() As Color = {Color.LightCyan, Color.LightGreen, Color.LightPink}

#End Region

#Region "Propiedades"
    Private WithEvents _compases As New List(Of Compas)
    Public Property Compases() As List(Of Compas)
        Get
            Return _compases
        End Get
        Set(ByVal value As List(Of Compas))
            _compases = value
        End Set
    End Property
    Shared _instancia As CancionVista
    Shared ReadOnly Property Instancia As CancionVista
        Get
            If _instancia Is Nothing Then
                _instancia = New CancionVista
            End If
            Return _instancia
        End Get

    End Property

#End Region

#Region "Metodos"
    Sub ActualizarHandlers()
        For Each compas As Compas In Me.Compases
            AddHandler compas.Event_CompasMouseUp, AddressOf CompasMouseUp
            AddHandler compas.Event_CompasmouseDown, AddressOf compasMouseDown
            AddHandler compas.Event_CompasmouseMove, AddressOf compasMouseMove
        Next
    End Sub

    Sub CargarControlesDeUsuario(Cancion_S As BLLS.Cancion_S)
        Me.Compases.Clear()

        Dim acordes As New List(Of Acorde)
        For Each Compas As BLLS.Compas_S In Cancion_S.Compases
            acordes.Clear()
            For Each Acorde_S As BLLS.Acorde_S In Compas.Acordes
                acordes.Add(New Acorde(Acorde_S))
            Next
            Me.Compases.Add(New Compas(Compas.Verso, acordes, Compas.Orden, Compas.PatronRitmico))
        Next
        ActualizarHandlers()
    End Sub

    Sub LlenarCancion(quecancion_S As BLLS.Cancion_S)
        Me.Compases.Clear()
        cancion_D.LlenarAcordes(Cancion_S)
        CargarPatrones(quecancion_S)
        CargarControlesDeUsuario(Cancion_S)
    End Sub

    Sub CargarPatrones(quecancion_S As BLLS.Cancion_S)
        For Each Compas As BLLS.Compas_S In quecancion_S.Compases
            Patrones(Compas.PatronRitmico.IdPatron - 1) = Compas.PatronRitmico
        Next

    End Sub

    Sub CargarEstaticoDeControles()
        ReasignarNumerosdeOrden()

        Me.Cancion_S.Compases.Clear()
        Dim AcordesAux As New List(Of BLLS.Acorde_S)


        For Each Compas As Compas In Me.Compases

            AcordesAux = New List(Of BLLS.Acorde_S)
            For Each Acorde As Acorde In Compas.Acordes
                AcordesAux.Add(Acorde.AcordeVista.acorde_S)
            Next
            Compas.Compas_S.Acordes = AcordesAux
            Compas.Compas_S.PatronRitmico = Compas.Patron

            Me.Cancion_S.Compases.Add(Compas.Compas_S)

        Next

        ActualizarHandlers()
    End Sub

    Sub IncrementarSemitono()
        Me.Compases.Clear()
        Dim acordes As New List(Of Acorde)
        For Each Compas As BLLS.Compas_S In Cancion_S.Compases
            acordes.Clear()
            For Each Acorde_S As BLLS.Acorde_S In Compas.Acordes
                Acorde_S.Raiz = IIf(Acorde_S.Raiz = 11, 0, Acorde_S.Raiz + 1)
                Acorde_S.Nota1 = IIf(Acorde_S.Nota1 = 11, 0, Acorde_S.Nota1 + 1)
                Acorde_S.Nota2 = IIf(Acorde_S.Nota2 = 11, 0, Acorde_S.Nota2 + 1)
                Acorde_S.Nota3 = IIf(Acorde_S.Nota3 = 11, 0, Acorde_S.Nota3 + 1)
                Acorde_S.Bajo = IIf(Acorde_S.Bajo = 11, 0, Acorde_S.Bajo + 1)
                acordes.Add(New Acorde(Acorde_S))
            Next
            Me.Compases.Add(New Compas(Compas.Verso, acordes, Compas.Orden))
        Next
        Me.CargarControlesDeUsuario(Me.Cancion_S)
    End Sub
    Sub DecrementarSemitono()
        Me.Compases.Clear()
        Dim acordes As New List(Of Acorde)
        For Each Compas As BLLS.Compas_S In Cancion_S.Compases
            acordes.Clear()
            For Each Acorde_S As BLLS.Acorde_S In Compas.Acordes
                Acorde_S.Raiz = IIf(Acorde_S.Raiz = 0, 11, Acorde_S.Raiz - 1)
                Acorde_S.Nota1 = IIf(Acorde_S.Nota1 = 0, 11, Acorde_S.Nota1 - 1)
                Acorde_S.Nota2 = IIf(Acorde_S.Nota2 = 0, 11, Acorde_S.Nota2 - 1)
                Acorde_S.Nota3 = IIf(Acorde_S.Nota3 = 0, 11, Acorde_S.Nota3 - 1)
                Acorde_S.Bajo = IIf(Acorde_S.Bajo = 0, 11, Acorde_S.Bajo - 1)
                acordes.Add(New Acorde(Acorde_S))
            Next
            Me.Compases.Add(New Compas(Compas.Verso, acordes, Compas.Orden))
        Next
        Me.CargarControlesDeUsuario(Me.Cancion_S)
    End Sub

    Sub ReasignarNumerosdeOrden()
        Dim i As Integer = 1
        For Each Compas As Compas In Compases
            Compas.Compas_S.Orden = i
            If Compas IsNot Nothing Then
                i += 1
            End If
        Next
    End Sub

    Public Function CrearSecuencia() As MidiSequence
        constructor = New ConstructorDeSecuencia
        Return constructor.CrearSecuencia(Me.Cancion_S)
    End Function

    Sub Reproducir()
        constructor = New ConstructorDeSecuencia
        MidiPlayer.Play(constructor.CrearSecuencia(Me.Cancion_S))
        MidiPlayer.CloseMidi()
    End Sub

    Sub Reproducir(quecancion As BLLS.Cancion_S)
        constructor = New ConstructorDeSecuencia
        MidiPlayer.Play(constructor.CrearSecuencia(quecancion))
        MidiPlayer.CloseMidi()
    End Sub

    Sub ExportarMidi(rutaCompleta As String)
        MidiPlayer.ExportFile(Me.CrearSecuencia, rutaCompleta)

    End Sub
#End Region

#Region "Eventos"
    Public Event Event_CompasMouseUp(sender As Object, e As MouseEventArgs)
    Sub CompasMouseUp(sender As Object, e As MouseEventArgs)

        Dim compas As Compas = DirectCast(sender, Compas)
        Dim clickIzquierdo As Boolean = IIf(e.Button = MouseButtons.Left, True, False)


        If e.Button = MouseButtons.Right Then
            Dim cms = New ContextMenuStrip
            Dim item1 = cms.Items.Add("Eliminar compas")
            item1.Tag = 1
         
            AddHandler item1.MouseDown, AddressOf Me.eliminarCompas

            Dim item3 = cms.Items.Add("Nuevo Acorde")
            item3.Tag = 3
             AddHandler item3.MouseDown, AddressOf Me.AgregarAcorde
            CompasSeleccionado = compas
            cms.Show(compas, e.Location)
        End If
        RaiseEvent Event_CompasMouseUp(sender, e)
    End Sub
    Public Event Event_CompasMouseDown(sender As Object, e As EventArgs)
    Sub compasMouseDown(sender As Object, e As MouseEventArgs)
        RaiseEvent Event_CompasMouseDown(sender, e)
    End Sub
    Public Event Event_CompasMouseMove(sender As Object, e As EventArgs)
    Sub compasMouseMove(sender As Object, e As MouseEventArgs)
        RaiseEvent Event_CompasMouseMove(sender, e)
    End Sub
    Public Event Event_CompasActualizado(sender As Object, e As EventArgs)
    Sub eliminarCompas(sender As Object, e As EventArgs)

        Dim ee As MouseEventArgs = e
        
        If ee.Button = MouseButtons.Left Then
            Compases.Remove(Compases.Find(Function(X) X.Compas_S.Orden = CompasSeleccionado.Compas_S.Orden))
            Me.ReasignarNumerosdeOrden()
            For Each Compas As Compas In Compases
                Compas.ordenarPorPocision()
            Next
            Me.CargarEstaticoDeControles()
            RaiseEvent Event_CompasActualizado(sender, e)

        End If
    End Sub
    Sub AgregarAcorde(sender As Object, e As EventArgs)
        Compases(CompasSeleccionado.Compas_S.Orden - 1).AgregarAcorde("A")
        RaiseEvent Event_CompasActualizado(sender, e)
    End Sub
    'Sub AgregarCompas(sender As Object, e As EventArgs)
    '    For Each compas As Compas In Compases
    '        If compas.Compas_S.Orden > CompasSeleccionado.Compas_S.Orden Then compas.Compas_S.Orden += 1
    '    Next
    '    Compases.Add(New Compas(CompasSeleccionado.Verso.Text, Nothing, CompasSeleccionado.Compas_S.Orden + 1))
    '    Me.CargarEstaticoDeControles()
    '    RaiseEvent Event_CompasActualizado(sender, e)
    'End Sub
#End Region

#Region "Constructores"
    Private Sub New()
        cancion_D = New BLLD.Cancion_D
        Cancion_S = New BLLS.Cancion_S(Singleton.Instancia.UsuarioActual.Usuario)
    End Sub
#End Region

 
End Class
