<%@ Page Title="Sistema de Integridad" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterSistemaIntegridad.Master" CodeBehind="MostrarMaterial.aspx.vb" Inherits="WEB_SISTEMA_INTEGRIDAD.MostrarMaterial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Font Awesome e importación de fuente Montserrat -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <link href="https://fonts.googleapis.com/css2?family=Montserrat&display=swap" rel="stylesheet">
    <style>
        body {
            font-family: 'Montserrat', sans-serif;
            font-size: 10pt; /* equivalente al primer estilo */
        }


        .titulo-centro {
            text-align: center;
            margin-bottom: 10px;
            font-weight: bold;
            color: #2c3e50;
        }

        .sidebar-menu, .main-sidebar {
            font-size: 10pt;
            font-family: Arial, sans-serif;
        }


        .subtitulo-centro {
            text-align: center;
            margin-bottom: 30px;
            color: #7b8a8b;
            font-size: 1.1rem;
        }

        .btn-custom {
            padding: 15px;
            text-align: center;
            border-radius: 15px;
            font-weight: bold;
            font-size: 1rem;
            box-shadow: 0 2px 8px rgba(0,0,0,0.05);
            transition: all 0.3s ease;
            cursor: pointer;
            display: block;
            text-decoration: none;
        }

            .btn-custom:hover {
                transform: scale(1.03);
                background-color: #ffffff;
                color: inherit;
                box-shadow: 0 4px 16px rgba(0,0,0,0.1);
                text-decoration: none;
            }

        .btn-green {
            background-color: #e8f5e9;
            color: #2e7d32;
            border: 2px solid #66bb6a;
        }

        .btn-red {
            background-color: #ffebee;
            color: #c62828;
            border: 2px solid #ef5350;
        }

        .btn-blue {
            background-color: #e3f2fd;
            color: #1565c0;
            border: 2px solid #42a5f5;
        }

        .btn-cyan {
            background-color: #e0f7fa;
            color: #00838f;
            border: 2px solid #4dd0e1;
        }

        .card {
            border-radius: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.05);
            height: 100%;
        }

        .fade-in {
            animation: fadeIn 0.8s ease-in;
        }

        hr.azul {
            border-top: 2px solid #1565c0;
            width: 100px;
        }

        .btn-volver {
            background-color: #fff3cd;
            color: #856404;
            border: 2px dashed #ffeeba;
            font-weight: bold;
            padding: 15px;
            text-align: center;
            border-radius: 15px;
            transition: all 0.3s ease;
            display: block;
            text-decoration: none;
        }

            .btn-volver:hover {
                background-color: #fff8e1;
                text-decoration: none;
                transform: scale(1.03);
            }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <h1 class="titulo-centro">Sistema de Integridad HOSDIP</h1>
        <p class="subtitulo-centro">Promoviendo el respeto, la transparencia y la ética institucional</p>

        <!-- Botones con tarjetas -->
        <div class="row g-3 mb-4 row-cols-1 row-cols-sm-2 row-cols-md-3">
            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=comité de integridad" class="btn-custom btn-green">
                            <i class="fas fa-users"></i>
                            <br />
                            COMITÉ DE INTEGRIDAD
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=ley karin" class="btn-custom btn-red">
                            <i class="fas fa-gavel"></i>
                            <br />
                            LEY KARIN
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=ceal-sm" class="btn-custom btn-red">
                            <i class="fas fa-hospital"></i>
                            <br />
                            CEAL-SM
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=reglamento interno del orden, higiene y seguridad" class="btn-custom btn-blue">
                            <i class="fas fa-file-alt"></i>
                            <br />
                            REGLAMENTO INTERNO DEL ORDEN, HIGIENE Y SEGURIDAD
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=código de ética" class="btn-custom btn-blue">
                            <i class="fas fa-balance-scale"></i>
                            <br />
                            CÓDIGO DE ÉTICA
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=protección a la maternidad" class="btn-custom btn-green">
                            <i class="fas fa-baby"></i>
                            <br />
                            PROTECCIÓN A LA MATERNIDAD
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=declaración, interés y patrimonio" class="btn-custom btn-green">
                            <i class="fas fa-id-card"></i>
                            <br />
                            DECLARACIÓN, INTERÉS Y PATRIMONIO
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=transparencia y lobby" class="btn-custom btn-red">
                            <i class="fas fa-university"></i>
                            <br />
                            TRANSPARENCIA Y LOBBY
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=unidad y análisis financiero" class="btn-custom btn-red">
                            <i class="fas fa-chart-line"></i>
                            <br />
                            UNIDAD Y ANÁLISIS FINANCIERO
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=compras públicas" class="btn-custom btn-blue">
                            <i class="fas fa-shopping-cart"></i>
                            <br />
                            COMPRAS PÚBLICAS
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="VerMaterial.aspx?grupo=participación ciudadana" class="btn-custom btn-cyan">
                            <i class="fas fa-comments"></i>
                            <br />
                            PARTICIPACIÓN CIUDADANA
                        </a>
                    </div>
                </div>
            </div>

            <div class="col">
                <div class="card fade-in">
                    <div class="card-body text-center">
                        <a href="http://168.88.162.229/app_new_intranet/Default.aspx" class="btn-custom btn-volver">
                            <i class="fas fa-arrow-left"></i>
                            <br />
                            VOLVER ATRÁS
                        </a>
                    </div>
                </div>
            </div>
        </div>

        <!-- Literal para contenido dinámico -->
        <asp:Literal ID="litContenido" runat="server" />
    </div>
</asp:Content>
