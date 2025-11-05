Imports System.Text.RegularExpressions
Public Class ValidadorForms

    Sub New(queForm As Form)
        _form = queForm
    End Sub

    Private _form As Form
    Public Property form() As Form
        Get
            Return _form
        End Get
        Set(ByVal value As Form)
            _form = value
        End Set
    End Property

    Private _validez As Boolean = True
    Public Property Validez() As Boolean
        Get
            Return _validez
        End Get
        Set(ByVal value As Boolean)
            _validez = value
        End Set
    End Property

    Private _motivo As String
    Public Property Motivo() As String
        Get
            Return _motivo
        End Get
        Set(ByVal value As String)
            _motivo = value
        End Set
    End Property


    Function validar(queForm As Form)
        _form = queForm
        Return validar()
    End Function

    Function validar()

        For Each ctrl As Control In _form.Controls
            If TypeOf ctrl Is TextBox Then
                If ctrl.Name.StartsWith("Mail") Then
                    Dim regex = "^[_a-z0-9-]+(.[a-z0-9-]+)@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$"
                    Dim acordeRegEx As New Regex(regex)
                    If acordeRegEx.IsMatch(ctrl.Text) = False Then
                        _motivo += "Por favor, llene correctamente el campo: " + ctrl.Name + vbCrLf
                        _validez = False
                    End If
                ElseIf ctrl.Name.EndsWith("txt") Then
                    If ctrl.Text = "" Then
                        _motivo += "Por favor, llene correctamente el campo: " + ctrl.Name + vbCrLf
                        _validez = False
                    End If
                ElseIf ctrl.Name.EndsWith("int") Then
                    If Not IsNumeric(ctrl.Text) Then
                        _motivo += "Por favor, llene correctamente el campo: " + ctrl.Name + vbCrLf
                        _validez = False
                    End If
                End If
            End If
        Next
        Return Validez
    End Function

End Class
