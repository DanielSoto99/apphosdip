Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Linq
Imports System.Web
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Configuration

Public Class CargarMaterial
    Inherits System.Web.UI.Page

#Region "== Constantes y campos =="

    ' Carpetas (ajústalas si cambian)
    Private Const UPLOADS_SECCIONES As String = "~/uploads/"
    Private Const UPLOADS_DOCS As String = "~/uploads/docs_relacionados/"
    Private Const UPLOADS_GRUPOS As String = "~/uploads/grupos/"
    Private Const DEFAULT_GROUP_IMG As String = "~/Images/btn_ServiciosHosDip.jpg"

    ' Conexión
    Private ReadOnly Property ConnStr As String
        Get
            Return ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString
        End Get
    End Property

    ' Dependencia original
    Private ReadOnly Clases As New Funciones()

#End Region

#Region "== Ciclo de vida =="

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        ' 0) No-cache para evitar volver con back tras logout
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.Cache.SetNoStore()
        Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1))

        ' 1) Requiere sesión activa
        If Session("RutUsuario") Is Nothing Then
            Response.Redirect("~/Default.aspx")
            Return
        End If

        ' 2) Validar permisos
        If Not UsuarioTieneAcceso(Session("IdUsuario")) Then
            Response.Redirect("~/MostrarMaterial.aspx")
            Return
        End If

        ' 3) Carga inicial
        If Not IsPostBack Then
            LlenarGrupos()
            fuDocsRelacionados.Attributes.Add("multiple", "multiple")

            ' Preselección por querystring
            If Not String.IsNullOrEmpty(Request.QueryString("idgrupo")) Then
                Dim idGrupoStr As String = Request.QueryString("idgrupo")
                If ddlGrupo.Items.FindByValue(idGrupoStr) IsNot Nothing Then
                    ddlGrupo.SelectedValue = idGrupoStr
                    ViewState("IDGrupoSeleccionado") = idGrupoStr
                End If
            End If

            ' Bloquea cambio de grupo en edición
            ddlGrupo.Enabled = Not (Request("editar") = "1")

            ' Mensaje de éxito
            If Request("msg") = "ok" Then
                MostrarMensajeExito()
            End If

            ' Cargar datos o sección vacía
            If ddlGrupo.SelectedValue <> "0" Then
                CargarDatosGrupo(Convert.ToInt32(ddlGrupo.SelectedValue))
            Else
                AgregarSeccionVacia()
            End If
        End If
    End Sub

    ' Mantener sólo lectura (no disabled) para que postee el valor
    Protected Sub Page_PreRender(sender As Object, e As EventArgs) Handles Me.PreRender
        txtRedirectUrl.ReadOnly = chkRedirectEnable.Checked
    End Sub

    Private Sub MostrarMensajeExito()
        Dim script As String = "<script>Swal.fire('¡Éxito!', 'Los archivos se han guardado correctamente.', 'success');</script>"
        ClientScript.RegisterStartupScript(Me.GetType(), "alertaOK", script)
    End Sub

#End Region

#Region "== Seguridad =="

    Private Function UsuarioTieneAcceso(idUsuario As Object) As Boolean
        If idUsuario Is Nothing Then Return False
        Dim servicio As Integer = Clases.Bsc_y_retorna_Numero(
            "IDSERVICIOS",
            "DB_INTRANET.DBO.M_USUARIOS",
            $"ACTIVO = 1 AND IDUSUARIO = {idUsuario} AND (IDSERVICIOS = 15 OR IDSERVICIOS = 32)"
        )
        Return servicio = 15 OrElse servicio = 32
    End Function

    ' WebMethods no pasan por Page_Load
    Private Shared Function UsuarioAutenticado() As Boolean
        Dim ctx = HttpContext.Current
        If ctx Is Nothing Then Return False
        Return ctx.Session IsNot Nothing AndAlso ctx.Session("RutUsuario") IsNot Nothing
    End Function

    ' Permite borrar sólo bajo la carpeta de docs relacionados
    Private Shared Function EsRutaLocalPermitida(rutaRel As String) As Boolean
        If String.IsNullOrWhiteSpace(rutaRel) Then Return False
        Dim norma = rutaRel.Replace("\", "/")
        If Not norma.StartsWith("~") Then norma = "~" & norma
        Return norma.StartsWith(UPLOADS_DOCS, StringComparison.OrdinalIgnoreCase)
    End Function

#End Region

#Region "== WebMethods: Documentación Relacionada =="

    <System.Web.Services.WebMethod()>
    Public Shared Function EliminarDocumentoRelacionado(ruta As String) As Boolean
        Try
            If Not UsuarioAutenticado() Then Return False

            Dim connStr As String = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString

            ' ¿Es URL externa?
            Dim esUrl As Boolean =
                Not String.IsNullOrWhiteSpace(ruta) AndAlso
                (ruta.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse
                 ruta.StartsWith("https://", StringComparison.OrdinalIgnoreCase))

            If esUrl Then
                Using conn As New SqlConnection(connStr)
                    conn.Open()
                    Using cmd As New SqlCommand("DELETE FROM M_DOCUMENTOS WHERE RUTA_ARCHIVO = @ruta", conn)
                        cmd.Parameters.AddWithValue("@ruta", ruta)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                Return True
            Else
                ' Local (la UI suele mandar sin "~")
                Dim rutaRelativa As String = If(ruta.StartsWith("~"), ruta, "~" & ruta)
                If Not EsRutaLocalPermitida(rutaRelativa) Then Return False

                Dim rutaFisica As String = HttpContext.Current.Server.MapPath(rutaRelativa)
                If File.Exists(rutaFisica) Then File.Delete(rutaFisica)

                Using conn As New SqlConnection(connStr)
                    conn.Open()
                    Using cmd As New SqlCommand("DELETE FROM M_DOCUMENTOS WHERE RUTA_ARCHIVO = @ruta", conn)
                        cmd.Parameters.AddWithValue("@ruta", rutaRelativa)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                Return True
            End If
        Catch
            Return False
        End Try
    End Function

    <System.Web.Services.WebMethod()>
    Public Shared Function ActualizarDocumentoRelacionado(id As Integer, nuevoTitulo As String, nuevaUrl As String) As Boolean
        Try
            If Not UsuarioAutenticado() Then Return False

            Dim connStr As String = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString
            Using conn As New SqlConnection(connStr)
                conn.Open()

                ' Ruta actual (para saber si es URL o local)
                Dim rutaActual As String = Nothing
                Using cmdSel As New SqlCommand("SELECT RUTA_ARCHIVO FROM M_DOCUMENTOS WHERE ID = @ID", conn)
                    cmdSel.Parameters.AddWithValue("@ID", id)
                    Dim obj = cmdSel.ExecuteScalar()
                    If obj Is Nothing OrElse obj Is DBNull.Value Then Return False
                    rutaActual = obj.ToString()
                End Using

                Dim esUrlActual As Boolean = Not String.IsNullOrWhiteSpace(rutaActual) AndAlso IsLikelyUrlShared(rutaActual)
                nuevoTitulo = If(nuevoTitulo, "").Trim()

                If esUrlActual Then
                    ' Si es URL, se puede actualizar título y URL
                    Dim url As String = If(nuevaUrl, "").Trim()
                    If url = "" Then Return False

                    ' Normaliza esquema
                    If Not (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse
                            url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) Then
                        url = "https://" & url
                    End If
                    ' Valida absoluta http/https
                    If Not IsValidAbsoluteHttpUrl(url) Then Return False

                    Using cmdUp As New SqlCommand("
                        UPDATE M_DOCUMENTOS
                           SET TITULO = @TIT, RUTA_ARCHIVO = @URL
                         WHERE ID = @ID", conn)
                        cmdUp.Parameters.AddWithValue("@TIT", If(String.IsNullOrWhiteSpace(nuevoTitulo), CType(DBNull.Value, Object), nuevoTitulo))
                        cmdUp.Parameters.AddWithValue("@URL", url)
                        cmdUp.Parameters.AddWithValue("@ID", id)
                        cmdUp.ExecuteNonQuery()
                    End Using
                Else
                    ' Local: sólo título (no se toca la ruta)
                    Using cmdUp As New SqlCommand("
                        UPDATE M_DOCUMENTOS
                           SET TITULO = @TIT
                         WHERE ID = @ID", conn)
                        cmdUp.Parameters.AddWithValue("@TIT", If(String.IsNullOrWhiteSpace(nuevoTitulo), CType(DBNull.Value, Object), nuevoTitulo))
                        cmdUp.Parameters.AddWithValue("@ID", id)
                        cmdUp.ExecuteNonQuery()
                    End Using
                End If
            End Using
            Return True
        Catch
            Return False
        End Try
    End Function

    ' Helpers compartidos para WebMethods
    Private Shared Function IsLikelyUrlShared(pathOrUrl As String) As Boolean
        If String.IsNullOrWhiteSpace(pathOrUrl) Then Return False
        Return pathOrUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) _
            OrElse pathOrUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Function IsValidAbsoluteHttpUrl(u As String) As Boolean
        Try
            Dim x As New Uri(u)
            Return (x.Scheme = Uri.UriSchemeHttp OrElse x.Scheme = Uri.UriSchemeHttps) AndAlso x.IsAbsoluteUri
        Catch
            Return False
        End Try
    End Function

#End Region

#Region "== Binding/UI: Grupo, Secciones y Documentos =="

    Private Sub LlenarGrupos()
        Using conn As New SqlConnection(ConnStr)
            Dim cmd As New SqlCommand("SELECT IDGRUPO, NOMBREGRUPO FROM M_GRUPOS ORDER BY NOMBREGRUPO", conn)
            conn.Open()
            ddlGrupo.DataSource = cmd.ExecuteReader()
            ddlGrupo.DataTextField = "NOMBREGRUPO"
            ddlGrupo.DataValueField = "IDGRUPO"
            ddlGrupo.DataBind()
            ddlGrupo.Items.Insert(0, New ListItem("-- Seleccione --", "0"))
        End Using
    End Sub

    Protected Sub ddlGrupo_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim idGrupo As Integer = Convert.ToInt32(ddlGrupo.SelectedValue)

        If idGrupo = 0 Then
            ViewState("IDGrupoSeleccionado") = Nothing
            ViewState("ModoEdicion") = False
            LimpiarFormulario()
            AgregarSeccionVacia()
            Exit Sub
        End If

        ViewState("IDGrupoSeleccionado") = idGrupo
        ViewState("ModoEdicion") = True

        phImagenGrupo.Controls.Clear()
        phSecciones.Controls.Clear()
        phDocsRelacionados.Controls.Clear()

        CargarDatosGrupo(idGrupo)
    End Sub

    Private Sub LimpiarFormulario()
        txtSubtitulo.Text = ""
        phImagenGrupo.Controls.Clear()
        phSecciones.Controls.Clear()
        phDocsRelacionados.Controls.Clear()
        chkRedirectEnable.Checked = False
        txtRedirectUrl.Text = ""
    End Sub

    Private Sub CargarDatosGrupo(idGrupo As Integer)
        Dim nextIndex As Integer = 0

        Using conn As New SqlConnection(ConnStr)
            conn.Open()

            ' 1) Subtítulo e imagen
            txtSubtitulo.Text = ObtenerSubtituloGrupo(idGrupo, conn)
            CargarImagenGrupo(idGrupo, conn)

            ' 2) Redirección (lectura segura de columnas)
            Dim tieneRedirectEnable As Boolean, tieneRedirectUrl As Boolean, tieneRedirectText As Boolean
            Using cmdCol As New SqlCommand("
                SELECT 
                  CASE WHEN COL_LENGTH('dbo.M_GRUPOS','REDIRECT_ENABLE') IS NOT NULL THEN 1 ELSE 0 END,
                  CASE WHEN COL_LENGTH('dbo.M_GRUPOS','REDIRECT_URL')    IS NOT NULL THEN 1 ELSE 0 END,
                  CASE WHEN COL_LENGTH('dbo.M_GRUPOS','REDIRECT_TEXT')   IS NOT NULL THEN 1 ELSE 0 END", conn)
                Using rd = cmdCol.ExecuteReader()
                    If rd.Read() Then
                        tieneRedirectEnable = (rd.GetInt32(0) = 1)
                        tieneRedirectUrl = (rd.GetInt32(1) = 1)
                        tieneRedirectText = (rd.GetInt32(2) = 1)
                    End If
                End Using
            End Using

            If tieneRedirectEnable OrElse tieneRedirectUrl OrElse tieneRedirectText Then
                Using cmdR As New SqlCommand("
                    SELECT " & If(tieneRedirectEnable, "REDIRECT_ENABLE", "NULL") & " AS EN,
                           " & If(tieneRedirectUrl, "REDIRECT_URL", "NULL") & " AS URL,
                           " & If(tieneRedirectText, "REDIRECT_TEXT", "NULL") & " AS TXT
                      FROM M_GRUPOS
                     WHERE IDGRUPO = @ID", conn)
                    cmdR.Parameters.Add("@ID", SqlDbType.Int).Value = idGrupo

                    Using rd As SqlDataReader = cmdR.ExecuteReader()
                        If rd.Read() Then
                            Dim en As Boolean = If(rd.IsDBNull(0), False, Convert.ToBoolean(rd.GetValue(0)))
                            Dim url As String = If(rd.IsDBNull(1), "", rd.GetString(1))
                            Dim txt As String = If(rd.IsDBNull(2), "", rd.GetString(2))

                            chkRedirectEnable.Checked = en
                            txtRedirectUrl.Text = url

                            lblRedirectGuardada.Text = If(String.IsNullOrWhiteSpace(url),
                                "Sin URL guardada.",
                                "Guardada: " & Server.HtmlEncode(url))
                        Else
                            chkRedirectEnable.Checked = False
                            txtRedirectUrl.Text = ""
                            lblRedirectGuardada.Text = "Sin URL guardada."
                            litRedirectInfo.Text = ""
                        End If
                    End Using
                End Using
            Else
                chkRedirectEnable.Checked = False
                txtRedirectUrl.Text = ""
                lblRedirectGuardada.Text = "Sin URL guardada."
                litRedirectInfo.Text = ""
            End If

            ' 3) Secciones
            Using cmd As New SqlCommand("SELECT * FROM M_CONTENIDOS WHERE IDGRUPO = @IDGRUPO ORDER BY ID ASC", conn)
                cmd.Parameters.AddWithValue("@IDGRUPO", idGrupo)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    Dim index As Integer = 0
                    If reader.HasRows Then
                        While reader.Read()
                            Dim idContenido As String = reader("ID").ToString()
                            Dim titulo As String = reader("TITULO").ToString()
                            Dim descripcion As String = reader("DESCRIPCION").ToString()
                            Dim tipoArchivo As String = reader("TIPO_ARCHIVO").ToString()
                            Dim rutaArchivo As String = reader("RUTA_ARCHIVO").ToString()

                            If Not String.IsNullOrWhiteSpace(rutaArchivo) AndAlso IsLikelyUrl(rutaArchivo) AndAlso String.IsNullOrWhiteSpace(tipoArchivo) Then
                                tipoArchivo = InferTipoArchivoFromPath(rutaArchivo, False)
                            End If

                            Dim vistaPrevia As String = GenerarPreviewArchivo(tipoArchivo, rutaArchivo)
                            Dim nombreArchivo As String = If(String.IsNullOrWhiteSpace(rutaArchivo) OrElse IsLikelyUrl(rutaArchivo), "", Path.GetFileName(rutaArchivo))
                            Dim urlExterna As String = If(Not String.IsNullOrWhiteSpace(rutaArchivo) AndAlso IsLikelyUrl(rutaArchivo), rutaArchivo, "")

                            Dim htmlSeccion As String = GenerarSeccionHTML(index, titulo, descripcion, vistaPrevia, idContenido, False, nombreArchivo, urlExterna)
                            phSecciones.Controls.Add(New LiteralControl(htmlSeccion))
                            index += 1
                        End While

                        nextIndex = index
                    Else
                        Dim htmlVacia As String = GenerarSeccionHTML(0)
                        phSecciones.Controls.Add(New LiteralControl(htmlVacia))
                        nextIndex = 1
                    End If
                End Using
            End Using

            ' 4) Documentación relacionada
            CargarDocumentosRelacionados(idGrupo, conn)
        End Using

        ' JS: índice para nuevas secciones
        Dim js As String = $"window.seccionIndex = {nextIndex};"
        ClientScript.RegisterStartupScript(Me.GetType(), "initSeccionIndex", js, True)

        txtRedirectUrl.ReadOnly = chkRedirectEnable.Checked
    End Sub

    Private Function ObtenerSubtituloGrupo(idGrupo As Integer, conn As SqlConnection) As String
        Using cmd As New SqlCommand("SELECT TOP 1 SUBTITULO FROM M_CONTENIDOS WHERE IDGRUPO = @ID", conn)
            cmd.Parameters.AddWithValue("@ID", idGrupo)
            Dim result = cmd.ExecuteScalar()
            Return If(result IsNot Nothing, result.ToString(), String.Empty)
        End Using
    End Function

    Private Sub CargarImagenGrupo(idGrupo As Integer, conn As SqlConnection)
        ' Limpia el contenedor de preview
        phImagenGrupo.Controls.Clear()

        ' Lee lo que está guardado (si existe)
        Dim rutaGuardada As String = Nothing
        Using cmd As New SqlCommand("SELECT IMAGEN_GRUPO FROM M_GRUPOS WHERE IDGRUPO = @ID", conn)
            cmd.Parameters.AddWithValue("@ID", idGrupo)
            Dim obj = cmd.ExecuteScalar()
            If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                rutaGuardada = Convert.ToString(obj).Trim()
            End If
        End Using

        ' ¿Mostramos la guardada o la imagen por defecto?
        Dim rutaMostrar As String = If(String.IsNullOrWhiteSpace(rutaGuardada),
                                   ResolveUrl(DEFAULT_GROUP_IMG),
                                   ResolveUrl(rutaGuardada))
        Dim puedeEliminar As Boolean = Not String.IsNullOrWhiteSpace(rutaGuardada)

        ' Resetea flag de eliminación al entrar
        hfEliminarImgGrupo.Value = "false"

        ' Render del preview (+ botón eliminar solo si hay imagen guardada en BD)
        Dim sb As New StringBuilder()
        sb.Append("<div id='previewImagenGrupo' class='mt-2'>")
        sb.AppendFormat(
        "<img src=""{0}?v={1}"" class='img-fluid' style='max-height:200px;' />",
        Server.HtmlEncode(rutaMostrar),
        Guid.NewGuid().ToString("N")
    )

        If puedeEliminar Then
            sb.Append(" " &
            "<button type='button' class='btn btn-sm btn-outline-danger mt-2 ml-2 btn-eliminar-imggrupo' " &
            "onclick=""document.getElementById('hfEliminarImgGrupo').value='true';" &
                       "var prev=document.getElementById('previewImagenGrupo'); if(prev) prev.remove();" &
                       "var fu=document.getElementById('" & fuImagenGrupo.ClientID & "'); if(fu) fu.value='';" &
                       "var span=document.querySelector('.nombre-archivo-imagen'); if(span) span.textContent='';" &
                    """>Eliminar archivo</button>")
        End If

        sb.Append("</div>")
        phImagenGrupo.Controls.Add(New LiteralControl(sb.ToString()))
    End Sub

    Private Sub CargarSecciones(idGrupo As Integer, conn As SqlConnection)
        Dim dt As New DataTable()
        Using da As New SqlDataAdapter("SELECT * FROM M_CONTENIDOS WHERE IDGRUPO = @ID", conn)
            da.SelectCommand.Parameters.AddWithValue("@ID", idGrupo)
            da.Fill(dt)
        End Using

        phSecciones.Controls.Clear()

        For i As Integer = 0 To dt.Rows.Count - 1
            Dim row As DataRow = dt.Rows(i)
            Dim titulo As String = row("TITULO").ToString()
            Dim descripcion As String = row("DESCRIPCION").ToString()
            Dim rutaArchivo As String = row("RUTA_ARCHIVO").ToString()
            Dim nombreArchivo As String = Path.GetFileName(rutaArchivo)
            Dim idContenido As String = row("ID").ToString()

            Dim vistaPrevia As String = ObtenerVistaPreviaHTML(rutaArchivo, nombreArchivo)

            Dim literal As New LiteralControl($"
        <div class='seccion mb-3 border p-3 rounded shadow-sm bg-light position-relative'>
            <button type='button' class='btn btn-danger btn-sm eliminar-seccion position-absolute' 
                    style='top: 10px; right: 10px;' title='Eliminar sección'>×</button>

            <label class='font-weight-bold'>Título</label>
            <input type='text' name='titulo[]' class='form-control' value=""{titulo.Replace("""", "&quot;")}"" />

            <label class='mt-2'>Descripción</label>
            <textarea name='descripcion[]' class='form-control' rows='3'>{descripcion}</textarea>

            <input type='hidden' name='idContenido[]' value='{idContenido}' />
            <input type='hidden' name='seccionEliminada[]' value='false' />
            <input type='hidden' name='archivoEliminado[]' value='false' />

            <div class='form-group mt-2'>
                <label>Archivo de sección (imagen, PDF o video)</label><br />
                <div class='input-file-wrapper left-align'>
                    <label class='input-file-btn'>
                        Seleccionar archivo
                        <input type='file' name='archivoSeccion[{i}]' class='archivo-seccion form-control-file' accept='.mp4,.pdf,.jpg,.jpeg,.png,.gif' />
                    </label>
                    <span class='ml-2 nombre-archivo text-muted small'>{nombreArchivo}</span>
                </div>

                <div class='preview-archivo mt-2'>
                    {vistaPrevia}
                </div>

                <button type='button' class='btn btn-sm btn-outline-danger mt-2 btn-eliminar-archivo' onclick='eliminarArchivoSeccion(this)'>Eliminar archivo</button>
            </div>
        </div>")
            phSecciones.Controls.Add(literal)
        Next
    End Sub

    Private Sub CargarDocumentosRelacionados(idGrupo As Integer, conn As SqlConnection)
        Dim dtDocs As New DataTable()
        Using da As New SqlDataAdapter("SELECT ID, TITULO, RUTA_ARCHIVO FROM M_DOCUMENTOS WHERE IDGRUPO = @ID ORDER BY ID ASC", conn)
            da.SelectCommand.Parameters.AddWithValue("@ID", idGrupo)
            da.Fill(dtDocs)
        End Using

        phDocsRelacionados.Controls.Clear()

        For Each row As DataRow In dtDocs.Rows
            Dim docId As Integer = Convert.ToInt32(row("ID"))
            Dim ruta As String = row("RUTA_ARCHIVO").ToString()
            Dim titulo As String = If(row.IsNull("TITULO"), "", row("TITULO").ToString())
            Dim esUrl As Boolean = IsLikelyUrl(ruta)

            Dim linkHref As String
            Dim texto As String

            If esUrl Then
                linkHref = ruta
                texto = If(String.IsNullOrWhiteSpace(titulo), DerivarNombreDesdeUrl(ruta), titulo)
            Else
                linkHref = ruta.Replace("~", "")
                texto = If(String.IsNullOrWhiteSpace(titulo), Path.GetFileName(linkHref), titulo)
            End If

            Dim icono As String = "<i class='fas fa-file'></i>"
            If esUrl Then
                icono = "<i class='fas fa-external-link-alt'></i>"
            Else
                Dim ext As String = Path.GetExtension(linkHref).ToLower()
                Select Case ext
                    Case ".pdf" : icono = "<i class='fas fa-file-pdf text-danger'></i>"
                    Case ".doc", ".docx" : icono = "<i class='fas fa-file-word text-primary'></i>"
                    Case ".xls", ".xlsx" : icono = "<i class='fas fa-file-excel text-success'></i>"
                    Case ".ppt", ".pptx" : icono = "<i class='fas fa-file-powerpoint text-warning'></i>"
                End Select
            End If

            Dim urlInputHtml As String =
                If(esUrl,
                   $"<input type='url' class='form-control form-control-sm mt-1 input-doc-url' value=""{Server.HtmlEncode(linkHref)}"" placeholder='https://...' />",
                   "<small class='text-muted mt-1 d-block'>Este documento es un archivo local. Solo puedes editar el título.</small>")

            Dim html As String =
$"<div class='archivo-previo mb-2 p-2 border rounded' data-doc-id='{docId}'>
    <div class='d-flex align-items-center'>
        <a href='{Server.HtmlEncode(linkHref)}' target='_blank' class='btn btn-outline-secondary btn-sm flex-grow-1 text-left'>
            {icono} {Server.HtmlEncode(texto)}
        </a>
        <button type='button' class='btn btn-sm btn-outline-danger ml-2'
                onclick=""eliminarDocumento('{Server.HtmlEncode(If(esUrl, linkHref, linkHref))}', this)"">Eliminar</button>
    </div>
    <div class='row mt-2'>
        <div class='col-md-6'>
            <label class='small mb-1'>Título</label>
            <input type='text' class='form-control form-control-sm input-doc-titulo' value=""{Server.HtmlEncode(titulo)}"" placeholder='Título...' />
        </div>
        <div class='col-md-6'>
            <label class='small mb-1'>URL</label>
            {urlInputHtml}
        </div>
    </div>
    <div class='text-right mt-2'>
        <button type='button' class='btn btn-sm btn-primary'
            onclick='guardarCambiosDocumento(this)'>Guardar cambios</button>
    </div>
</div>"

            phDocsRelacionados.Controls.Add(New LiteralControl(html))
        Next
    End Sub

    Private Function DerivarNombreDesdeUrl(u As String) As String
        Try
            Dim x As New Uri(u)
            Dim t = (x.Host & x.AbsolutePath).TrimEnd("/"c)
            Return If(String.IsNullOrWhiteSpace(t), u, t)
        Catch
            Return u
        End Try
    End Function

#End Region

#Region "== Guardar =="

    Protected Sub btnGuardar_Click(sender As Object, e As EventArgs)
        Try
            If ddlGrupo.SelectedIndex = 0 Then
                lblMensaje.Text = "<strong>Debe seleccionar un grupo.</strong>"
                lblMensaje.CssClass = "text-danger"
                Return
            End If

            Dim idGrupo As Integer = Convert.ToInt32(ddlGrupo.SelectedValue)
            Dim subtitulo As String = txtSubtitulo.Text.Trim()

            ' --- Redirección (leer SIEMPRE desde el form) ---
            ' --- Redirección (leer SIEMPRE desde el form) ---
            Dim postedUrl As String = Convert.ToString(Request.Form(txtRedirectUrl.UniqueID))
            Dim redirectEnable As Boolean = chkRedirectEnable.Checked
            Dim redirectUrl As String = If(postedUrl, String.Empty).Trim()

            ' Normaliza esquema si hay valor
            If redirectUrl <> "" AndAlso
   Not redirectUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) AndAlso
   Not redirectUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then
                redirectUrl = "https://" & redirectUrl
            End If

            ' Nombre legible desde la URL (host + path)
            Dim redirectName As String = Nothing
            If Not String.IsNullOrWhiteSpace(redirectUrl) Then
                Try
                    Dim u As New Uri(redirectUrl)
                    redirectName = (u.Host & u.AbsolutePath).TrimEnd("/"c)
                Catch
                    redirectName = redirectUrl
                End Try
            End If

            ' Si el check NO está marcado, borra URL y nombre
            If Not redirectEnable Then
                redirectUrl = ""
                redirectName = Nothing
            End If

            Using conn As New SqlConnection(ConnStr)
                conn.Open()

                ' 🔹 Imagen de grupo (opcional)
                If fuImagenGrupo.HasFile Then
                    ' Subir nueva imagen y actualizar ruta
                    Dim extImg As String = Path.GetExtension(fuImagenGrupo.FileName).ToLower()
                    Dim nombreImg As String = $"grupo_{idGrupo}_{Now:yyyyMMddHHmmss}{extImg}"
                    Dim rutaImgRel As String = "~/uploads/grupos/" & nombreImg
                    fuImagenGrupo.SaveAs(Server.MapPath(rutaImgRel))

                    Using cmd As New SqlCommand("UPDATE dbo.M_GRUPOS SET IMAGEN_GRUPO = @img WHERE IDGRUPO = @id", conn)
                        cmd.Parameters.AddWithValue("@img", rutaImgRel)
                        cmd.Parameters.AddWithValue("@id", idGrupo)
                        cmd.ExecuteNonQuery()
                    End Using

                    ' si sube nueva, no hay eliminación
                    hfEliminarImgGrupo.Value = "false"

                ElseIf String.Equals(hfEliminarImgGrupo.Value, "true", StringComparison.OrdinalIgnoreCase) Then
                    ' Eliminar imagen existente (DB y archivo físico si es local)
                    Dim rutaActual As String = Nothing
                    Using cmdSel As New SqlCommand("SELECT IMAGEN_GRUPO FROM dbo.M_GRUPOS WHERE IDGRUPO=@id", conn)
                        cmdSel.Parameters.AddWithValue("@id", idGrupo)
                        Dim obj = cmdSel.ExecuteScalar()
                        If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                            rutaActual = Convert.ToString(obj)
                        End If
                    End Using

                    ' borra archivo físico si es ruta local con "~"
                    If Not String.IsNullOrWhiteSpace(rutaActual) AndAlso rutaActual.StartsWith("~") Then
                        Dim fis = Server.MapPath(rutaActual)
                        If File.Exists(fis) Then
                            Try : File.Delete(fis) : Catch : End Try
                        End If
                    End If

                    Using cmdDel As New SqlCommand("UPDATE dbo.M_GRUPOS SET IMAGEN_GRUPO = NULL WHERE IDGRUPO=@id", conn)
                        cmdDel.Parameters.AddWithValue("@id", idGrupo)
                        cmdDel.ExecuteNonQuery()
                    End Using
                End If

                ' 🔹 Subtítulo
                Using cmd As New SqlCommand("UPDATE dbo.M_CONTENIDOS SET SUBTITULO = @sub WHERE IDGRUPO = @id", conn)
                    cmd.Parameters.AddWithValue("@sub", subtitulo)
                    cmd.Parameters.AddWithValue("@id", idGrupo)
                    cmd.ExecuteNonQuery()
                End Using

                ' 🔹 ¿Existe REDIRECT_TEXT?
                Dim hasRedirectText As Boolean = False
                Using cmdCheck As New SqlCommand("SELECT CASE WHEN COL_LENGTH('dbo.M_GRUPOS','REDIRECT_TEXT') IS NOT NULL THEN 1 ELSE 0 END", conn)
                    hasRedirectText = (Convert.ToInt32(cmdCheck.ExecuteScalar()) = 1)
                End Using

                ' 🔹 Guardar redirección
                If hasRedirectText Then
                    Using cmd As New SqlCommand("
                        UPDATE dbo.M_GRUPOS
                           SET REDIRECT_ENABLE = @EN,
                               REDIRECT_URL    = @URL,
                               REDIRECT_TEXT   = @TXT
                         WHERE IDGRUPO = @ID", conn)
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = idGrupo
                        cmd.Parameters.Add("@EN", SqlDbType.Bit).Value = redirectEnable
                        cmd.Parameters.Add("@URL", SqlDbType.NVarChar, 500).Value =
                            If(String.IsNullOrWhiteSpace(redirectUrl), DBNull.Value, redirectUrl)
                        cmd.Parameters.Add("@TXT", SqlDbType.NVarChar, 200).Value =
                            If(String.IsNullOrWhiteSpace(redirectName), DBNull.Value, redirectName)
                        cmd.ExecuteNonQuery()
                    End Using
                Else
                    Using cmd As New SqlCommand("
                        UPDATE dbo.M_GRUPOS
                           SET REDIRECT_ENABLE = @EN,
                               REDIRECT_URL    = @URL
                         WHERE IDGRUPO = @ID", conn)
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = idGrupo
                        cmd.Parameters.Add("@EN", SqlDbType.Bit).Value = redirectEnable
                        cmd.Parameters.Add("@URL", SqlDbType.NVarChar, 500).Value =
                            If(String.IsNullOrWhiteSpace(redirectUrl), DBNull.Value, redirectUrl)
                        cmd.ExecuteNonQuery()
                    End Using
                End If

                ' 🔹 Secciones
                Dim titulos As String() = Request.Form.GetValues("titulo[]")
                Dim descripciones As String() = Request.Form.GetValues("descripcion[]")
                Dim seccionesEliminadas As String() = Request.Form.GetValues("seccionEliminada[]")
                Dim idContenidos As String() = Request.Form.GetValues("idContenido[]")
                Dim archivosEliminados As String() = Request.Form.GetValues("archivoEliminado[]")
                Dim urlsSeccion As String() = Request.Form.GetValues("archivoUrl[]") ' URLs por sección

                If titulos Is Nothing Then
                    lblMensaje.CssClass = "text-danger"
                    lblMensaje.Text = "No hay secciones para guardar."
                    Return
                End If

                Dim idxArchivoActivo As Integer = 0

                For i As Integer = 0 To titulos.Length - 1
                    Dim titulo As String = titulos(i).Trim()

                    Dim descripcion As String = ""
                    If (descripciones IsNot Nothing) AndAlso descripciones.Length > i Then
                        descripcion = If(descripciones(i), "").Trim()
                    End If

                    Dim eliminarSeccion As Boolean = False
                    If (seccionesEliminadas IsNot Nothing) AndAlso seccionesEliminadas.Length > i Then
                        eliminarSeccion = (seccionesEliminadas(i) = "true")
                    End If

                    Dim eliminarArchivo As Boolean = False
                    If (archivosEliminados IsNot Nothing) AndAlso archivosEliminados.Length > i Then
                        eliminarArchivo = (archivosEliminados(i) = "true")
                    End If

                    Dim idContenido As String = ""
                    If (idContenidos IsNot Nothing) AndAlso idContenidos.Length > i Then
                        idContenido = idContenidos(i)
                    End If

                    ' --- URL de sección (normalizada) ---
                    Dim urlSeccion As String = ""
                    If (urlsSeccion IsNot Nothing) AndAlso urlsSeccion.Length > i Then
                        urlSeccion = If(urlsSeccion(i), "").Trim()
                    End If
                    If urlSeccion <> "" AndAlso
                       Not urlSeccion.StartsWith("http://", StringComparison.OrdinalIgnoreCase) AndAlso
                       Not urlSeccion.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then
                        urlSeccion = "https://" & urlSeccion
                    End If
                    Dim esUrlValida As Boolean = (urlSeccion <> "" AndAlso (urlSeccion.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse urlSeccion.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))

                    If eliminarSeccion Then
                        If Not String.IsNullOrEmpty(idContenido) Then
                            Using cmd As New SqlCommand("DELETE FROM dbo.M_CONTENIDOS WHERE ID=@ID AND IDGRUPO=@G", conn)
                                cmd.Parameters.AddWithValue("@ID", idContenido)
                                cmd.Parameters.AddWithValue("@G", idGrupo)
                                cmd.ExecuteNonQuery()
                            End Using
                        End If
                        idxArchivoActivo += 1
                        Continue For
                    End If

                    Dim claveArchivo As String = $"archivoSeccion[{idxArchivoActivo}]"
                    Dim archivo As HttpPostedFile = Request.Files(claveArchivo)
                    Dim archivoNuevo As Boolean = (archivo IsNot Nothing AndAlso archivo.ContentLength > 0)

                    Dim tieneArchivoPrevio As Boolean = False
                    Dim prevRuta As String = Nothing
                    If Not String.IsNullOrEmpty(idContenido) Then
                        Using cmdPrev As New SqlCommand("SELECT RUTA_ARCHIVO FROM dbo.M_CONTENIDOS WHERE ID=@ID AND IDGRUPO=@G", conn)
                            cmdPrev.Parameters.AddWithValue("@ID", idContenido)
                            cmdPrev.Parameters.AddWithValue("@G", idGrupo)
                            Dim objPrev = cmdPrev.ExecuteScalar()
                            If objPrev IsNot Nothing AndAlso objPrev IsNot DBNull.Value Then
                                prevRuta = objPrev.ToString()
                                tieneArchivoPrevio = Not String.IsNullOrWhiteSpace(prevRuta)
                            End If
                        End Using
                    End If

                    Dim sinContenido As Boolean =
                        String.IsNullOrWhiteSpace(titulo) AndAlso
                        String.IsNullOrWhiteSpace(descripcion) AndAlso
                        Not archivoNuevo AndAlso
                        Not tieneArchivoPrevio AndAlso
                        Not esUrlValida

                    If sinContenido Then
                        If Not String.IsNullOrEmpty(idContenido) Then
                            Using cmd As New SqlCommand("DELETE FROM dbo.M_CONTENIDOS WHERE ID=@ID AND IDGRUPO=@G", conn)
                                cmd.Parameters.AddWithValue("@ID", idContenido)
                                cmd.Parameters.AddWithValue("@G", idGrupo)
                                cmd.ExecuteNonQuery()
                            End Using
                        End If
                        idxArchivoActivo += 1
                        Continue For
                    End If

                    If eliminarArchivo AndAlso Not archivoNuevo AndAlso Not String.IsNullOrEmpty(idContenido) Then
                        If Not String.IsNullOrWhiteSpace(prevRuta) AndAlso Not IsLikelyUrl(prevRuta) AndAlso prevRuta.StartsWith("~") Then
                            Dim rutaFisica = Server.MapPath(prevRuta)
                            If File.Exists(rutaFisica) Then File.Delete(rutaFisica)
                        End If
                        Using cmdClr As New SqlCommand("UPDATE dbo.M_CONTENIDOS SET RUTA_ARCHIVO=NULL, TIPO_ARCHIVO=NULL, IMAGEN=NULL WHERE ID=@ID", conn)
                            cmdClr.Parameters.AddWithValue("@ID", idContenido)
                            cmdClr.ExecuteNonQuery()
                        End Using
                    End If

                    Dim rutaRelativa As String = Nothing
                    Dim tipoArchivo As String = Nothing
                    Dim buffer As Byte() = Nothing

                    If archivoNuevo Then
                        Dim ext = Path.GetExtension(archivo.FileName).ToLower()
                        Select Case ext
                            Case ".mp4" : tipoArchivo = "video"
                            Case ".pdf" : tipoArchivo = "pdf"
                            Case ".jpg", ".jpeg", ".png", ".gif" : tipoArchivo = "imagen"
                            Case Else : tipoArchivo = "otro"
                        End Select

                        Dim nombreUnico As String = $"{Path.GetFileNameWithoutExtension(archivo.FileName)}_{Now:yyyyMMddHHmmssfff}{ext}"
                        rutaRelativa = UPLOADS_SECCIONES & nombreUnico
                        archivo.SaveAs(Server.MapPath(rutaRelativa))

                        If tipoArchivo = "imagen" Then
                            Using fs As FileStream = File.OpenRead(Server.MapPath(rutaRelativa))
                                Using ms As New MemoryStream()
                                    fs.CopyTo(ms)
                                    buffer = ms.ToArray()
                                End Using
                            End Using
                        End If

                    ElseIf esUrlValida Then
                        rutaRelativa = urlSeccion
                        tipoArchivo = InferTipoArchivoFromPath(urlSeccion, False) ' url_img/url_pdf/url_video/url
                        buffer = Nothing
                    End If

                    If String.IsNullOrEmpty(idContenido) Then
                        If archivoNuevo Then
                            Using cmd As New SqlCommand("
                                INSERT INTO dbo.M_CONTENIDOS (IDGRUPO, SUBTITULO, TITULO, DESCRIPCION, IMAGEN, TIPO_ARCHIVO, RUTA_ARCHIVO)
                                VALUES (@G, @S, @T, @D, @IMG, @TIPO, @RUTA)", conn)
                                cmd.Parameters.AddWithValue("@G", idGrupo)
                                cmd.Parameters.AddWithValue("@S", subtitulo)
                                cmd.Parameters.AddWithValue("@T", titulo)
                                cmd.Parameters.AddWithValue("@D", descripcion)
                                cmd.Parameters.Add("@IMG", SqlDbType.VarBinary).Value = If(buffer IsNot Nothing, CType(buffer, Object), DBNull.Value)
                                cmd.Parameters.AddWithValue("@TIPO", If(tipoArchivo, CType(DBNull.Value, Object)))
                                cmd.Parameters.AddWithValue("@RUTA", If(rutaRelativa, CType(DBNull.Value, Object)))
                                cmd.ExecuteNonQuery()
                            End Using
                        ElseIf esUrlValida Then
                            Using cmd As New SqlCommand("
                                INSERT INTO dbo.M_CONTENIDOS (IDGRUPO, SUBTITULO, TITULO, DESCRIPCION, IMAGEN, TIPO_ARCHIVO, RUTA_ARCHIVO)
                                VALUES (@G, @S, @T, @D, NULL, @TIPO, @RUTA)", conn)
                                cmd.Parameters.AddWithValue("@G", idGrupo)
                                cmd.Parameters.AddWithValue("@S", subtitulo)
                                cmd.Parameters.AddWithValue("@T", titulo)
                                cmd.Parameters.AddWithValue("@D", descripcion)
                                cmd.Parameters.AddWithValue("@TIPO", tipoArchivo)
                                cmd.Parameters.AddWithValue("@RUTA", rutaRelativa)
                                cmd.ExecuteNonQuery()
                            End Using
                        Else
                            Using cmd As New SqlCommand("
                                INSERT INTO dbo.M_CONTENIDOS (IDGRUPO, SUBTITULO, TITULO, DESCRIPCION)
                                VALUES (@G, @S, @T, @D)", conn)
                                cmd.Parameters.AddWithValue("@G", idGrupo)
                                cmd.Parameters.AddWithValue("@S", subtitulo)
                                cmd.Parameters.AddWithValue("@T", titulo)
                                cmd.Parameters.AddWithValue("@D", descripcion)
                                cmd.ExecuteNonQuery()
                            End Using
                        End If
                    Else
                        If archivoNuevo Then
                            If Not String.IsNullOrWhiteSpace(prevRuta) AndAlso Not IsLikelyUrl(prevRuta) AndAlso prevRuta.StartsWith("~") Then
                                Dim rutaFisica = Server.MapPath(prevRuta)
                                If File.Exists(rutaFisica) Then File.Delete(rutaFisica)
                            End If
                            Using cmd As New SqlCommand("
                                UPDATE dbo.M_CONTENIDOS
                                   SET TITULO=@T, DESCRIPCION=@D,
                                       IMAGEN=@IMG, TIPO_ARCHIVO=@TIPO, RUTA_ARCHIVO=@RUTA
                                 WHERE ID=@ID AND IDGRUPO=@G", conn)
                                cmd.Parameters.AddWithValue("@ID", idContenido)
                                cmd.Parameters.AddWithValue("@G", idGrupo)
                                cmd.Parameters.AddWithValue("@T", titulo)
                                cmd.Parameters.AddWithValue("@D", descripcion)
                                cmd.Parameters.Add("@IMG", SqlDbType.VarBinary).Value = If(buffer IsNot Nothing, buffer, DBNull.Value)
                                cmd.Parameters.AddWithValue("@TIPO", tipoArchivo)
                                cmd.Parameters.AddWithValue("@RUTA", rutaRelativa)
                                cmd.ExecuteNonQuery()
                            End Using
                        ElseIf esUrlValida Then
                            If Not String.IsNullOrWhiteSpace(prevRuta) AndAlso Not IsLikelyUrl(prevRuta) AndAlso prevRuta.StartsWith("~") Then
                                Dim rutaFisica = Server.MapPath(prevRuta)
                                If File.Exists(rutaFisica) Then File.Delete(rutaFisica)
                            End If
                            Using cmd As New SqlCommand("
                                UPDATE dbo.M_CONTENIDOS
                                   SET TITULO=@T, DESCRIPCION=@D,
                                       IMAGEN=NULL, TIPO_ARCHIVO=@TIPO, RUTA_ARCHIVO=@RUTA
                                 WHERE ID=@ID AND IDGRUPO=@G", conn)
                                cmd.Parameters.AddWithValue("@ID", idContenido)
                                cmd.Parameters.AddWithValue("@G", idGrupo)
                                cmd.Parameters.AddWithValue("@T", titulo)
                                cmd.Parameters.AddWithValue("@D", descripcion)
                                cmd.Parameters.AddWithValue("@TIPO", tipoArchivo)
                                cmd.Parameters.AddWithValue("@RUTA", rutaRelativa)
                                cmd.ExecuteNonQuery()
                            End Using
                        Else
                            Dim prevEraUrl As Boolean = Not String.IsNullOrWhiteSpace(prevRuta) AndAlso IsLikelyUrl(prevRuta)
                            If prevEraUrl Then
                                If String.IsNullOrWhiteSpace(titulo) AndAlso String.IsNullOrWhiteSpace(descripcion) Then
                                    Using cmdDel As New SqlCommand("DELETE FROM dbo.M_CONTENIDOS WHERE ID=@ID AND IDGRUPO=@G", conn)
                                        cmdDel.Parameters.AddWithValue("@ID", idContenido)
                                        cmdDel.Parameters.AddWithValue("@G", idGrupo)
                                        cmdDel.ExecuteNonQuery()
                                    End Using
                                Else
                                    Using cmdClr As New SqlCommand("
                                        UPDATE dbo.M_CONTENIDOS
                                           SET TITULO=@T, DESCRIPCION=@D,
                                               IMAGEN=NULL, TIPO_ARCHIVO=NULL, RUTA_ARCHIVO=NULL
                                         WHERE ID=@ID AND IDGRUPO=@G", conn)
                                        cmdClr.Parameters.AddWithValue("@ID", idContenido)
                                        cmdClr.Parameters.AddWithValue("@G", idGrupo)
                                        cmdClr.Parameters.AddWithValue("@T", titulo)
                                        cmdClr.Parameters.AddWithValue("@D", descripcion)
                                        cmdClr.ExecuteNonQuery()
                                    End Using
                                End If
                            Else
                                Using cmd As New SqlCommand("
                                    UPDATE dbo.M_CONTENIDOS
                                       SET TITULO=@T, DESCRIPCION=@D
                                     WHERE ID=@ID AND IDGRUPO=@G", conn)
                                    cmd.Parameters.AddWithValue("@ID", idContenido)
                                    cmd.Parameters.AddWithValue("@G", idGrupo)
                                    cmd.Parameters.AddWithValue("@T", titulo)
                                    cmd.Parameters.AddWithValue("@D", descripcion)
                                    cmd.ExecuteNonQuery()
                                End Using
                            End If
                        End If
                    End If

                    idxArchivoActivo += 1
                Next

                ' 🔹 Documentación relacionada - ARCHIVOS múltiples (con títulos desde docFileTitulo[])
                Dim archivos As HttpFileCollection = Request.Files
                Dim titulosArch() As String = Request.Form.GetValues("docFileTitulo[]")
                Dim contadorLocales As Integer = 0

                For i As Integer = 0 To archivos.Count - 1
                    Dim key As String = archivos.GetKey(i)
                    If (key IsNot Nothing) AndAlso key.Contains("fuDocsRelacionados") Then
                        Dim file As HttpPostedFile = archivos(i)
                        If (file IsNot Nothing) AndAlso file.ContentLength > 0 Then
                            ' Título enviado por el usuario (si existe) o nombre limpio por defecto
                            Dim tituloUsr As String = ""
                            If titulosArch IsNot Nothing AndAlso titulosArch.Length > contadorLocales Then
                                tituloUsr = If(titulosArch(contadorLocales), "").Trim()
                            End If

                            Dim ext As String = Path.GetExtension(file.FileName).ToLower()
                            Dim baseName As String = Regex.Replace(Path.GetFileNameWithoutExtension(file.FileName), "[^a-zA-Z0-9_\- ]", "")
                            Dim tituloFinal As String = If(String.IsNullOrWhiteSpace(tituloUsr), baseName, tituloUsr)

                            Dim nombreUnico As String = $"docrel_{idGrupo}_{Now:yyyyMMddHHmmssfff}_{contadorLocales}{ext}"
                            Dim rutaRelativaDoc As String = UPLOADS_DOCS & nombreUnico
                            file.SaveAs(Server.MapPath(rutaRelativaDoc))

                            Using cmd As New SqlCommand("INSERT INTO dbo.M_DOCUMENTOS (IDGRUPO, TITULO, RUTA_ARCHIVO) VALUES (@G, @T, @R)", conn)
                                cmd.Parameters.AddWithValue("@G", idGrupo)
                                cmd.Parameters.AddWithValue("@T", tituloFinal)
                                cmd.Parameters.AddWithValue("@R", rutaRelativaDoc)
                                cmd.ExecuteNonQuery()
                            End Using

                            contadorLocales += 1
                        End If
                    End If
                Next

                ' 🔹 Documentación relacionada - LINKS múltiples (creación)
                Dim docUrls As String() = Request.Form.GetValues("docUrl[]")
                Dim docUrlTitulos As String() = Request.Form.GetValues("docUrlTitulo[]")

                If (docUrls IsNot Nothing) Then
                    For i As Integer = 0 To docUrls.Length - 1
                        Dim url As String = If(docUrls(i), "").Trim()
                        Dim titulo As String = ""
                        If (docUrlTitulos IsNot Nothing) AndAlso docUrlTitulos.Length > i Then
                            titulo = If(docUrlTitulos(i), "").Trim()
                        End If

                        If url = "" Then Continue For

                        If Not (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse
                                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) Then
                            url = "https://" & url
                        End If

                        Dim esValida As Boolean = False
                        Try
                            Dim u As New Uri(url)
                            esValida = (u.Scheme = Uri.UriSchemeHttp OrElse u.Scheme = Uri.UriSchemeHttps) AndAlso u.IsAbsoluteUri
                        Catch
                            esValida = False
                        End Try
                        If Not esValida Then Continue For

                        If String.IsNullOrWhiteSpace(titulo) Then
                            Try
                                Dim u As New Uri(url)
                                titulo = (u.Host & u.AbsolutePath).TrimEnd("/"c)
                            Catch
                                titulo = url
                            End Try
                        End If

                        Using cmd As New SqlCommand("
                            INSERT INTO dbo.M_DOCUMENTOS (IDGRUPO, TITULO, RUTA_ARCHIVO)
                            VALUES (@G, @T, @R)", conn)
                            cmd.Parameters.AddWithValue("@G", idGrupo)
                            cmd.Parameters.AddWithValue("@T", titulo)
                            cmd.Parameters.AddWithValue("@R", url)
                            cmd.ExecuteNonQuery()
                        End Using
                    Next
                End If
            End Using

            Response.Redirect("CargarMaterial.aspx?msg=ok", False)
            Context.ApplicationInstance.CompleteRequest()

        Catch ex As Exception
            lblMensaje.Text = "<strong>Error: " & ex.Message & "</strong>"
            lblMensaje.CssClass = "text-danger"
        End Try
    End Sub

#End Region

#Region "== Render helpers =="

    Private Sub AgregarSeccionVacia()
        Dim literal As New LiteralControl("
    <div class='seccion mb-3 border p-3 rounded shadow-sm bg-light position-relative'>
        <button type='button' class='btn btn-danger btn-sm eliminar-seccion position-absolute' style='top: 10px; right: 10px;'>×</button>

        <label class='font-weight-bold'>Título</label>
        <input type='text' name='titulo[]' class='form-control' />

        <label class='mt-2'>Descripción</label>
        <textarea name='descripcion[]' class='form-control' rows='3'></textarea>

        <input type='hidden' name='seccionEliminada[]' value='false' />
        <input type='hidden' name='archivoEliminado[]' value='false' />
        <input type='hidden' name='idContenido[]' value='' />

        <div class='form-group mt-2'>
            <label>Archivo de sección (imagen, PDF o video)</label><br />
            <div class='input-file-wrapper left-align'>
                <label class='input-file-btn'>
                    Seleccionar archivo
                    <input type='file' name='archivoSeccion[0]' accept='.jpg,.jpeg,.png,.gif,.pdf,.mp4' class='archivo-seccion' />
                </label>
            </div>
            <span class='ml-2 nombre-archivo text-muted small'></span>
            <div class='preview-archivo mt-2'></div>
        </div>

        <div class='mb-2'>
            <button type='button' class='btn btn-outline-secondary btn-sm btn-subir-link'>
                <i class='fas fa-link'></i> Subir link
            </button>
        </div>

        <div class='form-group bloque-url d-none'>
            <label>Archivo desde URL (opcional)</label>
            <input type='url' name='archivoUrl[]' class='form-control input-url-seccion' placeholder='https://...' />
            <small class='text-muted d-block'>Pega aquí un enlace a imagen, PDF o video (MP4).</small>
            <div class='preview-url mt-2'></div>
            <button type='button' class='btn btn-sm btn-outline-danger mt-2 btn-eliminar-url'>Eliminar URL</button>
        </div>
    </div>")
        phSecciones.Controls.Add(literal)
    End Sub

    Private Function GenerarSeccionHTML(
        index As Integer,
        Optional titulo As String = "",
        Optional descripcion As String = "",
        Optional archivoHtml As String = "",
        Optional idContenido As String = "",
        Optional eliminado As Boolean = False,
        Optional nombreArchivo As String = "",
        Optional urlExterna As String = ""
    ) As String
        Dim html As New StringBuilder()

        html.Append("<div class='card p-3 mb-3 border seccion position-relative' style='background-color: #f8f9fa;'>")

        html.Append("<div class='form-group'><label>Título</label>")
        html.Append($"<input type='text' name='titulo[]' class='form-control' value=""{titulo.Replace("""", "&quot;")}"" /></div>")

        html.Append("<div class='form-group'><label>Descripción</label>")
        html.Append($"<textarea name='descripcion[]' class='form-control' rows='3'>{descripcion}</textarea></div>")

        html.Append("<div class='form-group'>")
        html.Append("<label class='d-block' style='font-weight: 600;'>Archivo de sección (imagen, PDF o video)</label>")
        html.Append("<div class='input-file-wrapper'>")
        html.Append($"<label class='btn btn-outline-primary btn-block' style='width: 100%; max-width: 180px;'>Seleccionar archivo")
        html.Append($"<input type='file' name='archivoSeccion[{index}]' class='archivo-seccion d-none' accept='.mp4,.pdf,.jpg,.jpeg,.png,.gif' />")
        html.Append("</label></div>")
        html.Append($"<span class='ml-2 nombre-archivo text-muted small'>{nombreArchivo}</span>")
        html.Append("<div class='preview-archivo mt-2'>")
        html.Append(archivoHtml)
        html.Append("</div>")
        If Not String.IsNullOrWhiteSpace(nombreArchivo) Then
            html.Append("<button type='button' class='btn btn-sm btn-outline-danger mt-2 btn-eliminar-archivo' onclick='eliminarArchivoSeccion(this)'>Eliminar archivo</button>")
        End If
        html.Append("</div>")

        ' ===== Botón y bloque URL =====
        html.Append("<div class='mb-2'>")
        html.Append("<button type='button' class='btn btn-outline-secondary btn-sm btn-subir-link'>")
        html.Append("<i class='fas fa-link'></i> Subir link</button>")
        html.Append("</div>")

        Dim claseBloque As String = If(String.IsNullOrWhiteSpace(urlExterna), "form-group bloque-url d-none", "form-group bloque-url")
        html.Append($"<div class=""{claseBloque}"">")
        html.Append("<label>Archivo desde URL (opcional)</label>")
        html.Append($"<input type='url' name='archivoUrl[]' class='form-control input-url-seccion' placeholder='https://...' value=""{Server.HtmlEncode(urlExterna)}"" />")
        html.Append("<small class='text-muted d-block'>Pega aquí un enlace a imagen, PDF o video (MP4).</small>")
        html.Append("<div class='preview-url mt-2'></div>")
        html.Append("<button type='button' class='btn btn-sm btn-outline-danger mt-2 btn-eliminar-url'>Eliminar URL</button>")
        html.Append("</div>")

        html.Append("<button type='button' class='btn btn-danger btn-sm eliminar-seccion position-absolute' style='top: 10px; right: 10px;' title='Eliminar sección'>✖</button>")
        html.Append($"<input type='hidden' name='idContenido[]' value='{idContenido}' />")
        html.Append($"<input type='hidden' name='seccionEliminada[]' value='{eliminado.ToString().ToLower()}' />")
        html.Append("<input type='hidden' name='archivoEliminado[]' value='false' />")
        html.Append("</div>")

        Return html.ToString()
    End Function

    Private Function GenerarPreviewArchivo(tipo As String, ruta As String) As String
        If String.IsNullOrEmpty(tipo) OrElse String.IsNullOrEmpty(ruta) Then Return ""

        Dim rutaRelativa As String = ruta.Replace("~", "")
        Select Case tipo.ToLower()
            Case "imagen"
                Return $"<img src='{rutaRelativa}' alt='Imagen' class='img-fluid archivo-preview' style='max-height: 200px;' />"
            Case "pdf"
                Return $"<a href='{rutaRelativa}' target='_blank' class='btn btn-outline-primary btn-sm mt-1 archivo-preview'>Ver PDF</a>"
            Case "video"
                Return $"<video width='100%' height='240' controls class='mt-2 archivo-preview'>
                       <source src='{rutaRelativa}' type='video/mp4'>
                     </video>"
            Case Else
                Return $"<a href='{rutaRelativa}' target='_blank' class='archivo-preview'>Ver archivo</a>"
        End Select
    End Function

    Private Function ObtenerVistaPreviaHTML(rutaArchivo As String, nombreArchivo As String) As String
        Dim ext As String = Path.GetExtension(nombreArchivo).ToLower()
        Dim rutaRelativa As String = ResolveUrl(rutaArchivo)
        Dim cacheBuster As String = "?v=" & Guid.NewGuid().ToString()

        Select Case ext
            Case ".mp4"
                Return $"<video width='100%' height='240' controls class='mt-2 archivo-preview'>
                        <source src='{rutaRelativa}{cacheBuster}' type='video/mp4'>
                    </video>"
            Case ".pdf"
                Return $"<div class='archivo-preview mt-2'><i class='fas fa-file-pdf text-danger'></i> <strong>{nombreArchivo}</strong><br><a href='{rutaRelativa}{cacheBuster}' target='_blank' class='btn btn-sm btn-outline-primary mt-2'>Ver archivo</a></div>"
            Case ".jpg", ".jpeg", ".png", ".gif"
                Return $"<img src='{rutaRelativa}{cacheBuster}' class='archivo-preview img-fluid mt-2' style='max-height:200px;' />"
            Case ".doc", ".docx", ".xls", ".xlsx"
                Return $"<div class='archivo-preview mt-2'><strong>{nombreArchivo}</strong><br><a href='{rutaRelativa}{cacheBuster}' target='_blank' class='btn btn-sm btn-outline-primary mt-2'>Ver archivo</a></div>"
            Case Else
                Return $"<div class='archivo-preview mt-2'><strong>{nombreArchivo}</strong></div>"
        End Select
    End Function

#End Region

#Region "== Helpers URL/Tipo =="

    Private Function IsLikelyUrl(pathOrUrl As String) As Boolean
        If String.IsNullOrWhiteSpace(pathOrUrl) Then Return False
        Return pathOrUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) _
            OrElse pathOrUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function InferTipoArchivoFromPath(ruta As String, esLocal As Boolean) As String
        If String.IsNullOrWhiteSpace(ruta) Then Return If(esLocal, "", "url")

        Dim p As String = ruta.ToLowerInvariant()
        Dim ext As String = ""
        Try
            Dim baseP As String = p.Split("?"c)(0).Split("#"c)(0)
            ext = System.IO.Path.GetExtension(baseP)
        Catch
            ext = ""
        End Try

        Dim baseTipo As String
        Select Case ext
            Case ".jpg", ".jpeg", ".png", ".gif", ".webp" : baseTipo = "img"
            Case ".pdf" : baseTipo = "pdf"
            Case ".mp4", ".webm", ".ogg" : baseTipo = "video"
            Case Else
                If p.Contains(".pdf") Then
                    baseTipo = "pdf"
                ElseIf p.Contains(".mp4") OrElse p.Contains(".webm") OrElse p.Contains(".ogg") Then
                    baseTipo = "video"
                ElseIf p.Contains(".jpg") OrElse p.Contains(".jpeg") OrElse p.Contains(".png") OrElse p.Contains(".gif") OrElse p.Contains(".webp") Then
                    baseTipo = "img"
                Else
                    baseTipo = "url"
                End If
        End Select

        If esLocal Then
            Return baseTipo
        Else
            Select Case baseTipo
                Case "img" : Return "url_img"
                Case "pdf" : Return "url_pdf"
                Case "video" : Return "url_video"
                Case Else : Return "url"
            End Select
        End If
    End Function


#End Region

End Class
