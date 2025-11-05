<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Alta_de_familia
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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
        Me.Arbol = New System.Windows.Forms.TreeView()
        Me.AltaBtn = New System.Windows.Forms.Button()
        Me.FamiliaTxt = New System.Windows.Forms.TextBox()
        Me.CancelarBtn = New System.Windows.Forms.Button()
        Me.TituloAltaFamilia = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Arbol
        '
        Me.Arbol.Location = New System.Drawing.Point(12, 12)
        Me.Arbol.Name = "Arbol"
        Me.Arbol.Size = New System.Drawing.Size(335, 374)
        Me.Arbol.TabIndex = 0
        '
        'AltaBtn
        '
        Me.AltaBtn.Location = New System.Drawing.Point(353, 59)
        Me.AltaBtn.Name = "AltaBtn"
        Me.AltaBtn.Size = New System.Drawing.Size(75, 23)
        Me.AltaBtn.TabIndex = 1
        Me.AltaBtn.Text = "Alta"
        Me.AltaBtn.UseVisualStyleBackColor = True
        '
        'FamiliaTxt
        '
        Me.FamiliaTxt.Location = New System.Drawing.Point(353, 33)
        Me.FamiliaTxt.Name = "FamiliaTxt"
        Me.FamiliaTxt.Size = New System.Drawing.Size(173, 20)
        Me.FamiliaTxt.TabIndex = 2
        '
        'CancelarBtn
        '
        Me.CancelarBtn.Location = New System.Drawing.Point(353, 88)
        Me.CancelarBtn.Name = "CancelarBtn"
        Me.CancelarBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelarBtn.TabIndex = 15
        Me.CancelarBtn.Text = "Cancelar"
        Me.CancelarBtn.UseVisualStyleBackColor = True
        '
        'TituloAltaFamilia
        '
        Me.TituloAltaFamilia.AutoSize = True
        Me.TituloAltaFamilia.BackColor = System.Drawing.Color.Transparent
        Me.TituloAltaFamilia.ForeColor = System.Drawing.SystemColors.ControlText
        Me.TituloAltaFamilia.Location = New System.Drawing.Point(353, 12)
        Me.TituloAltaFamilia.Name = "TituloAltaFamilia"
        Me.TituloAltaFamilia.Size = New System.Drawing.Size(72, 13)
        Me.TituloAltaFamilia.TabIndex = 16
        Me.TituloAltaFamilia.Text = "Alta de familia"
        '
        'Alta_de_familia
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(567, 468)
        Me.Controls.Add(Me.TituloAltaFamilia)
        Me.Controls.Add(Me.CancelarBtn)
        Me.Controls.Add(Me.FamiliaTxt)
        Me.Controls.Add(Me.AltaBtn)
        Me.Controls.Add(Me.Arbol)
        Me.Name = "Alta_de_familia"
        Me.Text = "Alta_de_familia"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Arbol As System.Windows.Forms.TreeView
    Friend WithEvents AltaBtn As System.Windows.Forms.Button
    Friend WithEvents FamiliaTxt As System.Windows.Forms.TextBox
    Friend WithEvents CancelarBtn As System.Windows.Forms.Button
    Friend WithEvents TituloAltaFamilia As System.Windows.Forms.Label
End Class
