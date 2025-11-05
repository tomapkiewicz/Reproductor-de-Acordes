Imports Toub.Sound.Midi
Public Class Compas

#Region "Campos"
    Dim AcordeSeleccionado As Acorde = Nothing
    '  Dim WithEvents ac As New Acorde
    Dim X As Integer = 10
    Dim EAux As MouseButtons
#End Region

#Region "Eventos"

    Private Sub Compas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Verso.Top = Panel1.Top + Panel1.Height
        Me.Height = Panel1.Height + Verso.Height
        Verso.Width = Me.Width - 30
        Panel1.Width = Me.Width - 30
        Verso.Left = Me.Left
        Panel1.Left = Me.Left
    End Sub

#Region "Eventos: Acorde"

    Sub AcordeClick(sender As Object, e As MouseEventArgs)
        Dim acorde As Acorde = DirectCast(sender, Acorde)
        EAux = e.Button
        Dim cms = New ContextMenuStrip

        Dim item1 = cms.Items.Add("Copiar acorde")
        item1.Tag = 1
        AddHandler item1.Click, AddressOf AgregarAcorde
        Dim item2 = cms.Items.Add("Eliminar acorde")
        item2.Tag = 2
        AddHandler item2.Click, AddressOf EliminarAcorde
        Dim item3 = cms.Items.Add("Reproducir acorde")
        item3.Tag = 3
        AddHandler item3.Click, AddressOf ReproducirAcorde
        AcordeSeleccionado = acorde
        cms.Show(acorde, e.Location)
    End Sub

    Sub AcordeMouseDown(sender As Object, e As Windows.Forms.MouseEventArgs)
        Dim acorde As Acorde = DirectCast(sender, Acorde)
        acorde.Movimiento = True
        AcordeSeleccionado = acorde
    End Sub

    Sub AcordeMouseUp(sender As Object, e As Windows.Forms.MouseEventArgs) Handles Me.MouseUp
        Try
            For Each acorde As Acorde In Acordes
                acorde.Movimiento = False
            Next
            If e.Button = Windows.Forms.MouseButtons.Left And TypeOf (sender) Is Acorde Then ReproducirAcorde(sender, e)
            ordenarPorPocision()
        Catch ex As Exception
        End Try
    End Sub

    Sub AcordeMouseMove(sender As Object, e As Windows.Forms.MouseEventArgs)
        Try
            Static oldX, oldY As Integer
            If TypeOf (sender) Is Acorde Then
                Dim queacorde As Acorde = sender
                If queacorde.Movimiento Then
                    queacorde.Location = New Point(queacorde.Left + e.X - oldX, queacorde.Top)
                Else
                    oldX = e.X
                    oldY = e.Y
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    Sub AcordeTextChanged(sender As Object, e As KeyEventArgs)
        Me.ordenarPorPocision()
    End Sub

#End Region

#Region "Eventos: Compas"
    Sub Compas_Click(sender As Object, e As MouseEventArgs) Handles Me.Click
        EAux = e.Button
    End Sub

    Public Event Event_CompasMouseUp(sender As Object, e As Windows.Forms.MouseEventArgs)
    Private Sub Panel1_MouseUP(sender As System.Object, e As Windows.Forms.MouseEventArgs) Handles Panel1.MouseUp, Verso.MouseUp
        RaiseEvent Event_CompasMouseUp(Me, e)
    End Sub

    Public Event Event_CompasmouseDown(sender As Object, e As Windows.Forms.MouseEventArgs)
    Private Sub Panel1_mouseDown(sender As System.Object, e As Windows.Forms.MouseEventArgs) Handles Panel1.MouseDown, Verso.MouseDown
        RaiseEvent Event_CompasmouseDown(Me, e)
    End Sub

    Public Event Event_CompasmouseMove(sender As Object, e As Windows.Forms.MouseEventArgs)
    Private Sub Panel1_mouseMove(sender As System.Object, e As Windows.Forms.MouseEventArgs) Handles Panel1.MouseMove, Verso.MouseMove
        RaiseEvent Event_CompasmouseMove(Me, e)
    End Sub

#End Region

#End Region

#Region "Metodos"

    Sub AgregarAcorde(sender As Object, e As EventArgs)
        If EAux = MouseButtons.Right Then
            AgregarAcorde(AcordeSeleccionado.Acordetxt.Text)
        End If
    End Sub

    Sub agregarAcorde(queTexto As String)
        Dim nuevoAcorde As New Acorde(queTexto)
        X += nuevoAcorde.Width + 15
        If Acordes.Count > 0 Then
            X = Acordes(Acordes.Count - 1).Left + Acordes(Acordes.Count - 1).Width + 5
        End If
        nuevoAcorde.Left = X
        AddHandler nuevoAcorde.Event_AcordeMouseDown, AddressOf AcordeMouseDown
        AddHandler nuevoAcorde.Event_AcordeMouseUp, AddressOf AcordeMouseUp
        AddHandler nuevoAcorde.Event_AcordeMouseMove, AddressOf AcordeMouseMove
        AddHandler nuevoAcorde.Event_AcordeClick, AddressOf AcordeClick
        AddHandler nuevoAcorde.Event_Acorde_TextChanged, AddressOf AcordeTextChanged
        Acordes.Add(nuevoAcorde)
        Acordes_S.Add(nuevoAcorde.AcordeVista.acorde_S)
        Me.Compas_S.Acordes = Acordes_S
        If nuevoAcorde.AcordeVista.acorde_S IsNot Nothing Then nuevoAcorde.AcordeVista.acorde_S.Compas = Me.Compas_S
        Panel1.Controls.Add(nuevoAcorde)
        pintarAcordes()
        ordenarPorPocision()
        AsignarPosiciones()

        nuevoAcorde.MoverArea.BackColor = Color
    End Sub

    Sub EliminarAcorde(sender As Object, e As EventArgs)
        If EAux = MouseButtons.Right Then
            Me.Acordes.Remove(AcordeSeleccionado)
            AcordeSeleccionado.Dispose()

            ordenarPorPocision()
        End If
    End Sub

    Sub ReproducirAcorde(sender As Object, e As EventArgs)

        MidiPlayer.CloseMidi()
        MidiPlayer.OpenMidi()
        Dim zero, d As Byte
        Dim notenum As Byte
        d = 127

        Dim acordeS As BLLS.Acorde_S = AcordeSeleccionado.AcordeVista.acorde_S
        If acordeS Is Nothing Then Return

        notenum = acordeS.Raiz + (12 * 4)
        MidiPlayer.Play(New NoteOn(0, zero, notenum, d))
        notenum = acordeS.Nota1 + (12 * 4)
        MidiPlayer.Play(New NoteOn(0, zero, notenum, d))
        notenum = acordeS.Nota2 + (12 * 4)
        MidiPlayer.Play(New NoteOn(0, zero, notenum, d))
        notenum = acordeS.Nota3 + (12 * 4)
        MidiPlayer.Play(New NoteOn(0, zero, notenum, d))
        notenum = acordeS.Bajo + (12 * 3)
        MidiPlayer.Play(New NoteOn(0, zero, notenum, d))

    End Sub

    Sub ordenarPorPocision()
        If Me.Acordes.Count > 0 Then
            Dim a = Me.Acordes(Me.Acordes.Count - 1)
            If a IsNot Nothing Then
                If a.AcordeVista.acorde_S IsNot Nothing Then
                    Me.Acordes.Sort(Function(Y, X) Y.Left.CompareTo(X.Left))
                    For i As Integer = 1 To Me.Acordes.Count
                        Dim EsteAcorde As BLLS.Acorde_S = Me.Acordes(i - 1).AcordeVista.acorde_S
                        If EsteAcorde IsNot Nothing Then
                            EsteAcorde.Orden = i
                            EsteAcorde.Compas = Me.Compas_S
                            Me.Acordes(i - 1).Ajustar(Me.Acordes(i - 1).Acordetxt)
                        End If
                    Next

                End If
            End If
        End If

        If Me.Compas_S.Orden Mod 2 = 0 Then
            Panel1.BackColor = Color.WhiteSmoke
        Else : Panel1.BackColor = Color.White
        End If
        Verso.BackColor = Panel1.BackColor

    End Sub


    Sub AsignarPosiciones()
        Dim xx = 10
        '  Me.Acordes.Sort(Function(Y, X) Y.Left.CompareTo(X.Left))
        For Each queAcorde As Acorde In Acordes
            queAcorde.Left = xx
            xx += 75
        Next
    End Sub

    Sub ActualizarPanel()
        For i As Integer = 1 To 5
            For Each contrl As Control In Panel1.Controls
                If TypeOf (contrl) Is Acorde Then Panel1.Controls.Remove(contrl)
            Next
        Next
        For Each Acorde As Acorde In Acordes
            Panel1.Controls.Add(Acorde)
        Next
    End Sub


    Sub actualizarAcordes()
        PintarAcordes()
        AsignarPosiciones()
        ordenarPorPocision()
        ActualizarPanel()
        ActualizarHandlers()
    End Sub

    Sub pintarAcordes()
        For Each Acorde As Acorde In Acordes
            Acorde.MoverArea.BackColor = Color
        Next
    End Sub

    Sub ActualizarHandlers()
        For Each acorde As Acorde In Acordes
            AddHandler acorde.Event_AcordeMouseDown, AddressOf AcordeMouseDown
            AddHandler acorde.Event_AcordeMouseUp, AddressOf AcordeMouseUp
            AddHandler acorde.Event_AcordeMouseMove, AddressOf AcordeMouseMove
            AddHandler acorde.Event_AcordeClick, AddressOf AcordeClick
            AddHandler acorde.Event_Acorde_TextChanged, AddressOf AcordeTextChanged
        Next
    End Sub
#End Region

#Region "Propiedades"

    Private _patron As BLLS.PatronRitmico_S
    Public Property Patron() As BLLS.PatronRitmico_S
        Get
            Return _patron
        End Get
        Set(ByVal value As BLLS.PatronRitmico_S)
            _patron = value
            pintarAcordes()
        End Set
    End Property

    Private _color As Color
    Public ReadOnly Property Color() As Color
        Get
            Return CancionVista.Instancia.coloresAux(Me.Patron.IdPatron - 1)
        End Get
    End Property


    Private _compas_S As New BLLS.Compas_S
    Public Property Compas_S() As BLLS.Compas_S
        Get
            Return _compas_S
        End Get
        Set(ByVal value As BLLS.Compas_S)
            _compas_S = value
            Me.Verso.Text = value.Verso
        End Set
    End Property

    Private WithEvents _acordes_S As New List(Of BLLS.Acorde_S)
    Private ReadOnly Property Acordes_S() As List(Of BLLS.Acorde_S)
        Get
            _acordes_S.Clear()
            For Each Acorde As Acorde In Me.Acordes
                If Acorde.AcordeVista.acorde_S IsNot Nothing Then _acordes_S.Add(Acorde.AcordeVista.acorde_S)
            Next
            Return _acordes_S
        End Get

    End Property

    Private WithEvents _acordes As New List(Of Acorde)
    Public Property Acordes() As List(Of Acorde)
        Get
            Return _acordes
        End Get
        Set(ByVal value As List(Of Acorde))
            _acordes = value

        End Set
    End Property

#End Region

#Region "Constructores"

    Sub New()
        Me.New("por defecto", Nothing, Nothing)
    End Sub

    Sub New(queVerso As String)
        Me.New(queVerso, Nothing, Nothing)
    End Sub

    Sub New(queVerso As String, quepocision As Integer)
        Me.New(queVerso, Nothing, quepocision)
    End Sub

    Sub New(queVerso As String, ByRef queAcordes As List(Of Acorde), queposicion As Integer)
        Me.New(queVerso, queAcordes, queposicion, New BLLS.PatronRitmico_S(1))
    End Sub

    Sub New(queVerso As String, ByRef queAcordes As List(Of Acorde), queposicion As Integer, quepatron As BLLS.PatronRitmico_S)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()
        Me.SuspendLayout()
        Me.Patron = quepatron
        Me.Verso.Text = queVerso
        If queAcordes IsNot Nothing Then
            Me.Acordes.AddRange(queAcordes)
            Me.Compas_S = New BLLS.Compas_S(queposicion, queVerso, Me.Acordes_S)
            actualizarAcordes()
        End If

        Me.ResumeLayout()
    End Sub



#End Region
     
  
End Class
