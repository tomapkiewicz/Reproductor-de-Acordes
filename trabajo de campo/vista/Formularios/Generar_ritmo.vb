Public Class Generar_ritmo
    Implements IObservador

#Region "Campos"
    Dim herramienta As Button = dibujarbtn
   
    Dim WithEvents PanelDinamico As New TableLayoutPanel()
    Dim nombreTabla As New Hashtable()
    Dim tamaño As Integer = 20
    Dim cancion As CancionVista = CancionVista.Instancia
    Dim moviendo As Boolean
    Dim Rpercusion As New BLLS.Ritmo_S(1)
    Dim Rbajo As New BLLS.Ritmo_S(2)
    Dim RAcordes As New BLLS.Ritmo_S(3)
    Dim A As New BLLS.PatronRitmico_S(1)
    Dim aux = -2
    Dim cancionseleccionada As String
#End Region

#Region "Eventos"
    Private Sub Generar_ritmo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        generarGrilla(4)
        EscribirTextosEjeX()
        posicionarControlesMuteo()
        actualizarCancionesCombo()
        herramienta = dibujarbtn
    End Sub

#Region "Herramientas"
    Sub dibujar(sender As Object, e As MouseEventArgs)
        If e.Button = Windows.Forms.MouseButtons.Left Then
            moviendo = True
        End If
        If e.Button = Windows.Forms.MouseButtons.Right Then
            Me.Controls.Remove(sender)
        End If
    End Sub

    Sub bemol(sender As Object, e As MouseEventArgs)
        Dim lbl As Label = DirectCast(sender, Label)
        lbl.Tag = -1
        lbl.Text = "b"
    End Sub

    Sub sostenido(sender As Object, e As MouseEventArgs)
        Dim lbl As Label = DirectCast(sender, Label)
        lbl.Tag = 1
        lbl.Text = "#"
    End Sub

    Sub Borrar(sender As Object, e As MouseEventArgs)
        Me.Controls.Remove(sender)
    End Sub

#End Region

#Region "Nota"
    Sub Nota_mouseUp(sender As Object, e As MouseEventArgs)
        moviendo = False
        Dim lbl As Label = DirectCast(sender, Label)
        Dim numeroS As String = lbl.Width.ToString
        Dim unidadS As String = numeroS(Len(numeroS) - 1)
        Dim unidad As Integer = CInt(unidadS)

        If unidad > 5 And unidad < 10 Then
            lbl.Width += 10 - unidad
        ElseIf unidad <= 5 And unidad >= 1 Then
            lbl.Width -= unidad
        End If

        If lbl.Width = 0 Then lbl.Width = tamaño
        numeroS = lbl.Width.ToString

        Dim unidad2S As String = numeroS(Len(numeroS) - 2)
        Dim unidad2 As Integer = CInt(unidad2S)

        If unidad2 Mod 2 = 0 Then
        Else
            lbl.Width += 10
        End If

        If lbl.Width + lbl.Left > PanelDinamico.Width + PanelDinamico.Left Then lbl.Width = PanelDinamico.Width - lbl.Left + PanelDinamico.Left

        lbl.BringToFront()
        ActualizarPatron()
    End Sub
    Sub Nota_mousemove(sender As Object, e As MouseEventArgs)
        If moviendo Then
            Dim lbl As Label = DirectCast(sender, Label)
            lbl.Width = e.Location.X
            lbl.BringToFront()
        End If

        Select Case herramienta.Tag
            Case "dibujar"
                Me.Cursor = Cursors.SizeWE
            Case "bemol"
                Me.Cursor = Cursors.Hand
            Case "sostenido"
                Me.Cursor = Cursors.Hand
            Case "borrar"
                Me.Cursor = Cursors.Cross

        End Select



    End Sub
    Sub Nota_mouseDown(sender As Object, e As MouseEventArgs)
        Select Case herramienta.Tag
            Case "dibujar"
                dibujar(sender, e)
            Case "bemol"
                bemol(sender, e)
            Case "sostenido"
                sostenido(sender, e)
            Case "borrar"
                Borrar(sender, e)
        End Select

    End Sub
    Sub tiempo_mouseMove(sender As Object, e As MouseEventArgs) Handles Me.MouseMove
        If Me.Cursor <> Cursors.Default Then Me.Cursor = Cursors.Default
    End Sub
    Sub tiempo_click(sender As Object, e As MouseEventArgs)
        If e.Button = Windows.Forms.MouseButtons.Left Then
            Dim nota As New Label
            nota.Name = sender.name
            nota.Tag = 0
            nota.Size = sender.size
            nota.BackColor = Color.Maroon
            nota.BorderStyle = BorderStyle.FixedSingle
            nota.Location = New Point(sender.left + PanelDinamico.Left, sender.top + PanelDinamico.Top)
            nota.Font = New System.Drawing.Font(nota.Font, FontStyle.Bold)
            nota.ForeColor = Color.White

            AddHandler nota.MouseDown, AddressOf Nota_mouseDown
            AddHandler nota.MouseUp, AddressOf Nota_mouseUp
            AddHandler nota.MouseMove, AddressOf Nota_mousemove
            Me.Controls.Add(nota)
            nota.BringToFront()
            Me.Cursor = Cursors.Default
        End If
        ActualizarPatron()
    End Sub
#End Region

#Region "Botones"
    Private Sub LimpiarTextoBtn_Click(sender As Object, e As EventArgs) Handles LimpiarTextoBtn.Click
        limpiarPanel()

    End Sub
    Private Sub CancionesCmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CancionesCmb.SelectedIndexChanged
        If aux < 0 Then
            aux += 1
            Return
        End If

        If CancionesCmb.SelectedValue IsNot Nothing Then cancionseleccionada = CancionesCmb.SelectedValue.nombre

        cargarCanciondeCombo()
        cancion.LlenarCancion(cancion.Cancion_S)

        ActualizarPanel()
        ' ActualizarPatron()
    End Sub
    Private Sub GuardarBtn_Click(sender As Object, e As EventArgs) Handles GuardarBtn.Click
        cancion.cancion_D.GuardarCancion(cancion.Cancion_S)
        MsgBox("El ritmo se ha guardado correctamente")
    End Sub
    Private Sub Herramienta_Click(sender As Object, e As EventArgs) Handles dibujarbtn.Click, bemolbtn.Click, borrarbtn.Click, sostenidobtn.Click
        herramienta = sender
    End Sub
    Private Sub Generar_ritmo_MouseMove(sender As Object, e As MouseEventArgs) Handles Me.MouseMove
        Me.Cursor = Cursors.Default
    End Sub
    Private Sub Mute_Click(sender As Object, e As EventArgs) Handles mb.Click, mg.Click, mp.Click
        Dim label As Label = DirectCast(sender, Label)
        If label.BackColor = Color.Maroon Then
            label.BackColor = Color.White
            If label.Name.StartsWith("mp") Then mute1.Visible = True
            If label.Name.StartsWith("mb") Then mute2.Visible = True
            If label.Name.StartsWith("mg") Then mute3.Visible = True
        Else
            label.BackColor = Color.Maroon
            If label.Name.StartsWith("mp") Then mute1.Visible = False
            If label.Name.StartsWith("mb") Then mute2.Visible = False
            If label.Name.StartsWith("mg") Then mute3.Visible = False
        End If
    End Sub
    Private Sub ReproducirBtn_Click(sender As Object, e As EventArgs) Handles ReproducirBtn.Click
        If cancion.Cancion_S.Compases.Count = 0 Then Return
        Dim Indice As Integer
        For i As Integer = 0 To 20
            If cancion.Cancion_S.Compases(i).Acordes.Count > 0 Then
                Indice = i
                Exit For
            End If
        Next
        A = New BLLS.PatronRitmico_S(1, Rpercusion, Rbajo, RAcordes)

        Dim cancionReproduccion As New BLLS.Cancion_S
        cancionReproduccion = New BLLS.Cancion_S(cancion.Cancion_S)

        Indice = 2
        For i As Integer = 0 To Indice
            cancionReproduccion.Compases.Add(cancion.Cancion_S.Compases(i))
            cancionReproduccion.Compases(i).PatronRitmico = A
        Next

        If mb.BackColor <> Color.Maroon Then
            cancionReproduccion.Compases(0).PatronRitmico.RitmoBajo = New BLLS.Ritmo_S
        End If
        If mg.BackColor <> Color.Maroon Then
            cancionReproduccion.Compases(0).PatronRitmico.RitmoAcordes = New BLLS.Ritmo_S
        End If
        If mp.BackColor <> Color.Maroon Then
            cancionReproduccion.Compases(0).PatronRitmico.RitmoPercusion = New BLLS.Ritmo_S
        End If

        cancion.Reproducir(cancionReproduccion)
    End Sub

#End Region

#End Region

#Region "Metodos"
    Sub generarGrilla(numerador As Integer)
        Dim instrumentos() As String = {"per_", "baj_", "gui_"}
        Dim cuerpos() As String = {"A", "B", "C", "D", "E", "F", "G", "H"}
        Dim nombresPercusion() As String = {"Bombo", "Redoblante", "HiHat Abierto", "Hihat Cerrado", "Tom1", "Tom2", "Crash", "Ride"}
        Dim nombresBajo() As String = cuerpos
        Dim nombresAcordes() As String = cuerpos

        If PanelDinamico IsNot Nothing Then
            Me.Controls.Remove(PanelDinamico)
            PanelDinamico.Dispose()
            PanelDinamico = New TableLayoutPanel()
        End If



        PanelDinamico.Location = New System.Drawing.Point(100, 100)
        PanelDinamico.Name = "PanelDinamico"
        PanelDinamico.AutoSize = True
        Me.AutoSize = True
        PanelDinamico.BackColor = Color.LightGreen
        PanelDinamico.ColumnCount = 4 * numerador
        PanelDinamico.RowCount = 24

        Me.Controls.Add(PanelDinamico)

        Dim nombre As String
        Dim num As Integer
        nombreTabla.Clear()

        PanelDinamico.SuspendLayout()

        For inst As Integer = 1 To 3
            For cuerpo As Integer = 1 To 8
                nombre = instrumentos(3 - inst) + cuerpos(cuerpo - 1)
                num = inst * 10 + 8 - cuerpo
                For tiempo As Integer = 1 To PanelDinamico.ColumnCount
                    Dim label As New Label
                    label.Tag = tiempo
                    label.Name = nombre
                    label.Size = New Size(tamaño, tamaño)
                    label.BorderStyle = BorderStyle.FixedSingle
                    label.BackColor = cancion.colores(inst - 1)
                    label.Margin = New Padding(0)
                    AddHandler label.MouseDown, AddressOf tiempo_click
                    AddHandler label.MouseMove, AddressOf tiempo_mouseMove
                    PanelDinamico.Controls.Add(label, tiempo - 1, num - 1)
                Next
                nombreTabla.Add(nombre, num)
            Next
        Next
        PanelDinamico.ResumeLayout()
        pintarRayas()
    End Sub
    Sub pintarRayas()
        Dim rayas() As Label = {New Label, New Label, New Label, New Label, New Label}

        For i As Integer = 0 To 2
            rayas(i).BackColor = Color.Black
            rayas(i).Size = New Size(2, 24 * 20)
            Me.Controls.Add(rayas(i))
            rayas(i).BringToFront()
        Next

        rayas(0).Location = New Point(PanelDinamico.Left + 4 * tamaño, PanelDinamico.Top)
        rayas(1).Location = New Point(PanelDinamico.Left + 8 * tamaño, PanelDinamico.Top)
        rayas(2).Location = New Point(PanelDinamico.Left + 12 * tamaño, PanelDinamico.Top)
    End Sub
    Sub EscribirTextosEjeX()
        For Each ctr As Control In PanelDinamico.Controls
            If ctr.Left = 0 Then
                Dim lbl As New Label
                lbl.AutoSize = True
                lbl.Text = ctr.Name
                lbl.Location = New Point(PanelDinamico.Left - lbl.Width, ctr.Top + PanelDinamico.Top)
                Me.Controls.Add(lbl)
            End If
        Next
    End Sub
    Sub posicionarControlesMuteo()
        mp.Left = PanelDinamico.Left + PanelDinamico.Width + tamaño * 8
        mp.Top = PanelDinamico.Top + tamaño * 20
        mute1.Left = mp.Left + mp.Width + tamaño
        mute1.Top = mp.Top

        mb.Left = mp.Left
        mb.Top = PanelDinamico.Top + tamaño * 12
        mute2.Left = mute1.Left
        mute2.Top = mb.Top

        mg.Left = mp.Left
        mg.Top = PanelDinamico.Top + tamaño * 4
        mute3.Left = mute1.Left
        mute3.Top = mg.Top

        mb.BackColor = Color.Maroon
        mg.BackColor = Color.Maroon
        mp.BackColor = Color.Maroon

        mute1.Visible = False
        mute2.Visible = False
        mute3.Visible = False
    End Sub
    Sub limpiarPanel()
        For i As Integer = 1 To 10
            For Each ctr As Control In Me.Controls
                If TypeOf (ctr) Is Label And ctr.BackColor = Color.Maroon And Not ctr.Name.StartsWith("m") Then
                    Me.Controls.Remove(ctr)
                End If
            Next
        Next
        ReiniciarRitmos()
    End Sub

    Sub ReiniciarRitmos()
        Rpercusion = New BLLS.Ritmo_S(1)
        Rbajo = New BLLS.Ritmo_S(2)
        RAcordes = New BLLS.Ritmo_S(3)
    End Sub

    Sub ActualizarPanel()
        '     If cancion.Compases.Count = 0 Then Return
        ''       If cancion.Cancion_S.Compases(0).PatronRitmico.Ritmos(0) Is Nothing Then Return
        limpiarPanel()
        generarGrilla(cancion.Cancion_S.Numerador)

        For inst As Integer = 1 To 3
            For cuerpo As Integer = 1 To 8
                Dim Cuerpo_S As BLLS.Cuerpo_S = cancion.PatronSeleccionado.Ritmos(inst - 1).Cuerpos(cuerpo - 1)
                For tiempo As Integer = 1 To 16
                    Dim nota As New Label
                    Dim duracion As Integer = Cuerpo_S.duracion(tiempo - 1)
                    If duracion <> 0 Then
                        nota.Name = "inst_" + inst.ToString + "_Cuerpo" + cuerpo.ToString + "_duracion" + tiempo.ToString
                        nota.Tag = Cuerpo_S.Alteracion(tiempo - 1)
                        Select Case nota.Tag
                            Case -1
                                bemol(nota, Nothing)
                            Case 1
                                sostenido(nota, Nothing)
                        End Select

                        nota.Size = New Size(tamaño * duracion, tamaño)
                        nota.BackColor = Color.Maroon
                        nota.BorderStyle = BorderStyle.FixedSingle
                        nota.Location = New Point((tiempo - 1) * 20 + PanelDinamico.Left, PanelDinamico.Top + PanelDinamico.Height - tamaño - (cuerpo - 1) * tamaño - tamaño * 8 * (inst - 1))
                        nota.Font = New System.Drawing.Font(nota.Font, FontStyle.Bold)
                        nota.ForeColor = Color.White

                        AddHandler nota.MouseDown, AddressOf Nota_mouseDown
                        AddHandler nota.MouseUp, AddressOf Nota_mouseUp
                        AddHandler nota.MouseMove, AddressOf Nota_mousemove
                        Me.Controls.Add(nota)
                        nota.BringToFront()
                    End If
                Next
            Next
        Next



    End Sub

    Sub ActualizarPatron()
        Rpercusion = New BLLS.Ritmo_S(1)
        Rbajo = New BLLS.Ritmo_S(2)
        RAcordes = New BLLS.Ritmo_S(3)


        '     If cancion.Cancion_S.Compases.Count() = 0 Then Return

        Dim X, Y, Z, A As Integer
    
        For Each ctr As Control In Me.Controls
            If TypeOf (ctr) Is Label And ctr.BackColor = Color.Maroon And Not ctr.Name.StartsWith("m") Then
                X = 1 + (ctr.Left - PanelDinamico.Left) / tamaño
                Y = 24 - (ctr.Top - PanelDinamico.Top) / tamaño
                Z = ctr.Width / tamaño
                A = ctr.Tag

                If Y <= 8 Then
                    Rpercusion.Cuerpos(Y - 1).duracion(X - 1) = Z
                    Rpercusion.Cuerpos(Y - 1).Alteracion(X - 1) = A

                ElseIf Y > 16 Then
                    Y -= 16
                    RAcordes.Cuerpos(Y - 1).duracion(X - 1) = Z
                    RAcordes.Cuerpos(Y - 1).Alteracion(X - 1) = A
                Else
                    Y -= 8
                    Rbajo.Cuerpos(Y - 1).duracion(X - 1) = Z
                    Rbajo.Cuerpos(Y - 1).Alteracion(X - 1) = A
                End If
            End If
        Next

        cancion.PatronSeleccionado = New BLLS.PatronRitmico_S(cancion.PatronSeleccionado.IdPatron, Rpercusion, Rbajo, RAcordes)

        cancion.Patrones(cancion.PatronSeleccionado.IdPatron - 1) = cancion.PatronSeleccionado
 

        For Each Compas As Compas In cancion.Compases
            If Compas.Compas_S.PatronRitmico.IdPatron = cancion.PatronSeleccionado.IdPatron Then
                Compas.Compas_S.PatronRitmico = cancion.PatronSeleccionado
                Compas.Patron = cancion.PatronSeleccionado
            End If
        Next
        For Each Compas As BLLS.Compas_S In cancion.Cancion_S.Compases

            If Compas.PatronRitmico.IdPatron = cancion.PatronSeleccionado.IdPatron Then
                Compas.PatronRitmico = cancion.PatronSeleccionado
            End If
        Next

    End Sub

    Sub actualizarCancionesCombo()
        Dim BindingSource1 As New BindingSource
        BindingSource1.DataSource = cancion.cancion_D.TraerCanciones(Singleton.Instancia.UsuarioActual)
        CancionesCmb.DataSource = BindingSource1
        CancionesCmb.DisplayMember = "NombreAutor"
    End Sub

    Sub cargarCanciondeCombo()
        If CancionesCmb.SelectedIndex = -1 Then Return
        Dim bs As BindingSource = CancionesCmb.DataSource
        Dim canciones As List(Of BLLS.Cancion_S) = bs.DataSource
        CancionesCmb.SelectedItem = canciones.Find(Function(Y) Y.Nombre = cancionseleccionada)
        cancion.Cancion_S = canciones(CancionesCmb.SelectedIndex)
    End Sub
#Region "Iobservador"
    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir

    End Sub
#End Region
#End Region

   
    Private Sub PatronCmb_SelectedIndexChanged(sender As Object, e As EventArgs) Handles PatronCmb.SelectedIndexChanged
        cancion.PatronSeleccionado = cancion.Patrones(PatronCmb.SelectedIndex)
        Dim ColorP As Color = cancion.coloresAux(cancion.PatronSeleccionado.IdPatron - 1)
        cancion.colores = {ColorP, Color.White, ColorP}
        ActualizarPanel()
    End Sub
End Class