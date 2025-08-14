Public Class _Default
    Inherits System.Web.UI.Page
    Dim Clase As New Funciones

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Session.Clear()
        If Not Me.IsPostBack Then

        End If
    End Sub

    Public Sub BtnLogin_Click(sender As Object, e As EventArgs) Handles BtnLogin.ServerClick
        If TxtUsuario.Value <> "" And TxtPass.Value.Trim <> "" Then
            Dim Us As String = TxtUsuario.Value.Trim
            Dim Pw As String = TxtPass.Value.Trim
            ConsultaR(Us, Pw)
        End If
    End Sub

    Private Sub ConsultaR(TxtUsuario, TxtPassword)
        Dim dt2 As New DataTable
        dt2 = New Inicio.WebserviceFClinicaSoapClient().Info_UsuarioIntranet(TxtUsuario, TxtPassword)

        If IsNothing(dt2) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "toastr.error('SIN REGISTROS PARA CONSULTA', 'ERROR', { ""positionClass"": ""toast-top-center"" });", True)
            Exit Sub
        End If

        If dt2.Rows.Count = 0 Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "toastr.error('error de Clave o Usuario SIN AUTORIZACIÓN', 'ATENCIÓN', { ""positionClass"": ""toast-top-center"" });", True)
            Exit Sub
        End If

        For i = 0 To dt2.Rows.Count - 1

            Session("TOKEN") = Trim(dt2.Rows(i).Item("TOKEN"))
            Session("IdUsuario") = Trim(dt2.Rows(i).Item("IDUSUARIO"))
            Session("RutUsuario") = Trim(dt2.Rows(i).Item("rut"))


            If dt2.Rows(i).Item("FOTO2") IsNot DBNull.Value Then
                Session("FotoUser") = "data:image/png;base64," + Convert.ToBase64String(dt2.Rows(i).Item("FOTO2"))
            Else
                Session("FotoUser") = "Images\sinfoto.png"
            End If

            Session("Usuario") = StrConv(dt2.Rows(i).Item("NOM_FUNC"), VbStrConv.ProperCase)

            Dim nc As String = ShortName(dt2.Rows(i).Item("NOMBRES"))
            Session("Usuario") = nc & " " & StrConv(dt2.Rows(i).Item("PATERNO"), VbStrConv.ProperCase)
            Session("Cargo") = StrConv(dt2.Rows(i).Item("DESEMPENO"), VbStrConv.ProperCase)
            Session("Servicio") = StrConv(dt2.Rows(i).Item("SERVICIO"), VbStrConv.ProperCase)



        Next

        Dim Usr_App As Integer = Clase.Bsc_y_retorna_Numero(
                                             "IDSERVICIOS",
                                             "DB_INTRANET.DBO.M_USUARIOS",
        "ACTIVO = 1 AND IDUSUARIO = " & Session("IdUsuario") & " AND (IDSERVICIOS = 15 OR IDSERVICIOS = 32)")


        If Usr_App > 0 Then
            Session("Privilegio_Usr") = Usr_App
            Response.Redirect("CargarMaterial.aspx")
        Else
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "toastr.error('error de Clave o Usuario SIN AUTORIZACIÓN', 'ATENCIÓN', { ""positionClass"": ""toast-top-center"" });", True)
            Exit Sub
        End If
    End Sub


    ' Devuelve el primer nombre en Capitalize
    Public Function ShortName(n)
        Dim a As String() = n.Split(" "c)
        Dim shn As String = a(0)
        Dim ShName As String = StrConv(shn, VbStrConv.ProperCase)
        Return ShName
    End Function


End Class

