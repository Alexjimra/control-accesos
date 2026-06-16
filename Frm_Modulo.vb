Imports System.IO
Imports System.Data
Imports System.Data.OleDb

Public Class frm_Modulo

    Dim i_posicion As Integer 'Bandera que indica la parte en la que se esta trabajando en pantalla. '1:Modulo  2:Menu  3:Submenu
    Dim b_borro As Boolean 'Bandera que indica que se borró el elemento

    Private Sub Muestra_elementos()

        'Rutina que verifica que elementos del modulo seleccionado tiene agregados y los muestra.
        Dim s_ddtModulo As New DataTable
        Dim s_qryBase1 As String

        'Habilito las opciones del menú
        Me.lbl_menu.Enabled = True
        Me.txt_menu.Enabled = True
        Me.btn_agmenu.Enabled = True
        Me.lst_menu.Enabled = True
        Me.btn_emenu.Enabled = True


        'Mestra elementos de listbox,  1:Modulo   2: Menu   3:Sub-menu
        Select Case i_posicion
            Case 1
                Me.lst_menu.Items.Clear() 'limpia menu
                Me.lst_submenu.Items.Clear() 'limpia sub-menu

            Case 2 : Me.lst_submenu.Items.Clear() 'limpia sub-menu
        End Select

        Try
            'Cadena de conexión
            s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
            s_conexion.Open()

            Select Case i_posicion
                Case 1 : s_qryBase1 = "Select * from Menu where Menu = '" & Me.lst_modulo.Text & "' and Menu1 <> '' and Menu2 = ''"
                Case 2 : s_qryBase1 = "Select * from Menu where Menu1 = '" & Me.lst_menu.Text & "' and Menu2 <> '' and Menu2 <> ''"
            End Select

            Dim s_adpBase1 As New OleDbDataAdapter(s_qryBase1, s_conexion)
            s_adpBase1.Fill(s_ddtModulo)

            'Reviso si ya existe el elemento
            If s_ddtModulo.Rows.Count > 0 Then

                Select Case i_posicion
                    Case 1 'Muestra elementos de Menu contenidos en el Modulo
                        If lst_menu.Items.Count = 0 Then
                            With lst_menu
                                For i = 0 To s_ddtModulo.Rows.Count - 1
                                    .Items.Add(s_ddtModulo.Rows(i).Item(1))
                                Next
                            End With
                        End If

                    Case 2 'Muestra elementos del Sub-menu contenidos en Menu
                        If lst_submenu.Items.Count = 0 Then
                            With lst_submenu
                                For i = 0 To s_ddtModulo.Rows.Count - 1
                                    .Items.Add(s_ddtModulo.Rows(i).Item(2))
                                Next
                            End With
                        End If
                End Select
            End If
            'Cierro conexión
            s_conexion.Close()

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub Elimina_elementos()

        'Rutina para eliminar un modulo del listbox y de la BD

        Dim s_qryBase1 As String
        Dim i As Integer

        'Calculo la posicion del elemento en el listbox
        Select Case i_posicion
            Case 1 : i = Me.lst_modulo.SelectedIndex
            Case 2 : i = Me.lst_menu.SelectedIndex
            Case 3 : i = Me.lst_submenu.SelectedIndex
        End Select

        If i >= 0 Then

            If MsgBox("Va a eliminar este elemento, es correcto ?", MsgBoxStyle.OkCancel, Me.Name) = MsgBoxResult.Ok Then

                Try
                    'Ruta de la conexión
                    s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
                    s_conexion.Open()

                    'Arma la consulta para eliminar
                    '1: Elimina modulo y todos sus elementos
                    '2: Elimina menu y sus elementos
                    '3: Elimina sub-menu
                    Select Case i_posicion
                        Case 1 : s_qryBase1 = "Delete * from Menu where Menu = '" & Me.lst_modulo.Text & "'"
                        Case 2
                            If Me.lst_submenu.Text = "" Then
                                s_qryBase1 = "Delete * from Menu where Menu1 = '" & Me.lst_menu.Text & "'"
                            Else
                                s_qryBase1 = "Delete * from Menu where Menu1 = '" & Me.lst_menu.Text & "' and Menu2 <> ''"
                            End If
                        Case 3 : s_qryBase1 = "Delete * from Menu where Menu2 = '" & Me.lst_submenu.Text & "'"
                    End Select

                    'Ejecuto el command para eliminar
                    Dim s_cmm As New OleDbCommand(s_qryBase1, s_conexion)
                    s_cmm.CommandType = CommandType.Text
                    s_cmm.ExecuteNonQuery()

                    'Cierra la conexión
                    s_conexion.Close()

                    'Elimina el elemento del listbox 
                    b_borro = False
                    Select Case i_posicion
                        Case 1
                            b_borro = True
                            Me.lst_modulo.Items.Remove(Me.lst_modulo.Items(i).ToString)
                            Me.lst_menu.Items.Clear()
                            Me.lst_submenu.Items.Clear()

                            'Inhabilito menu y sub-menu
                            Me.lbl_menu.Enabled = False
                            Me.txt_menu.Enabled = False
                            Me.btn_agmenu.Enabled = False
                            Me.lst_menu.Enabled = False
                            Me.btn_emenu.Enabled = False

                            'Sub-menu
                            Me.lbl_submenu.Enabled = False
                            Me.txt_submenu.Enabled = False
                            Me.btn_agsubmenu.Enabled = False
                            Me.lst_submenu.Enabled = False
                            Me.btn_esubmenu.Enabled = False
                            b_borro = False

                        Case 2
                            b_borro = True
                            Me.lst_menu.Items.Remove(Me.lst_menu.Items(i).ToString)
                            Me.lst_submenu.Items.Clear()

                            'Inahabilito Sub-menu
                            Me.lbl_submenu.Enabled = False
                            Me.txt_submenu.Enabled = False
                            Me.btn_agsubmenu.Enabled = False
                            Me.lst_submenu.Enabled = False
                            Me.btn_esubmenu.Enabled = False
                            b_borro = False

                        Case 3
                            'b_borro = True
                            Me.lst_submenu.Items.Remove(Me.lst_submenu.Items(i).ToString)
                    End Select

                Catch ex As Exception
                    MsgBox("Error: ", ex.Message)
                End Try
            End If
        End If

    End Sub

    Private Sub Agrega_elementos()

        'Rutina para agregar un modulo en el listbox y en la BD

        Dim s_qryBase1 As String
        Dim s_dttBase1 As New DataTable


        Select Case i_posicion
            Case 1 'Boton modulo
                If Me.txt_modulo.Text = "" Then
                    MsgBox("Debe capturar un elemento", MsgBoxStyle.Information, Me.Name)
                    Me.txt_modulo.Focus()
                    Exit Sub
                End If
            Case 2 'Boton menu
                If Me.txt_menu.Text = "" Then
                    MsgBox("Debe capturar un elemento", MsgBoxStyle.Information, Me.Name)
                    Me.txt_menu.Focus()
                    Exit Sub
                End If
            Case 3 'Boton sub-menu
                If Me.txt_submenu.Text = "" Then
                    MsgBox("Debe capturar un elemento", MsgBoxStyle.Information, Me.Name)
                    Me.txt_submenu.Focus()
                    Exit Sub
                End If
        End Select

        Try
            'Cadena de conexión
            s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
            s_conexion.Open()

            'Boton agregar,  1:Agregar modulo  2:Agregar menu  3:Agregar sub-menu
            Select Case i_posicion
                Case 1
                    'Abro la tabla de menu solo con el dato del campo Menu
                    s_qryBase1 = "Select * from Menu where Menu = '" & Me.txt_modulo.Text & "'"

                Case 2
                    'Abro la tabla de menu solo con los datos del campo Menu y Menu1
                    s_qryBase1 = "Select * from Menu where Menu = '" & Me.lst_modulo.Text & "'" & _
                                                    " and Menu1 = '" & Me.txt_menu.Text & "'"

                Case 3
                    'Abro la tabla de menu solo con los datos del campo Menu, Menu1 y Menu2
                    s_qryBase1 = "Select * from Menu where Menu = '" & Me.lst_modulo.Text & "'" & _
                                                    " and Menu1 = '" & Me.lst_menu.Text & "'" & _
                                                    " and Menu2 = '" & Me.txt_submenu.Text & "'"
            End Select

            'Créo el adapter para sacar los datos de la consulta y vaciarlos a s_dttBase1
            Dim s_adpBase1 As New OleDbDataAdapter(s_qryBase1, s_conexion)
            s_adpBase1.Fill(s_dttBase1)


        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

        'Verifico si elemento que intenta agregar ya existe en la tabla menu
        'si existe mando mensaje, sino lo agrego
        If s_dttBase1.Rows.Count = 0 Then

            Try
                'Agrego el modulo al listbox y a la tabla Menu
                Select Case i_posicion
                    Case 1 'Agrega el modulo a la lista
                        Me.lst_modulo.Items.Add(Me.txt_modulo.Text)

                        'Guarda en la tabla Menu el nuevo modulo
                        s_qryBase1 = "Insert into Menu (Menu, Menu1, Menu2)" & _
                                           " values ('" & Me.txt_modulo.Text & "', '" & _
                                                       Me.txt_menu.Text & "','" & _
                                                       Me.txt_submenu.Text & "')"

                    Case 2 'Agrega el menu a la lista
                        Me.lst_menu.Items.Add(Me.txt_menu.Text)

                        'Guarda en la tabla Menu el nuevo menu del modulo seleccionado
                        s_qryBase1 = "Insert into Menu (Menu, Menu1, Menu2)" & _
                                           " values ('" & Me.lst_modulo.Text & "', '" & _
                                                       Me.txt_menu.Text & "','" & _
                                                       Me.txt_submenu.Text & "')"

                    Case 3 'Agrega el sub-menu a la lista
                        Me.lst_submenu.Items.Add(Me.txt_submenu.Text)

                        'Guarda en la tabla Menu el nuevo modulo
                        s_qryBase1 = "Insert into Menu (Menu, Menu1, Menu2)" & _
                                           " values ('" & Me.lst_modulo.Text & "', '" & _
                                                       Me.lst_menu.Text & "','" & _
                                                       Me.txt_submenu.Text & "')"
                End Select

                'Ejecuto el command para guardar
                Dim s_cmm As New OleDbCommand(s_qryBase1, s_conexion)
                s_cmm.CommandType = CommandType.Text
                s_cmm.ExecuteNonQuery()

                Select Case i_posicion
                    Case 1
                        Me.txt_modulo.Text = ""
                        Me.txt_modulo.Focus()
                    Case 2
                        Me.txt_menu.Text = ""
                        Me.txt_menu.Focus()
                    Case 3
                        Me.txt_submenu.Text = ""
                        Me.txt_submenu.Focus()
                End Select

            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try

        Else
            MsgBox("Elemento existente, capture otro", MsgBoxStyle.Information, Me.Name)
            Select Case i_posicion
                Case 1
                    Me.txt_modulo.Text = ""
                    Me.txt_modulo.Focus()
                Case 2
                    Me.txt_menu.Text = ""
                    Me.txt_menu.Focus()
                Case 3
                    Me.txt_submenu.Text = ""
                    Me.txt_submenu.Focus()
            End Select
        End If
        s_conexion.Close()

    End Sub

    Private Sub Carga_modulos()

        Dim s_ddtModulo As New DataTable
        Dim s_qryBase1 As String
        Dim s_cmm As New OleDbCommand

        Try
            'Ruta de la conexión
            s_conexion.ConnectionString = s_Cnnx & My.Application.Info.DirectoryPath & "\Base1.accdb;"
            s_qryBase1 = "Select * from Menu where Menu1 = '' order by Menu ASC"

            'Abro la conexión y ejecuto la consulta
            s_conexion.Open()

            Dim s_adpBase1 As New OleDbDataAdapter(s_qryBase1, s_conexion)
            s_adpBase1.Fill(s_ddtModulo)

            'Muestro los elementos del Modulo
            If lst_modulo.Items.Count = 0 Then
                With lst_modulo
                    For i = 0 To s_ddtModulo.Rows.Count - 1
                        .Items.Add(s_ddtModulo.Rows(i).Item(0))
                    Next
                End With
            End If

            'Cierro la conexión
            s_conexion.Close()

        Catch ex As Exception
            MsgBox("Error: ", ex.Message)
        End Try

    End Sub
    Private Sub Salir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Salir.Click
        Me.Close()
    End Sub

    Private Sub btn_agmodulo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_agmodulo.Click
        i_posicion = 1
        Call Agrega_elementos()
    End Sub
    Private Sub btn_agmodulo_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_agmodulo.GotFocus
        If Me.txt_modulo.Text <> "" Then
            Me.txt_modulo.Text = UCase(Me.txt_modulo.Text)
        End If
    End Sub

    Private Sub frm_Modulo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Left = 0
        Me.Top = 0
        Call Carga_modulos()
    End Sub

    Private Sub lst_modulo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lst_modulo.SelectedIndexChanged

        If b_borro = False Then
            'Inhabilito Sub-menu
            Me.lbl_submenu.Enabled = False
            Me.btn_agsubmenu.Enabled = False
            Me.lst_submenu.Enabled = False
            Me.btn_esubmenu.Enabled = False
            Me.lst_menu.Items.Clear()
            Me.lst_submenu.Items.Clear()

            i_posicion = 1
            Call Muestra_elementos()
            Me.txt_menu.Focus()
        End If
        b_borro = False

    End Sub

    Private Sub txt_modulo_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_modulo.GotFocus
        'Inhabilito menu y sub-menu
        Me.lbl_menu.Enabled = False
        Me.txt_menu.Enabled = False
        Me.btn_agmenu.Enabled = False
        Me.lst_menu.Enabled = False
        Me.btn_emenu.Enabled = False
        Me.lst_menu.Items.Clear()

        'Sub-menu
        Me.lbl_submenu.Enabled = False
        Me.txt_submenu.Enabled = False
        Me.btn_agsubmenu.Enabled = False
        Me.lst_submenu.Enabled = False
        Me.btn_esubmenu.Enabled = False
        Me.lst_submenu.Items.Clear()

    End Sub

    Private Sub btn_agmenu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_agmenu.Click
        i_posicion = 2
        Call Agrega_elementos()
    End Sub

    Private Sub btn_agsubmenu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_agsubmenu.Click
        i_posicion = 3
        Call Agrega_elementos()
    End Sub

    Private Sub lst_menu_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lst_menu.SelectedIndexChanged

        If b_borro = False Then
            'Habilito las opciones del sub-menu
            Me.lbl_submenu.Enabled = True
            Me.txt_submenu.Enabled = True
            Me.btn_agsubmenu.Enabled = True
            Me.lst_submenu.Enabled = True
            Me.btn_esubmenu.Enabled = True
            Me.txt_submenu.Focus()

            i_posicion = 2
            Call Muestra_elementos()
        End If
        b_borro = False

    End Sub

    Private Sub txt_menu_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txt_menu.GotFocus
        'Inhabilito sub-menu
        Me.lbl_submenu.Enabled = False
        Me.txt_submenu.Enabled = False
        Me.btn_agsubmenu.Enabled = False
        Me.lst_submenu.Enabled = False
        Me.btn_esubmenu.Enabled = False
        Me.lst_submenu.Items.Clear()

    End Sub
    Private Sub btn_agmenu_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_agmenu.GotFocus
        Me.txt_menu.Text = UCase(Me.txt_menu.Text)
    End Sub
    Private Sub btn_agsubmenu_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_agsubmenu.GotFocus
        Me.txt_submenu.Text = UCase(Me.txt_submenu.Text)
    End Sub
    Private Sub btn_emodulo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_emodulo.Click
        i_posicion = 1
        Call Elimina_elementos()
    End Sub
    Private Sub btn_emenu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_emenu.Click
        i_posicion = 2
        Call Elimina_elementos()
    End Sub
    Private Sub btn_esubmenu_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_esubmenu.Click
        i_posicion = 3
        Call Elimina_elementos()
    End Sub
End Class