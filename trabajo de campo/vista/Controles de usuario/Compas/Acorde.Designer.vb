<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Acorde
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
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.Acordetxt = New System.Windows.Forms.TextBox()
        Me.MoverArea = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Size = New System.Drawing.Size(88, 32)
        Me.ShapeContainer1.TabIndex = 0
        Me.ShapeContainer1.TabStop = False
        '
        'Acordetxt
        '
        Me.Acordetxt.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.Acordetxt.Font = New System.Drawing.Font("Calibri", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Acordetxt.ForeColor = System.Drawing.Color.Maroon
        Me.Acordetxt.Location = New System.Drawing.Point(0, 11)
        Me.Acordetxt.Name = "Acordetxt"
        Me.Acordetxt.Size = New System.Drawing.Size(100, 19)
        Me.Acordetxt.TabIndex = 0
        Me.Acordetxt.Text = "Acorde"
        Me.Acordetxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'MoverArea
        '
        Me.MoverArea.BackColor = System.Drawing.Color.DarkRed
        Me.MoverArea.Cursor = System.Windows.Forms.Cursors.NoMoveHoriz
        Me.MoverArea.FlatAppearance.BorderSize = 0
        Me.MoverArea.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Maroon
        Me.MoverArea.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick
        Me.MoverArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.MoverArea.Location = New System.Drawing.Point(0, 0)
        Me.MoverArea.Name = "MoverArea"
        Me.MoverArea.Size = New System.Drawing.Size(88, 10)
        Me.MoverArea.TabIndex = 1
        Me.MoverArea.UseVisualStyleBackColor = False
        '
        'Acorde
        '
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Controls.Add(Me.MoverArea)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.Controls.Add(Me.Acordetxt)
        Me.Name = "Acorde"
        Me.Size = New System.Drawing.Size(88, 32)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Acordetxt As Windows.Forms.TextBox
    Friend WithEvents MoverArea As System.Windows.Forms.Button
    Private WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer

End Class
