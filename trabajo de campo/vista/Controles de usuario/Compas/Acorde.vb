Public Class Acorde

#Region "Campos"
    Private ValidadorAcordes As New BLLD.ValidadorAcordes_D
#End Region

#Region "Propiedades"
    Private _Movimiento As Boolean = False
    Public Property Movimiento() As Boolean
        Get
            Return _Movimiento
        End Get
        Set(ByVal value As Boolean)
            _Movimiento = value
        End Set
    End Property

    Public Property Texto() As String
        Get
            Return Acordetxt.Text
        End Get
        Set(ByVal value As String)
            Acordetxt.Text = value
        End Set
    End Property

    Private _validez As Boolean
    Public Property Validez() As Boolean
        Get
            Return _validez
        End Get
        Set(ByVal value As Boolean)
            _validez = value
        End Set
    End Property

    Private _acordeVista As New AcordeVista
    Public Property AcordeVista() As AcordeVista
        Get
            Return _acordeVista
        End Get
        Set(ByVal value As AcordeVista)
            _acordeVista = value
        End Set
    End Property

#End Region

#Region "Eventos"

    Public Event Event_Acorde_TextChanged(sender As Object, e As EventArgs)
    Private Sub Acordes_TextChanged(sender As System.Windows.Forms.TextBox, e As EventArgs) Handles Acordetxt.KeyUp
        Pintar(sender)
        Ajustar(sender)
        Me.AcordeVista.acorde_S = Me.AcordeVista.acorde_D.Convertir(sender.Text)
        RaiseEvent Event_Acorde_TextChanged(sender, e)
    End Sub

    Public Event Event_AcordeMouseDown(sender As Object, e As Windows.Forms.MouseEventArgs)
    Private Sub MoverArea_MouseDown(sender As System.Object, e As Windows.Forms.MouseEventArgs) Handles MoverArea.MouseDown
        Try
            '  Dim ee As New HandledMouseEventArgs(e.Button, e.Clicks, e.Location.X, e.Location.Y, e.Delta)
            If e.Button = Windows.Forms.MouseButtons.Right Then
                RaiseEvent Event_AcordeClick(Me, e)
            ElseIf e.Button = Windows.Forms.MouseButtons.Left Then
                RaiseEvent Event_AcordeMouseDown(Me, e)
            End If
        Catch ex As Exception

        End Try

    End Sub

    Public Event Event_AcordeMouseUp(sender As Object, e As Windows.Forms.MouseEventArgs)
    Private Sub MoverArea_MouseUP(sender As System.Object, e As Windows.Forms.MouseEventArgs) Handles MoverArea.MouseUp
        Try
            '  Dim ee As New HandledMouseEventArgs(e.Button, e.Clicks, e.Location.X, e.Location.Y, e.Delta)
            RaiseEvent Event_AcordeMouseUp(Me, e)
        Catch ex As Exception

        End Try

    End Sub

    Public Event Event_AcordeMouseMove(sender As Object, e As Windows.Forms.MouseEventArgs)
    Private Sub MoverArea_MouseMove(sender As System.Object, e As Windows.Forms.MouseEventArgs) Handles MoverArea.MouseMove
        Try
            '    Dim ee As New HandledMouseEventArgs(e.Button, e.Clicks, e.Location.X, e.Location.Y, e.Delta)
            RaiseEvent Event_AcordeMouseMove(Me, e)

        Catch ex As Exception

        End Try
    End Sub

    Public Event Event_AcordeClick(sender As Object, e As Windows.Forms.MouseEventArgs)
    Private Sub MoverArea_MouseClick(sender As System.Object, e As Windows.Forms.MouseEventArgs) Handles MoverArea.MouseClick
    End Sub

#End Region

#Region "Metodos"
    Sub Pintar(AcordeTextbox As System.Windows.Forms.TextBox)
        If ValidadorAcordes.validarAcorde(AcordeTextbox.Text) Then
            AcordeTextbox.ForeColor = Color.Black
        Else
            AcordeTextbox.ForeColor = Color.Red
        End If
    End Sub

    Sub Ajustar(AcordeTextbox As System.Windows.Forms.TextBox)
        With AcordeTextbox
            Dim g As Graphics = .CreateGraphics
            .Width = g.MeasureString(.Text, .Font).Width + 10
            Me.MoverArea.Width = .Width

            g.Dispose()
        End With
    End Sub

#End Region

#Region "Constructores"
    Sub New()
        Me.New("A")
    End Sub

    Sub New(quetexto As String)
        ' Llamada necesaria para el diseñador.
        InitializeComponent()
        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

        MoverArea.Left = Acordetxt.Left
        Acordetxt.MaxLength = 10
        MoverArea.Top = Acordetxt.Top - Acordetxt.Height
        MoverArea.Width = Acordetxt.Width
        MoverArea.Top = Acordetxt.Top - MoverArea.Height
        Me.AutoSize = True
        Me.AcordeVista.acorde_S = Me.AcordeVista.acorde_D.Convertir(quetexto)
        If Me.AcordeVista.acorde_S Is Nothing Then Return
        Me.Acordetxt.Text = quetexto
        Me.pintar(Me.Acordetxt)
        Me.Ajustar(Me.Acordetxt)

        Me.Validez = ValidadorAcordes.ValidarAcorde(quetexto)
    End Sub

    Sub New(queacorde As BLLS.Acorde_S)
        Me.New(queacorde.Nombre)
        Me.AcordeVista.acorde_S.Compas = queacorde.Compas
    End Sub

#End Region


End Class
