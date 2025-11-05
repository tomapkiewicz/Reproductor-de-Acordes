<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Ver_bitacora
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.UsuTxt = New System.Windows.Forms.TextBox()
        Me.UsuarioLbl = New System.Windows.Forms.Label()
        Me.AccionLbl = New System.Windows.Forms.Label()
        Me.FechaAccionLbl = New System.Windows.Forms.Label()
        Me.RefinarPorLbl = New System.Windows.Forms.Label()
        Me.TituloBitacoraLbl = New System.Windows.Forms.Label()
        Me.AccionTxt = New System.Windows.Forms.TextBox()
        Me.DesdeDate = New System.Windows.Forms.DateTimePicker()
        Me.HastaDate = New System.Windows.Forms.DateTimePicker()
        Me.DesdeLbl = New System.Windows.Forms.Label()
        Me.HastaLbl = New System.Windows.Forms.Label()
        Me.DetalleTxt = New System.Windows.Forms.RichTextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(12, 55)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(447, 662)
        Me.DataGridView1.TabIndex = 0
        '
        'UsuTxt
        '
        Me.UsuTxt.Location = New System.Drawing.Point(541, 259)
        Me.UsuTxt.Name = "UsuTxt"
        Me.UsuTxt.Size = New System.Drawing.Size(200, 20)
        Me.UsuTxt.TabIndex = 1
        '
        'UsuarioLbl
        '
        Me.UsuarioLbl.AutoSize = True
        Me.UsuarioLbl.BackColor = System.Drawing.Color.Transparent
        Me.UsuarioLbl.Location = New System.Drawing.Point(486, 262)
        Me.UsuarioLbl.Name = "UsuarioLbl"
        Me.UsuarioLbl.Size = New System.Drawing.Size(43, 13)
        Me.UsuarioLbl.TabIndex = 2
        Me.UsuarioLbl.Text = "Usuario"
        '
        'AccionLbl
        '
        Me.AccionLbl.AutoSize = True
        Me.AccionLbl.BackColor = System.Drawing.Color.Transparent
        Me.AccionLbl.Location = New System.Drawing.Point(486, 289)
        Me.AccionLbl.Name = "AccionLbl"
        Me.AccionLbl.Size = New System.Drawing.Size(40, 13)
        Me.AccionLbl.TabIndex = 2
        Me.AccionLbl.Text = "Accion"
        '
        'FechaAccionLbl
        '
        Me.FechaAccionLbl.AutoSize = True
        Me.FechaAccionLbl.BackColor = System.Drawing.Color.Transparent
        Me.FechaAccionLbl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FechaAccionLbl.Location = New System.Drawing.Point(486, 356)
        Me.FechaAccionLbl.Name = "FechaAccionLbl"
        Me.FechaAccionLbl.Size = New System.Drawing.Size(87, 13)
        Me.FechaAccionLbl.TabIndex = 2
        Me.FechaAccionLbl.Text = "Fecha de accion"
        '
        'RefinarPorLbl
        '
        Me.RefinarPorLbl.AutoSize = True
        Me.RefinarPorLbl.BackColor = System.Drawing.Color.Transparent
        Me.RefinarPorLbl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RefinarPorLbl.Location = New System.Drawing.Point(486, 231)
        Me.RefinarPorLbl.Name = "RefinarPorLbl"
        Me.RefinarPorLbl.Size = New System.Drawing.Size(133, 13)
        Me.RefinarPorLbl.TabIndex = 2
        Me.RefinarPorLbl.Text = "Refinar busqueda por "
        '
        'TituloBitacoraLbl
        '
        Me.TituloBitacoraLbl.AutoSize = True
        Me.TituloBitacoraLbl.BackColor = System.Drawing.Color.Transparent
        Me.TituloBitacoraLbl.Location = New System.Drawing.Point(9, 10)
        Me.TituloBitacoraLbl.Name = "TituloBitacoraLbl"
        Me.TituloBitacoraLbl.Size = New System.Drawing.Size(46, 13)
        Me.TituloBitacoraLbl.TabIndex = 3
        Me.TituloBitacoraLbl.Text = "Bitacora"
        '
        'AccionTxt
        '
        Me.AccionTxt.Location = New System.Drawing.Point(541, 289)
        Me.AccionTxt.Name = "AccionTxt"
        Me.AccionTxt.Size = New System.Drawing.Size(200, 20)
        Me.AccionTxt.TabIndex = 1
        '
        'DesdeDate
        '
        Me.DesdeDate.Location = New System.Drawing.Point(541, 395)
        Me.DesdeDate.Name = "DesdeDate"
        Me.DesdeDate.Size = New System.Drawing.Size(200, 20)
        Me.DesdeDate.TabIndex = 5
        '
        'HastaDate
        '
        Me.HastaDate.Location = New System.Drawing.Point(541, 442)
        Me.HastaDate.Name = "HastaDate"
        Me.HastaDate.Size = New System.Drawing.Size(200, 20)
        Me.HastaDate.TabIndex = 5
        '
        'DesdeLbl
        '
        Me.DesdeLbl.AutoSize = True
        Me.DesdeLbl.BackColor = System.Drawing.Color.Transparent
        Me.DesdeLbl.Location = New System.Drawing.Point(486, 402)
        Me.DesdeLbl.Name = "DesdeLbl"
        Me.DesdeLbl.Size = New System.Drawing.Size(38, 13)
        Me.DesdeLbl.TabIndex = 2
        Me.DesdeLbl.Text = "Desde"
        '
        'HastaLbl
        '
        Me.HastaLbl.AutoSize = True
        Me.HastaLbl.BackColor = System.Drawing.Color.Transparent
        Me.HastaLbl.Location = New System.Drawing.Point(486, 448)
        Me.HastaLbl.Name = "HastaLbl"
        Me.HastaLbl.Size = New System.Drawing.Size(35, 13)
        Me.HastaLbl.TabIndex = 2
        Me.HastaLbl.Text = "Hasta"
        '
        'DetalleTxt
        '
        Me.DetalleTxt.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DetalleTxt.Location = New System.Drawing.Point(472, 55)
        Me.DetalleTxt.Name = "DetalleTxt"
        Me.DetalleTxt.ReadOnly = True
        Me.DetalleTxt.Size = New System.Drawing.Size(597, 163)
        Me.DetalleTxt.TabIndex = 6
        Me.DetalleTxt.Text = ""
        '
        'Ver_bitacora
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.ReproductorDeAcordes.My.Resources.Resources.fondo_textura
        Me.ClientSize = New System.Drawing.Size(1341, 745)
        Me.Controls.Add(Me.HastaDate)
        Me.Controls.Add(Me.DesdeDate)
        Me.Controls.Add(Me.AccionTxt)
        Me.Controls.Add(Me.UsuTxt)
        Me.Controls.Add(Me.DetalleTxt)
        Me.Controls.Add(Me.TituloBitacoraLbl)
        Me.Controls.Add(Me.RefinarPorLbl)
        Me.Controls.Add(Me.HastaLbl)
        Me.Controls.Add(Me.DesdeLbl)
        Me.Controls.Add(Me.FechaAccionLbl)
        Me.Controls.Add(Me.AccionLbl)
        Me.Controls.Add(Me.UsuarioLbl)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "Ver_bitacora"
        Me.Text = "Ver_bitacora"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents UsuTxt As System.Windows.Forms.TextBox
    Friend WithEvents UsuarioLbl As System.Windows.Forms.Label
    Friend WithEvents AccionLbl As System.Windows.Forms.Label
    Friend WithEvents FechaAccionLbl As System.Windows.Forms.Label
    Friend WithEvents RefinarPorLbl As System.Windows.Forms.Label
    Friend WithEvents TituloBitacoraLbl As System.Windows.Forms.Label
    Friend WithEvents AccionTxt As System.Windows.Forms.TextBox
    Friend WithEvents DesdeDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents HastaDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents DesdeLbl As System.Windows.Forms.Label
    Friend WithEvents HastaLbl As System.Windows.Forms.Label
    Friend WithEvents DetalleTxt As System.Windows.Forms.RichTextBox
End Class
