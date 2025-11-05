Imports System.Data
Imports System.Data.SqlClient
Public Class CancionDatos
    Dim comando As New DAL_S.Comando
    Dim canciones As New List(Of BLLS.Cancion_S)
    Dim parametros As New List(Of SqlParameter)
    Dim dt As New DataTable


    Sub GuardarCancion(quecancion As BLLS.Cancion_S)
        parametros.Clear()
        parametros.Add(New SqlParameter("Nombre", quecancion.Nombre))
        parametros.Add(New SqlParameter("Autor", quecancion.Autor))
        parametros.Add(New SqlParameter("Tempo", quecancion.Tempo))
        parametros.Add(New SqlParameter("IdUsuario", quecancion.Usuario))
        parametros.Add(New SqlParameter("InstrumentoAcordes ", quecancion.InstrumentoAcordes))
        parametros.Add(New SqlParameter("InstrumentoBajo", quecancion.InstrumentoBajo))
        parametros.Add(New SqlParameter("numerador", quecancion.Numerador))
        parametros.Add(New SqlParameter("denominador", quecancion.Denominador))

        comando.EjecutarSP("Cancion_Alta", parametros)
        quecancion.IdCancion = comando.EjecutarSP("Cancion_Obtener_ID")(0)(0)

        For Each compas As BLLS.Compas_S In quecancion.Compases
            parametros.Clear()
            parametros.Add(New SqlParameter("idCancion", quecancion.IdCancion))
            parametros.Add(New SqlParameter("idCompas", compas.Orden))
            parametros.Add(New SqlParameter("verso", compas.Verso))
            parametros.Add(New SqlParameter("idpatron", compas.PatronRitmico.IdPatron))
            comando.EjecutarSP("Compas_Alta", parametros)
            If compas.Acordes.Count = 0 Then
                dt.CaseSensitive = False
            End If
            For Each acorde As BLLS.Acorde_S In compas.Acordes
                parametros.Clear()
                With acorde
                    parametros.Add(New SqlParameter("Nombre", .Nombre))
                    parametros.Add(New SqlParameter("Nota1", .Nota1))
                    parametros.Add(New SqlParameter("Nota2", .Nota2))
                    parametros.Add(New SqlParameter("Nota3", .Nota3))
                    parametros.Add(New SqlParameter("Bajo", .Bajo))
                    parametros.Add(New SqlParameter("IdCompas", compas.Orden))
                    parametros.Add(New SqlParameter("Raiz", .Raiz))
                    parametros.Add(New SqlParameter("idCancion", quecancion.IdCancion))
                    parametros.Add(New SqlParameter("Familia", .Familia))
                    parametros.Add(New SqlParameter("Orden", .Orden))
                    parametros.Add(New SqlParameter("Repeticiones", .Repeticiones))
                    comando.EjecutarSP("Acorde_Alta", parametros)
                End With
            Next
        Next

        For Each compas As BLLS.Compas_S In quecancion.Compases
            For Each ritmo As BLLS.Ritmo_S In compas.PatronRitmico.Ritmos
                For Each cuerpo As BLLS.Cuerpo_S In ritmo.Cuerpos
                    For x As Integer = 0 To 15
                        parametros.Clear()
                        parametros.Add(New SqlParameter("idCancion", quecancion.IdCancion))
                        parametros.Add(New SqlParameter("idcompas", compas.Orden))
                        parametros.Add(New SqlParameter("idpatron", compas.PatronRitmico.IdPatron))
                        parametros.Add(New SqlParameter("idInstrumento", ritmo.IdRitmoInstrumento))
                        parametros.Add(New SqlParameter("IDCuerpo", cuerpo.Idcuerpo))
                        parametros.Add(New SqlParameter("idTiempo", x))
                        parametros.Add(New SqlParameter("Duracion", cuerpo.duracion(x)))
                        parametros.Add(New SqlParameter("Alteracion", cuerpo.Alteracion(x)))
                        comando.EjecutarSP("Patron_alta", parametros)
                    Next
                Next
            Next
        Next


    End Sub

    Function TraerCanciones(queUsuario As BLLS.Usuario_S) As List(Of BLLS.Cancion_S)
        parametros.Clear()
        parametros.Add(New SqlParameter("IdUsuario", queUsuario.Usuario))
        dt.Clear()
        dt = comando.EjecutarSP("Cancion_Traer", parametros)
        canciones.Clear()
        For Each f As DataRow In dt.Rows
            canciones.Add(New BLLS.Cancion_S(f("Idusuario"), f("nombre"), f("Autor"), f("idCancion"),
                                             f("Tempo"), f("InstrumentoAcordes"), f("InstrumentoBajo"), f("numerador"), f("denominador")))
        Next
        Return canciones
    End Function

    Sub LlenarAcordes(quecancion As BLLS.Cancion_S)
        Dim acordes As New List(Of BLLS.Acorde_S)
        Dim compases As New List(Of BLLS.Compas_S)
        parametros.Clear()
        dt.Clear()
        parametros.Add(New SqlParameter("IdCancion", quecancion.IdCancion))
        dt = comando.EjecutarSP("Acordes_Traer", parametros)
        For Each f As DataRow In dt.Rows
            acordes.Add(New BLLS.Acorde_S(f("Familia"), f("Raiz"), f("Nota1"), f("Nota2"), f("Nota3"), _
                                     f("orden"), f("IdCompas"), f("Repeticiones"), f("Bajo")))
        Next

        Dim escalaDat As New EscalaDatos
        For Each ac As BLLS.Acorde_S In acordes
            escalaDat.CargarEscala(ac)
        Next

        parametros.Clear()
        parametros.Add(New SqlParameter("IdCancion", quecancion.IdCancion))
        dt.Clear()
        dt = comando.EjecutarSP("Compases_Traer", parametros)

        For Each f As DataRow In dt.Rows
            compases.Add(New BLLS.Compas_S(f("IdCompas"), f("Verso"), _
                                           acordes.Where(Function(X) X.Compas.Orden = f("idCompas")).ToList, _
                                           New BLLS.PatronRitmico_S(f("idPatron"))))
        Next
        For Each acorde As BLLS.Acorde_S In acordes
            acorde.Compas = compases.Find(Function(X) X.Orden = acorde.Compas.Orden)
        Next
        quecancion.Compases.Clear()
        quecancion.Compases.AddRange(compases)
        CargarPatrones(quecancion)
    End Sub



    Sub CargarPatrones(quecancion As BLLS.Cancion_S)
        For Each compas As BLLS.Compas_S In quecancion.Compases
            dt.Clear()
            parametros.Clear()
            parametros.Add(New SqlParameter("idcancion", quecancion.IdCancion))
            parametros.Add(New SqlParameter("idCompas", compas.Orden))
            dt = comando.EjecutarSP("Patron_Traer", parametros)
            If dt.Rows.Count = 0 Then Return

            For Each Ftiempo As DataRow In dt.Rows
                compas.PatronRitmico.Ritmos(Ftiempo("idInstrumento") - 1).Cuerpos(Ftiempo("idCuerpo") - 1).duracion(Ftiempo("IDTiempo")) = Ftiempo("Duracion")
                compas.PatronRitmico.Ritmos(Ftiempo("idinstrumento") - 1).Cuerpos(Ftiempo("idCuerpo") - 1).Alteracion(Ftiempo("IDTiempo")) = Ftiempo("Alteracion")
            Next

        Next
    End Sub

    Sub eliminarCancion(quecancion As BLLS.Cancion_S)
        parametros.Clear()
        parametros.Add(New SqlParameter("nombre", quecancion.Nombre))
        parametros.Add(New SqlParameter("autor", quecancion.Autor))
        parametros.Add(New SqlParameter("IdUsuario", quecancion.Usuario))
        comando.EjecutarSP("Cancion_Baja", parametros)
    End Sub
End Class
