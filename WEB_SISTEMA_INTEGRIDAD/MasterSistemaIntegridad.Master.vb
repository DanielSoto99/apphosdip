Imports System.Text

Public Class MasterSistemaIntegridad
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        ' Siempre recargar el menú, incluso tras postbacks
        If Not Page.IsPostBack Then

            FotoUser.ImageUrl = Session("FotoUser")
            Lbluser.Text = Session("Usuario")

            'Ficha Usuario
            Pf_Img.ImageUrl = Session("FotoUser")
            Pf_Nombre.Text = Session("Usuario")
            Pf_Cargo.Text = Session("Cargo")
            Pf_Servicio.Text = Session("Servicio")

        End If
        LLENA_MENU()
    End Sub

    Private Sub LLENA_MENU()
        Dim htmlMnAdm As New StringBuilder()
        Try
            ' ----- MENÚ FIJO PARA TODOS -----
            htmlMnAdm.Append("
            <li class='nav-item'>
              <a href='MostrarMaterial.aspx' class='nav-link'>
                <i class='fa-solid fa-globe'></i>
                <p>Sistema de Integridad</p>
              </a>
            </li>")

            ' ----- MENÚ ADMINISTRADOR -----
            ' Aquí decides si quieres basarte en Session("Privilegio_Usr")
            ' Para este ejemplo lo mostramos siempre:
            htmlMnAdm.Append("
<li class='nav-item has-treeview' id='mAdmin'>
  <a href='#' class='nav-link' id='linkAdmin'>
    <i class='fa-solid fa-user-tie'></i>
    <p>Administrador DGDP<i class='right fas fa-angle-left'></i></p>
  </a>
  <ul class='nav nav-treeview' id='ulAdmin'>
    <li class='nav-item'>
      <a href='CargarMaterial.aspx' class='nav-link' id='mMantenedor'>
        <i class='fa-solid fa-file'></i>
        <p>Publicar Archivo</p>
      </a>
    </li>
  </ul>
</li>")


            ' ----- LIMPIAR Y RENDERIZAR -----
            PHMenu.Controls.Clear()
            PHMenu.Controls.Add(New Literal() With {.Text = htmlMnAdm.ToString()})

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop",
                "toastr.error('" & Replace(ex.Message, "'", "") & "', 'ERROR');", True)
        End Try
    End Sub

End Class
