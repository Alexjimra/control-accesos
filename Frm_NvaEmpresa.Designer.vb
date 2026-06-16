<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_NvaEmpresa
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_NvaEmpresa))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.cmb_Ciudad = New System.Windows.Forms.ComboBox
        Me.Txt_Del = New System.Windows.Forms.TextBox
        Me.Txt_CP = New System.Windows.Forms.TextBox
        Me.Txt_Colonia = New System.Windows.Forms.TextBox
        Me.Txt_Calle = New System.Windows.Forms.TextBox
        Me.Txt_Empresa = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.Btn_Ruta = New System.Windows.Forms.Button
        Me.Txt_Ruta = New System.Windows.Forms.TextBox
        Me.Btn_Salir = New System.Windows.Forms.Button
        Me.Btn_Generar = New System.Windows.Forms.Button
        Me.Fbd_Ruta = New System.Windows.Forms.FolderBrowserDialog
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cmb_Ciudad)
        Me.GroupBox1.Controls.Add(Me.Txt_Del)
        Me.GroupBox1.Controls.Add(Me.Txt_CP)
        Me.GroupBox1.Controls.Add(Me.Txt_Colonia)
        Me.GroupBox1.Controls.Add(Me.Txt_Calle)
        Me.GroupBox1.Controls.Add(Me.Txt_Empresa)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(799, 214)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Datos de la nueva empresa..."
        '
        'cmb_Ciudad
        '
        Me.cmb_Ciudad.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmb_Ciudad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmb_Ciudad.FormattingEnabled = True
        Me.cmb_Ciudad.Location = New System.Drawing.Point(561, 172)
        Me.cmb_Ciudad.Name = "cmb_Ciudad"
        Me.cmb_Ciudad.Size = New System.Drawing.Size(225, 27)
        Me.cmb_Ciudad.TabIndex = 6
        '
        'Txt_Del
        '
        Me.Txt_Del.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Txt_Del.Location = New System.Drawing.Point(147, 172)
        Me.Txt_Del.MaxLength = 50
        Me.Txt_Del.Name = "Txt_Del"
        Me.Txt_Del.Size = New System.Drawing.Size(299, 26)
        Me.Txt_Del.TabIndex = 5
        '
        'Txt_CP
        '
        Me.Txt_CP.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Txt_CP.Location = New System.Drawing.Point(561, 124)
        Me.Txt_CP.MaxLength = 5
        Me.Txt_CP.Name = "Txt_CP"
        Me.Txt_CP.Size = New System.Drawing.Size(225, 26)
        Me.Txt_CP.TabIndex = 4
        '
        'Txt_Colonia
        '
        Me.Txt_Colonia.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Txt_Colonia.Location = New System.Drawing.Point(147, 127)
        Me.Txt_Colonia.MaxLength = 150
        Me.Txt_Colonia.Name = "Txt_Colonia"
        Me.Txt_Colonia.Size = New System.Drawing.Size(299, 26)
        Me.Txt_Colonia.TabIndex = 3
        '
        'Txt_Calle
        '
        Me.Txt_Calle.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Txt_Calle.Location = New System.Drawing.Point(147, 80)
        Me.Txt_Calle.MaxLength = 255
        Me.Txt_Calle.Name = "Txt_Calle"
        Me.Txt_Calle.Size = New System.Drawing.Size(639, 26)
        Me.Txt_Calle.TabIndex = 2
        '
        'Txt_Empresa
        '
        Me.Txt_Empresa.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Txt_Empresa.Location = New System.Drawing.Point(147, 35)
        Me.Txt_Empresa.MaxLength = 255
        Me.Txt_Empresa.Name = "Txt_Empresa"
        Me.Txt_Empresa.Size = New System.Drawing.Size(639, 26)
        Me.Txt_Empresa.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(452, 130)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(110, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Codigo postal:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(451, 175)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(104, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Ciudad / Edo:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 178)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(119, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Del. / Municipio:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(6, 133)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(62, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Colonia"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(6, 86)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(117, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Calle y número:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(6, 41)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(135, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nombre empresa:"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Btn_Ruta)
        Me.GroupBox2.Controls.Add(Me.Txt_Ruta)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 232)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(799, 89)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Ruta donde se instalara Data Vortex..."
        '
        'Btn_Ruta
        '
        Me.Btn_Ruta.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Ruta.ForeColor = System.Drawing.Color.Black
        Me.Btn_Ruta.Image = Global.Admin_2010.My.Resources.Resources.Ajustes
        Me.Btn_Ruta.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_Ruta.Location = New System.Drawing.Point(702, 29)
        Me.Btn_Ruta.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Btn_Ruta.Name = "Btn_Ruta"
        Me.Btn_Ruta.Size = New System.Drawing.Size(90, 41)
        Me.Btn_Ruta.TabIndex = 8
        Me.Btn_Ruta.Text = "Ruta"
        Me.Btn_Ruta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Ruta.UseVisualStyleBackColor = True
        '
        'Txt_Ruta
        '
        Me.Txt_Ruta.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.Txt_Ruta.Location = New System.Drawing.Point(10, 36)
        Me.Txt_Ruta.MaxLength = 255
        Me.Txt_Ruta.Name = "Txt_Ruta"
        Me.Txt_Ruta.Size = New System.Drawing.Size(679, 26)
        Me.Txt_Ruta.TabIndex = 7
        '
        'Btn_Salir
        '
        Me.Btn_Salir.ForeColor = System.Drawing.Color.Black
        Me.Btn_Salir.Image = Global.Admin_2010.My.Resources.Resources.Salir
        Me.Btn_Salir.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_Salir.Location = New System.Drawing.Point(696, 330)
        Me.Btn_Salir.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Btn_Salir.Name = "Btn_Salir"
        Me.Btn_Salir.Size = New System.Drawing.Size(115, 39)
        Me.Btn_Salir.TabIndex = 10
        Me.Btn_Salir.Text = "Salir"
        Me.Btn_Salir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Salir.UseVisualStyleBackColor = True
        '
        'Btn_Generar
        '
        Me.Btn_Generar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn_Generar.ForeColor = System.Drawing.Color.Black
        Me.Btn_Generar.Image = Global.Admin_2010.My.Resources.Resources.Aceptar
        Me.Btn_Generar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Btn_Generar.Location = New System.Drawing.Point(573, 330)
        Me.Btn_Generar.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Btn_Generar.Name = "Btn_Generar"
        Me.Btn_Generar.Size = New System.Drawing.Size(115, 39)
        Me.Btn_Generar.TabIndex = 9
        Me.Btn_Generar.Text = "Generar"
        Me.Btn_Generar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Btn_Generar.UseVisualStyleBackColor = True
        '
        'Fbd_Ruta
        '
        '
        'Frm_NvaEmpresa
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(823, 375)
        Me.Controls.Add(Me.Btn_Salir)
        Me.Controls.Add(Me.Btn_Generar)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "Frm_NvaEmpresa"
        Me.Text = "Adm Vortex - Alta de empresas"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Txt_Colonia As System.Windows.Forms.TextBox
    Friend WithEvents Txt_Calle As System.Windows.Forms.TextBox
    Friend WithEvents Txt_Empresa As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Txt_CP As System.Windows.Forms.TextBox
    Friend WithEvents Txt_Del As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Txt_Ruta As System.Windows.Forms.TextBox
    Friend WithEvents Btn_Ruta As System.Windows.Forms.Button
    Friend WithEvents Btn_Salir As System.Windows.Forms.Button
    Friend WithEvents Btn_Generar As System.Windows.Forms.Button
    Friend WithEvents Fbd_Ruta As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents cmb_Ciudad As System.Windows.Forms.ComboBox
End Class
