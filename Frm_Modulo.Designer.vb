<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_Modulo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_Modulo))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.btn_esubmenu = New System.Windows.Forms.Button
        Me.lst_submenu = New System.Windows.Forms.ListBox
        Me.btn_agsubmenu = New System.Windows.Forms.Button
        Me.txt_submenu = New System.Windows.Forms.TextBox
        Me.lbl_submenu = New System.Windows.Forms.Label
        Me.btn_emenu = New System.Windows.Forms.Button
        Me.lst_menu = New System.Windows.Forms.ListBox
        Me.btn_agmenu = New System.Windows.Forms.Button
        Me.txt_menu = New System.Windows.Forms.TextBox
        Me.lbl_menu = New System.Windows.Forms.Label
        Me.btn_emodulo = New System.Windows.Forms.Button
        Me.lst_modulo = New System.Windows.Forms.ListBox
        Me.btn_agmodulo = New System.Windows.Forms.Button
        Me.txt_modulo = New System.Windows.Forms.TextBox
        Me.lbl_modulo = New System.Windows.Forms.Label
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip
        Me.Salir = New System.Windows.Forms.ToolStripButton
        Me.GroupBox1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btn_esubmenu)
        Me.GroupBox1.Controls.Add(Me.lst_submenu)
        Me.GroupBox1.Controls.Add(Me.btn_agsubmenu)
        Me.GroupBox1.Controls.Add(Me.txt_submenu)
        Me.GroupBox1.Controls.Add(Me.lbl_submenu)
        Me.GroupBox1.Controls.Add(Me.btn_emenu)
        Me.GroupBox1.Controls.Add(Me.lst_menu)
        Me.GroupBox1.Controls.Add(Me.btn_agmenu)
        Me.GroupBox1.Controls.Add(Me.txt_menu)
        Me.GroupBox1.Controls.Add(Me.lbl_menu)
        Me.GroupBox1.Controls.Add(Me.btn_emodulo)
        Me.GroupBox1.Controls.Add(Me.lst_modulo)
        Me.GroupBox1.Controls.Add(Me.btn_agmodulo)
        Me.GroupBox1.Controls.Add(Me.txt_modulo)
        Me.GroupBox1.Controls.Add(Me.lbl_modulo)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(955, 297)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        '
        'btn_esubmenu
        '
        Me.btn_esubmenu.Enabled = False
        Me.btn_esubmenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_esubmenu.Image = Global.Admin_2010.My.Resources.Resources.Cancelar
        Me.btn_esubmenu.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_esubmenu.Location = New System.Drawing.Point(645, 252)
        Me.btn_esubmenu.Name = "btn_esubmenu"
        Me.btn_esubmenu.Size = New System.Drawing.Size(297, 39)
        Me.btn_esubmenu.TabIndex = 14
        Me.btn_esubmenu.Text = "Eliminar"
        Me.btn_esubmenu.UseVisualStyleBackColor = True
        '
        'lst_submenu
        '
        Me.lst_submenu.Enabled = False
        Me.lst_submenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lst_submenu.FormattingEnabled = True
        Me.lst_submenu.ItemHeight = 20
        Me.lst_submenu.Location = New System.Drawing.Point(645, 78)
        Me.lst_submenu.Name = "lst_submenu"
        Me.lst_submenu.Size = New System.Drawing.Size(297, 164)
        Me.lst_submenu.TabIndex = 13
        '
        'btn_agsubmenu
        '
        Me.btn_agsubmenu.Enabled = False
        Me.btn_agsubmenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_agsubmenu.Image = Global.Admin_2010.My.Resources.Resources.Aceptar
        Me.btn_agsubmenu.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_agsubmenu.Location = New System.Drawing.Point(835, 33)
        Me.btn_agsubmenu.Name = "btn_agsubmenu"
        Me.btn_agsubmenu.Size = New System.Drawing.Size(107, 39)
        Me.btn_agsubmenu.TabIndex = 12
        Me.btn_agsubmenu.Text = "Agregar"
        Me.btn_agsubmenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_agsubmenu.UseVisualStyleBackColor = True
        '
        'txt_submenu
        '
        Me.txt_submenu.Enabled = False
        Me.txt_submenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_submenu.Location = New System.Drawing.Point(645, 39)
        Me.txt_submenu.Name = "txt_submenu"
        Me.txt_submenu.Size = New System.Drawing.Size(184, 26)
        Me.txt_submenu.TabIndex = 11
        '
        'lbl_submenu
        '
        Me.lbl_submenu.AutoSize = True
        Me.lbl_submenu.Enabled = False
        Me.lbl_submenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_submenu.Location = New System.Drawing.Point(659, 16)
        Me.lbl_submenu.Name = "lbl_submenu"
        Me.lbl_submenu.Size = New System.Drawing.Size(168, 20)
        Me.lbl_submenu.TabIndex = 10
        Me.lbl_submenu.Text = "Sub-menú del modulo "
        '
        'btn_emenu
        '
        Me.btn_emenu.Enabled = False
        Me.btn_emenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_emenu.Image = Global.Admin_2010.My.Resources.Resources.Cancelar
        Me.btn_emenu.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_emenu.Location = New System.Drawing.Point(331, 252)
        Me.btn_emenu.Name = "btn_emenu"
        Me.btn_emenu.Size = New System.Drawing.Size(297, 39)
        Me.btn_emenu.TabIndex = 9
        Me.btn_emenu.Text = "Eliminar"
        Me.btn_emenu.UseVisualStyleBackColor = True
        '
        'lst_menu
        '
        Me.lst_menu.Enabled = False
        Me.lst_menu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lst_menu.FormattingEnabled = True
        Me.lst_menu.ItemHeight = 20
        Me.lst_menu.Location = New System.Drawing.Point(331, 78)
        Me.lst_menu.Name = "lst_menu"
        Me.lst_menu.Size = New System.Drawing.Size(297, 164)
        Me.lst_menu.TabIndex = 8
        '
        'btn_agmenu
        '
        Me.btn_agmenu.Enabled = False
        Me.btn_agmenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_agmenu.Image = Global.Admin_2010.My.Resources.Resources.Aceptar
        Me.btn_agmenu.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_agmenu.Location = New System.Drawing.Point(521, 33)
        Me.btn_agmenu.Name = "btn_agmenu"
        Me.btn_agmenu.Size = New System.Drawing.Size(107, 39)
        Me.btn_agmenu.TabIndex = 7
        Me.btn_agmenu.Text = "Agregar"
        Me.btn_agmenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_agmenu.UseVisualStyleBackColor = True
        '
        'txt_menu
        '
        Me.txt_menu.Enabled = False
        Me.txt_menu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_menu.Location = New System.Drawing.Point(331, 39)
        Me.txt_menu.Name = "txt_menu"
        Me.txt_menu.Size = New System.Drawing.Size(184, 26)
        Me.txt_menu.TabIndex = 6
        '
        'lbl_menu
        '
        Me.lbl_menu.AutoSize = True
        Me.lbl_menu.Enabled = False
        Me.lbl_menu.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_menu.Location = New System.Drawing.Point(357, 16)
        Me.lbl_menu.Name = "lbl_menu"
        Me.lbl_menu.Size = New System.Drawing.Size(130, 20)
        Me.lbl_menu.TabIndex = 5
        Me.lbl_menu.Text = "Menú del modulo"
        '
        'btn_emodulo
        '
        Me.btn_emodulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_emodulo.Image = Global.Admin_2010.My.Resources.Resources.Cancelar
        Me.btn_emodulo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_emodulo.Location = New System.Drawing.Point(17, 252)
        Me.btn_emodulo.Name = "btn_emodulo"
        Me.btn_emodulo.Size = New System.Drawing.Size(297, 39)
        Me.btn_emodulo.TabIndex = 4
        Me.btn_emodulo.Text = "Eliminar"
        Me.btn_emodulo.UseVisualStyleBackColor = True
        '
        'lst_modulo
        '
        Me.lst_modulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lst_modulo.FormattingEnabled = True
        Me.lst_modulo.ItemHeight = 20
        Me.lst_modulo.Location = New System.Drawing.Point(17, 78)
        Me.lst_modulo.Name = "lst_modulo"
        Me.lst_modulo.Size = New System.Drawing.Size(297, 164)
        Me.lst_modulo.TabIndex = 3
        '
        'btn_agmodulo
        '
        Me.btn_agmodulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_agmodulo.Image = Global.Admin_2010.My.Resources.Resources.Aceptar
        Me.btn_agmodulo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btn_agmodulo.Location = New System.Drawing.Point(207, 33)
        Me.btn_agmodulo.Name = "btn_agmodulo"
        Me.btn_agmodulo.Size = New System.Drawing.Size(107, 39)
        Me.btn_agmodulo.TabIndex = 2
        Me.btn_agmodulo.Text = "Agregar"
        Me.btn_agmodulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_agmodulo.UseVisualStyleBackColor = True
        '
        'txt_modulo
        '
        Me.txt_modulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_modulo.Location = New System.Drawing.Point(17, 39)
        Me.txt_modulo.Name = "txt_modulo"
        Me.txt_modulo.Size = New System.Drawing.Size(184, 26)
        Me.txt_modulo.TabIndex = 1
        '
        'lbl_modulo
        '
        Me.lbl_modulo.AutoSize = True
        Me.lbl_modulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_modulo.Location = New System.Drawing.Point(60, 16)
        Me.lbl_modulo.Name = "lbl_modulo"
        Me.lbl_modulo.Size = New System.Drawing.Size(105, 20)
        Me.lbl_modulo.TabIndex = 0
        Me.lbl_modulo.Text = "Modulo Inicial"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 365)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(979, 22)
        Me.StatusStrip1.TabIndex = 1
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(32, 32)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.Salir})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 326)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(979, 39)
        Me.ToolStrip1.TabIndex = 2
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
        Me.Salir.ToolTipText = "Salir"
        '
        'frm_Modulo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(979, 387)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frm_Modulo"
        Me.Text = "Alta de modulos"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents txt_modulo As System.Windows.Forms.TextBox
    Friend WithEvents lbl_modulo As System.Windows.Forms.Label
    Friend WithEvents btn_emodulo As System.Windows.Forms.Button
    Friend WithEvents lst_modulo As System.Windows.Forms.ListBox
    Friend WithEvents btn_agmodulo As System.Windows.Forms.Button
    Friend WithEvents btn_esubmenu As System.Windows.Forms.Button
    Friend WithEvents lst_submenu As System.Windows.Forms.ListBox
    Friend WithEvents btn_agsubmenu As System.Windows.Forms.Button
    Friend WithEvents txt_submenu As System.Windows.Forms.TextBox
    Friend WithEvents lbl_submenu As System.Windows.Forms.Label
    Friend WithEvents btn_emenu As System.Windows.Forms.Button
    Friend WithEvents lst_menu As System.Windows.Forms.ListBox
    Friend WithEvents btn_agmenu As System.Windows.Forms.Button
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents Salir As System.Windows.Forms.ToolStripButton
    Friend WithEvents txt_menu As System.Windows.Forms.TextBox
    Friend WithEvents lbl_menu As System.Windows.Forms.Label
End Class
