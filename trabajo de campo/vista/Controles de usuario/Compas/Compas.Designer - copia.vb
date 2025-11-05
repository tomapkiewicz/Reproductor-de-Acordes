<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Compas
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms. 
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Verso = New System.Windows.Forms.TextBox()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Verso)
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(745, 60)
        Me.Panel1.TabIndex = 6
        '
        'Verso
        '
        Me.Verso.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Verso.Location = New System.Drawing.Point(0, 30)
        Me.Verso.Multiline = True
        Me.Verso.Name = "Verso"
        Me.Verso.Size = New System.Drawing.Size(745, 30)
        Me.Verso.TabIndex = 7
        '
        'Compas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Compas"
        Me.Size = New System.Drawing.Size(744, 60)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Verso As System.Windows.Forms.TextBox
    ' Private WithEvents LineShape1 As Microsoft.VisualBasic.PowerPacks.LineShape

End Class
