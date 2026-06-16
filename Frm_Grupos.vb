Imports System.Data.OleDb

Public Class Frm_Grupos

    Private Sub Eliminar_grupo()

        Dim s_dttGrupos As New DataTable
        Dim s_qryGrupos As String
        Dim i_r As Integer 'Variable que indica el registro seleccionado

        If Me.dgv_grupos.Rows.Count = 1 Then
            Me.dgv_grupos.DataSource = 0
        Else
            If Me.dgv_grupos.Rows.Count > 0 Then
                If MsgBox("Va a eliminar el grupo seleccionado, ¿ Es correcto ?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, Me.Name) = MsgBoxResult.Yes Then
                    Try
                        'Cadena de conexión
                        s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
                        s_conexion.Open()

                        i_r = Me.dgv_grupos.CurrentRow.Index
                        s_qryGrupos = "Delete * from Grupo where Rec = '" & Me.dgv_grupos.Rows(i_r).Cells(0).Value.ToString & "'"

                        Dim s_cmmGrupos As New OleDbCommand(s_qryGrupos, s_conexion)
                        s_cmmGrupos.CommandType = CommandType.Text
                        s_cmmGrupos.ExecuteNonQuery()

                        'Muestro nuevamente la tabla con los cambios realizados
                        s_qryGrupos = "Select * from Grupo Order by Rec ASC"

                        Dim s_adpMuestra As New OleDbDataAdapter(s_qryGrupos, s_conexion)
                        s_adpMuestra.Fill(s_dttGrupos)

                        Me.dgv_grupos.DataSource = s_dttGrupos
                        Me.txt_agregar.Text = ""
                        Me.txt_agregar.Focus()

                    Catch ex As Exception
                        MsgBox("Error: " & ex.Message)
                    End Try
                End If
            End If
        End If
        'Cierro conexión
        s_conexion.Close()

    End Sub
    Private Sub Agregar_grupo()

        Dim s_dttGrupos As New DataTable
        Dim s_qryGrupos As String


        If Me.txt_agregar.Text = "" Then
            Me.txt_agregar.Focus()
            Exit Sub
        Else

            Try
                'Cadena de conexión
                s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
                s_conexion.Open()

                'Registro que está seleccionado
                s_qryGrupos = "Select * from Grupo where Rec = '" & Me.txt_agregar.Text & "'"

                Dim s_adpGrupos As New OleDbDataAdapter(s_qryGrupos, s_conexion)
                s_adpGrupos.Fill(s_dttGrupos)


                'Si no existe el grupo, lo guardo de lo contrario se pide capturar un grupo diferente
                If s_dttGrupos.Rows.Count = 0 Then

                    s_qryGrupos = "Insert into Grupo (Rec) values ('" & Me.txt_agregar.Text & "')"

                    Dim s_cmmGrupos As New OleDbCommand(s_qryGrupos, s_conexion)
                    s_cmmGrupos.CommandType = CommandType.Text
                    s_cmmGrupos.ExecuteNonQuery()

                    s_qryGrupos = "Select * from Grupo Order by Rec ASC"

                    Dim s_adpMuestra As New OleDbDataAdapter(s_qryGrupos, s_conexion)
                    s_adpMuestra.Fill(s_dttGrupos)
                    Me.dgv_grupos.DataSource = s_dttGrupos
                    Me.txt_agregar.Text = ""

                    'Muestro el titulo del encabezado y su ancho
                    Me.dgv_grupos.Columns(1).Visible = False
                    Me.dgv_grupos.Columns(0).HeaderText = "GRUPO"
                    Me.dgv_grupos.Columns(0).Width = 300
                Else
                    MsgBox("Ya existe el grupo en la lista, capture otro", MsgBoxStyle.Information, Me.Name)
                    Me.txt_agregar.Text = ""
                End If
                Me.txt_agregar.Focus()

                'Cierro conexión
                s_conexion.Close()

            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End If

    End Sub

    Private Sub Frm_Grupos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        'Carga los elementos de la tabla Grupo y los muestro en DGV

        Dim s_dttGrupos As New DataTable
        Dim s_qryGrupos As String

        Me.Top = 0
        Me.Left = 0

        Try
            'Cadena de conexión
            s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
            s_conexion.Open()

            s_qryGrupos = "Select * from Grupo Order by Rec ASC"

            Dim s_adpGrupos As New OleDbDataAdapter(s_qryGrupos, s_conexion)
            s_adpGrupos.Fill(s_dttGrupos)

            'Cierro conexión
            s_conexion.Close()

            'Si existen grupos, los muestro en el DGV
            If s_dttGrupos.Rows.Count > 0 Then
                Me.dgv_grupos.DataSource = s_dttGrupos

                'Muestro el titulo del encabezado y su ancho
                Me.dgv_grupos.Columns(1).Visible = False
                Me.dgv_grupos.Columns(0).HeaderText = "GRUPO"
                Me.dgv_grupos.Columns(0).Width = 300

            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub ToolStrip1_ItemClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ToolStrip1.ItemClicked

        Select Case e.ClickedItem.Name
            Case "Salir"
                Me.Close()
            Case "Agregar"
                Call Agregar_grupo()
            Case "Eliminar"
                Call Eliminar_grupo()
        End Select
    End Sub

    Private Sub Salir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Salir.Click
        Frm_Usuarios.MdiParent = MDI_Inicio
        Frm_Usuarios.Show()
    End Sub

    Private Sub Agregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Agregar.Click

    End Sub

    Private Sub Eliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Eliminar.Click

    End Sub
End Class