<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Modificacion_de_familia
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
        Me.ModificacionBtn = New System.Windows.Forms.Button()
        Me.FamiliasCmb = New System.Windows.Forms.ComboBox()
        Me.CancelarBtn = New System.Windows.Forms.Button()
        Me.TituloModificacionFamilia = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Arbol
        '
        Me.Arbol.CheckBoxes = True
        Me.Arbol.Location = New System.Drawing.Point(12, 12)
        Me.Arbol.Name = "Arbol"
        Me.Arbol.Size = New System.Drawing.Size(335, 620)
        Me.Arbol.TabIndex = 0
        '
        'ModificacionBtn
        '
        Me.ModificacionBtn.Location = New System.Drawing.Point(353, 64)
        Me.ModificacionBtn.Name = "ModificacionBtn"
        Me.ModificacionBtn.Size = New System.Drawing.Size(75, 23)
        Me.ModificacionBtn.TabIndex = 1
        Me.ModificacionBtn.Text = "Modificacion"
        Me.ModificacionBtn.UseVisualStyleBackColor = True
        '
        'FamiliasCmb
        '
        Me.FamiliasCmb.FormattingEnabled = True
        Me.FamiliasCmb.Location = New System.Drawing.Point(353, 37)
        Me.FamiliasCmb.Name = "FamiliasCmb"
        Me.FamiliasCmb.Size = New System.Drawing.Size(173, 21)
        Me.FamiliasCmb.TabIndex = 3
        '
        'CancelarBtn
        '
        Me.CancelarBtn.Location = New System.Drawing.Point(353, 93)
        Me.CancelarBtn.Name = "CancelarBtn"
        Me.CancelarBtn.Size = New System.Drawing.Size(75, 23)
        Me.CancelarBtn.TabIndex = 16
        Me.CancelarBtn.Text = "Cancelar"
        Me.CancelarBtn.UseVisualStyleBackColor = True
        '
        'TituloModificacionFamilia
        '
        Me.TituloModificacionFamilia.AutoSize = True
        Me.TituloModificacionFamilia.BackColor = System.Drawing.Color.Transparent
        Me.TituloModificacionFamilia.Location = New System.Drawing.Point(353, 16)
        Me.TituloModificacionFamilia.Name = "TituloModificacionFamilia"
        Me.TituloModificacionFamilia.Size = New System.Drawing.Size(114, 13)
        Me.TituloModificacionFamilia.TabIndex = 17
        Me.TituloModificacionFamilia.Text = "Modificacion de familia"
        '
        'Modificacion_de_familia
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(816, 725)
        Me.Controls.Add(Me.TituloModificacionFamilia)
        Me.Controls.Add(Me.CancelarBtn)
        Me.Controls.Add(Me.FamiliasCmb)
        Me.Controls.Add(Me.ModificacionBtn)
        Me.Controls.Add(Me.Arbol)
        Me.Name = "Modificacion_de_familia"
        Me.Text = "Modificacion_de_familia"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Arbol As System.Windows.Forms.TreeView
    Friend WithEvents ModificacionBtn As System.Windows.Forms.Button
    Friend WithEvents FamiliasCmb As System.Windows.Forms.ComboBox
    Friend WithEvents CancelarBtn As System.Windows.Forms.Button
    Friend WithEvents TituloModificacionFamilia As System.Windows.Forms.Label
End Class
