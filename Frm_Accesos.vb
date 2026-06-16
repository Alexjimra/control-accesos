Imports System.Data.OleDb

Public Class Frm_Accesos

    Private Sub Elimina_acceso()

        Dim s_dttDenegado As New DataTable
        Dim s_qryDenegado As String
        Dim i_r As Integer

        If Me.dgv_denegado.RowCount = 1 Then
            Me.dgv_denegado.DataSource = 0
        End If

        If Me.dgv_denegado.Rows.Count > 0 Then

            i_r = Me.dgv_denegado.CurrentRow.Index

            If Me.dgv_denegado.Rows(i_r).Cells(0).Value.ToString <> "" Then
                'Conexión
                s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
                s_conexion.Open()


                s_qryDenegado = "Delete * from Acc where Grupo = '" & Me.dgv_denegado.Rows(i_r).Cells(0).Value.ToString & "'" & _
                                                    " and Menu = '" & Me.dgv_denegado.Rows(i_r).Cells(1).Value.ToString & "'" & _
                                                    " and Menu1 = '" & Me.dgv_denegado.Rows(i_r).Cells(2).Value.ToString & "'" & _
                                                    " and Menu2 = '" & Me.dgv_denegado.Rows(i_r).Cells(3).Value.ToString & "'"


                Dim s_cmmDenegado As New OleDbCommand(s_qryDenegado, s_conexion)
                s_cmmDenegado.CommandType = CommandType.Text
                s_cmmDenegado.ExecuteNonQuery()

                s_qryDenegado = "Select * from Acc where Grupo = '" & Me.cbo_grupos.Text & "' Order by Grupo, Menu, Menu1, Menu2"

                Dim s_adpDenegado = New OleDbDataAdapter(s_qryDenegado, s_conexion)
                s_adpDenegado.Fill(s_dttDenegado)

                Me.dgv_denegado.DataSource = s_dttDenegado
                Me.dgv_denegado.Columns(0).Width = 150
                Me.dgv_denegado.Columns(1).HeaderText = "Modulo"
                Me.dgv_denegado.Columns(1).Width = 250
                Me.dgv_denegado.Columns(2).HeaderText = "Menu"
                Me.dgv_denegado.Columns(2).Width = 150
                Me.dgv_denegado.Columns(3).HeaderText = "Sub-menu"
                Me.dgv_denegado.Columns(3).Width = 150

            End If
        End If
        'Cierro conexión
        s_conexion.Close()

    End Sub


    Private Sub Autoriza_acceso()

        Dim s_dttPrincipal As New DataTable
        Dim s_dttDenegado As New DataTable
        Dim s_dttExiste As New DataTable
        Dim s_qryPrincipal As String
        Dim s_qryDenegado As String
        Dim i_r As Integer


        s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
        s_conexion.Open()

        i_r = Me.dgv_principal.CurrentRow.Index
        s_qryDenegado = "Select * from Acc where Grupo = '" & Me.cbo_grupos.Text & "'" & _
                                            " and Menu = '" & Me.dgv_principal.Rows(i_r).Cells(0).Value.ToString & "'" & _
                                            " and Menu1 = '" & Me.dgv_principal.Rows(i_r).Cells(1).Value.ToString & "'" & _
                                            " and Menu2 = '" & Me.dgv_principal.Rows(i_r).Cells(2).Value.ToString & "'"

        Dim s_adpExiste As New OleDbDataAdapter(s_qryDenegado, s_conexion)
        s_adpExiste.Fill(s_dttExiste)

        If s_dttExiste.Rows.Count = 0 Then

            s_qryPrincipal = "Insert Into Acc (Grupo, Menu, Menu1, Menu2)" & _
                                    " values ('" & Me.cbo_grupos.Text & "','" & _
                                       Me.dgv_principal.Rows(i_r).Cells(0).Value.ToString & "','" & _
                                       Me.dgv_principal.Rows(i_r).Cells(1).Value.ToString & "','" & _
                                       Me.dgv_principal.Rows(i_r).Cells(2).Value.ToString & "')"

            Dim s_cmmDenegado As New OleDbCommand(s_qryPrincipal, s_conexion)
            s_cmmDenegado.CommandType = CommandType.Text
            s_cmmDenegado.ExecuteNonQuery()

            s_qryDenegado = "Select * from Acc where Grupo = '" & Me.cbo_grupos.Text & "' Order by Grupo, Menu, Menu1, Menu2"

            Dim s_adpDenegado = New OleDbDataAdapter(s_qryDenegado, s_conexion)
            s_adpDenegado.Fill(s_dttDenegado)
            Me.dgv_denegado.DataSource = s_dttDenegado
            Me.dgv_denegado.Columns(0).Width = 150
            Me.dgv_denegado.Columns(1).HeaderText = "Modulo"
            Me.dgv_denegado.Columns(1).Width = 250
            Me.dgv_denegado.Columns(2).HeaderText = "Menu"
            Me.dgv_denegado.Columns(2).Width = 150
            Me.dgv_denegado.Columns(3).HeaderText = "Sub-menu"
            Me.dgv_denegado.Columns(3).Width = 150
        Else
            MsgBox("El elemento que intenta agregar ya está en la lista, seleccione otro", MsgBoxStyle.Information, Me.Name)
        End If
        'Cierro conexión
        s_conexion.Close()

    End Sub

    Private Sub Frm_Accesos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Dim s_dttGrupos As New DataTable
        Dim s_dttPrincipal As New DataTable
        Dim s_qryGrupos As String
        Dim s_qryPrincipal As String

        Me.Top = 0
        Me.Left = 0
        'Carga los elementos en el combo de Grupos
        s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
        s_conexion.Open()

        s_qryGrupos = "Select * from Grupo Order by Rec ASC"


        Dim s_adpGrupos As New OleDbDataAdapter(s_qryGrupos, s_conexion)
        s_adpGrupos.Fill(s_dttGrupos)

        If s_dttGrupos.Rows.Count > 0 Then
            For i = 0 To s_dttGrupos.Rows.Count - 1
                Me.cbo_grupos.Items.Add(s_dttGrupos.Rows(i).Item(0).ToString)
            Next
        End If

        s_qryPrincipal = "Select * from Menu Order by Menu, Menu1, Menu2 ASC"

        Dim s_adpPrincipal As New OleDbDataAdapter(s_qryPrincipal, s_conexion)
        s_adpPrincipal.Fill(s_dttPrincipal)

        If s_dttPrincipal.Rows.Count > 0 Then
            Me.dgv_principal.DataSource = s_dttPrincipal
            Me.dgv_principal.Columns(0).HeaderText = "Modulo"
            Me.dgv_principal.Columns(0).Width = 250
            Me.dgv_principal.Columns(1).HeaderText = "Menu"
            Me.dgv_principal.Columns(1).Width = 200
            Me.dgv_principal.Columns(2).HeaderText = "Sub-menu"
            Me.dgv_principal.Columns(2).Width = 200
        End If

        'Cierro conexión
        s_conexion.Close()

    End Sub

    Private Sub Salir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Salir.Click
        Me.Close()
    End Sub

    Private Sub cbo_grupos_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles cbo_grupos.KeyPress

        'Navegar al dar enter ó tab
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If

    End Sub

    Private Sub cbo_grupos_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbo_grupos.LostFocus

        'Si han seleccionado un grupo habilita los botones y limpia los grids
        If Me.cbo_grupos.Text <> "" Then
            Me.btn_autorizar.Enabled = True
            Me.btn_denegar.Enabled = True
        Else
            'Si no han seleccionado un grupo inhabilita los botones y limpia los grids
            Me.btn_autorizar.Enabled = False
            Me.btn_denegar.Enabled = False
            Me.dgv_grupos.DataSource = 0
            Me.dgv_denegado.DataSource = 0
        End If

    End Sub

    Private Sub cbo_grupos_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbo_grupos.SelectedIndexChanged

        Dim s_dttGrupo As New DataTable
        Dim s_dttDenegado As New DataTable
        Dim s_qryGrupo As String
        Dim s_qryDenegado As String


        s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
        s_conexion.Open()

        s_qryGrupo = "Select * from Users where Grupo = '" & Me.cbo_grupos.SelectedItem.ToString & "'"

        Dim s_adpGrupos As New OleDbDataAdapter(s_qryGrupo, s_conexion)
        s_adpGrupos.Fill(s_dttGrupo)
        Me.dgv_grupos.DataSource = 0
        'Muestro elementos de dgv_grupos
        If s_dttGrupo.Rows.Count > 0 Then
            Me.dgv_grupos.DataSource = s_dttGrupo
            For i = 0 To s_dttGrupo.Rows.Count - 1
                Me.dgv_grupos.Rows(i).Cells(0).Value = Desencriptar(s_dttGrupo.Rows(i).Item(0), "DataVortex1.0")
            Next
            Me.dgv_grupos.Columns(0).Width = 300
            Me.dgv_grupos.Columns(0).HeaderText = "Usuarios de " & Me.cbo_grupos.Text
            Me.dgv_grupos.Columns(1).Visible = False
            Me.dgv_grupos.Columns(2).Visible = False
            Me.dgv_grupos.Columns(3).Visible = False
            Me.dgv_grupos.Columns(4).Visible = False
            Me.dgv_grupos.Columns(5).Visible = False
            Me.dgv_grupos.Columns(6).Visible = False
            Me.dgv_grupos.Columns(7).Visible = False
            Me.dgv_grupos.Columns(8).Visible = False
            Me.dgv_grupos.Columns(9).Visible = False
        End If


        s_qryDenegado = "Select * from Acc where Grupo = '" & Me.cbo_grupos.Text & "'"
        Dim s_adpDenegado As New OleDbDataAdapter(s_qryDenegado, s_conexion)
        s_adpDenegado.Fill(s_dttDenegado)

        'Muestro elementos de dgv_grupos
        If s_dttDenegado.Rows.Count > 0 Then
            Me.dgv_denegado.DataSource = s_dttDenegado
            Me.dgv_denegado.Columns(0).Width = 150
            Me.dgv_denegado.Columns(1).HeaderText = "Modulo"
            Me.dgv_denegado.Columns(1).Width = 250
            Me.dgv_denegado.Columns(2).HeaderText = "Menu"
            Me.dgv_denegado.Columns(2).Width = 150
            Me.dgv_denegado.Columns(3).HeaderText = "Sub-menu"
            Me.dgv_denegado.Columns(3).Width = 150
        Else
            Me.dgv_denegado.DataSource = 0
        End If

        'Cierro(conexión)
        s_conexion.Close()

    End Sub

    Private Sub btn_autorizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_autorizar.Click
        Call Autoriza_acceso()
    End Sub

    Private Sub btn_denegar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_denegar.Click
        Call Elimina_acceso()
    End Sub
End Class