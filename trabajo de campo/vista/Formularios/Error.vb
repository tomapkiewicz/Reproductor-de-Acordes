Public Class ErrorFrm
    Inherits Form
    Implements IObservador


    Shared newMessageBox As ErrorFrm
    Shared Button_id As String
    Shared miBitacora As New BitacoraVista
    Dim miidiomavista As New IdiomaVista

    Public Sub abrir() Implements IObservador.abrir
        Me.Show()
        Singleton.Instancia.Observadores.Add(Me)
        Me.Traducir(Singleton.Instancia.Idioma)
    End Sub
    Sub New(ByRef unForm As Form)
        _queForm = unForm
        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Shared _queForm As Form
    Public Shared Property QueForm() As Form
        Get
            Return _queForm
        End Get
        Set(ByVal value As Form)
            _queForm = value
        End Set
    End Property


    Shared Function mostrar(txtMessage As String)
        newMessageBox = New ErrorFrm(_queForm)
        newMessageBox.Lblmessage.Text = txtMessage
        newMessageBox.ShowDialog()

        miBitacora.Bitacora_S.IdUsuario = 0
        miBitacora.Bitacora_S.Accion = "Error"
        miBitacora.Bitacora_S.ValorNuevo = txtMessage
        miBitacora.Bitacora_S.FechaAccion = Now
        miBitacora.Bitacora_S.idTabla = 1
        miBitacora.Bitacora_D.EscribirHistorial(miBitacora.Bitacora_S)
        Return Button_id
    End Function


    Public Function mostrar(txtMessage As String, txtTitle As String)
        newMessageBox = New ErrorFrm(_queForm)
        newMessageBox.Lblmessage.Text = txtMessage
        newMessageBox.Text = txtTitle
        newMessageBox.ShowDialog()

        miBitacora.Bitacora_S.IdUsuario = 0
        miBitacora.Bitacora_S.Accion = "Error"
        miBitacora.Bitacora_S.ValorNuevo = txtTitle + ": " + txtMessage
        miBitacora.Bitacora_S.FechaAccion = Now
        miBitacora.Bitacora_S.idTabla = 1

        Return Button_id
    End Function


    Private Sub BtnOk_Click(sender As Object, e As EventArgs) Handles BtnOk.Click
        Button_id = "1"
        Me.Close()
        ' newMessageBox.Dispose()
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        ' newMessageBox.Dispose()
        Button_id = "2"
        Me.Close()

    End Sub

    Private Sub ErrorFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public Sub Traducir(Idioma As String) Implements IObservador.Traducir
        BtnCancel.Text = miidiomavista.idiomaD.Traducir("Cancel", Idioma)
    End Sub


End Class