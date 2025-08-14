<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Default.aspx.vb" Inherits="WEB_SISTEMA_INTEGRIDAD._Default" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link rel="shortcut icon" href="Images/favicon.ico" type="image/x-icon" />
    <title>Login</title>
    <!-- Estilos -->
    <link href="dist\css\adminlte.css" rel="stylesheet" />
    <link href="Librerias/FontAwesone-5.13/css/all.min.css" rel="stylesheet" />
    <link href="Librerias/Toast/build/toastr.css" rel="stylesheet" />
    <link href="Css/Login.css" rel="stylesheet" />

    <!-- Scripts -->
    <script src="Librerias/Jquery-3.7.1/Jquery3.7.1.js"></script>
    <script src="Librerias/bootstrap-4.4.1/js/bootstrap.bundle.min.js"></script>
    <script src="Librerias/FontAwesone-5.13/js/all.min.js"></script>
    <script src="Librerias/Toast/build/toastr.min.js"></script>

</head>
<body>
    <div class="py-5"></div>

    <div class="container" style="text-align: center;">
        <div class="login">
            <img src="Images/logo_head.png" class="img-fluid" />
            <!-- Título del a aplicación que se verá en el Login -->
            <p class="app-login">Plataforma Sistema de Integridad</p>
            <form id="form1" runat="server">
                <div class="input-group mb-3">
                    <div class="input-group-append">
                        <div class="input-group-text">
                            <span class="fas fa-user"></span>
                        </div>
                    </div>
                    <input type="text" id="TxtUsuario" runat="server" class="form-control" placeholder="Usuario" onpaste="return false" maxlength="8" onkeypress="return justNumbers(event);" required>
                </div>
                <div class="py-2"></div>
                <div class="input-group mb-3">
                    <div class="input-group-append">
                        <div class="input-group-text">
                            <span class="fas fa-lock"></span>
                        </div>
                    </div>
                    <input type="password" id="TxtPass" runat="server" class="form-control" placeholder="Contraseña" onpaste="return false" required />
                </div>
                <p><small class="text-muted">Recuerde: Su usuario es su rut, sin puntos, sin guión ni dígito verificador.</small></p>
                <button type="button" id="BtnLogin" runat="server" class="btn btn-info btn-login" onserverclick="BtnLogin_Click">Ingresar</button>
            </form>
        </div>
    </div>

</body>

</html>
