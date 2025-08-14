Imports System.Data.SqlClient
Imports System.IO
Imports System.Text

Public Class VerMaterial
    Inherits System.Web.UI.Page

    Dim connStr As String = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim grupo As String = Request.QueryString("grupo")

            If Not String.IsNullOrEmpty(grupo) Then
                MostrarContenido(grupo)
            Else
                litContenido.Text = "<div class='text-center'><h4>Seleccione un grupo desde los botones para ver su contenido.</h4></div>"
            End If
        End If
    End Sub

    Private Sub MostrarContenido(grupo As String)
        Dim sb As New StringBuilder()
        Dim idGrupo As Integer = -1
        Dim rutaImagenGrupo As String = "~/Images/btn_ServiciosHosDip.jpg"

        ' --- Guardamos (si corresponde) una URL de grupo para mostrar botón "Ver material" (cuando NO se redirige)
        Dim groupUrlForButton As String = Nothing

        ' === BUSCAR GRUPO Y REDIRECCIÓN DIRECTA SI CORRESPONDE ===
        Using conn As New SqlConnection(connStr)
            conn.Open()
            Dim cmdGrupo As New SqlCommand("
            SELECT IDGRUPO, IMAGEN_GRUPO, REDIRECT_ENABLE, REDIRECT_URL
            FROM M_GRUPOS
            WHERE LOWER(LTRIM(RTRIM(NOMBREGRUPO))) COLLATE Latin1_General_CI_AI = @grupo", conn)
            cmdGrupo.Parameters.AddWithValue("@grupo", grupo.ToLower())
            Dim reader As SqlDataReader = cmdGrupo.ExecuteReader()

            If reader.Read() Then
                idGrupo = Convert.ToInt32(reader("IDGRUPO"))

                If Not IsDBNull(reader("IMAGEN_GRUPO")) Then
                    rutaImagenGrupo = reader("IMAGEN_GRUPO").ToString()
                End If

                Dim redirectEnable As Boolean =
                    (Not IsDBNull(reader("REDIRECT_ENABLE")) AndAlso
                     (If(TypeOf reader("REDIRECT_ENABLE") Is Boolean, CBool(reader("REDIRECT_ENABLE")), Convert.ToInt32(reader("REDIRECT_ENABLE")) = 1)))

                Dim redirectUrl As String = If(IsDBNull(reader("REDIRECT_URL")), "", reader("REDIRECT_URL").ToString().Trim())

                If Not String.IsNullOrEmpty(redirectUrl) Then
                    ' Normaliza esquema
                    If Not redirectUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) AndAlso
                       Not redirectUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase) Then
                        redirectUrl = "https://" & redirectUrl
                    End If

                    ' NUEVO: si está habilitada la redirección, NO redirigimos,
                    ' mostramos botón externo "Ir al sitio" arriba del contenido.
                    If redirectEnable Then
                        ' Guardamos en ViewState para renderizar el botón más adelante
                        ViewState("RedirectExternalUrl") = redirectUrl
                    Else
                        ' No redireccionamos: mostraremos botón "Ver material" del grupo arriba (modal embebido)
                        groupUrlForButton = redirectUrl
                    End If
                End If
            Else
                litContenido.Text = "<div class='alert alert-warning'>Grupo no encontrado.</div>"
                Return
            End If
        End Using

        ' === CONTENIDO NORMAL (si no hubo redirección) ===
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connStr)
            Dim query As String = "SELECT SUBTITULO, TITULO, DESCRIPCION, IMAGEN, TIPO_ARCHIVO, RUTA_ARCHIVO FROM M_CONTENIDOS WHERE IDGRUPO = @id ORDER BY ID ASC"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", idGrupo)
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dt)
        End Using

        If dt.Rows.Count > 0 OrElse Not String.IsNullOrEmpty(groupUrlForButton) OrElse ViewState("RedirectExternalUrl") IsNot Nothing Then
            sb.Append("<div class='encabezado-material mb-4'>")
            sb.Append($"<img src='{ResolveUrl(rutaImagenGrupo)}' alt='Imagen del grupo' class='img-banner'>")
            sb.Append($"<div class='titulo-sobre-imagen'>{grupo.ToUpper()}</div>")
            sb.Append("</div>")

            ' --- NUEVO: Botón "Ir al sitio" (target=_blank) con leyenda aclaratoria ---
            If ViewState("RedirectExternalUrl") IsNot Nothing Then
                Dim externalUrl As String = CStr(ViewState("RedirectExternalUrl"))
                sb.Append("<div class='mb-4 text-center'>")

                ' Botones con separación amplia manual
                sb.Append("  <div class='d-flex justify-content-center flex-wrap'>")
                sb.Append($"    <a href='{externalUrl}' target='_blank' rel='noopener' class='btn btn-primary btn-lg' style='margin-right:25px;'>Ir al sitio</a>")
                sb.Append("    <a href='MostrarMaterial.aspx' class='btn btn-secondary btn-lg'>Volver atrás</a>")
                sb.Append("  </div>")

                ' Leyenda aclaratoria
                sb.Append("  <p class='small mt-3 text-dark'>Al presionar el botón saldrá de la página de HOSDIP y será redirigido a otro enlace.</p>")

                sb.Append("</div>")
            End If



            ' --- Si hay URL de grupo (pero sin redirigir), mostramos botón con modal embebido
            If Not String.IsNullOrEmpty(groupUrlForButton) Then
                Dim modalIdGrupo As String = $"grupoModal_{Guid.NewGuid().ToString("N")}"
                Dim tipoGrupo As String = InferTipoFromUrl(groupUrlForButton)

                sb.Append("<div class='mb-4 text-center'>")
                sb.Append($"  <button type='button' class='btn btn-danger' data-toggle='modal' data-target='#{modalIdGrupo}'>")
                sb.Append("    <i class='fas fa-external-link-alt'></i> Ver material")
                sb.Append("  </button>")
                sb.Append("</div>")

                sb.Append($"
<div class='modal fade' id='{modalIdGrupo}' tabindex='-1' role='dialog' aria-labelledby='{modalIdGrupo}_label' aria-hidden='true'>
  <div class='modal-dialog modal-lg' role='document'>
    <div class='modal-content'>
      <div class='modal-header'>
        <h5 class='modal-title' id='{modalIdGrupo}_label'>Material del grupo</h5>
        <button type='button' class='close' data-dismiss='modal' aria-label='Cerrar'>
          <span aria-hidden='true'>&times;</span>
        </button>
      </div>
      <div class='modal-body text-center'>
")
                sb.Append(BuildEmbedHtml(groupUrlForButton, tipoGrupo))
                sb.Append("
      </div>
    </div>
  </div>
</div>")
            End If

            If dt.Rows.Count > 0 AndAlso Not String.IsNullOrWhiteSpace(dt.Rows(0)("SUBTITULO").ToString()) Then
                sb.Append($"<h4 class='mb-4'>{dt.Rows(0)("SUBTITULO")}</h4>")
            End If

            For Each row As DataRow In dt.Rows
                sb.Append("<div class='mb-4 p-3 rounded shadow-sm bg-white'>")
                ' sb.Append("<div class='mb-4 p-3 rounded bg-transparent border-0 shadow-none'>")

                ' --- Título ---
                Dim titulo As String = If(row.IsNull("TITULO"), "", row("TITULO").ToString().Trim())
                If titulo <> "" Then sb.Append($"<h5 class='titulo-celeste'>{titulo}</h5>")

                ' --- Primero averiguamos si hay RUTA_ARCHIVO y qué es ---
                Dim ruta As String = If(row.IsNull("RUTA_ARCHIVO"), "", row("RUTA_ARCHIVO").ToString().Trim())
                Dim tipo As String = If(row.IsNull("TIPO_ARCHIVO"), "", row("TIPO_ARCHIVO").ToString().Trim().ToLowerInvariant())
                Dim hayRuta As Boolean = (ruta <> "")
                Dim esUrl As Boolean = hayRuta AndAlso (IsLikelyUrl(ruta) OrElse (tipo <> "" AndAlso tipo.StartsWith("url")))
                Dim urlVisible As String = If(esUrl, ruta, If(hayRuta, ResolveUrl(ruta), ""))
                Dim ext As String = ""
                If hayRuta Then
                    Try : ext = Path.GetExtension(ruta).ToLowerInvariant()
                    Catch : ext = "" : End Try
                End If

                ' --- IMAGEN BINARIA: solo si NO hay RUTA_ARCHIVO ---
                If Not hayRuta AndAlso Not row.IsNull("IMAGEN") Then
                    Dim bytes As Byte() = TryCast(row("IMAGEN"), Byte())
                    If bytes IsNot Nothing AndAlso bytes.Length > 0 Then
                        Dim base64Img As String = Convert.ToBase64String(bytes)
                        Dim modalIdImgBin As String = $"imgBinModal_{Guid.NewGuid().ToString("N")}"
                        sb.Append("<div class='mt-3 text-center'>")
                        sb.Append($"  <button type='button' class='btn btn-danger' data-toggle='modal' data-target='#{modalIdImgBin}'>")
                        sb.Append("    <i class='fas fa-image'></i> Ver imagen")
                        sb.Append("  </button>")
                        sb.Append("</div>")
                        sb.Append($"
<div class='modal fade' id='{modalIdImgBin}' tabindex='-1' role='dialog' aria-hidden='true'>
  <div class='modal-dialog modal-lg' role='document'>
    <div class='modal-content'>
      <div class='modal-header'>
        <h5 class='modal-title'>Imagen</h5>
        <button type='button' class='close' data-dismiss='modal' aria-label='Cerrar'>
          <span aria-hidden='true'>&times;</span>
        </button>
      </div>
      <div class='modal-body text-center'>
        <img src='data:image/png;base64,{base64Img}' class='img-fluid rounded' style='max-height:600px;' alt='Imagen' />
      </div>
    </div>
  </div>
</div>")
                    End If
                End If

                ' --- Descripción ---
                Dim descripcion As String = If(row.IsNull("DESCRIPCION"), "", row("DESCRIPCION").ToString()).Replace(Environment.NewLine, "<br>")
                sb.Append($"<p class='desc-material'>{descripcion}</p>")

                ' ===== Archivos / Enlaces por sección (RUTA_ARCHIVO) =====
                If hayRuta Then
                    If esUrl Then
                        ' URL externa → modal embebido
                        Dim tipoUrl As String = If(tipo.StartsWith("url"), tipo, InferTipoFromUrl(ruta))
                        Dim modalId As String = $"extModal_{Guid.NewGuid().ToString("N")}"
                        sb.Append("<div class='mt-3 text-center'>")
                        sb.Append($"  <button type='button' class='btn btn-danger' data-toggle='modal' data-target='#{modalId}'>")
                        sb.Append("    <i class='fas fa-external-link-alt'></i> Ver material")
                        sb.Append("  </button>")
                        sb.Append("</div>")
                        sb.Append($"
<div class='modal fade' id='{modalId}' tabindex='-1' role='dialog' aria-labelledby='{modalId}_label' aria-hidden='true'>
  <div class='modal-dialog modal-lg' role='document'>
    <div class='modal-content'>
      <div class='modal-header'>
        <h5 class='modal-title' id='{modalId}_label'>Documento Cargado</h5>
        <button type='button' class='close' data-dismiss='modal' aria-label='Cerrar'>
          <span aria-hidden='true'>&times;</span>
        </button>
      </div>
      <div class='modal-body text-center'>
")
                        sb.Append(BuildEmbedHtml(urlVisible, tipoUrl))
                        sb.Append("
      </div>
    </div>
  </div>
</div>")

                    Else
                        ' Recurso local
                        If ext = ".mp4" OrElse tipo = "video" Then
                            ' Video → modal
                            Dim modalId As String = $"videoModal_{Guid.NewGuid().ToString("N")}"
                            sb.Append("<div class='mt-3 text-center'>")
                            sb.Append($"  <button type='button' class='btn btn-danger' data-toggle='modal' data-target='#{modalId}'>")
                            sb.Append("    <i class='fas fa-play-circle'></i> Ver video")
                            sb.Append("  </button>")
                            sb.Append("</div>")
                            sb.Append($"
<div class='modal fade' id='{modalId}' tabindex='-1' role='dialog' aria-labelledby='{modalId}_label' aria-hidden='true'>
  <div class='modal-dialog modal-lg' role='document'>
    <div class='modal-content'>
      <div class='modal-header'>
        <h5 class='modal-title' id='{modalId}_label'>Reproducción de video</h5>
        <button type='button' class='close' data-dismiss='modal' aria-label='Cerrar'>
          <span aria-hidden='true'>&times;</span>
        </button>
      </div>
      <div class='modal-body text-center'>
        <video class='w-100' controls>
          <source src='{urlVisible}' type='video/mp4'>
          Tu navegador no soporta el video.
        </video>
      </div>
    </div>
  </div>
</div>")

                        ElseIf ext = ".jpg" OrElse ext = ".jpeg" OrElse ext = ".png" OrElse ext = ".gif" OrElse ext = ".webp" OrElse tipo = "imagen" Then
                            ' Imagen local → modal
                            Dim modalId As String = $"imgModal_{Guid.NewGuid().ToString("N")}"
                            sb.Append("<div class='mt-3 text-center'>")
                            sb.Append($"  <button type='button' class='btn btn-danger' data-toggle='modal' data-target='#{modalId}'>")
                            sb.Append("    <i class='fas fa-image'></i> Ver imagen")
                            sb.Append("  </button>")
                            sb.Append("</div>")
                            sb.Append($"
<div class='modal fade' id='{modalId}' tabindex='-1' role='dialog' aria-hidden='true'>
  <div class='modal-dialog modal-lg' role='document'>
    <div class='modal-content'>
      <div class='modal-header'>
        <h5 class='modal-title'>Imagen</h5>
        <button type='button' class='close' data-dismiss='modal' aria-label='Cerrar'>
          <span aria-hidden='true'>&times;</span>
        </button>
      </div>
      <div class='modal-body text-center'>
        <img src='{urlVisible}' class='img-fluid rounded' style='max-height:600px;' alt='Imagen' />
      </div>
    </div>
  </div>
</div>")

                        Else
                            ' Otros (PDF/DOC/XLS/PPT)
                            Dim icono As String = "<i class='fas fa-download'></i>"
                            If ext = ".pdf" Then
                                icono = "<i class='fas fa-file-pdf'></i>"
                            ElseIf ext = ".doc" OrElse ext = ".docx" Then
                                icono = "<i class='fas fa-file-word'></i>"
                            ElseIf ext = ".xls" OrElse ext = ".xlsx" Then
                                icono = "<i class='fas fa-file-excel'></i>"
                            ElseIf ext = ".ppt" OrElse ext = ".pptx" Then
                                icono = "<i class='fas fa-file-powerpoint'></i>"
                            ElseIf ext = ".jpg" OrElse ext = ".jpeg" OrElse ext = ".png" OrElse ext = ".gif" OrElse ext = ".webp" Then
                                icono = "<i class='fas fa-image'></i>"
                            End If

                            Dim archivoOriginal As String = Path.GetFileNameWithoutExtension(ruta)
                            Dim regexFecha As New System.Text.RegularExpressions.Regex("(_\d{8}_\d{9,})$")
                            Dim nombreLimpio As String = If(regexFecha.IsMatch(archivoOriginal), regexFecha.Replace(archivoOriginal, ""), archivoOriginal)
                            nombreLimpio = nombreLimpio.Replace("_", " ").Replace("-", " ")
                            Dim nombreFinal As String = Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nombreLimpio.ToLower())

                            sb.Append($"<div class='mt-2 d-flex justify-content-center'><a href='{urlVisible}' target='_blank' class='btn btn-outline-danger'>{icono} {nombreFinal}</a></div>")
                        End If
                    End If
                End If

                sb.Append("</div>")
            Next

        Else
            sb.Append("<div class='alert alert-info'>No hay contenido disponible para este grupo.</div>")
        End If

        ' --- DOCUMENTACIÓN RELACIONADA ---
        Dim dtDocs As New DataTable()
        Using conn As New SqlConnection(connStr)
            Dim queryDocs As String = "SELECT ID, TITULO, RUTA_ARCHIVO FROM M_DOCUMENTOS WHERE IDGRUPO = @id ORDER BY ID ASC"
            Dim cmd As New SqlCommand(queryDocs, conn)
            cmd.Parameters.AddWithValue("@id", idGrupo)
            Dim da As New SqlDataAdapter(cmd)
            da.Fill(dtDocs)
        End Using

        If dtDocs.Rows.Count > 0 Then
            sb.Append("<hr class='my-5' />")
            sb.Append("<div class='documentacion-relacionada'>")
            sb.Append("<h4 class='text-info font-weight-bold mb-3'>Documentación relacionada:</h4>")
            'sb.Append("<p style='font-family: Montserrat, sans-serif; font-size: 12pt;'>Los siguientes son los documentos relacionados que puede descargar en formato PDF:</p>")
            sb.Append("<div class='mb-3'>")

            For Each docRow As DataRow In dtDocs.Rows
                Dim rutaDoc As String = ResolveUrl(docRow("RUTA_ARCHIVO").ToString())
                Dim ext As String = Path.GetExtension(rutaDoc).ToLower()
                Dim icono As String = "<i class='fas fa-file'></i>"

                Select Case ext
                    Case ".pdf" : icono = "<i class='fas fa-file-pdf text-danger'></i>"
                    Case ".doc", ".docx" : icono = "<i class='fas fa-file-word text-primary'></i>"
                    Case ".xls", ".xlsx" : icono = "<i class='fas fa-file-excel text-success'></i>"
                    Case ".ppt", ".pptx" : icono = "<i class='fas fa-file-powerpoint text-warning'></i>"
                End Select

                Dim nombreOriginal As String = Path.GetFileNameWithoutExtension(docRow("TITULO").ToString())
                Dim regexFechaDoc As New System.Text.RegularExpressions.Regex("(_\d{8,}_\d{1,})")
                Dim nombreLimpio As String = regexFechaDoc.Replace(nombreOriginal, "")
                nombreLimpio = nombreLimpio.Replace("_", " ").Replace("-", " ")
                Dim tituloDoc As String = Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nombreLimpio.ToLower())

                sb.Append($"<div class='mb-2'><a href='{rutaDoc}' target='_blank' class='btn btn-outline-info'>{icono} {tituloDoc}</a></div>")
            Next

            sb.Append("</div>")
            sb.Append("</div>")
        End If

        litContenido.Text = sb.ToString()
    End Sub

    ' ===== Helpers =====
    Private Function IsLikelyUrl(pathOrUrl As String) As Boolean
        If String.IsNullOrWhiteSpace(pathOrUrl) Then Return False
        Return pathOrUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) _
            OrElse pathOrUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
    End Function

    ' Devuelve: url_img, url_pdf, url_video, url (genérico)
    Private Function InferTipoFromUrl(url As String) As String
        If String.IsNullOrWhiteSpace(url) Then Return "url"
        Dim p As String = url.ToLowerInvariant()
        Dim baseP As String = p.Split("?"c)(0).Split("#"c)(0)
        Dim ext As String = ""
        Try
            ext = Path.GetExtension(baseP)
        Catch
            ext = ""
        End Try

        Select Case ext
            Case ".jpg", ".jpeg", ".png", ".gif", ".webp" : Return "url_img"
            Case ".pdf" : Return "url_pdf"
            Case ".mp4", ".webm", ".ogg" : Return "url_video"
        End Select

        If baseP.Contains(".pdf") Then Return "url_pdf"
        If baseP.Contains(".mp4") OrElse baseP.Contains(".webm") OrElse baseP.Contains(".ogg") Then Return "url_video"
        If baseP.Contains(".jpg") OrElse baseP.Contains(".jpeg") OrElse baseP.Contains(".png") OrElse baseP.Contains(".gif") OrElse baseP.Contains(".webp") Then Return "url_img"
        Return "url"
    End Function

    ' ====== EMBED HELPERS ======
    Private Function BuildEmbedHtml(url As String, tipoUrl As String) As String
        If String.IsNullOrWhiteSpace(url) Then Return ""

        ' Normaliza https
        If url.StartsWith("//") Then url = "https:" & url
        If Not (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) OrElse url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) Then
            url = "https://" & url.TrimStart("/"c)
        End If

        ' YouTube
        If IsYouTubeUrl(url) Then
            Dim id As String = ExtractYouTubeId(url)
            If Not String.IsNullOrEmpty(id) Then
                Dim embed As String = $"https://www.youtube.com/embed/{id}?rel=0&modestbranding=1"
                Return $"<div class='position-relative'>
                            <iframe width='100%' height='400' src='{embed}' frameborder='0'
                              allow='accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share'
                              allowfullscreen></iframe>
                            <div class='mt-2'><a class='btn btn-sm btn-outline-secondary' href='{url}' target='_blank' rel='noopener'>Abrir en nueva pestaña</a></div>
                         </div>"
            End If
        End If

        ' Vimeo
        If IsVimeoUrl(url) Then
            Dim id As String = ExtractVimeoId(url)
            If Not String.IsNullOrEmpty(id) Then
                Dim embed As String = $"https://player.vimeo.com/video/{id}"
                Return $"<div class='position-relative'>
                            <iframe width='100%' height='400' src='{embed}' frameborder='0'
                              allow='autoplay; fullscreen; picture-in-picture' allowfullscreen></iframe>
                            <div class='mt-2'><a class='btn btn-sm btn-outline-secondary' href='{url}' target='_blank' rel='noopener'>Abrir en nueva pestaña</a></div>
                         </div>"
            End If
        End If

        ' Google Drive (file preview)
        If IsGoogleDriveFileUrl(url) Then
            Dim preview As String = ToGoogleDrivePreview(url)
            Return $"<div class='position-relative'>
                        <iframe width='100%' height='400' src='{preview}' frameborder='0' allow='autoplay'></iframe>
                        <div class='mt-2'><a class='btn btn-sm btn-outline-secondary' href='{url}' target='_blank' rel='noopener'>Abrir en nueva pestaña</a></div>
                     </div>"
        End If

        ' Tipado por extensión/heurística
        Select Case tipoUrl
            Case "url_video"
                Return $"<div class='position-relative'>
                            <video class='w-100' controls>
                                <source src='{url}' />
                                Tu navegador no soporta el video.
                            </video>
                            <div class='mt-2'><a class='btn btn-sm btn-outline-secondary' href='{url}' target='_blank' rel='noopener'>Abrir en nueva pestaña</a></div>
                         </div>"
            Case "url_pdf"
                Return $"<div class='position-relative'>
                            <object data='{url}' type='application/pdf' width='100%' height='600'>
                                <p>No se pudo mostrar el PDF.
                                   <a href='{url}' target='_blank' rel='noopener'>Abrir en nueva pestaña</a></p>
                            </object>
                            <div class='mt-2'><a class='btn btn-sm btn-outline-secondary' href='{url}' target='_blank' rel='noopener'>Abrir en nueva pestaña</a></div>
                         </div>"
            Case "url_img"
                Return $"<div class='text-center'>
                            <img src='{url}' class='img-fluid rounded' style='max-height:600px;' alt='Imagen' />
                            <div class='mt-2'><a class='btn btn-sm btn-outline-secondary' href='{url}' target='_blank' rel='noopener'>Abrir en nueva pestaña</a></div>
                         </div>"
            Case Else
                ' Puede fallar por X-Frame-Options/CSP → dejamos link fallback
                Return $"<div class='position-relative'>
                            <iframe src='{url}' width='100%' height='600' frameborder='0' allowfullscreen></iframe>
                            <div class='mt-2'><a class='btn btn-sm btn-outline-secondary' href='{url}' target='_blank' rel='noopener'>Abrir en nueva pestaña</a></div>
                         </div>"
        End Select
    End Function

    Private Function IsYouTubeUrl(u As String) As Boolean
        Dim p As String = u.ToLowerInvariant()
        Return p.Contains("youtube.com/watch") OrElse p.Contains("youtube.com/shorts") OrElse p.Contains("youtu.be/")
    End Function

    Private Function ExtractYouTubeId(u As String) As String
        Try
            Dim url As New Uri(u)
            Dim host As String = url.Host.ToLowerInvariant()
            If host.Contains("youtu.be") Then
                Return url.AbsolutePath.Trim("/"c)
            End If
            If host.Contains("youtube.com") Then
                If url.AbsolutePath.StartsWith("/shorts/", StringComparison.OrdinalIgnoreCase) Then
                    Return url.AbsolutePath.Replace("/shorts/", "").Trim("/"c)
                End If
                Dim qs = System.Web.HttpUtility.ParseQueryString(url.Query)
                Dim id = qs("v")
                If Not String.IsNullOrEmpty(id) Then Return id
            End If
        Catch
        End Try
        Return ""
    End Function

    Private Function IsVimeoUrl(u As String) As Boolean
        Dim p As String = u.ToLowerInvariant()
        Return p.Contains("vimeo.com/")
    End Function

    Private Function ExtractVimeoId(u As String) As String
        Try
            Dim url As New Uri(u)
            Dim segs = url.AbsolutePath.Split("/"c)
            Dim lastSeg As String = ""
            For i = segs.Length - 1 To 0 Step -1
                If Not String.IsNullOrWhiteSpace(segs(i)) Then
                    lastSeg = segs(i)
                    Exit For
                End If
            Next
            If IsNumeric(lastSeg) Then Return lastSeg
            If segs.Length >= 3 AndAlso segs(segs.Length - 2) = "video" AndAlso IsNumeric(lastSeg) Then
                Return lastSeg
            End If
        Catch
        End Try
        Return ""
    End Function

    Private Function IsGoogleDriveFileUrl(u As String) As Boolean
        Dim p As String = u.ToLowerInvariant()
        Return p.Contains("drive.google.com/file/d/")
    End Function

    Private Function ToGoogleDrivePreview(u As String) As String
        Try
            Dim url As New Uri(u)
            Dim basePath = url.AbsolutePath
            Dim idx = basePath.IndexOf("/file/d/", StringComparison.OrdinalIgnoreCase)
            If idx >= 0 Then
                Dim rest = basePath.Substring(idx + "/file/d/".Length)
                Dim parts = rest.Split("/"c)
                Dim id = parts(0)
                Return $"https://drive.google.com/file/d/{id}/preview"
            End If
        Catch
        End Try
        Return u
    End Function

End Class
