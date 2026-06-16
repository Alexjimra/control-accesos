Imports System.IO
Imports System.Security.Permissions
Public Class Frm_NvaEmpresa

    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub Btn_Cancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Salir.Click
        Me.Close()
    End Sub



    Private Sub Btn_Generar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Generar.Click
        'Creamos la nueva empresa

        'Validamos campos
        If Trim(Txt_Empresa.Text) = "" Then
            MsgBox("Debe ingresar el nombre de la empresa.", MsgBoxStyle.Critical, Me.CancelButton)
            Txt_Empresa.Focus()
            Exit Sub
        End If
        If Trim(Txt_Calle.Text) = "" Then
            MsgBox("Ingrese la calle y numero.", MsgBoxStyle.Critical, Me.CancelButton)
            Txt_Calle.Focus()
            Exit Sub
        End If
        If Trim(Txt_Colonia.Text) = "" Then
            MsgBox("Debe ingresar una colonia", MsgBoxStyle.Critical, Me.CancelButton)
            Txt_Colonia.Focus()
            Exit Sub
        End If
        If Trim(Txt_CP.Text) = "" Then
            MsgBox("Debe ingresar el código postal", MsgBoxStyle.Critical, Me.CancelButton)
            Txt_CP.Focus()
            Exit Sub
        End If
        If Trim(Txt_Del.Text) = "" Then
            MsgBox("Debe ingresar la delegación o municipio", MsgBoxStyle.Critical, Me.CancelButton)
            Txt_Del.Focus()
            Exit Sub
        End If
        If Trim(cmb_Ciudad.Text) = "" Then
            MsgBox("Debe ingresar una ciudad o estado", MsgBoxStyle.Critical, Me.CancelButton)
            cmb_Ciudad.Focus()
            Exit Sub
        End If
        If Trim(Txt_Ruta.Text) = "" Then
            MsgBox("Debe seleccionar la ruta destino donde se instalara el sistema Data Vortex", MsgBoxStyle.Critical, Me.CancelButton)
            Txt_Ruta.Focus()
            Exit Sub
        End If

        'Verificamos si ya existe la empresa
        Dim Consulta As String
        Dim a_adp As New OleDb.OleDbDataAdapter
        Dim s_dtt As New DataTable
        'conexion
        s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.ACCDB;"
        Consulta = "Select * From Empresas Where Empresa='" & Txt_Empresa.Text & "'"
        a_adp = New OleDb.OleDbDataAdapter(Consulta, s_conexion)
        a_adp.Fill(s_dtt)
        s_conexion.Open()
        '¿Existe empresa?
        If s_dtt.Rows.Count <> 0 Then 'No creamos empresa
            MsgBox("El nombre de la empresa que pretende crear ya existe, por favor verifique e intente nuevamente", MsgBoxStyle.Critical, Me.CancelButton)
            Txt_Empresa.Focus()
            s_conexion.Close()
            Exit Sub
        Else 'Creamos empresa
            'Datos de la empresa
            Consulta = "Insert Into Empresas(Empresa,Calle,Colonia,CP,Del,Ciudad,Ruta) " & _
            "Values ('" & Txt_Empresa.Text & "','" & Txt_Calle.Text & "','" & Txt_Colonia.Text & "','" & Txt_CP.Text & "','" & Txt_Del.Text & "','" & cmb_Ciudad.Text & "','" & Txt_Ruta.Text & "')"
            a_adp = New OleDb.OleDbDataAdapter(Consulta, s_conexion)
            a_adp.Fill(s_dtt)
           
            'CREAMOS ESTRUCTURA DE DIRECTORIOS EN LA RUTA ESPECIFICADA POR EL USUARIO
            Dim Ruta1, Ruta2, Ruta3 As String
            Dim BD, RPT, USR As String
            'Carpetas a crear
            Ruta1 = Txt_Ruta.Text & "\Data_Vortex"
            Ruta2 = Ruta1 & "\Datos"
            Ruta3 = Ruta2 & "\" & Trim(Txt_Empresa.Text)
            BD = Ruta3 & "\BD"
            RPT = Ruta3 & "\RPT"
            USR = Ruta3 & "\USR"
            'Verificamos si existe la carpeta de instalación y creamos la estructura de directorios
            If My.Computer.FileSystem.DirectoryExists(Txt_Ruta.Text & "\Data_Vortex") = False Then 'Si no existen rutas
                MkDir(Ruta1)
                MkDir(Ruta2)
                MkDir(Ruta3)
                MkDir(BD)
                MkDir(RPT)
                MkDir(USR)
                'Copiamos el directorio de BD en blanco
                My.Computer.FileSystem.CopyDirectory(My.Application.Info.DirectoryPath & "\BLK", Ruta3 & "\BLK", True)
            Else 'Si existe la carpeta de instalación solo creamos estructura de directorios.
                MkDir(Ruta3)
                MkDir(BD)
                MkDir(RPT)
                MkDir(USR)
                'Copiamos el directorio de BD en blanco
                My.Computer.FileSystem.CopyDirectory(My.Application.Info.DirectoryPath & "\BLK", Ruta3 & "\BLK", True)
            End If
            'Para logueo de la empresa
            Consulta = "Insert Into T1(Nombre,DirData) Values('" & Txt_Empresa.Text & "','" & Ruta3 & "')"
            a_adp = New OleDb.OleDbDataAdapter(Consulta, s_conexion)
            a_adp.Fill(s_dtt)
            s_conexion.Close()

            MsgBox("Empresa creada existosamente...!", MsgBoxStyle.Information, Me.Text)
            Me.Close()
            Frm_Empresa.MdiParent = MDI_Inicio
            Frm_Empresa.Show()
        End If
    End Sub

    Private Sub Btn_Ruta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_Ruta.Click
        'Mostramos un cuadro de dialogo para que el usuario seleccione la ruta destino de instalación del sistema.
        Fbd_Ruta.ShowDialog()
        Txt_Ruta.Text = Fbd_Ruta.SelectedPath
    End Sub

    Private Sub FolderBrowserDialog1_HelpRequest(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Fbd_Ruta.HelpRequest

    End Sub

    Private Sub Frm_NvaEmpresa_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Lenamos combo de estados
        Dim s_qryEdos As String
        Dim s_dtrEdos As OleDb.OleDbDataReader
        Dim S_CmmEdos As New OleDb.OleDbCommand

        Me.Top = 0
        Me.Left = 0

        'Conectamos a BD
        s_conexion.ConnectionString = s_Cnnx & s_Cnnx & My.Application.Info.DirectoryPath & "\Estados.accdb;"
        s_qryEdos = "Select * From Estados Order by Estado"
        s_conexion.Open()
        S_CmmEdos = New OleDb.OleDbCommand(s_qryEdos, s_conexion)
        s_dtrEdos = S_CmmEdos.ExecuteReader()

        'Llenamos combo de estados
        cmb_Ciudad.Items.Clear()
        While s_dtrEdos.Read()
            cmb_Ciudad.Items.Add(s_dtrEdos("Estado"))
        End While
        cmb_Ciudad.SelectedIndex = 0
        s_conexion.Close()
    End Sub

    Private Sub Txt_Empresa_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Empresa.KeyPress
        'e.Handled = G_Mod.Caracteres(e.KeyChar)
        If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Return) Then
            Txt_Calle.Focus()
        End If
    End Sub

    Private Sub Txt_Empresa_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txt_Empresa.TextChanged
     
    End Sub

    Private Sub Txt_Calle_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Calle.KeyPress
        'e.Handled = G_Mod.Caracteres(e.KeyChar)
        If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Return) Then
            Txt_Colonia.Focus()
        End If
    End Sub

    Private Sub Txt_Calle_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Txt_Calle.TextChanged

    End Sub

    Private Sub Txt_Colonia_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Colonia.KeyPress
        'e.Handled = G_Mod.Caracteres(e.KeyChar)
        If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Return) Then
            Txt_CP.Focus()
        End If
    End Sub
    Private Sub Txt_CP_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_CP.KeyPress
        e.Handled = G_Mod.Numeros(e.KeyChar)
        If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Return) Then
            Txt_Del.Focus()
        End If
    End Sub

    Private Sub Txt_Del_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles Txt_Del.KeyPress
        'e.Handled = G_Mod.Caracteres(e.KeyChar)
        If e.KeyChar = Microsoft.VisualBasic.ChrW(Keys.Return) Then
            cmb_Ciudad.Focus()
        End If
    End Sub
End Class