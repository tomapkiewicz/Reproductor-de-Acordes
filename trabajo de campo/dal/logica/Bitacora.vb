Imports System.Data.SqlClient
Public Class Bitacora
    Dim miDigitoVerificador As DigitoVerificador
    Dim miComando As New DAL_S.Comando
    Public mibitacoraS As New BLLS.Bitacora_S
    Dim bitacoras_S As New List(Of BLLS.Bitacora_S)
    Dim parametros As New List(Of SqlClient.SqlParameter)

    Sub EscribirHistorial(quebitacora As BLLS.Bitacora_S)
        miDigitoVerificador = New DigitoVerificador(quebitacora)
        Dim queDigitoH = miDigitoVerificador.CalcularDigitoHorizontal()

        parametros.Clear()
        parametros.Add(New SqlParameter("IdUsuario", quebitacora.IdUsuario))
        parametros.Add(New SqlParameter("IdTabla_afectada", quebitacora.idTabla))
        parametros.Add(New SqlParameter("Accion", quebitacora.Accion))
        parametros.Add(New SqlParameter("Fecha_accion", quebitacora.FechaAccion))
        parametros.Add(New SqlParameter("Valor_Nuevo", quebitacora.ValorNuevo))
        parametros.Add(New SqlParameter("DVH", queDigitoH))
        miComando.EjecutarSP("Bitacora_Registrar", parametros)
    End Sub

    Public Function VerHistorial()
        bitacoras_S.Clear()
        Dim dt As DataTable = miComando.EjecutarSP("Bitacora_VerTodo")
        For Each f As DataRow In dt.Rows
            bitacoras_S.Add(New BLLS.Bitacora_S(f("Usuario"), f("Accion"), f("Nombre_Tabla"), f("Fecha_Accion"), f("Valor_Nuevo")))
        Next
        Return bitacoras_S
    End Function

    Public Function VerHIstorial(quebitacora As BLLS.Bitacora_S) As List(Of BLLS.Bitacora_S)
        bitacoras_S.Clear()
        parametros.clear()
        parametros.Add(New SqlParameter("Usuario", quebitacora.usuario))
        parametros.Add(New SqlParameter("accion", quebitacora.Accion))
        parametros.Add(New SqlParameter("desde", quebitacora.FechaDesde))
        parametros.Add(New SqlParameter("hasta", quebitacora.FechaHasta))

        Dim dt As DataTable = miComando.EjecutarSP("Bitacora_Ver", parametros)
        For Each f As DataRow In dt.Rows
            bitacoras_S.Add(New BLLS.Bitacora_S(f("Usuario"), f("Accion"), f("Nombre_Tabla"), f("Fecha_Accion"), f("Valor_Nuevo")))
        Next
        Return bitacoras_S
    End Function

End Class
