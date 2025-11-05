Public Class Principal
    Implements IObservador
    Implements IDisposable

    Dim misingleton As Singleton = Singleton.Instancia
    Dim mimenu As MenuComposite
    Dim listaforms As New List(Of Type)

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        mimenu.cargarMenu()
    End Sub

  
    Private Sub Principal_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        For Each t As Type In Me.GetType.Assembly.GetTypes
            If t.IsSubclassOf(GetType(Form)) = True Then
                listaforms.Add(t)
            End If
        Next

        Try
            misingleton.Observadores.Add(Me)

            Me.WindowState = FormWindowState.Maximized
            Dim menustrip1 As New MenuStrip
            Me.MainMenuStrip = menustrip1
            Me.IsMdiContainer = True
            Me.AutoSize = True
            mimenu = New MenuComposite(menustrip1)
            AddHandler mimenu.Event_Menu_Click, AddressOf Menu_evento
            Me.Controls.Add(mimenu.cargarMenu())

            Dim usu As New UsuarioVista
            usu.usuarioDinamico.verificarIntegridad()

        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message)
        End Try
    End Sub

    Sub Menu_evento(sender As Menu_Item, queTool As ToolStripMenuItem)

        For Each FormHijo As Form In Me.MdiChildren
            FormHijo.Hide()
        Next

        Try

            Dim Formulario As Form
            Dim Observador As IObservador
            Dim t As Type = listaforms.Find(Function(Y) Y.Name = sender.Menu.Nombre)
            Formulario = Activator.CreateInstance(t)
            Observador = Formulario

            If Formulario Is Nothing Then Return

            Formulario.MdiParent = Me
            Formulario.ControlBox = False
            Formulario.WindowState = FormWindowState.Minimized
            Formulario.WindowState = FormWindowState.Maximized
            Formulario.BackColor = Color.White

            Observador.abrir()
            For Each Control As Control In Formulario.Controls
                If Control.Name.Length >= 6 Then
                    If Control.Name.Substring(0, 6) = "Titulo" Then
                        Control.Font = Singleton.Instancia.Fuente
                    End If
                End If

            Next

        Catch ex As Exception
            ErrorFrm.mostrar(ex.Message + " " + ex.Data.ToString)
        End Try


    End Sub


End Class