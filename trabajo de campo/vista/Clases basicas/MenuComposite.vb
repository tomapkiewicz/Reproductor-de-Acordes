Public Class MenuComposite
    Sub New(quemenustrip As MenuStrip)
        Menustrip = quemenustrip
    End Sub
    Sub New()
    End Sub

    Public WithEvents Menuopciones As New List(Of Menu_Item)
    Public WithEvents MenuContenedores As New List(Of Menu_Item)
    Public WithEvents MenuRaices As New List(Of Menu_Item)

    Dim MiusuarioVista As New UsuarioVista
    Dim MiMenuVista As New menuVista

    Dim Menus As New List(Of BLLS.Menu_S)
    Dim MiSingleton As Singleton = Singleton.Instancia


    Private _menustrip As MenuStrip
    Public Property Menustrip() As MenuStrip
        Get
            Return _menustrip
        End Get
        Set(ByVal value As MenuStrip)
            _menustrip = value
        End Set
    End Property


    Function cargarMenu() As MenuStrip
        If MiSingleton.UsuarioActual Is Nothing Then
            ErrorFrm.mostrar("Usuario vacío")
            Return Menustrip
        End If
        If Menustrip Is Nothing Then Return Menustrip

        Menus.Clear()
        Menustrip.Items.Clear()
        Menucontenedores.Clear()
        Menuopciones.Clear()
        MenuRaices.Clear()

        Menus = MiMenuVista.menuD.TraerMenu(MiSingleton.Idioma)

        MiusuarioVista.usuarioEstatico = MiSingleton.UsuarioActual
        MiusuarioVista.usuarioDinamico.CargarPatentes(MiSingleton.UsuarioActual)

        Dim permiso As Boolean
        Dim suNombre As String

        For Each menu As BLLS.Menu_S In Menus

            suNombre = menu.Nombre
            permiso = MiSingleton.UsuarioActual.patentes.Exists(Function(Y) Y.patente = suNombre)



            If permiso = True Then

                If menu.EsHoja = False And menu.Padre = "0" Then
                    MenuRaices.Add(New Menu_Contenedor(menu))
                End If
                If menu.EsHoja = False And menu.Padre <> "0" Then
                    MenuContenedores.Add(New Menu_Contenedor(menu))
                End If
                If menu.EsHoja = True Then
                    Dim opcion As New Menu_Opcion(menu)
                    Menuopciones.Add(opcion)
                End If
            End If
        Next

        Dim suPadre As String
        Dim Resultado As Menu_Contenedor

        For Each QuePadre As Menu_Contenedor In MenuContenedores
            suPadre = QuePadre.Menu.Padre
            Resultado = MenuContenedores.Find(Function(Y) Y.Menu.Nombre = suPadre)
            If Resultado IsNot Nothing Then
                Resultado.Items.Add(QuePadre)
            Else
                Resultado = MenuRaices.Find(Function(Y) Y.Menu.Nombre = suPadre)
                If Resultado IsNot Nothing Then
                    Resultado.Items.Add(QuePadre)
                End If
            End If
        Next

        For Each QueOpcion As Menu_Opcion In Menuopciones


            suPadre = QueOpcion.Menu.Padre
            Resultado = Menucontenedores.Find(Function(Y) Y.Menu.Nombre = suPadre)
            If resultado IsNot Nothing Then
                Resultado.Items.Add(QueOpcion)
            Else
                Resultado = MenuRaices.Find(Function(Y) Y.Menu.Nombre = suPadre)
                If Resultado IsNot Nothing Then
                    Resultado.Items.Add(QueOpcion)
                End If
            End If

        Next

        MenuRaices = MenuRaices.OrderBy(Function(Y) Y.Menu.Orden).ToList

        For Each Contenedor As Menu_Contenedor In MenuRaices
            Contenedor.mostrar(Menustrip.Items)
        Next

        For Each Opcion As Menu_Opcion In Menuopciones
            AddHandler Opcion.opcion_click, AddressOf Menu_Click
        Next

        Return Menustrip
    End Function


    Public Event Event_Menu_Click(sender As Menu_Item, queTool As ToolStripMenuItem)
    Public Sub Menu_Click(sender As Menu_Item, queTool As ToolStripMenuItem)
        RaiseEvent Event_Menu_Click(sender, queTool)
    End Sub
     
 
End Class
