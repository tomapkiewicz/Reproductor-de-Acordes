Imports System.Data.SqlClient

Public Class UsuarioDatos
    Implements Iabmc
#Region "Campos"
    Public MiUsuario_S As BLLS.Usuario_S
    Public objetos As New List(Of Object)
    Public usuarios As New List(Of BLLS.Usuario_S)
    Dim Micomando As New DAL_S.Comando
    Dim Parametros As New List(Of SqlParameter)
    Dim MiEncriptador As New Encriptador
    Dim miDigitoVerificador As DigitoVerificador
    Dim MiAutenticador As Autenticador
    Dim MiBitacora As New Bitacora
    Dim mitabla As New DataTable
    Dim patentes As New List(Of BLLS.Patente_S)
    Dim patente As New BLLS.Patente_S
#End Region
#Region "IAbmc"
    Public Function ConsultarTodos() As List(Of Object) Implements Iabmc.consultarTodos
        mitabla = Micomando.EjecutarSP("Usuario_SelectAll")

        Dim usuario As String
        Dim contraseña As String
        Dim nombre As String
        Dim apellido As String
        Dim mail As String
        Dim codigo As Integer
        Dim fecha_nacimiento As Date
        Dim familia As String
        Dim intentos As Integer
        Dim estado As Integer
        Dim dv As String
        objetos.Clear()
        For Each fila As DataRow In mitabla.Rows

            usuario = fila("usuario")
            contraseña = fila("contraseña")
            nombre = fila("nombre")
            apellido = fila("apellido")
            mail = fila("mail")
            codigo = fila("codigo")
            fecha_nacimiento = fila("Fnac")
            familia = fila("familia")
            intentos = fila("intentos")
            estado = fila("estado")
            dv = fila("DV")
            MiUsuario_S = New BLLS.Usuario_S(usuario, contraseña, nombre, apellido, mail, codigo, fecha_nacimiento, familia, intentos, estado, dv)

            If MiUsuario_S.Estado = 1 Then objetos.Add(MiUsuario_S)

        Next
        Return objetos
    End Function
    Public Function alta(queObjeto As Object) As Boolean Implements Iabmc.alta
        Try
            MiUsuario_S = CType(queObjeto, BLLS.Usuario_S)
            MiUsuario_S.Codigo = 0
            Parametros.Clear()
            Dim dtusuarios As New DataTable
            Dim parametro As New SqlParameter("usuario", MiUsuario_S.Usuario)
            Parametros.Add(parametro)
            dtusuarios = Micomando.EjecutarSP("Usuario_SelectAll", Parametros)
            If dtusuarios.Rows.Count > 0 Then
                MsgBox("El nombre de usuario elegido ya se encuentra en la base de datos. Elija otro, por favor.")
                Return False
            End If

            MiEncriptador = New Encriptador
            MiUsuario_S.Contraseña = MiEncriptador.Encriptar(MiUsuario_S.Contraseña)

            miDigitoVerificador = New DigitoVerificador(MiUsuario_S)
            Dim queDigitoH = miDigitoVerificador.CalcularDigitoHorizontal()

            Parametros.Clear()

            Parametros.Add(New SqlParameter("Apellido", MiUsuario_S.Apellido))
            Parametros.Add(New SqlParameter("Nombre", MiUsuario_S.Nombre))
            Parametros.Add(New SqlParameter("Mail", MiUsuario_S.Mail))
            Parametros.Add(New SqlParameter("Usuario", MiUsuario_S.Usuario))
            Parametros.Add(New SqlParameter("Contraseña", MiUsuario_S.Contraseña))
            Parametros.Add(New SqlParameter("fecha_nacimiento", MiUsuario_S.Fecha_nacimiento))
            Parametros.Add(New SqlParameter("DVH", queDigitoH))
            Parametros.Add(New SqlParameter("familia", MiUsuario_S.familia))
            Dim dt = Micomando.EjecutarSP("Usuario_Alta ", Parametros)

            Parametros.Clear()
            Dim queDigitoV = miDigitoVerificador.CalcularDigitoVertical("usuario")
            Parametros.Add(New SqlParameter("DVV", queDigitoV))
            Parametros.Add(New SqlParameter("nombreTabla", "usuario"))
            Micomando.EjecutarSP("DVV_Actualizar", Parametros)

            MiBitacora.mibitacoraS.IdUsuario = MiUsuario_S.Codigo
            MiBitacora.mibitacoraS.Accion = "ALTA"
            MiBitacora.mibitacoraS.idTabla = 7
            MiBitacora.mibitacoraS.FechaAccion = Now
            MiBitacora.mibitacoraS.ValorNuevo = "Nombre: " + MiUsuario_S.Apellido + " " + MiUsuario_S.Nombre
            MiBitacora.mibitacoraS.ValorNuevo += "Mail: " + MiUsuario_S.Mail
            MiBitacora.mibitacoraS.ValorNuevo += "Usuario: " + MiUsuario_S.Usuario
            MiBitacora.mibitacoraS.ValorNuevo += "Contraseña: " + MiUsuario_S.Contraseña
            MiBitacora.mibitacoraS.ValorNuevo += "Fecha_nacimiento: " + MiUsuario_S.Fecha_nacimiento
            MiBitacora.EscribirHistorial(MiBitacora.mibitacoraS)
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    Public Sub baja(queObjeto As Object) Implements Iabmc.baja
        MiUsuario_S = CType(queObjeto, BLLS.Usuario_S)
        Parametros.Clear()
        Parametros.Add(New SqlParameter("Usuario", MiUsuario_S.Usuario))

        Micomando.EjecutarSP("Usuario_Baja", Parametros)

        miDigitoVerificador = New DigitoVerificador(MiUsuario_S)
        Parametros.Clear()
        Dim queDigitoV = miDigitoVerificador.CalcularDigitoVertical("usuario")
        Parametros.Add(New SqlParameter("DVV", queDigitoV))
        Parametros.Add(New SqlParameter("nombreTabla", "usuario"))
        Micomando.EjecutarSP("DVV_Actualizar", Parametros)


        MiBitacora.mibitacoraS.IdUsuario = MiUsuario_S.Codigo
        MiBitacora.mibitacoraS.Accion = "BAJA"
        MiBitacora.mibitacoraS.idTabla = 7
        MiBitacora.mibitacoraS.FechaAccion = Now
        MiBitacora.mibitacoraS.ValorNuevo = "usuario: " + MiUsuario_S.Usuario
        MiBitacora.EscribirHistorial(MiBitacora.mibitacoraS)
    End Sub
    Public Sub modificacion(queObjeto As Object) Implements Iabmc.modificacion
        MiUsuario_S = CType(queObjeto, BLLS.Usuario_S)
        Dim queCodigo As Integer = MiUsuario_S.Codigo
        MiEncriptador = New Encriptador
        MiUsuario_S.Contraseña = MiEncriptador.Encriptar(MiUsuario_S.Contraseña)
        MiUsuario_S.Codigo = 0
        miDigitoVerificador = New DigitoVerificador(MiUsuario_S)
        Dim queDigitoH = miDigitoVerificador.CalcularDigitoHorizontal()

        Parametros.Clear()

        Parametros.Add(New SqlParameter("Codigo", queCodigo))
        Parametros.Add(New SqlParameter("Apellido", MiUsuario_S.Apellido))
        Parametros.Add(New SqlParameter("Nombre", MiUsuario_S.Nombre))
        Parametros.Add(New SqlParameter("Mail", MiUsuario_S.Mail))
        Parametros.Add(New SqlParameter("Contraseña", MiUsuario_S.Contraseña))
        Parametros.Add(New SqlParameter("Usuario", MiUsuario_S.Usuario))
        Parametros.Add(New SqlParameter("fecha_nacimiento", MiUsuario_S.Fecha_nacimiento))
        Parametros.Add(New SqlParameter("DVH", queDigitoH))
        Parametros.Add(New SqlParameter("familia", MiUsuario_S.familia))
        Micomando.EjecutarSP("Usuario_Modificacion", Parametros)

        Dim queDigitoV = miDigitoVerificador.CalcularDigitoVertical("usuario")

        Parametros.Clear()
        Parametros.Add(New SqlParameter("DVV", queDigitoV))
        Parametros.Add(New SqlParameter("nombreTabla", "usuario"))
        Micomando.EjecutarSP("DVV_Actualizar", Parametros)

        MiBitacora.mibitacoraS.IdUsuario = MiUsuario_S.Codigo
        MiBitacora.mibitacoraS.Accion = "MODIFICACION"
        MiBitacora.mibitacoraS.idTabla = 7
        MiBitacora.mibitacoraS.FechaAccion = Now
        MiBitacora.mibitacoraS.ValorNuevo = "Nombre: " + MiUsuario_S.Apellido + " " + MiUsuario_S.Nombre
        MiBitacora.mibitacoraS.ValorNuevo += "Mail: " + MiUsuario_S.Mail
        MiBitacora.mibitacoraS.ValorNuevo += "Usuario: " + MiUsuario_S.Usuario
        MiBitacora.mibitacoraS.ValorNuevo += "Contraseña: " + MiUsuario_S.Contraseña
        MiBitacora.mibitacoraS.ValorNuevo += "Fecha_nacimiento: " + MiUsuario_S.Fecha_nacimiento
        MiBitacora.EscribirHistorial(MiBitacora.mibitacoraS)


    End Sub
#End Region
#Region "Funciones"
    Function PruebaConexion(QueServidor As String) As Boolean
        Dim conexion As New DAL_S.Conexion
        Return conexion.PruebaConexion(QueServidor)
    End Function
  
    Public Function ConsultarDesactivados() As List(Of BLLS.Usuario_S)
        mitabla = Micomando.EjecutarSP("Usuario_SelectALL")

        Dim usuario As String
        Dim contraseña As String
        Dim nombre As String
        Dim apellido As String
        Dim mail As String
        Dim codigo As Integer
        Dim fecha_nacimiento As Date
        Dim familia As String
        Dim intentos As Integer
        Dim estado As Integer
        Dim dv As String
        usuarios.Clear()
        For Each fila As DataRow In mitabla.Rows

            usuario = fila("usuario")
            contraseña = fila("contraseña")
            nombre = fila("nombre")
            apellido = fila("apellido")
            mail = fila("mail")
            codigo = fila("codigo")
            fecha_nacimiento = fila("Fnac")
            familia = fila("familia")
            intentos = fila("intentos")
            estado = fila("estado")
            dv = fila("DV")
            MiUsuario_S = New BLLS.Usuario_S(usuario, contraseña, nombre, apellido, mail, codigo, fecha_nacimiento, familia, intentos, estado, dv)

            If MiUsuario_S.Estado = 2 Then usuarios.Add(MiUsuario_S)

        Next
        Return usuarios
    End Function

    Public Function ValidarUsuario(queusuario As BLLS.Usuario_S) As Boolean
        MiAutenticador = New Autenticador(queusuario)
        Dim validez As Boolean = MiAutenticador.validarUsuario

        MiBitacora.mibitacoraS.IdUsuario = queusuario.Codigo
        MiBitacora.mibitacoraS.Accion = "LOGIN " + IIf(validez, "EXITOSO", "FALLIDO")
        MiBitacora.mibitacoraS.idTabla = 12
        MiBitacora.mibitacoraS.FechaAccion = Now
        MiBitacora.mibitacoraS.ValorNuevo = "usuario: " + queusuario.Usuario
        MiBitacora.EscribirHistorial(MiBitacora.mibitacoraS)

        Return validez
    End Function

    Public Function TraerUsuario(queusu As String) As BLLS.Usuario_S
        Dim parametros As New List(Of SqlParameter)
        parametros.Add(New SqlParameter("usuario", queusu))
        mitabla = Micomando.EjecutarSP("Usuario_selectAll", parametros)
        Dim queusuario As New BLLS.Usuario_S(mitabla(0)("usuario"), mitabla(0)("contraseña"), mitabla(0)("nombre"),
                                        mitabla(0)("apellido"),
                                        mitabla(0)("mail"), mitabla(0)("codigo"), mitabla(0)("fnac"), mitabla(0)("familia"),
                                        mitabla(0)("intentos"), mitabla(0)("estado"), mitabla(0)("dv"))
        Return queusuario
    End Function

    Public Function VerificarIntegridad() As Boolean
        Dim miusuario_s As New BLLS.Usuario_S
        Dim TablaUsuario As New DataTable
        TablaUsuario = Micomando.EjecutarSP("Usuario_SelectAll")
        If TablaUsuario.Rows.Count < 1 Then Return True

        Dim ValidezBD As Boolean = True

        For Each row As DataRow In TablaUsuario.Rows
            miusuario_s.Codigo = 0
            miusuario_s.Nombre = row("Nombre").ToString
            miusuario_s.Apellido = row("Apellido").ToString
            miusuario_s.Usuario = row("Usuario").ToString
            miusuario_s.Contraseña = (row("Contraseña").ToString)
            miusuario_s.Mail = row("Mail").ToString
            miusuario_s.Fecha_nacimiento = CType(row("Fnac"), Date)
            miusuario_s.familia = row("familia")

            Dim DigitoBD = row("DV").ToString
            miDigitoVerificador = New DigitoVerificador(miusuario_s)
            Dim queDigitoH = miDigitoVerificador.CalcularDigitoHorizontal()
            If queDigitoH <> DigitoBD Then
                ValidezBD = False
                ' MsgBox("digito calculado: " + queDigitoH + " digito en base: " + DigitoBD)
                MsgBox("Error de integridad de base de datos para Usuario: " + miusuario_s.Usuario.ToString)
            End If
        Next

        Parametros.Clear()
        Dim parametro As New SqlParameter("NombreTabla", "usuario")
        Parametros.Add(parametro)
        Dim digitoV As Long = miDigitoVerificador.CalcularDigitoVertical("usuario")
        Dim digitoVDB As Long = Micomando.EjecutarSP("DVV_Selectall", Parametros)(0)(1)
        Dim digitoV2 = miDigitoVerificador.CalcularDigitoVertical("usuario")

        If digitoV <> digitoVDB Then
            MsgBox("Error de integridad. El Dígito verificador vertical calculado no coincide con  el de la base de datos. Comuniquese con el administrador de la base de datos")
            '   MsgBox("digito calculado: " + digitoV.ToString + " digito en base: " + digitoVDB.ToString)
            ValidezBD = False
        End If

        Return ValidezBD
    End Function

#End Region
#Region "Procedimientos"
  
    Public Sub Reactivar(queusuario As BLLS.Usuario_S)
        MiUsuario_S = queusuario
        Parametros.Clear()
        Parametros.Add(New SqlParameter("Usuario", MiUsuario_S.Usuario))

        Micomando.EjecutarSP("Usuario_Reactivar", Parametros)

        miDigitoVerificador = New DigitoVerificador(MiUsuario_S)
        Parametros.Clear()
        Dim queDigitoV = miDigitoVerificador.CalcularDigitoVertical("usuario")
        Parametros.Add(New SqlParameter("DVV", queDigitoV))
        Parametros.Add(New SqlParameter("nombreTabla", "usuario"))
        Micomando.EjecutarSP("DVV_Actualizar", Parametros)


        MiBitacora.mibitacoraS.IdUsuario = MiUsuario_S.Codigo
        MiBitacora.mibitacoraS.Accion = "REACTIVACION"
        MiBitacora.mibitacoraS.idTabla = 7
        MiBitacora.mibitacoraS.FechaAccion = Now
        MiBitacora.mibitacoraS.ValorNuevo = "usuario: " + MiUsuario_S.Usuario
        MiBitacora.EscribirHistorial(MiBitacora.mibitacoraS)
    End Sub

    Public Sub CambiarContraseña(queusuario As BLLS.Usuario_S)
        Dim usuarios As New List(Of Object)(ConsultarTodos)
        MiUsuario_S = usuarios.Find(Function(Y) Y.Usuario = queusuario.Usuario)
        MiUsuario_S.Contraseña = MiEncriptador.Encriptar(queusuario.Contraseña)

        Dim queCodigo As Integer = MiUsuario_S.Codigo
        MiUsuario_S.Codigo = 0

        miDigitoVerificador = New DigitoVerificador(MiUsuario_S)
        Dim queDigitoH = miDigitoVerificador.CalcularDigitoHorizontal()

        Parametros.Clear()

        Parametros.Add(New SqlParameter("Codigo", queCodigo))
        Parametros.Add(New SqlParameter("Apellido", MiUsuario_S.Apellido))
        Parametros.Add(New SqlParameter("Nombre", MiUsuario_S.Nombre))
        Parametros.Add(New SqlParameter("Mail", MiUsuario_S.Mail))
        Parametros.Add(New SqlParameter("Contraseña", MiUsuario_S.Contraseña))
        Parametros.Add(New SqlParameter("Usuario", MiUsuario_S.Usuario))
        Parametros.Add(New SqlParameter("fecha_nacimiento", MiUsuario_S.Fecha_nacimiento))
        Parametros.Add(New SqlParameter("DVH", queDigitoH))
        Parametros.Add(New SqlParameter("familia", MiUsuario_S.familia))
        Micomando.EjecutarSP("Usuario_Modificacion", Parametros)

        Dim queDigitoV = miDigitoVerificador.CalcularDigitoVertical("usuario")

        Parametros.Clear()
        Parametros.Add(New SqlParameter("DVV", queDigitoV))
        Parametros.Add(New SqlParameter("nombreTabla", "usuario"))
        Micomando.EjecutarSP("DVV_Actualizar", Parametros)

        MiBitacora.mibitacoraS.IdUsuario = MiUsuario_S.Codigo
        MiBitacora.mibitacoraS.Accion = "CAMBIAR CONTRASEÑA"
        MiBitacora.mibitacoraS.idTabla = 7
        MiBitacora.mibitacoraS.FechaAccion = Now
        MiBitacora.mibitacoraS.ValorNuevo = "Nombre: " + MiUsuario_S.Apellido + " " + MiUsuario_S.Nombre
        MiBitacora.mibitacoraS.ValorNuevo += "Mail: " + MiUsuario_S.Mail
        MiBitacora.mibitacoraS.ValorNuevo += "Usuario: " + MiUsuario_S.Usuario
        MiBitacora.mibitacoraS.ValorNuevo += "Contraseña: " + MiUsuario_S.Contraseña
        MiBitacora.mibitacoraS.ValorNuevo += "Fecha_nacimiento: " + MiUsuario_S.Fecha_nacimiento
        MiBitacora.EscribirHistorial(MiBitacora.mibitacoraS)


    End Sub
    Public Sub CorregirDigitoVerificador()
        Dim miusuario_s As New BLLS.Usuario_S
        Dim TablaUsuario As New DataTable
        TablaUsuario = Micomando.EjecutarSP("Usuario_SelectAll")
        If TablaUsuario.Rows.Count < 1 Then Return

        Dim ValidezBD As Boolean = True

        For Each row As DataRow In TablaUsuario.Rows
            miusuario_s.Codigo = 0
            miusuario_s.Nombre = row("Nombre").ToString
            miusuario_s.Apellido = row("Apellido").ToString
            miusuario_s.Usuario = row("Usuario").ToString
            miusuario_s.Contraseña = (row("Contraseña").ToString)
            miusuario_s.Mail = row("Mail").ToString
            miusuario_s.Fecha_nacimiento = CType(row("Fnac"), Date)
            miusuario_s.familia = row("familia")

            Dim DigitoBD = row("DV").ToString
            miDigitoVerificador = New DigitoVerificador(miusuario_s)
            Dim queDigitoH = miDigitoVerificador.CalcularDigitoHorizontal()
            If queDigitoH <> DigitoBD Then
                ValidezBD = False
                Parametros.Clear()
                Parametros.Add(New SqlParameter("usuario", miusuario_s.Usuario))
                Parametros.Add(New SqlParameter("DVH", queDigitoH))
                Micomando.EjecutarSP("DVH_Corregir", Parametros)

                MsgBox("Dígito verificador horizontal corregido en la base de datos para Usuario: " + miusuario_s.Usuario.ToString)
            End If
        Next

        Parametros.Clear()
        Dim parametro As New SqlParameter("NombreTabla", "usuario")
        Parametros.Add(parametro)
        Dim digitoV As Long = miDigitoVerificador.CalcularDigitoVertical("usuario")
        Dim digitoVDB As Long = Micomando.EjecutarSP("DVV_Selectall", Parametros)(0)(1)


        If digitoV <> digitoVDB Then
            Parametros.Clear()
            Parametros.Add(New SqlParameter("idTabla", 7))
            Parametros.Add(New SqlParameter("DVV", digitoV))
            Micomando.EjecutarSP("DVV_Corregir", Parametros)
            MsgBox("Dígito verificador vertical corregido en la base de datos para la tabla Usuarios ")
            ValidezBD = False
        End If


    End Sub
    Sub CargarPatentes(ByRef queusuario As BLLS.Usuario_S)
        patentes = New List(Of BLLS.Patente_S)
        Dim parametro As New SqlParameter("Familia", queusuario.familia)
        Parametros.Clear()
        Parametros.Add(parametro)
        mitabla = Micomando.EjecutarSP("Familia_Patentes_Select", Parametros)

        For Each fila As DataRow In mitabla.Rows
            Dim queFamilia As String = fila("Familia")
            Dim quePatente As String = fila("Patente")
            Dim queEsFamilia As String = fila("EsFamilia")

            patente = New BLLS.Patente_S(queFamilia, quePatente, queEsFamilia)
            If patente.esFamilia = False Then
                patentes.Add(patente)
            Else
                patentes.Add(patente)
                BuscarFamilia(patente.patente)
            End If

        Next

        queusuario.Patentes.Clear()
        queusuario.Patentes.AddRange(patentes)

    End Sub
    Sub BuscarFamilia(familia As String)
        Parametros.Clear()
        Parametros.Add(New SqlClient.SqlParameter("familia", familia))
        mitabla = Micomando.EjecutarSP("Familia_patentes_select", Parametros)
        For Each fila As DataRow In mitabla.Rows
            patente = New BLLS.Patente_S(fila("Familia"), fila("Patente"), fila("esFamilia"))
            If patente.esFamilia = False Then
                patentes.Add(patente)
            Else
                BuscarFamilia(patente.patente)
            End If
        Next
    End Sub

#End Region

End Class
 