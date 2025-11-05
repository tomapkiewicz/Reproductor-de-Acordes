Public Class Editar_cancion
#Region "Iobservador"
    Implements IObservador

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        nombreLbl.Text = miidiomavista.idiomaD.Traducir("NombreCancion", Idioma)
        AutorLbl.Text = miidiomavista.idiomaD.Traducir("AutorCancion", Idioma)
        TempoLbl.Text = miidiomavista.idiomaD.Traducir("TempoCancion", Idioma)
        GuardadasLbl.Text = miidiomavista.idiomaD.Traducir("GuardadasCancion", Idioma)
        TonalidadLbl.Text = miidiomavista.idiomaD.Traducir("TonalidadCancion", Idioma)
        buscarBtn.Text = miidiomavista.idiomaD.Traducir("buscarCancion", Idioma)
    End Sub

#End Region

#Region "Campos"
    Dim WithEvents Panel1 As New Panel
    Dim aux As Integer = -2, CancionSeleccionada As String
    Dim y As Integer = 20, X As Integer = Me.Left + 20
    Dim WithEvents cancion As CancionVista = CancionVista.Instancia
    Dim WithEvents compas As Compas
    Dim miidiomavista As New IdiomaVista
    Dim numerador As Integer = 4
    Dim denominador As Integer = 2
    Dim moviendo As Boolean
    Dim PuntoI, PuntoF As Point
    Dim lbl As Label
    Dim ancho, alto As Integer
    Dim compasesSeleccionados As New List(Of Compas)
    Dim compasesPatron() As List(Of Compas) = {New List(Of Compas), New List(Of Compas), New List(Of Compas)}
    Dim iman As Boolean = False
#End Region

#Region "Metodos"

    Sub actualizarCancionesCombo()
        Dim BindingSource1 As New BindingSource
        BindingSource1.DataSource = cancion.cancion_D.TraerCanciones(Singleton.Instancia.UsuarioActual)
        CancionesCmb.DataSource = BindingSource1
        CancionesCmb.DisplayMember = "NombreAutor"
    End Sub
    Sub cargarCanciondeCombo()
        If CancionesCmb.SelectedIndex = -1 Then Return
        Try
            Dim bs As BindingSource = CancionesCmb.DataSource
            Dim canciones As List(Of BLLS.Cancion_S) = bs.DataSource
            cancion.Cancion_S = canciones(CancionesCmb.SelectedIndex)
            cargarControlesDeCancion()
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub
    Sub CargarPanel()
        Panel1.Controls.Clear()
        Panel1.Padding = New Padding(0)
        Panel1.AutoScroll = True

        RichTextBox1.Clear()
        y = 20
        X = Me.Left + 20
        Dim i As Integer = 0
        Dim lineaAcordes As String = ""

        For Each Compas As Compas In cancion.Compases
            Compas.Location = New Point(X, y)
            y += Compas.Height
            AddHandler Compas.MouseDown, AddressOf Editar_cancion_MouseDown
            AddHandler Compas.MouseUp, AddressOf Editar_cancion_MouseUp
            AddHandler Compas.MouseMove, AddressOf Editar_cancion_MouseMove

            panel1.Controls.Add(Compas)
            Pintar(Compas)
            lineaAcordes = ""
            For Each Acorde As Acorde In Compas.Acordes
                lineaAcordes += Acorde.Acordetxt.Text + "  "
            Next
            i += 1
            RichTextBox1.Text += lineaAcordes + vbCrLf
            RichTextBox1.Text += Compas.Verso.Text + vbCrLf
            i += 1
        Next

    End Sub
    Sub Pintar(compas As Compas)
        Dim p As BLLS.PatronRitmico_S = cancion.Patrones(compas.Patron.IdPatron - 1)
        compas.Patron = p
        compas.Compas_S.PatronRitmico = p
        For Each Acorde As Acorde In compas.Acordes
            Acorde.MoverArea.BackColor = cancion.coloresAux(compas.Patron.IdPatron - 1)
        Next
    End Sub
    Sub cargarControlesDeCancion()
        ValorTempoLbl.Text = cancion.Cancion_S.Tempo
        Nombretxt.Text = cancion.Cancion_S.Nombre
        AutorTxt.Text = cancion.Cancion_S.Autor

        If cancion.Cancion_S.Numerador = 3 Then
            compasCmb.SelectedItem = "3/4"
        Else
            compasCmb.SelectedItem = "4/4"
        End If

    End Sub

    Dim PosCopiados As Integer
    Dim PosSeleccionados As Integer
    Private Sub compasesAutomaticos()
        If compasesSeleccionados.Count = 0 Then Return
        If compasesPatron(cancion.PatronSeleccionado.IdPatron - 1).Count = 0 Then
            PosCopiados = compasesSeleccionados.Min(Function(Y) Y.Compas_S.Orden) - 1
        Else
            PosSeleccionados = compasesSeleccionados.Min(Function(Y) Y.Compas_S.Orden) - 1
        End If


        Dim quecompas As Compas = Nothing
        Dim QueAcordes As New List(Of Acorde)
        Dim QueAcordesAux As New List(Of Acorde)
        'CompasesPatronSeleccionado es la referencia para llenar la lista de CompasesPatron
        Dim CompasesPatronSeleccionado As List(Of Compas) = compasesPatron(cancion.PatronSeleccionado.IdPatron - 1)

        'Dim Compases As New List(Of Compas)
        'Compases = compasesPatron(cancion.PatronSeleccionado.IdPatron - 1)
        If CompasesPatronSeleccionado.Count = 0 Then

            For Each c In compasesSeleccionados
                QueAcordes = New List(Of Acorde)
                QueAcordes = c.Acordes
                QueAcordesAux = New List(Of Acorde)
                For Each ac As Acorde In QueAcordes
                    QueAcordesAux.Add(New Acorde(ac.Texto))
                Next

                CompasesPatronSeleccionado.Add(New Compas(c.Verso.Text, QueAcordesAux, c.Compas_S.Orden, c.Patron))
            Next
        Else

            For Each c As Compas In compasesSeleccionados

                Dim Modular As Integer = 0
                quecompas = Nothing
                While quecompas Is Nothing
                    quecompas = CompasesPatronSeleccionado.Find(Function(Y) Y.Compas_S.Orden - PosCopiados + Modular = c.Compas_S.Orden - PosSeleccionados)
                    Modular += CompasesPatronSeleccionado.Count
                    If Modular > 1000 Then
                        Throw New Exception("Error en el copiado de acordes imantados")
                        Return
                    End If

                End While
                QueAcordes = New List(Of Acorde)
                QueAcordes = quecompas.Acordes

                If QueAcordes.Count = 0 Then Return
                QueAcordesAux = New List(Of Acorde)
                For Each ac As Acorde In QueAcordes
                    QueAcordesAux.Add(New Acorde(ac.Texto))
                Next
                c.Acordes = New List(Of Acorde)
                c.actualizarAcordes()
                For Each ac As Acorde In QueAcordesAux
                    ac.AcordeVista.acorde_S.Compas.Orden = c.Compas_S.Orden
                Next
                c.Acordes = QueAcordesAux
                c.actualizarAcordes()
            Next
        End If
    End Sub

#End Region

#Region "Eventos"

#Region "Botones"


    Private Sub NuevaCancion_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Controls.Add(Panel1)
        Me.BackColor = Color.White

        Me.WindowState = FormWindowState.Maximized

        Panel1.Left = Nombretxt.Left + Nombretxt.Width + 20
        Panel1.Top = Me.Top + Abtn.Height + 50
        Panel1.Height = Me.Height * 0.9
        Panel1.Width = Me.Width - RichTextBox1.Width - 100 - Nombretxt.Width
        Panel1.Dock = False
        Panel1.AutoScroll = True
        Panel1.Controls.Clear()

        RichTextBox1.Left = Panel1.Left + Panel1.Width + 5
        RichTextBox1.Width = 25 * Me.Width / 100
        RichTextBox1.Height = 100 * Me.Height / 100 - 150
        HScrollBar1.Value = 100
        ValorTempoLbl.Text = HScrollBar1.Value

        GenerarBtn.Left = RichTextBox1.Left
        LimpiarTextoBtn.Left = GenerarBtn.Left + GenerarBtn.Width + 5
        PanelVisibleBtn.Left = LimpiarTextoBtn.Left + LimpiarTextoBtn.Width + 5
        actualizarCancionesCombo()
        cargarControlesDeCancion()
        CargarPanel()
        AddHandler cancion.Event_CompasActualizado, AddressOf CargarPanel



    End Sub

    Private Sub ReproducirBtn_Click(sender As Object, e As EventArgs) Handles ReproducirBtn.Click
        Try

            If ValorTempoLbl.Text <> "" Then cancion.Cancion_S.Tempo = CInt(ValorTempoLbl.Text)
            cancion.Reproducir()
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub GenerarBtn_Click(sender As Object, e As EventArgs) Handles GenerarBtn.Click
        '       Dim generador As New Generador(Panel1, RichTextBox1, compas)
        '         Generador.Generar()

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
                    compas = New Compas(linea, acordesX, i)
                    acordes.Clear()
                Else
                    compas = New Compas(linea, i)
                End If
                AddHandler compas.MouseDown, AddressOf Editar_cancion_MouseDown
                AddHandler compas.MouseUp, AddressOf Editar_cancion_MouseUp
                AddHandler compas.MouseMove, AddressOf Editar_cancion_MouseMove
                compas.Patron = cancion.Patrones(0)
                cancion.Compases.Add(compas)
                i += 1
            End If
        Next
        cancion.CargarEstaticoDeControles()
        CargarPanel()

    End Sub

    Private Sub GuardarBtn_Click(sender As Object, e As EventArgs) Handles GuardarBtn.Click
        For Each compas As Compas In cancion.Compases
            If compas.Patron Is Nothing Then compas.Patron = cancion.Patrones(0)
            If compas.Compas_S.PatronRitmico Is Nothing Then compas.Patron = cancion.Patrones(0)
        Next
        For Each compas As BLLS.Compas_S In cancion.Cancion_S.Compases
            If compas.PatronRitmico Is Nothing Then compas.PatronRitmico = cancion.Patrones(0)
        Next
        If ValorTempoLbl.Text <> "" Then cancion.Cancion_S.Tempo = CInt(ValorTempoLbl.Text)
        cancion.Cancion_S.Nombre = Nombretxt.Text
        cancion.Cancion_S.Autor = AutorTxt.Text

        cancion.CargarEstaticoDeControles()

        cancion.cancion_D.GuardarCancion(cancion.Cancion_S)
        aux = -1
        actualizarCancionesCombo()
        Dim bs As BindingSource = CancionesCmb.DataSource
        Dim canciones As List(Of BLLS.Cancion_S) = bs.DataSource
        CancionesCmb.SelectedItem = canciones.Find(Function(Y) Y.Nombre = CancionSeleccionada)
        CargarPanel()
        MsgBox("La canción se ha guardado exitosamente")
    End Sub

    Private Sub EliminarBtn_Click(sender As Object, e As EventArgs) Handles EliminarBtn.Click
        aux = -1
        Try
            cargarCanciondeCombo()
            cancion.cancion_D.eliminarCancion(cancion.Cancion_S)
            actualizarCancionesCombo()
            Panel1.Controls.Clear()
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub CancionesCmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CancionesCmb.SelectedIndexChanged
        If aux < 0 Then
            aux += 1
            Return
        End If
        Try
            If CancionesCmb.SelectedValue IsNot Nothing Then CancionSeleccionada = CancionesCmb.SelectedValue.nombre
            cargarCanciondeCombo()
            cancion.LlenarCancion(cancion.Cancion_S)
            CargarPanel()
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub Buscar_Click(sender As Object, e As EventArgs) Handles buscarBtn.Click
        'Dim busqueda As String = Nombretxt.Text.Replace(" ", "+") + IIf(AutorTxt.Text <> "", "+" + AutorTxt.Text.Replace(" ", "+"), "")
        'Dim address1 As String = "http://acordes.lacuerda.net/busca.php?canc=0&ord=0&ini=0&exp=" + busqueda
        'Dim address2 As String = "http://www.ultimate-guitar.com/search.php?search_type=title&type=300&value=" + busqueda

        'Dim direccion As String = ""
        'If IdiomaCancion.SelectedItem = "" Then
        '    direccion = address1
        'ElseIf IdiomaCancion.SelectedItem = "In English" Then
        '    direccion = address2
        'ElseIf IdiomaCancion.SelectedItem = "En Español" Then
        '    direccion = address1
        'End If

        'Process.Start(direccion)
        Buscador.Buscar(Nombretxt.Text, AutorTxt.Text, IdiomaCancion.SelectedItem)
    End Sub

    Private Sub Compas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles compasCmb.SelectedIndexChanged
        Select Case compasCmb.SelectedItem
            Case "3/4"
                numerador = 3
            Case "4/4"
                numerador = 4
            Case "2/4"
                numerador = 2
        End Select
        cancion.Cancion_S.Numerador = numerador
    End Sub

    Private Sub IncrementarBtn_Click(sender As Object, e As EventArgs) Handles IncrementarBtn.Click
        Try
            cancion.IncrementarSemitono()
            CargarPanel()
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub
    Private Sub DecrementarBtn_Click(sender As Object, e As EventArgs) Handles DecrementarBtn.Click
        Try
            cancion.DecrementarSemitono()
            CargarPanel()
        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Private Sub LimpiarTexto_Click(sender As Object, e As EventArgs) Handles LimpiarTextoBtn.Click
        RichTextBox1.Clear()
        Panel1.Controls.Clear()
        Me.cancion.Cancion_S = New BLLS.Cancion_S(Singleton.Instancia.UsuarioActual.Usuario)
        cargarControlesDeCancion()
    End Sub

    Private Sub HScrollBar1_Scroll(sender As Object, e As ScrollEventArgs) Handles HScrollBar1.Scroll
        ValorTempoLbl.Text = e.NewValue
    End Sub

    Private Sub ValorTempoLbl_Click(sender As Object, e As EventArgs) Handles ValorTempoLbl.TextChanged
        HScrollBar1.Value = ValorTempoLbl.Text
    End Sub
#End Region
#Region "Botones Partes"
    Private Sub Abtn_Click(sender As Object, e As EventArgs) Handles Abtn.Click
        Bbtn.BackColor = DefaultBackColor
        Cbtn.BackColor = DefaultBackColor
    End Sub

    Private Sub Bbtn_Click(sender As Object, e As EventArgs) Handles Bbtn.Click
        Abtn.BackColor = DefaultBackColor
        Cbtn.BackColor = DefaultBackColor
    End Sub

    Private Sub Cbtn_Click(sender As Object, e As EventArgs) Handles Cbtn.Click
        Bbtn.BackColor = DefaultBackColor
        Abtn.BackColor = DefaultBackColor
    End Sub
    Dim Pintar_ As Boolean
    Private Sub PatronesBtn_Click(sender As Object, e As EventArgs) Handles Abtn.Click, Bbtn.Click, Cbtn.Click
        If sender.BackColor = DefaultBackColor Or sender.backcolor = Color.White Then
            Pintar_ = True
            sender.backcolor = cancion.coloresAux(sender.tag - 1)
            cancion.PatronSeleccionado = cancion.Patrones(sender.tag - 1)
            compasesPatron(sender.tag - 1).Clear()
        Else
            sender.backcolor = DefaultBackColor
            Pintar_ = False
        End If
    End Sub

    Private Sub ImanBtn_Click(sender As Object, e As EventArgs) Handles ImanBtn.Click
        If iman Then
            iman = False
            ImanBtn.BackColor = Color.Transparent
        Else
            iman = True
            ImanBtn.BackColor = Color.FromKnownColor(KnownColor.ActiveCaption)
        End If
    End Sub
#End Region
#Region "Mouse"
    Public Sub Editar_cancion_MouseDown(sender As Object, e As MouseEventArgs) Handles Me.MouseDown, Panel1.MouseDown, cancion.Event_CompasMouseDown
        If e.Button = Windows.Forms.MouseButtons.Left Then
            Me.Controls.Remove(lbl)
            lbl = New Label
            lbl.BackColor = Color.Transparent
            lbl.BorderStyle = BorderStyle.FixedSingle
            PuntoI = e.Location
            If TypeOf (sender) Is Panel Then
                lbl.Left = PuntoI.X + Panel1.Left
                lbl.Top = PuntoI.Y + Panel1.Top
            ElseIf TypeOf (sender) Is Form Then
                lbl.Location = PuntoI
            ElseIf TypeOf (sender) Is Compas Then
                lbl.Left = MousePosition.X
                lbl.Top = MousePosition.Y - sender.Height
            End If
            moviendo = True
            lbl.BringToFront()
            Me.Controls.Add(lbl)
            lbl.BringToFront()
        End If
        If e.Button = Windows.Forms.MouseButtons.Middle Then
            Timer1.Enabled = IIf(Timer1.Enabled, False, True)
        End If
    End Sub
     

    Public Sub Editar_cancion_MouseMove(sender As Object, e As MouseEventArgs) Handles Me.MouseMove, Panel1.MouseMove, cancion.Event_CompasMouseMove
        If moviendo Then
            PuntoF = e.Location
            ancho = Math.Abs(PuntoF.X - PuntoI.X)
            alto = Math.Abs(PuntoF.Y - PuntoI.Y)
            If TypeOf (sender) Is Panel Then
                If PuntoF.X < PuntoI.X Then lbl.Left = PuntoF.X + Panel1.Left
                If PuntoF.Y < PuntoI.Y Then lbl.Top = PuntoF.Y + Panel1.Top
            ElseIf TypeOf (sender) Is Form Then
                If PuntoF.X < PuntoI.X Then lbl.Left = PuntoF.X
                If PuntoF.Y < PuntoI.Y Then lbl.Top = PuntoF.Y
            ElseIf TypeOf (sender) Is Compas Then
                If PuntoF.X < PuntoI.X Then lbl.Left = MousePosition.X
                If PuntoF.Y < PuntoI.Y Then lbl.Top = MousePosition.Y - sender.Height
            End If
            lbl.Size = New Size(ancho, alto)

            lbl.BringToFront()
        End If
    End Sub

    Public Sub Editar_cancion_MouseUp(sender As Object, e As MouseEventArgs) Handles Me.MouseUp, Panel1.MouseUp, cancion.Event_CompasMouseUp
        If e.Button = Windows.Forms.MouseButtons.Right Then Return
        If moviendo Then moviendo = False
        If lbl Is Nothing Then Return

        Dim CompasTop, CompasBottom, LblBottom As Integer
        compasesSeleccionados = New List(Of Compas)
        For Each Compas As Compas In cancion.Compases

            CompasTop = Compas.Top + Panel1.Top
            CompasBottom = CompasTop + Compas.Height
            LblBottom = lbl.Top + lbl.Height
            ' si el compasTop es más alto lblBoton Y el CompasBottom es más bajo que lbl.Top

            If CompasTop < LblBottom And CompasBottom > lbl.Top And Pintar_ = True Then
                Compas.Patron = cancion.PatronSeleccionado
                Pintar(Compas)
                compasesSeleccionados.Add(Compas)
            End If
        Next

        If iman Then
            compasesAutomaticos()
        End If
        Me.Controls.Remove(lbl)
    End Sub

    Private Sub Editar_cancion_DragDrop(sender As Object, e As DragEventArgs) Handles Me.DragLeave
        Me.Controls.Remove(lbl)
    End Sub

#End Region

#End Region

    Private Sub Panel1_Scroll(sender As Object, e As ScrollEventArgs) Handles Panel1.Scroll
        Panel1.Focus()
    End Sub

    Private Sub PanelVisibleBtn_Click(sender As Object, e As EventArgs) Handles PanelVisibleBtn.Click
        RichTextBox1.Visible = IIf(RichTextBox1.Visible, False, True)
    End Sub



    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Interval = 156 - CInt(ValorTempoLbl.Text) + 1
        If Timer1.Interval = 156 Then Return
        Panel1.VerticalScroll.Value = Panel1.VerticalScroll.Value + 1
    End Sub

    Private Sub MasBtn_Click(sender As Object, e As EventArgs) Handles MasBtn.Click
        'Dim cuanto As Double = 1.1
        'Dim cuanto2 As Double = 1

        'For Each compas As Compas In Panel1.Controls
        '    compas.Height *= cuanto
        '    compas.Width *= cuanto
        '    compas.Verso.Font = New Font(compas.Verso.Font.FontFamily, compas.Verso.Font.Size * cuanto2)
        '    compas.Verso.Height *= cuanto
        '    compas.Verso.Width *= cuanto
        '    If compas.Compas_S.Orden > 1 Then
        '        compas.Top = Panel1.Controls(compas.Compas_S.Orden - 2).Top + Panel1.Controls(compas.Compas_S.Orden - 2).Height
        '    End If


        '    For Each acorde As Acorde In compas.Acordes
        '        acorde.Height *= cuanto
        '        acorde.Width *= cuanto
        '        acorde.MoverArea.Height *= cuanto
        '        acorde.MoverArea.Width *= cuanto
        '        acorde.MoverArea.Top = compas.Top
        '        acorde.Acordetxt.Height *= cuanto
        '        acorde.Acordetxt.Width *= cuanto
        '        acorde.Acordetxt.Top = acorde.MoverArea.Top + acorde.MoverArea.Height
        '        acorde.Acordetxt.Font = New Font(acorde.Acordetxt.Font.FontFamily, acorde.Acordetxt.Font.Size * cuanto2)
        '    Next


        'Next
    End Sub
End Class