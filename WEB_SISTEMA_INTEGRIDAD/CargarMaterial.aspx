<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterSistemaIntegridad.Master" CodeBehind="CargarMaterial.aspx.vb" Inherits="WEB_SISTEMA_INTEGRIDAD.CargarMaterial" %>



<%@ Import Namespace="System.IO" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        body {
            font-family: 'Montserrat', sans-serif;
            font-size: 10pt;
        }

        .btn {
            margin-right: 5px;
            position: relative;
        }

            .btn:disabled {
                opacity: 0.5 !important;
                pointer-events: none;
            }

        .card {
            margin-bottom: 20px;
        }

        .d-none {
            display: none !important;
        }

        .input-file-wrapper {
            position: relative;
            overflow: hidden;
            display: inline-block;
        }

            .input-file-wrapper input[type="file"] {
                font-size: 100px;
                position: absolute;
                left: 0;
                top: 0;
                opacity: 0;
            }

        .input-file-btn {
            border: 2px solid #007bff;
            color: #007bff;
            background-color: transparent;
            padding: 6px 20px;
            border-radius: 5px;
            font-weight: 500;
            transition: 0.3s ease-in-out;
            display: inline-block;
            text-align: left;
            cursor: pointer;
        }

            .input-file-btn:hover {
                background-color: #007bff;
                color: white;
                cursor: pointer;
            }

        .input-file-wrapper.left-align {
            display: inline-block !important;
            text-align: left !important;
            width: auto !important;
            max-width: 100% !important;
        }

            .input-file-wrapper.left-align .input-file-btn {
                display: inline-block !important;
                text-align: left !important;
                margin: 0 !important;
            }

        .preview-archivo video {
            width: 100%;
            height: 240px; /* mismo alto en todos los casos */
            background: #000; /* fondo negro para mejor look */
            object-fit: contain; /* evita deformación */
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container py-4">
        <div class="card">
            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">Cargar Material de Integridad</h4>
            </div>

            <div class="card-body">
                <!-- 👈 deja abierto hasta el final -->
                <asp:Label ID="lblMensaje" runat="server" CssClass="text-success" />

                <div class="form-group">
                    <label>Grupo</label>
                    <asp:DropDownList ID="ddlGrupo" runat="server" CssClass="form-control"
                        AutoPostBack="True" OnSelectedIndexChanged="ddlGrupo_SelectedIndexChanged"
                        DataTextField="NOMBREGRUPO" DataValueField="IDGRUPO" />
                </div>

                <div class="form-group">
                    <label>Imagen del Grupo (opcional)</label><br />
                    <div class="input-file-wrapper left-align">
                        <label class="input-file-btn">
                            Seleccionar archivo
                            <asp:FileUpload ID="fuImagenGrupo" runat="server"
                                CssClass="form-control-file archivo-imagen-grupo" />
                        </label>
                        <span class="ml-2 nombre-archivo-imagen text-muted small"></span>
                    </div>

                    <!-- NUEVO: marca de eliminación para usarla en el guardado -->
                    <asp:HiddenField ID="hfEliminarImgGrupo" runat="server"
                        Value="false" ClientIDMode="Static" />

                    <!-- Aquí se renderiza el preview con botón "Eliminar" desde el code-behind -->
                    <asp:PlaceHolder ID="phImagenGrupo" runat="server" />
                </div>

                <!-- Redirección -->
                <div class="card mb-3">
                    <div class="card-body">
                        <h5 class="mb-3">Redirección (opcional)</h5>

                        <div class="form-group form-check">
                            <asp:CheckBox ID="chkRedirectEnable" runat="server" CssClass="form-check-input" ClientIDMode="Static" />
                            <label class="form-check-label" for="chkRedirectEnable">Activar redirección automática para este grupo</label>
                        </div>

                        <div class="form-group">
                            <label>URL de destino</label>
                            <asp:TextBox ID="txtRedirectUrl" runat="server" CssClass="form-control"
                                ClientIDMode="Static" placeholder="https://ejemplo/" />
                            <asp:Label ID="lblRedirectGuardada" runat="server" CssClass="small text-muted d-block" />
                        </div>

                        <asp:Literal ID="litRedirectInfo" runat="server" />
                        <small class="text-muted d-block mt-2">Si activas esta opción, el boton del grupo se redirigirá automáticamente a la URL indicada.</small>
                    </div>
                </div>

                <div class="form-group">
                    <label>Subtítulo</label>
                    <asp:TextBox ID="txtSubtitulo" runat="server" CssClass="form-control" ClientIDMode="Static" />
                </div>

                <div id="contenedorSecciones">
                    <asp:PlaceHolder ID="phSecciones" runat="server" />
                </div>

                <div class="d-flex justify-content-between align-items-end mt-3 flex-wrap">
                    <div class="mb-2">
                        <label class="d-block">Documentación relacionada (Archivos múltiples):</label>
                        <div class="input-file-wrapper">
                            <label class="input-file-btn">
                                Elegir archivos
                                <input type="file" id="inputVisibleDocs" multiple
                                    accept=".pdf,.doc,.docx,.xls,.xlsx,.ppt,.pptx" class="form-control-file" />
                                <asp:FileUpload ID="fuDocsRelacionados" runat="server" CssClass="d-none" AllowMultiple="true" />
                            </label>
                        </div>
                    </div>

                    <div class="mb-2">
                        <button type="button" class="btn btn-primary" onclick="agregarSeccion()">
                            <i class="fas fa-plus-circle"></i>Agregar otra sección
                        </button>
                    </div>
                </div>

                <!-- Documentación relacionada (links múltiples) -->
                <div class="form-group mt-3">
                    <label class="font-weight-bold d-block">Documentación relacionada (links)</label>

                    <div id="docLinksContainer" class="mb-2"></div>

                    <button type="button" class="btn btn-outline-secondary btn-sm" id="btnAddDocLink">
                        <i class="fas fa-link"></i>Agregar link
                    </button>

                    <small class="text-muted d-block mt-2">Puedes agregar varios enlaces (PDF, imágenes, videos, Google Drive, etc.). Se guardarán junto con los archivos.</small>
                </div>

                <asp:PlaceHolder ID="phDocsRelacionados" runat="server" />
                <div id="contenedorDocsRelacionados" class="mt-3"></div>

                <div id="contadorDocs" class="text-muted mt-2"></div>
                <div id="listaDocsRelacionados" class="mt-2"></div>
                <asp:HiddenField ID="hfArchivosRelacionados" runat="server" />
            </div>
            <!-- /card-body -->
        </div>
        <!-- /card -->

        <div class="d-flex justify-content-between mt-4">
            <div>
                <% If Request("editar") = "1" Then %>
                <a href="CargarMaterial.aspx" class="btn btn-outline-secondary">← Volver a selección de grupo</a>
                <% End If %>
            </div>
            <div>
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-success" OnClick="btnGuardar_Click" />
            </div>
        </div>

        <div id="uploadSpinner" class="text-center mt-3 d-none">
            <div class="spinner-border text-success" role="status"><span class="sr-only">Cargando...</span></div>
            <p>Subiendo archivos, por favor espera...</p>
        </div>
    </div>

    <script type="text/javascript">
        /* =================== Helpers generales =================== */
        (function () {
            function applyRedirectState() {
                var cb = document.getElementById('chkRedirectEnable');
                var tb = document.getElementById('txtRedirectUrl');
                if (!cb || !tb) return;
                var ro = cb.checked;         // readonly cuando está activada
                tb.readOnly = ro;
                tb.classList.toggle('bg-light', ro);
                tb.classList.toggle('text-muted', ro);
            }
            document.addEventListener('DOMContentLoaded', function () {
                applyRedirectState();
                var cb = document.getElementById('chkRedirectEnable');
                if (cb) cb.addEventListener('change', applyRedirectState);
            });
        })();

        /* =================== Agregar sección =================== */
        function agregarSeccion() {
            const contenedor = document.querySelector('#contenedorSecciones');
            const i = (typeof window.seccionIndex === 'number') ? window.seccionIndex : 0;

            const div = document.createElement('div');
            div.className = 'seccion';
            div.innerHTML = `
    <div class="card p-3 mb-3 border position-relative" style="background-color:#f8f9fa;">
      <div class="form-group">
        <label>Título</label>
        <input type="text" name="titulo[]" class="form-control" />
      </div>
      <div class="form-group">
        <label>Descripción</label>
        <textarea name="descripcion[]" class="form-control" rows="3"></textarea>
      </div>

      <div class="form-group">
        <label class="d-block" style="font-weight:600;">Archivo de sección (imagen, PDF o video)</label>
        <div class="input-file-wrapper">
          <label class="btn btn-outline-primary" style="max-width:180px;width:100%;">
            Seleccionar archivo
            <input type="file"
              name="archivoSeccion[${i}]"
              class="archivo-seccion d-none"
              accept=".mp4,.pdf,.jpg,.jpeg,.png,.gif" />
          </label>
          <span class="ml-2 nombre-archivo text-muted small"></span>
        </div>
        <div class="preview-archivo mt-2"></div>
      </div>

      <div class="mb-2">
        <button type="button" class="btn btn-outline-secondary btn-sm btn-subir-link">
          <i class="fas fa-link"></i> Subir link
        </button>
      </div>

      <div class="form-group bloque-url d-none">
        <label>Archivo desde URL (opcional)</label>
        <input type="url" name="archivoUrl[]" class="form-control input-url-seccion" placeholder="https://..." />
        <small class="text-muted d-block">Pega aquí un enlace a imagen, PDF o video (MP4).</small>
        <div class="preview-url mt-2"></div>
        <button type="button" class="btn btn-sm btn-outline-danger mt-2 btn-eliminar-url">Eliminar URL</button>
      </div>

      <button type="button" class="btn btn-danger btn-sm eliminar-seccion position-absolute"
        style="top:10px;right:10px;z-index:10;" title="Eliminar sección"
        onclick="marcarSeccionEliminada(this)">✖</button>

      <input type="hidden" name="idContenido[]" value="" />
      <input type="hidden" name="seccionEliminada[]" value="false" />
      <input type="hidden" name="archivoEliminado[]" value="false" />
    </div>`;
            contenedor.appendChild(div);
            window.seccionIndex = i + 1;
        }

        /* =================== Validar formulario =================== */
        function validarFormulario() {
            var ddlGrupo = document.getElementById('<%= ddlGrupo.ClientID %>');
            var titulos = document.getElementsByName('titulo[]');
            var descripciones = document.getElementsByName('descripcion[]');

            if (ddlGrupo.selectedIndex === 0) {
                alert("Debe seleccionar un grupo.");
                return false;
            }
            for (var i = 0; i < titulos.length; i++) {
                if (titulos[i].value.trim() === "") { alert("Todos los campos de título deben estar completos."); return false; }
                if (descripciones[i].value.trim() === "") { alert("Todos los campos de descripción deben estar completos."); return false; }
            }
            document.getElementById("uploadSpinner").classList.remove("d-none");
            return true;
        }

        /* =================== Helpers URL preview en sección =================== */
        function isValidAbsoluteUrl(url) {
            try { const u = new URL(url); return u.protocol === 'http:' || u.protocol === 'https:'; }
            catch { return false; }
        }
        function getExtFromPathOrQuery(u) {
            try { const b = u.split('#')[0].split('?')[0]; const ix = b.lastIndexOf('.'); return ix === -1 ? '' : b.substring(ix + 1).toLowerCase(); }
            catch { return ''; }
        }
        function inferTipoDeUrl(url) {
            const ext = getExtFromPathOrQuery(url);
            if (['jpg', 'jpeg', 'png', 'gif', 'webp'].includes(ext)) return 'img';
            if (ext === 'pdf') return 'pdf';
            if (['mp4', 'webm', 'ogg'].includes(ext)) return 'video';
            if (url.includes('.pdf')) return 'pdf';
            if (/\.(mp4|webm|ogg)(\?|#|$)/i.test(url)) return 'video';
            if (/\.(jpe?g|png|gif|webp)(\?|#|$)/i.test(url)) return 'img';
            return 'link';
        }
        function renderPreviewUrl(container, url) {
            const tipo = inferTipoDeUrl(url);
            let html = '';
            if (tipo === 'img') {
                html = `<img src="${url}" class="img-fluid" style="max-height:200px;" />`;
            } else if (tipo === 'pdf') {
                html = `<object data="${url}" type="application/pdf" width="100%" height="300"></object>`;
            } else if (tipo === 'video') {
                html = `<video src="${url}" controls style="width:100%;max-height:260px;"></video>`;
            } else {
                html = `<a href="${url}" target="_blank" rel="noopener"><i class="fas fa-external-link-alt"></i> Abrir enlace</a>`;
            }
            container.innerHTML = html;
        }

        // Click en "Eliminar archivo" de imagen de grupo (existente o recién seleccionada)
        document.addEventListener('click', function (e) {
            const btn = e.target.closest('.btn-eliminar-imggrupo');
            if (!btn) return;

            const formGroup = btn.closest('.form-group');
            const input = formGroup ? formGroup.querySelector('.archivo-imagen-grupo') : null;
            const spanName = formGroup ? formGroup.querySelector('.nombre-archivo-imagen') : null;
            const preview = formGroup ? formGroup.querySelector('#previewImagenGrupo') : null;
            const hf = document.getElementById('hfEliminarImgGrupo');

            // (opcional) confirmar con SweetAlert2
            Swal.fire({
                title: '¿Eliminar imagen del grupo?',
                text: 'Se eliminará al guardar los cambios.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#3085d6',
                confirmButtonText: 'Sí, eliminar',
                cancelButtonText: 'Cancelar'
            }).then(r => {
                if (!r.isConfirmed) return;

                if (input) input.value = '';
                if (spanName) spanName.textContent = '';
                if (preview) preview.remove();
                if (hf) hf.value = 'true';

                Swal.fire('Eliminado', 'La imagen se eliminará al guardar.', 'success');
            });
        });

        // Cuando seleccionas una imagen nueva, asegura que NO quede marcada la eliminación
        document.addEventListener('change', function (e) {
            const input = e.target;
            if (input && input.classList.contains('archivo-imagen-grupo')) {
                const hf = document.getElementById('hfEliminarImgGrupo');
                if (hf) hf.value = 'false';
            }
        });

        /* =================== UI sección: toggle URL, eliminar URL, limpiar al elegir archivo =================== */
        document.addEventListener('click', function (e) {
            if (e.target.classList.contains('btn-subir-link')) {
                const seccion = e.target.closest('.seccion');
                if (!seccion) return;
                const bloque = seccion.querySelector('.bloque-url');
                if (!bloque) return;
                bloque.classList.toggle('d-none');
            }
        });
        document.addEventListener('input', function (e) {
            if (e.target && e.target.classList.contains('input-url-seccion')) {
                const seccion = e.target.closest('.seccion');
                const url = e.target.value.trim();
                const previewUrl = seccion.querySelector('.preview-url');
                const inputFile = seccion.querySelector('input[type="file"].archivo-seccion');
                const previewArchivo = seccion.querySelector('.preview-archivo');
                const nombreSpan = seccion.querySelector('.nombre-archivo');

                if (!previewUrl) return;

                if (url && isValidAbsoluteUrl(url)) {
                    if (inputFile) inputFile.value = '';
                    if (previewArchivo) previewArchivo.innerHTML = '';
                    if (nombreSpan) nombreSpan.textContent = '';
                    renderPreviewUrl(previewUrl, url);
                } else if (!url) {
                    previewUrl.innerHTML = '';
                }
            }
        });
        document.addEventListener('click', function (e) {
            const btn = e.target.closest('.btn-eliminar-url');
            if (!btn) return;

            const seccion = btn.closest('.seccion');
            const inputUrl = seccion ? seccion.querySelector('.input-url-seccion') : null;
            const preview = seccion ? seccion.querySelector('.preview-url') : null;
            const bloqueUrl = btn.closest('.bloque-url');

            Swal.fire({
                title: '¿Eliminar URL?',
                text: 'Se quitará el enlace de esta sección.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#3085d6',
                confirmButtonText: 'Sí, eliminar',
                cancelButtonText: 'Cancelar'
            }).then((r) => {
                if (!r.isConfirmed) return;
                if (inputUrl) inputUrl.value = '';
                if (preview) preview.innerHTML = '';
                // opcional: ocultar el bloque URL
                // if (bloqueUrl) bloqueUrl.classList.add('d-none');
                Swal.fire('Eliminado', 'El enlace fue eliminado.', 'success');
            });
        });
        document.addEventListener("change", function (e) {
            const input = e.target;
            if (input.classList && input.classList.contains("archivo-seccion")) {
                const seccion = input.closest(".seccion");
                const inputUrl = seccion.querySelector('.input-url-seccion');
                const previewUrl = seccion.querySelector('.preview-url');
                if (inputUrl) inputUrl.value = '';
                if (previewUrl) previewUrl.innerHTML = '';
            }
        });

        /* =================== Eliminar secciones (soporta .eliminar-seccion y .btn-eliminar) =================== */
        (function () {
            document.addEventListener('click', function (e) {
                const btn = e.target.closest('.eliminar-seccion, .btn-eliminar');
                if (!btn) return;

                const seccion = btn.closest('.seccion');
                if (!seccion) return;

                const activas = getSeccionesActivas();
                if (activas.length <= 1) {
                    if (window.Swal) {
                        Swal.fire({
                            icon: 'warning',
                            title: 'Acción no permitida',
                            text: 'Debe existir al menos una sección.',
                            confirmButtonText: 'Entendido'
                        });
                    } else {
                        alert('Debe existir al menos una sección.');
                    }
                    return;
                }

                const doDelete = () => {
                    // ocultar visualmente
                    seccion.style.display = 'none';

                    // marcar para backend
                    let inputEliminado = seccion.querySelector('input[name="seccionEliminada[]"]');
                    if (!inputEliminado) {
                        inputEliminado = document.createElement('input');
                        inputEliminado.type = 'hidden';
                        inputEliminado.name = 'seccionEliminada[]';
                        seccion.appendChild(inputEliminado);
                    }
                    inputEliminado.value = 'true';

                    // limpiar archivo/preview para no enviar nada accidental
                    const file = seccion.querySelector('input[type="file"].archivo-seccion');
                    if (file) file.value = '';
                    const markFileDel = seccion.querySelector('input[name="archivoEliminado[]"]');
                    if (markFileDel) markFileDel.value = 'true';
                    seccion.querySelectorAll('.preview-archivo, .preview-url, .archivo-preview')
                        .forEach(n => n.innerHTML = '');

                    reindexarSecciones();
                };

                if (window.Swal) {
                    Swal.fire({
                        title: '¿Eliminar sección?',
                        text: 'Este cambio no se podrá deshacer.',
                        icon: 'warning',
                        showCancelButton: true,
                        confirmButtonColor: '#d33',
                        cancelButtonColor: '#3085d6',
                        confirmButtonText: 'Sí, eliminar',
                        cancelButtonText: 'Cancelar'
                    }).then(res => { if (res.isConfirmed) doDelete(); });
                } else {
                    if (confirm('¿Eliminar sección?')) doDelete();
                }
            });

            function getSeccionesActivas() {
                return Array.from(document.querySelectorAll('#contenedorSecciones .seccion'))
                    .filter(esSeccionActiva);
            }

            function esSeccionActiva(sec) {
                const eliminado = sec.querySelector('input[name="seccionEliminada[]"]');
                // activa si NO está marcada como eliminada y no está visualmente oculta
                return !(eliminado && eliminado.value === 'true') && sec.style.display !== 'none';
            }

            // Reindexa inputs file solo de secciones activas (coincide con tu backend)
            function reindexarSecciones() {
                const activas = getSeccionesActivas();
                activas.forEach((sec, idx) => {
                    const inputArchivo = sec.querySelector('input[type="file"].archivo-seccion');
                    if (inputArchivo) inputArchivo.name = `archivoSeccion[${idx}]`;
                });
                // Mantén el índice global coherente para nuevas secciones
                window.seccionIndex = activas.length;
            }
        })();

        /* =================== Eliminar archivo de sección =================== */
        document.addEventListener('click', function (e) {
            if (e.target.classList.contains('btn-eliminar-archivo')) {
                e.preventDefault();
                eliminarArchivoSeccionConfirm(e.target);
            }
        });
        function eliminarArchivoSeccionConfirm(boton) {
            const seccion = boton.closest('.seccion');
            if (!seccion) return;

            Swal.fire({
                title: '¿Eliminar archivo?',
                text: 'Se eliminará definitivamente al guardar.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#d33',
                cancelButtonColor: '#3085d6',
                confirmButtonText: 'Sí, eliminar',
                cancelButtonText: 'Cancelar'
            }).then((r) => {
                if (!r.isConfirmed) return;

                const campoEliminado = seccion.querySelector('input[name="archivoEliminado[]"]');
                if (campoEliminado) campoEliminado.value = 'true';

                const inputArchivo = seccion.querySelector('input[type="file"].archivo-seccion');
                if (inputArchivo) inputArchivo.value = '';

                const spanNombre = seccion.querySelector('.nombre-archivo');
                if (spanNombre) spanNombre.textContent = '';

                const previewDiv = seccion.querySelector('.preview-archivo');
                if (previewDiv) previewDiv.innerHTML = '';

                seccion.querySelectorAll('.btn-eliminar-archivo').forEach(b => b.remove());

                if (previewDiv) {
                    const info = document.createElement('small');
                    info.className = 'text-muted';
                    info.textContent = 'Archivo eliminado (pendiente de guardar).';
                    previewDiv.appendChild(info);
                }

                Swal.fire('Eliminado', 'El archivo fue marcado para eliminar.', 'success');
            });
        }

        /* =================== Preview imagen de grupo =================== */
        document.addEventListener("change", function (e) {
            const input = e.target;
            if (input.classList && input.classList.contains("archivo-imagen-grupo")) {
                const span = input.closest('.input-file-wrapper').querySelector(".nombre-archivo-imagen");
                const formGroup = input.closest('.form-group');
                const prev = formGroup.querySelector("#previewImagenGrupo");
                const archivo = input.files[0];
                span.textContent = archivo ? archivo.name : "";
                if (prev) prev.remove();
                if (archivo) {
                    const previewDiv = document.createElement("div");
                    previewDiv.id = "previewImagenGrupo";
                    previewDiv.className = "mt-2";
                    if (archivo.type.startsWith("image/")) {
                        const img = document.createElement("img");
                        img.src = URL.createObjectURL(archivo);
                        img.className = "img-fluid";
                        img.style.maxHeight = "200px";
                        previewDiv.appendChild(img);
                    } else {
                        previewDiv.innerHTML = `<div class="text-muted">Archivo seleccionado: ${archivo.name}</div>`;
                    }
                    const btnEliminar = document.createElement("button");
                    btnEliminar.type = "button";
                    btnEliminar.className = "btn btn-sm btn-outline-danger mt-2 ml-2 btn-eliminar-imggrupo";
                    btnEliminar.textContent = "Eliminar archivo";
                    btnEliminar.onclick = () => { input.value = ""; span.textContent = ""; previewDiv.remove(); };
                    previewDiv.appendChild(btnEliminar);
                    formGroup.appendChild(previewDiv);
                }
            }
        });

        /* =================== Cambio archivo de sección =================== */
        document.addEventListener("change", function (e) {
            const input = e.target;
            if (!input.classList) return;

            if (input.classList.contains("archivo-seccion")) {
                const seccion = input.closest(".seccion");
                if (!seccion) return;
                const nombreSpan = seccion.querySelector(".nombre-archivo");
                const previewDiv = seccion.querySelector(".preview-archivo");
                const f = input.files && input.files[0];

                if (nombreSpan) nombreSpan.textContent = f ? f.name : "";
                if (previewDiv) {
                    previewDiv.innerHTML = "";
                    if (f) {
                        const ext = (f.name.split('.').pop() || '').toLowerCase();
                        const url = URL.createObjectURL(f);
                        let html = "";
                        if (ext === "mp4") {
                            html = `<video width="100%" height="240" controls class="mt-2 archivo-preview"><source src="${url}" type="video/mp4"></video>`;
                        } else if (["jpg", "jpeg", "png", "gif", "webp"].includes(ext)) {
                            html = `<img src="${url}" class="img-fluid mt-2 archivo-preview" style="max-height:200px;" />`;
                        } else if (ext === "pdf") {
                            html = `<p class="archivo-preview"><i class="fas fa-file-pdf text-danger"></i> ${escapeHtml(f.name)}</p>`;
                        } else {
                            html = `<p class="archivo-preview"><i class="fas fa-file text-muted"></i> ${escapeHtml(f.name)}</p>`;
                        }
                        previewDiv.innerHTML = html;

                        const oldBtn = seccion.querySelector(".btn-eliminar-archivo");
                        if (oldBtn) oldBtn.remove();
                        const btn = document.createElement("button");
                        btn.type = "button";
                        btn.className = "btn btn-sm btn-outline-danger mt-2 ml-2 btn-eliminar-archivo";
                        btn.textContent = "Eliminar archivo";
                        previewDiv.appendChild(btn);
                    }
                }

                const inputUrl = seccion.querySelector(".input-url-seccion");
                const previewUrl = seccion.querySelector(".preview-url");
                if (inputUrl) inputUrl.value = "";
                if (previewUrl) previewUrl.innerHTML = "";
            }
        });

        /* =================== Guardando con Swal =================== */
        document.addEventListener("DOMContentLoaded", function () {
            const btnGuardar = document.getElementById("<%= btnGuardar.ClientID %>");
            if (btnGuardar) {
                btnGuardar.addEventListener("click", function () {
                    Swal.fire({
                        title: 'Guardando...',
                        html: '<div class="spinner-border text-success" role="status"></div><br><br>Subiendo archivos, por favor espera...',
                        allowOutsideClick: false,
                        allowEscapeKey: false,
                        showConfirmButton: false,
                        didOpen: () => { Swal.showLoading(); }
                    });
                });
            }
        });

        /* =================== LINKS =================== */
        (function () {
            const container = document.getElementById('docLinksContainer');
            const btnAdd = document.getElementById('btnAddDocLink');
            if (!container || !btnAdd) return;

            function addLinkRow(url = '', titulo = '') {
                const row = document.createElement('div');
                row.className = 'input-group mb-2';
                row.innerHTML = `
      <input type="url" name="docUrl[]" class="form-control"
             placeholder="https://enlace-al-documento"
             value="${(url || '').replace(/"/g, '&quot;')}" />
      <input type="text" name="docUrlTitulo[]" class="form-control"
             placeholder="Título (opcional)"
             value="${(titulo || '').replace(/"/g, '&quot;')}" />
      <div class="input-group-append">
        <button type="button" class="btn btn-outline-danger btnRemoveDocLink" title="Quitar">&times;</button>
      </div>`;
                container.appendChild(row);
                row.querySelector('.btnRemoveDocLink').addEventListener('click', function () {
                    container.removeChild(row);
                });
            }

            btnAdd.addEventListener('click', () => addLinkRow());

            const form = document.getElementById('form1') || document.querySelector('form');
            if (form) {
                form.addEventListener('submit', () => {
                    [...container.querySelectorAll('.input-group')].forEach(row => {
                        const url = row.querySelector('input[name="docUrl[]"]').value.trim();
                        const title = row.querySelector('input[name="docUrlTitulo[]"]').value.trim();
                        if (!url && !title) row.remove();
                    });
                });
            }
        })();

        /* =======================================================================
           REEMPLAZO: Documentación relacionada (ARCHIVOS) + mini-CRUD con fetch
           ======================================================================= */
        (function () {
            const inputVisible = document.getElementById('inputVisibleDocs');  // UX
            const aspUpload = document.getElementById('<%= fuDocsRelacionados.ClientID %>'); // backend
            const lista = document.getElementById('listaDocsRelacionados');
            const contador = document.getElementById('contadorDocs');

            // Estado local de selección
            let archivosSeleccionados = [];

            // Renderiza la lista con título editable (docFileTitulo[])
            function renderLista() {
                lista.innerHTML = '';
                if (!archivosSeleccionados.length) {
                    if (contador) contador.innerHTML = '<strong>0 archivo(s) seleccionado(s)</strong>';
                    return;
                }
                if (contador) contador.innerHTML = `<strong>${archivosSeleccionados.length} archivo(s) seleccionado(s)</strong>`;

                archivosSeleccionados.forEach((file, index) => {
                    let icono = '<i class="fas fa-file"></i>';
                    const ext = (file.name.split('.').pop() || '').toLowerCase();
                    if (ext === 'pdf') icono = '<i class="fas fa-file-pdf text-danger"></i>';
                    else if (ext === 'doc' || ext === 'docx') icono = '<i class="fas fa-file-word text-primary"></i>';
                    else if (ext === 'xls' || ext === 'xlsx') icono = '<i class="fas fa-file-excel text-success"></i>';
                    else if (ext === 'ppt' || ext === 'pptx') icono = '<i class="fas fa-file-powerpoint text-warning"></i>';

                    const base = file.name.replace(/\.[^/.]+$/, '');
                    const sugerido = base.replace(/[^a-zA-Z0-9_\- ]/g, '');

                    const row = document.createElement('div');
                    row.className = 'd-flex align-items-center mb-2';
                    row.style.border = '2px solid black';
                    row.style.padding = '6px';
                    row.innerHTML = `
        <span class="ml-2" style="flex-grow:1;">${icono} ${escapeHtml(file.name)}
          <div class="mt-1">
            <label class="small mb-1">Título</label>
            <input type="text" name="docFileTitulo[]" class="form-control form-control-sm" value="${escapeHtml(sugerido)}">
          </div>
        </span>
        <button type="button" class="btn btn-sm btn-danger ml-2" data-index="${index}">X</button>`;
                    lista.appendChild(row);
                });

                // wire de eliminar
                lista.querySelectorAll('button[data-index]').forEach(btn => {
                    btn.addEventListener('click', () => {
                        const idx = parseInt(btn.getAttribute('data-index'), 10);
                        archivosSeleccionados.splice(idx, 1);
                        syncAspUpload();
                        renderLista();
                    });
                });
            }

            // Sincroniza al ASP:FileUpload para que el servidor reciba los archivos
            function syncAspUpload() {
                const dt = new DataTransfer();
                archivosSeleccionados.forEach(f => dt.items.add(f));
                aspUpload.files = dt.files;
            }

            // Selección desde el input visible
            if (inputVisible) {
                inputVisible.addEventListener('change', function () {
                    const nuevos = Array.from(this.files);
                    for (let f of nuevos) {
                        if (f.size > 1073741824) { // 1GB
                            Swal.fire('Archivo demasiado grande', `El archivo "${f.name}" excede 1 GB.`, 'warning');
                            this.value = '';
                            return;
                        }
                    }
                    // evita duplicados por nombre + tamaño
                    nuevos.forEach(n => {
                        const dup = archivosSeleccionados.some(f => f.name === n.name && f.size === n.size);
                        if (!dup) archivosSeleccionados.push(n);
                    });
                    syncAspUpload();
                    renderLista();
                    this.value = '';
                });
            }

            // ----------------- Mini-CRUD (fetch a WebMethods) -----------------
            window.eliminarDocumento = async function (ruta, boton) {
                try {
                    const conf = await Swal.fire({
                        title: '¿Eliminar documento?',
                        text: 'Este cambio no se puede deshacer.',
                        icon: 'warning',
                        showCancelButton: true,
                        confirmButtonText: 'Sí, eliminar',
                        cancelButtonText: 'Cancelar'
                    });
                    if (!conf.isConfirmed) return;

                    const resp = await fetch('CargarMaterial.aspx/EliminarDocumentoRelacionado', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json; charset=utf-8' },
                        body: JSON.stringify({ ruta })
                    });
                    const data = await resp.json();
                    if (data && data.d === true) {
                        Swal.fire('Eliminado', 'El documento ha sido eliminado.', 'success');
                        if (boton) boton.closest('.archivo-previo').remove();
                    } else {
                        Swal.fire('Error', 'No se pudo eliminar el documento.', 'error');
                    }
                } catch (err) {
                    console.error(err);
                    Swal.fire('Error', 'Ocurrió un error inesperado.', 'error');
                }
            };

            window.guardarCambiosDocumento = async function (btn) {
                const card = btn.closest('.archivo-previo');
                if (!card) return;

                const id = parseInt(card.getAttribute('data-doc-id'), 10);
                const inputTitulo = card.querySelector('.input-doc-titulo');
                const inputUrl = card.querySelector('.input-doc-url'); // solo para links
                const nuevoTitulo = inputTitulo ? inputTitulo.value.trim() : '';
                let nuevaUrl = inputUrl ? inputUrl.value.trim() : null;

                if (inputUrl) {
                    if (!nuevaUrl) { Swal.fire('URL requerida', 'Debes ingresar una URL válida.', 'warning'); return; }
                    if (!/^https?:\/\//i.test(nuevaUrl)) nuevaUrl = 'https://' + nuevaUrl;
                }

                Swal.fire({ title: 'Guardando...', allowOutsideClick: false, allowEscapeKey: false, showConfirmButton: false, didOpen: () => Swal.showLoading() });

                try {
                    const resp = await fetch('CargarMaterial.aspx/ActualizarDocumentoRelacionado', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json; charset=utf-8' },
                        body: JSON.stringify({ id, nuevoTitulo, nuevaUrl })
                    });
                    const data = await resp.json();
                    Swal.close();

                    if (!data || data.d !== true) {
                        Swal.fire('No se pudo guardar', 'Revisa el título/URL e intenta nuevamente.', 'error');
                        return;
                    }

                    // refresca el enlace visible
                    const a = card.querySelector('a.btn.btn-outline-secondary');
                    if (a) {
                        const visible = nuevoTitulo || (nuevaUrl ? derivarNombreDesdeUrl(nuevaUrl) : a.textContent);
                        a.innerHTML = a.innerHTML.replace(/>[^<]*$/, '> ' + escapeHtml(visible));
                        if (nuevaUrl) a.setAttribute('href', nuevaUrl);
                    }

                    Swal.fire('¡Guardado!', 'Los cambios se aplicaron correctamente.', 'success');
                } catch (err) {
                    console.error(err);
                    Swal.close();
                    Swal.fire('Error', 'Ocurrió un error al guardar.', 'error');
                }
            };

            // Utils locales
            function derivarNombreDesdeUrl(u) {
                try { const x = new URL(u); return (x.host + x.pathname).replace(/\/$/, ''); } catch { return u; }
            }
        })();

        /* =================== Refuerzos de UX =================== */
        document.addEventListener('input', function (e) {
            if (e.target && e.target.classList.contains('input-url-seccion')) {
                const seccion = e.target.closest('.seccion');
                const titulo = seccion ? seccion.querySelector('input[name="titulo[]"]') : null;
                const url = e.target.value.trim();
                if (titulo && !titulo.value.trim() && /^https?:\/\//i.test(url)) {
                    titulo.value = derivarNombreDesdeUrl(url);
                }
            }
        });

        // Necesario si sigues usando PageMethods en otras partes (no afecta fetch)
        try {
            Sys.WebForms.PageRequestManager.getInstance()._initialize('ScriptManager1', document.getElementById('form1'));
        } catch { }

        function escapeHtml(s) { return s.replace(/[&<>"']/g, m => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m])); }
        function derivarNombreDesdeUrl(u) { try { const x = new URL(u); return (x.host + x.pathname).replace(/\/$/, ''); } catch{ return u; } }
    </script>








</asp:Content>
