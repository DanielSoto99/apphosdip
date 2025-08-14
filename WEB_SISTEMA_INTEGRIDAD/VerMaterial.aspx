<%@ Page Title="Sistema de Integridad" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterSistemaIntegridad.Master" CodeBehind="VerMaterial.aspx.vb" Inherits="WEB_SISTEMA_INTEGRIDAD.VerMaterial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Montserrat&display=swap" rel="stylesheet">
    <style>

body {
    font-family: 'Montserrat', sans-serif;
    font-size: 10pt;
}

/* TITULO GENERAL CENTRADO */
.titulo-centro {
    text-align: center;
    margin-bottom: 30px;
    font-weight: bold;
    color: #2c3e50;
}

/* BOTÓN LINK */
.btn-link {
    display: block;
    margin-bottom: 10px;
}

/* HR AZUL */
hr.azul {
    border-top: 2px solid #1565c0;
    width: 700px;
}

/* VARIABLES */
:root {
    --Azul: #1565c0;
}

/* ENCABEZADO DE MATERIAL */
.encabezado-material {
    position: relative;
    border: 2px solid #4CAF50;
    border-radius: 10px;
    overflow: hidden;
    box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
}

/* IMAGEN DE BANNER */
.img-banner {
    width: 100%;
    height: 250px;
    object-fit: cover;
    display: block;
}

/* TÍTULO SOBRE IMAGEN */
.titulo-sobre-imagen {
    position: absolute;
    bottom: 20px;
    left: 20px;
    background-image: linear-gradient(to right, #A5C63A, #4CBAB5);
    color: white;
    padding: 8px 20px;
    font-size: 1.5rem;
    font-weight: bold;
    border-radius: 5px;
    box-shadow: 0 3px 6px rgba(0,0,0,0.2);
}

/* TITULOS CELESTE */
.titulo-celeste {
    color: #4CBAB5;
    font-weight: bold;
}

/* VIDEO */
video {
    max-height: 480px;
    background: #000;
}

  .desc-material{
    color:#000 !important;     /* negro */
    font-weight:400;           /* normal, sin bold */
    font-family:Montserrat, sans-serif;
    font-size:12pt;
    line-height:1.6;           /* opcional: mejor lectura */
  }



    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <asp:Literal ID="litContenido" runat="server" />
    </div>


    <script type="text/javascript">
    $(document).ready(function () {
        $('.modal').on('shown.bs.modal', function () {
            const video = $(this).find('video').get(0);
            if (video) {
                video.play();
            }
        });

        $('.modal').on('hidden.bs.modal', function () {
            const video = $(this).find('video').get(0);
            if (video) {
                video.pause();
                video.currentTime = 0; // Reinicia el video si deseas
            }
        });
        });

        
(function($){
  function addParams(u, obj){
    try{
      var url = new URL(u, window.location.origin);
      Object.keys(obj).forEach(function(k){ url.searchParams.set(k, obj[k]); });
      return url.toString();
    }catch(e){
      var sep = u.indexOf('?') > -1 ? '&' : '?';
      var s = Object.keys(obj).map(function(k){ return encodeURIComponent(k)+'='+encodeURIComponent(obj[k]); }).join('&');
      return u + sep + s;
    }
  }

  function toAutoplay(u){
    try{
      var a = document.createElement('a');
      a.href = u;
      var h = (a.hostname || '').toLowerCase();
      var p = a.pathname || '';

      // YouTube
      if (h.indexOf('youtu.be') > -1) {
        var id = p.replace(/^\/+/, '');
        return 'https://www.youtube.com/embed/' + id + '?rel=0&modestbranding=1&autoplay=1&mute=1';
      }
      if (h.indexOf('youtube.com') > -1) {
        if (p.indexOf('/embed/') === 0) {
          return addParams(u, { autoplay: 1, mute: 1 });
        }
        // /watch?v=...
        try{
          var params = new URL(u, window.location.origin).searchParams;
          var id = params.get('v');
          if (id) return 'https://www.youtube.com/embed/' + id + '?rel=0&modestbranding=1&autoplay=1&mute=1';
        }catch(e){}
      }

      // Vimeo
      if (h.indexOf('vimeo.com') > -1) {
        var m = p.match(/\/(?:video\/)?(\d+)/);
        if (m) return 'https://player.vimeo.com/video/' + m[1] + '?autoplay=1&muted=1';
        return addParams(u, { autoplay: 1 });
      }

      // Google Drive (file preview)
      if (h.indexOf('drive.google.com') > -1 && p.indexOf('/file/d/') > -1) {
        var id = p.split('/file/d/')[1].split('/')[0];
        return 'https://drive.google.com/file/d/' + id + '/preview';
      }

      // Genérico
      return addParams(u, { autoplay: 1 });
    } catch(e) {
      return u;
    }
  }

  function initIframe($iframe){
    var src = $iframe.attr('src') || $iframe.data('src') || '';
    if (!src) return;
    // guardamos la URL base (sin autoplay) y evitamos cargar hasta abrir el modal
    $iframe.attr('data-base-src', src);
    $iframe.attr('src', '');
  }

  function loadAutoplay($iframe){
    var base = $iframe.attr('data-base-src') || $iframe.data('src') || '';
    if (!base) return;
    var play = toAutoplay(base);
    if ($iframe.attr('src') !== play) {
      $iframe.attr('src', play);
    }
  }

  function stopIframe($iframe){
    var cur = $iframe.attr('src') || '';
    if (cur) {
      // opcional: conservar última URL como base para reabrir
      $iframe.attr('data-base-src', cur);
      $iframe.attr('src', '');
    }
  }

  $(function(){
    // Inicializa todos los iframes dentro de modales
    $('.modal iframe').each(function(){ initIframe($(this)); });

    // Al abrir modal: activar iframes y reproducir videos locales
    $('.modal').on('shown.bs.modal', function(){
      $(this).find('iframe').each(function(){ loadAutoplay($(this)); });
      $(this).find('video').each(function(){ try { this.play(); } catch(e) {} });
    });

    // Al cerrar modal: apagar iframes y pausar videos locales
    $('.modal').on('hidden.bs.modal', function(){
      $(this).find('iframe').each(function(){ stopIframe($(this)); });
      $(this).find('video').each(function(){ try { this.pause(); this.currentTime = 0; } catch(e) {} });
    });
  });
})(jQuery);
</script>
</asp:Content>
