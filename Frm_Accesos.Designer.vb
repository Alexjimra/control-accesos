<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_Accesos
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
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.cbo_grupos = New System.Windows.Forms.ComboBox
        Me.dgv_grupos = New System.Windows.Forms.DataGridView
        Me.lbl_grupos = New System.Windows.Forms.Label
        Me.dgv_principal = New System.Windows.Forms.DataGridView
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.dgv_denegado = New System.Windows.Forms.DataGridView
        Me.btn_denegar = New System.Windows.Forms.Button
        Me.btn_autorizar = New System.Windows.Forms.Button
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.Salir = New System.Windows.Forms.ToolStripButton
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgv_grupos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgv_principal, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.dgv_denegado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cbo_grupos)
        Me.GroupBox1.Controls.Add(Me.dgv_grupos)
        Me.GroupBox1.Controls.Add(Me.lbl_grupos)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GroupBox1.Location = New System.Drawing.Point(13, 42)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(743, 125)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Nombres de los grupos del sistema"
        '
        'cbo_grupos
        '
        Me.cbo_grupos.FormattingEnabled = True
        Me.cbo_grupos.Location = New System.Drawing.Point(83, 38)
        Me.cbo_grupos.Name = "cbo_grupos"
        Me.cbo_grupos.Size = New System.Drawing.Size(322, 28)
        Me.cbo_grupos.TabIndex = 0
        '
        'dgv_grupos
        '
        Me.dgv_grupos.AllowUserToAddRows = False
        Me.dgv_grupos.AllowUserToDeleteRows = False
        Me.dgv_grupos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_grupos.Location = New System.Drawing.Point(428, 21)
        Me.dgv_grupos.Name = "dgv_grupos"
        Me.dgv_grupos.ReadOnly = True
        Me.dgv_grupos.Size = New System.Drawing.Size(300, 91)
        Me.dgv_grupos.TabIndex = 3
        '
        'lbl_grupos
        '
        Me.lbl_grupos.AutoSize = True
        Me.lbl_grupos.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lbl_grupos.Location = New System.Drawing.Point(15, 41)
        Me.lbl_grupos.Name = "lbl_grupos"
        Me.lbl_grupos.Size = New System.Drawing.Size(62, 20)
        Me.lbl_grupos.TabIndex = 0
        Me.lbl_grupos.Text = "Grupos"
        '
        'dgv_principal
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv_principal.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle7
        Me.dgv_principal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_principal.GridColor = System.Drawing.SystemColors.ControlDarkDark
        Me.dgv_principal.Location = New System.Drawing.Point(18, 24)
        Me.dgv_principal.Name = "dgv_principal"
        Me.dgv_principal.ReadOnly = True
        Me.dgv_principal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_principal.Size = New System.Drawing.Size(710, 134)
        Me.dgv_principal.TabIndex = 1
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 578)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(764, 22)
        Me.StatusStrip1.TabIndex = 3
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.dgv_principal)
        Me.GroupBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GroupBox3.Location = New System.Drawing.Point(13, 172)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(743, 172)
        Me.GroupBox3.TabIndex = 5
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Accesos del sistema"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.dgv_denegado)
        Me.GroupBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.GroupBox4.Location = New System.Drawing.Point(13, 390)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(744, 185)
        Me.GroupBox4.TabIndex = 6
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Permite autorización a: "
        '
        'dgv_denegado
        '
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv_denegado.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.dgv_denegado.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv_denegado.Location = New System.Drawing.Point(20, 25)
        Me.dgv_denegado.Name = "dgv_denegado"
        Me.dgv_denegado.ReadOnly = True
        Me.dgv_denegado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv_denegado.Size = New System.Drawing.Size(708, 145)
        Me.dgv_denegado.TabIndex = 1
        '
        'btn_denegar
        '
        Me.btn_denegar.Enabled = False
        Me.btn_denegar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_denegar.Image = Global.Admin_2010.My.Resources.Resources.Cancelar
        Me.btn_denegar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_denegar.Location = New System.Drawing.Point(620, 350)
        Me.btn_denegar.Name = "btn_denegar"
        Me.btn_denegar.Size = New System.Drawing.Size(121, 43)
        Me.btn_denegar.TabIndex = 8
        Me.btn_denegar.Text = "Quitar"
        Me.btn_denegar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_denegar.UseVisualStyleBackColor = True
        '
        'btn_autorizar
        '
        Me.btn_autorizar.Enabled = False
        Me.btn_autorizar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_autorizar.Image = Global.Admin_2010.My.Resources.Resources.Aceptar
        Me.btn_autorizar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_autorizar.Location = New System.Drawing.Point(482, 350)
        Me.btn_autorizar.Name = "btn_autorizar"
        Me.btn_autorizar.Size = New System.Drawing.Size(121, 43)
        Me.btn_autorizar.TabIndex = 7
        Me.btn_autorizar.Text = "Permitir"
        Me.btn_autorizar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_autorizar.UseVisualStyleBackColor = True
        '
        'ToolStrip1
        '
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(32, 32)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Salir})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(764, 39)
        Me.ToolStrip1.TabIndex = 9
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'Salir
        '
        Me.Salir.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Salir.Image = Global.Admin_2010.My.Resources.Resources.Salir
        Me.Salir.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.Salir.Name = "Salir"
        Me.Salir.Size = New System.Drawing.Size(76, 36)
        Me.Salir.Text = "Salir"
        '
        'Frm_Accesos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(764, 600)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.btn_autorizar)
        Me.Controls.Add(Me.btn_denegar)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "Frm_Accesos"
        Me.Text = "Accesos"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgv_grupos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgv_principal, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.dgv_denegado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cbo_grupos As System.Windows.Forms.ComboBox
    Friend WithEvents lbl_grupos As System.Windows.Forms.Label
    Friend WithEvents dgv_principal As System.Windows.Forms.DataGridView
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents dgv_denegado As System.Windows.Forms.DataGridView
    Friend WithEvents btn_autorizar As System.Windows.Forms.Button
    Friend WithEvents btn_denegar As System.Windows.Forms.Button
    Friend WithEvents dgv_grupos As System.Windows.Forms.DataGridView
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents Salir As System.Windows.Forms.ToolStripButton
End Class
