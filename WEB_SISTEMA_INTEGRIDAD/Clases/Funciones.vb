Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Web.HttpServerUtility
Imports System.Drawing


Public Class Funciones
    Public Function EjecutarSqlColection(ByVal aoSql As Collection) As String
        Dim loTr As SqlTransaction,
            loCon As New Conexion(),
            loConn As New SqlConnection(),
            loCmd As New SqlCommand(),
            lsRet As String,
            i As Integer

        loConn.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString
        loConn.Open()
        loTr = loConn.BeginTransaction
        loCmd.Connection = loConn
        loCmd.Transaction = loTr

        Try
            For i = 1 To aoSql.Count
                loCmd.CommandText = aoSql(i)
                loCmd.ExecuteNonQuery()
            Next
            loTr.Commit()
            lsRet = ""
        Catch e As Exception
            lsRet = e.Message & " " & aoSql(i)
            loTr.Rollback()
        Finally
            loConn.Close()
        End Try
        Return lsRet
    End Function



    Public Function Paciente_VerHOSCAR_Docu_Traslado_holder(ByVal RutPac As Integer, ByVal Fech_tras2Atras As String) As StringBuilder
        Try

            Dim html_Infopac As New StringBuilder()
            Dim oConexion As New Conexion
            Dim dt As DataTable
            Dim str_cadena As String = ""
            Dim i As Integer
            Dim FechaHoy As String = Bsc_SoloFecha_Servidor()

            If IsNothing(RutPac) Or RutPac < 1 Then
                html_Infopac.Append("<div Class=""box"">")
                html_Infopac.Append("<div Class=""box-header With-border"">")
                html_Infopac.Append("<h3 Class=""box-title"">Error</h3>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div Class=""box-body"">")
                html_Infopac.Append("<strong>ERROR al recuperar Documento Proa (Contactese con el Administrador)</strong>")
                html_Infopac.Append("</div><!-- /.box-body -->")
                html_Infopac.Append("</div><!-- /.box -->")
                Return (html_Infopac)
                Exit Function
            End If


            str_cadena = " Select TOP 1*" &
                         " From DB_TRASLADOS.Dbo.M_TRASLADO" &
                         " Where RUT=" & RutPac &
                         " And Estado =2" &
                         " And fecha BETWEEN '" & Fech_tras2Atras & "'" &
                         " AND '" & FechaHoy & "'" &
                         " ORDER BY fecha DESC"


            ' InputBox("", "", str_cadena)
            dt = oConexion.GetInsumos(str_cadena)

            If dt.Rows.Count = 0 Then
                html_Infopac.Append("<div Class=""box"">")
                html_Infopac.Append("<div Class=""box-header With-border"">")
                html_Infopac.Append("<h3 Class=""box-title"">Error</h3>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div Class=""box-body"">")
                html_Infopac.Append("<strong>NO se encontrarón documento traslado Hoscar</strong>")
                html_Infopac.Append("</div><!-- /.box-body -->")
                html_Infopac.Append("</div><!-- /.box -->")
                Return (html_Infopac)
                Exit Function
            End If

            Dim PacNom As String = Bsc_y_retorna_CMP("top 1 (Rtrim(Ltrim(nombres)) + ' ' + Rtrim(Ltrim(paterno)) + ' ' + Rtrim(Ltrim(materno))) as PACIENTE",
                                                     " dbhospital.dbo.V_INFORMACIONES",
                                                     " Rut=" & RutPac &
                                                     " ORDER BY fecegreso  DESC")


            'html_Infopac.Append("<div class=""modal-header"">")
            'html_Infopac.Append("<button type=""button"" class=""close"" data-dismiss=""modal"" aria-label=""Close"">")
            'html_Infopac.Append("<span aria-hidden=""true"">&times;</span>")
            'html_Infopac.Append("</button>")
            'html_Infopac.Append("<div class=""container-fluid"">")
            'html_Infopac.Append("<a href=""#"">")
            'html_Infopac.Append("<h5 class=""box-title"">")
            'html_Infopac.Append("<i class=""fa fa-ambulance fa-2x ""></i> &nbsp;Traslado Hoscar/Hdipreca " & " (&nbsp;<strong>" & UCase(PacNom) & "&nbsp)</strong>")
            'html_Infopac.Append("</h5>")
            'html_Infopac.Append("</a>")
            'html_Infopac.Append("</div>")
            'html_Infopac.Append("</div>")



            '
            'html_Infopac.Append("<i class=""fa fa-leanpub""></i>&nbsp;" & " PACIENTE :&nbsp;<strong>" & UCase(PacNom) & "&nbsp</strong>")
            '
            'html_Infopac.Append("</h5>")
            'html_Infopac.Append("</div>")

            'html_Infopac.Append("<div Class=""modal-body"">")

            For i = 0 To dt.Rows.Count - 1


                '/// FIN  Cheched CULTIVOS

                'html_Infopac.Append("<div class=""box-body"">")



                '/// cuerpo



                Dim _hta As String = ""
                If UCase(Trim(dt.Rows(i).Item("hta"))) = 1 Then
                    _hta = "SI"
                Else
                    _hta = "NO"
                End If

                Dim _TXaCTO As String = ""
                If UCase(Trim(dt.Rows(i).Item("rut"))) = 1 Then
                    _TXaCTO = "SI"
                Else
                    _TXaCTO = "NO"
                End If

                Dim _DM As String = ""
                If UCase(Trim(dt.Rows(i).Item("DM"))) = 1 Then
                    _DM = "SI"
                Else
                    _DM = "NO"
                End If

                Dim _OH As String = ""
                If UCase(Trim(dt.Rows(i).Item("OH"))) = 1 Then
                    _OH = "SI"
                Else
                    _OH = "NO"
                End If

                Dim _Tabaco As String = ""
                If UCase(Trim(dt.Rows(i).Item("Tabaco"))) = 1 Then
                    _Tabaco = "SI"
                Else
                    _Tabaco = "NO"
                End If

                Dim _Cancer As String = ""
                If UCase(Trim(dt.Rows(i).Item("Cancer"))) = 1 Then
                    _Cancer = "SI"
                Else
                    _Cancer = "NO"
                End If


                html_Infopac.Append("")
                html_Infopac.Append("<!-- /.box- Ingreso N1 -->")
                html_Infopac.Append("<div class=""row"">")
                html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Fecha</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Fecha"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Institución</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("institucion"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Acto Servicio</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(_TXaCTO) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Rut</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("rut"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Cmc</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("cmc"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<!-- /.box- Ingreso N1  -->")
                html_Infopac.Append("")

                html_Infopac.Append("")
                html_Infopac.Append("<!-- /.box- Ingreso N2  -->")
                html_Infopac.Append("<div class=""row"">")
                html_Infopac.Append("<div class=""col-md-12 col-sm-12 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Diagnóstico</span>")
                html_Infopac.Append("<textarea name=""textarea"" class=""form-control"" rows=""5"" style=""margin: 0px -30.5px 0px 0px; resize: none;"" >" & Replace(UCase(Trim(dt.Rows(i).Item("Diagnostico"))), "\R\N", "") & "</textarea>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<!-- /.box- Ingreso N2  -->")
                html_Infopac.Append("")

                html_Infopac.Append("<!-- /. Mórbidos TITULO -->")
                html_Infopac.Append("<h5 class=""timeline-header""> <i class=""fa fa-stethoscope""><a href=""#""></a>&nbsp;Antecedentes Mórbidos</i></h6>")
                html_Infopac.Append("<!-- /.Mórbidos TITULO -->")

                html_Infopac.Append("")
                html_Infopac.Append("<!-- /.Mórbidos DETALLE n1 -->")
                html_Infopac.Append("<div class=""row"">")
                html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>HTA</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & _hta & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>DM</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & _DM & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>OH</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & _OH & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Tabaco</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & _Tabaco & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Cáncer</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & _Cancer & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<!-- /.Mórbidos DETALLE n1 -->")
                html_Infopac.Append("")

                If Replace(UCase(Trim(dt.Rows(i).Item("alergias"))), "\R\N", "") <> "" And
                     Replace(UCase(Trim(dt.Rows(i).Item("Otros"))), "\R\N", "") <> "" Then
                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.Mórbidos DETALLE n2 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-4 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Alergias</span>")
                    html_Infopac.Append("<textarea name=""textarea"" class=""form-control"" rows=""5"" style=""margin: 0px -30.5px 0px 0px; resize: none;"" >" & Replace(UCase(Trim(dt.Rows(i).Item("alergias"))), "\R\N", "") & "</textarea>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-8 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Otros</span>")
                    html_Infopac.Append("<textarea name=""textarea"" class=""form-control"" rows=""5"" style=""margin: 0px -30.5px 0px 0px; resize: none;"" >" & Replace(UCase(Trim(dt.Rows(i).Item("Otros"))), "\R\N", "") & "</textarea>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.Mórbidos DETALLE n2 -->")
                    html_Infopac.Append("")

                End If

                html_Infopac.Append("")
                html_Infopac.Append("<!-- /.box- Ingreso N3  -->")
                html_Infopac.Append("<div class=""row"">")
                html_Infopac.Append("<div class=""col-md-12 col-sm-12 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Anamnesis</span>")
                html_Infopac.Append("<textarea name=""textarea"" class=""form-control"" rows=""5"" style=""margin: 0px -30.5px 0px 0px; resize: none;"" >" & Replace(UCase(Trim(dt.Rows(i).Item("anamnesis"))), "\R\N", "") & "</textarea>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<!-- /.box- Ingreso N3  -->")
                html_Infopac.Append("")

                html_Infopac.Append("<!-- /. SIGNOS VITALES TITULO -->")
                html_Infopac.Append("<h5 class=""timeline-header""> <i class=""fa fa-heartbeat""><a href=""#""></a>&nbsp;Signos Vitales</i></h6>")
                html_Infopac.Append("<!-- /.SIGNOS VITALES TITULO -->")

                html_Infopac.Append("")
                html_Infopac.Append("<!-- /.SIGNOS VITALES DETALLE n1 -->")
                html_Infopac.Append("<div class=""row"">")
                html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>P. Arterial</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("presion1"))) & "/" & UCase(Trim(dt.Rows(i).Item("presion2"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>PAM</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("PAM"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>FC</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("FC"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Temperatura</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Temperatura"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>FR</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("FR"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<!-- /.SIGNOS VITALES DETALLE n1 -->")
                html_Infopac.Append("")

                html_Infopac.Append("")
                html_Infopac.Append("<!-- /.SIGNOS VITALES DETALLE n2 -->")
                html_Infopac.Append("<div class=""row"">")
                html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>SAT-02</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("SAT02"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>FI-02</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("FI02"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Eva</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Eva"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-2 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Glasgow</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Glasgow"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>HGT</span>")
                html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("HGT"))) & """ readonly=""readonly"" >")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<!-- /.SIGNOS VITALES DETALLE n2 -->")
                html_Infopac.Append("")


                html_Infopac.Append("")
                html_Infopac.Append("<!-- /.box- Ingreso N5  -->")
                html_Infopac.Append("<div class=""row"">")
                html_Infopac.Append("<div class=""col-md-12 col-sm-12 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Evaluación de Enfermería</span>")
                html_Infopac.Append("<textarea name=""textarea"" class=""form-control"" rows=""3"" style=""margin: 0px -30.5px 0px 0px; resize: none;"" >" & Replace(UCase(Trim(dt.Rows(i).Item("Evaluacion_Enfermeria"))), "\R\N", "") & "</textarea>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<!-- /.box- Ingreso N3  -->")
                html_Infopac.Append("")


                'TRATAMIENTO ADMINISTRADO

                If UCase(Trim(dt.Rows(i).Item("Tratamiento_1"))) <> "" Then

                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADOS TITULO -->")
                    html_Infopac.Append("<h5 class=""timeline-header""> <i class=""fa  fa-medkit""><a href=""#""></a>&nbsp;Tratamiento Administrado</i></h6>")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO TITULO -->")


                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n1 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Tratamiento</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Tratamiento_1"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Vía</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Via_1"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Dosis</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Dosis_1"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Hora</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Hora_1"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n1 -->")
                    html_Infopac.Append("")

                End If


                If UCase(Trim(dt.Rows(i).Item("Tratamiento_2"))) <> "" Then

                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n2 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Tratamiento</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Tratamiento_2"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Vía</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Via_2"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Dosis</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Dosis_2"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Hora</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Hora_2"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n2 -->")
                    html_Infopac.Append("")

                End If


                If UCase(Trim(dt.Rows(i).Item("Tratamiento_3"))) <> "" Then

                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n3 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Tratamiento</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Tratamiento_3"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Vía</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Via_3"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Dosis</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Dosis_3"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Hora</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Hora_3"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n3 -->")
                    html_Infopac.Append("")

                End If

                If UCase(Trim(dt.Rows(i).Item("Tratamiento_4"))) <> "" Then

                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n4 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Tratamiento</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Tratamiento_4"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Vía</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Via_4"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Dosis</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Dosis_4"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Hora</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Hora_4"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n4 -->")
                    html_Infopac.Append("")

                End If

                If UCase(Trim(dt.Rows(i).Item("Tratamiento_5"))) <> "" Then

                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n5 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Tratamiento</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Tratamiento_5"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Vía</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Via_5"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Dosis</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Dosis_5"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Hora</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Hora_5"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n5 -->")
                    html_Infopac.Append("")

                End If


                If UCase(Trim(dt.Rows(i).Item("Tratamiento_6"))) <> "" Then

                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n6 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Tratamiento</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Tratamiento_6"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Vía</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Via_6"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Dosis</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Dosis_6"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Hora</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Hora_6"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.TRATAMIENTO ADMINISTRADO n6 -->")
                    html_Infopac.Append("")

                End If


                'TRATAMIENTO ADMINISTRADO


                'TRATAMIENTO VIAS

                If UCase(Trim(dt.Rows(i).Item("Via_Calibre"))) <> "" Then

                    html_Infopac.Append("<!-- /.VÍAS TITULO -->")
                    html_Infopac.Append("<h5 class=""timeline-header""> <i class=""fa fa-flag""><a href=""#""></a>&nbsp;Vías de Administración</i></h6>")
                    html_Infopac.Append("<!-- /.VÍAS TITULO -->")


                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.VÍAS n1 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>&nbsp;</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;VÍA"" readonly=""readonly"" style='background-color: #E0E2E9;border: 1px solid #ccc' >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Calibre</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Via_Calibre"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Ubicación</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Via_Ubicacion"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Fecha</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Via_Fecha"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.VÍAS n1 -->")
                    html_Infopac.Append("")
                End If


                If UCase(Trim(dt.Rows(i).Item("Sng_Calibre"))) <> "" Then

                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.Sng_Calibre n2 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>&nbsp;</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;SNG"" readonly=""readonly"" style='background-color: #E0E2E9;border: 1px solid #ccc' >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Calibre</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Sng_Calibre"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Ubicación</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Sng_Ubicacion"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Fecha</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Sng_Fecha"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.Sng_Calibre n1 -->")
                    html_Infopac.Append("")
                End If


                If UCase(Trim(dt.Rows(i).Item("Sny_Calibre"))) <> "" Then

                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.Sny_Calibre n3 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>&nbsp;</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;SNY"" readonly=""readonly"" style='background-color: #E0E2E9;border: 1px solid #ccc' >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Calibre</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Sny_Calibre"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Ubicación</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Sny_Ubicacion"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Fecha</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("Sny_Fecha"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.Sny_Calibre n3 -->")
                    html_Infopac.Append("")
                End If


                If UCase(Trim(dt.Rows(i).Item("Sny_Calibre"))) <> "" Then

                    html_Infopac.Append("")
                    html_Infopac.Append("<!-- /.Sonda Foley n4 -->")
                    html_Infopac.Append("<div class=""row"">")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>&nbsp;</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;Sonda Foley"" readonly=""readonly"" style='background-color: #E0E2E9;border: 1px solid #ccc' >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Calibre</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("SFoley_Calibre"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Ubicación</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("SFoley_Ubicacion"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<div class=""col-md-3 col-sm-6 col-xs-12"">")
                    html_Infopac.Append("<div class=""form-group"" > ")
                    html_Infopac.Append("<span>Fecha</span>")
                    html_Infopac.Append("<input type=""text"" Class=""form-control input-sm""  value=""&nbsp;" & UCase(Trim(dt.Rows(i).Item("SFoley_Fecha"))) & """ readonly=""readonly"" >")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("</div>")
                    html_Infopac.Append("<!-- /.Sonda Foley n4 -->")
                    html_Infopac.Append("")
                End If

                'TRATAMIENTO vias

                html_Infopac.Append("")
                html_Infopac.Append("<!-- /.box- Ingreso N6  -->")
                html_Infopac.Append("<div class=""row"">")
                html_Infopac.Append("<div class=""col-md-12 col-sm-12 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Indicación Médica de Traslado</span>")
                html_Infopac.Append("<textarea name=""textarea"" class=""form-control"" rows=""3"" style=""margin: 0px -30.5px 0px 0px; resize: none;"" >" & Replace(UCase(Trim(dt.Rows(i).Item("indicaciones"))), "\R\N", "") & "</textarea>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<!-- /.box- Ingreso N6  -->")
                html_Infopac.Append("")

                html_Infopac.Append("")
                html_Infopac.Append("<!-- /.box- Ingreso N7 -->")
                html_Infopac.Append("<div class=""row"">")
                html_Infopac.Append("<div class=""col-md-12 col-sm-12 col-xs-12"">")
                html_Infopac.Append("<div class=""form-group"" > ")
                html_Infopac.Append("<span>Otras Observaciones</span>")
                html_Infopac.Append("<textarea name=""textarea"" class=""form-control"" rows=""3"" style=""margin: 0px -30.5px 0px 0px; resize: none;"" >" & Replace(UCase(Trim(dt.Rows(i).Item("Otras_Observaciones"))), "\R\N", "") & "</textarea>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("</div>")
                html_Infopac.Append("<!-- /.box- Ingreso N7  -->")
                html_Infopac.Append("")

                '/// cuerpo





                'html_Infopac.Append("</div><!-- /.box-body -->")

            Next

            'html_Infopac.Append("</div><!-- /.box -->")

            'html_Infopac.Append("<div class=""box-footer"">")
            'html_Infopac.Append("&nbsp;")
            'html_Infopac.Append("</div><!-- /.box-footer-->")
            'html_Infopac.Append("</div><!-- /.box -->")

            'InputBox("", "", html_Infopac.ToString)

            Return (html_Infopac)

        Catch e As Exception
            'Return e.Message
        Finally

        End Try
    End Function
    Public Function SeparaComas(ByVal asTexto As String, Optional ByVal asSeparador As String = ",") As Collection

        Dim loCol As New Collection
        Dim liIni, liFin As Integer
        Dim lsValor As String

        If Trim(asTexto) = "" Then Return loCol

        asTexto = Trim(asTexto)

        If Mid(asTexto, Len(asTexto), 1) <> asSeparador Then
            asTexto = asTexto & ","
        End If

        liIni = InStr(liFin + 1, asTexto, asSeparador)

        Do While liIni > 0

            lsValor = Mid(asTexto, liFin + 1, liIni - (liFin + 1))

            loCol.Add(lsValor)

            liFin = liIni

            liIni = InStr(liFin + 1, asTexto, asSeparador)

        Loop

        Return loCol

    End Function

    Public Function EnviarMail(ByVal RutaArchivo As String,
                               ByVal CtasMail As String,
                               ByVal TituloEmail As String,
                               ByVal Cuerpo_Email As String,
                               ByVal Tipo_Respuesta As String,
                               ByVal Envia_Archivo_respuesta As String) As String

        Dim _RutaArchivo As String = RutaArchivo
        Dim lsHost As String = "smtp-relay.gmail.com."
        Dim _collection_Email As New Collection

        _collection_Email = SeparaComas(CtasMail, ",")

        Dim CollectionItem As Object
        For Each CollectionItem In _collection_Email
            ' Perform desired processing on each item.
            Envia_Correo_por_CollectionPROA_Finalizado(CollectionItem.ToString, _RutaArchivo, lsHost, TituloEmail, Cuerpo_Email, Tipo_Respuesta, Envia_Archivo_respuesta)
        Next CollectionItem

        Return 0
    End Function

    Public Function Envia_Correo_por_CollectionPROA_Finalizado(ByVal _CtraEmail As String,
                                                               ByVal _RutaArchivo As String,
                                                               ByVal lsHost As String,
                                                               ByVal TituloEmail As String,
                                                               ByVal Cuerpo_Email As String,
                                                               ByVal Tipo_Respuesta As String,
                                                               ByVal Envia_Archivo_respuesta As String) As String

        Dim lsFrom As String = TituloEmail & "<noreply@Hospitaldipreca.cl>"
        Dim oMsg As New System.Net.Mail.MailMessage(lsFrom, _CtraEmail, TituloEmail, Cuerpo_Email)

        If Envia_Archivo_respuesta = "SI" Then
            Dim att As New System.Net.Mail.Attachment(_RutaArchivo)
            oMsg.Attachments.Add(att)
        End If

        oMsg.IsBodyHtml = True
        Dim client As System.Net.Mail.SmtpClient = New System.Net.Mail.SmtpClient(lsHost)
        Dim oCred As New Net.NetworkCredential("", "")
        client.Credentials = oCred

        Try
            client.Send(oMsg)

        Catch ex As System.Net.Mail.SmtpException
            ' MessageBox.Show(ex.ToString)
        End Try

        Return 0
    End Function


    Public Function Ejecuta_Sql(ByVal _LsSql As String) As String

        Dim loStrConn As New Conexion
        Dim loConn As New SqlConnection
        Dim loCmd As New SqlCommand
        Dim loTran As SqlTransaction
        Dim lsRet As String = ""
        Dim LsSql As String

        LsSql = _LsSql

        ' InputBox("", "", LsSql)

        loConn.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString
        loConn.Open()
        loTran = loConn.BeginTransaction
        loCmd.Connection = loConn
        loCmd.Transaction = loTran
        loCmd.CommandText = LsSql


        Try
            loCmd.ExecuteNonQuery()
            loTran.Commit()
        Catch e As Exception
            lsRet = (e.Message)
            loTran.Rollback()
        Finally
            loConn.Close()
        End Try

        Return lsRet


    End Function

    Public Function Crea_NumOT_Reg_CancerRetornaNum(ByVal _TipMarca As String, ByVal _FECHA As String, ByVal _IDAPP As Integer) As Integer
        Try


            Dim recCount As Integer = 0
            Dim conn As New SqlConnection()
            conn.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString
            conn.Open()


            Dim query As String = "Insert into FCLHD.dbo.M_CORRELATIVO_OT_RegCancer OUTPUT INSERTED.IDCORRELATIVO_OT Values (@Tipo_Consulta,@Fecha_Consulta,@Id_app)"
            Dim command As New SqlCommand(query, conn)
            command.Parameters.Add(New SqlParameter("@Tipo_Consulta", _TipMarca))
            command.Parameters.Add(New SqlParameter("@Fecha_Consulta", _FECHA))
            command.Parameters.Add(New SqlParameter("@Id_app", _IDAPP))


            recCount = command.ExecuteScalar

            If (IsDBNull(recCount) = True) Then
                recCount = 0
            End If

            conn.Close()

            Return recCount

        Catch e As Exception
            Return e.Message
        Finally

        End Try

    End Function





    Public Function Bsc_Fecha_Hora_Servidor() As String


        Dim SQLString As String = "Select DateAdd(Day,0,GetDate())"


        ' Inicializa conexi{on a la DB.
        Dim yourDBConnection As New SqlConnection()
        yourDBConnection.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString



        Dim cmd As New SqlCommand()
        Dim CAMPO_RET As String = ""

        yourDBConnection.Open()

        cmd.Connection = yourDBConnection
        cmd.CommandText = SQLString
        CAMPO_RET = cmd.ExecuteScalar

        If (IsDBNull(CAMPO_RET) = True) Then
            CAMPO_RET = ""
        End If

        yourDBConnection.Close()

        Return CAMPO_RET

    End Function

    Public Function Calcula_EDAD(ByVal Rut As Integer, ByVal Fecha As String) As String


        Dim SQLString As String = "Select top 1 (((365* year(getdate()))-(365*(year('" & Fecha & "'))))+ (month(getdate())-month('" & Fecha & "'))*30 +(day(getdate()) - day('" & Fecha & "')))/365  edad" &
                                  " From dbhospital.dbo.V_PACIENTES_CMC " &
                                  " Where run=" & Rut

        ' Inicializa conexi{on a la DB.
        Dim yourDBConnection As New SqlConnection()
        yourDBConnection.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString


        Dim cmd As New SqlCommand()
        Dim CAMPO_RET As String = ""

        yourDBConnection.Open()

        cmd.Connection = yourDBConnection
        cmd.CommandText = SQLString
        CAMPO_RET = cmd.ExecuteScalar

        If (IsDBNull(CAMPO_RET) = True) Then
            CAMPO_RET = ""
        End If

        yourDBConnection.Close()

        Return CAMPO_RET

    End Function

    Public Function Bsc_SoloFecha_Servidor() As String

        Dim SQLString As String = "SELECT CONVERT(VARCHAR(10), GETDATE(), 103)  "


        ' Inicializa conexi{on a la DB.
        Dim yourDBConnection As New SqlConnection()
        yourDBConnection.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString



        Dim cmd As New SqlCommand()
        Dim CAMPO_RET As String = ""

        yourDBConnection.Open()

        cmd.Connection = yourDBConnection
        cmd.CommandText = SQLString
        CAMPO_RET = cmd.ExecuteScalar

        If (IsDBNull(CAMPO_RET) = True) Then
            CAMPO_RET = ""
        End If

        yourDBConnection.Close()

        Return CAMPO_RET


    End Function


    Public Function Bsc_SoloHora_Servidor() As String

        Dim SQLString As String = "select convert(char(8), getdate(), 108) as [hh:mm:ss]"

        ' Inicializa conexi{on a la DB.
        Dim yourDBConnection As New SqlConnection()
        yourDBConnection.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString

        Dim cmd As New SqlCommand()
        Dim CAMPO_RET As String = ""

        yourDBConnection.Open()

        cmd.Connection = yourDBConnection
        cmd.CommandText = SQLString
        CAMPO_RET = cmd.ExecuteScalar

        If (IsDBNull(CAMPO_RET) = True) Then
            CAMPO_RET = ""
        End If

        yourDBConnection.Close()

        Return CAMPO_RET


    End Function

    Public Function Bsc_Fecha_Servidor_DIAS_MENOS_o_MAS(ByRef _DIAS As String) As String

        Dim SQLString As String = "SELECT CONVERT(VARCHAR(10), DATEADD(d," & _DIAS & ",GETDATE()), 103)"

        Dim yourDBConnection As New SqlConnection()
        yourDBConnection.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString

        Dim cmd As New SqlCommand()
        Dim recCount As String = ""

        yourDBConnection.Open()

        cmd.Connection = yourDBConnection
        cmd.CommandText = SQLString
        recCount = cmd.ExecuteScalar

        If (IsDBNull(recCount) = True) Then
            recCount = ""
        End If

        yourDBConnection.Close()

        Return recCount
    End Function

    Public Function Bsc_y_retorna_CMP(ByVal CAMPO_Retorno As String, ByVal Tabla_From As String, ByVal Ls_Where As String) As String
        Dim SQLString As String = "Select  " & CAMPO_Retorno &
                                " From " & Tabla_From &
                                " Where " & Ls_Where

        'InputBox("", "", SQLString)

        Dim yourDBConnection As New SqlConnection()
        yourDBConnection.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString

        Dim cmd As New SqlCommand()
        Dim recCount As String = ""

        yourDBConnection.Open()

        cmd.Connection = yourDBConnection
        cmd.CommandText = SQLString
        recCount = cmd.ExecuteScalar

        If (IsDBNull(recCount) = True) Then
            recCount = ""
        End If

        yourDBConnection.Close()

        Return recCount

    End Function

    Public Function Bsc_y_retorna_Numero(ByVal CAMPO_Retorno As String, ByVal Tabla_From As String, ByVal Ls_Where As String) As Integer

        Dim SQLString As String = "Select  " & CAMPO_Retorno &
                                  " From " & Tabla_From &
                                  " Where " & Ls_Where

        '  InputBox("", "", SQLString)
        Dim yourDBConnection As New SqlConnection()
        yourDBConnection.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString

        Dim cmd As New SqlCommand()
        Dim recCount As Integer = 0

        yourDBConnection.Open()

        cmd.Connection = yourDBConnection
        cmd.CommandText = SQLString
        recCount = cmd.ExecuteScalar

        If (IsDBNull(recCount) = True) Then
            recCount = 0
        End If

        yourDBConnection.Close()

        Return recCount


    End Function



    Public Function Crea_NumOT_Solicitud_exa_IMAGENOLOGIA(ByVal _TipMarca As String, ByVal _FECHA As String, ByVal _IDAPP As Integer) As Integer
        Try


            Dim recCount As Integer = 0
            Dim conn As New SqlConnection()
            conn.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString
            conn.Open()


            Dim query As String = "Insert into DB_CENTRAL_DISTRIBUCION.dbo.APP_IMAGENOLOGIA_NUMERO_OT OUTPUT INSERTED.ID_NUM_OT Values (@Tipo_Consulta,@Fecha_Consulta,@Id_app)"
            Dim command As New SqlCommand(query, conn)
            command.Parameters.Add(New SqlParameter("@Tipo_Consulta", _TipMarca))
            command.Parameters.Add(New SqlParameter("@Fecha_Consulta", _FECHA))
            command.Parameters.Add(New SqlParameter("@Id_app", _IDAPP))


            recCount = command.ExecuteScalar

            If (IsDBNull(recCount) = True) Then
                recCount = 0
            End If

            conn.Close()

            Return recCount

        Catch e As Exception
            Return e.Message
        Finally

        End Try

    End Function

    'Public Function NRol_Documento_Sol_Exa_Imagenologia_holder(ByVal _NUM_OT As Integer) As StringBuilder
    '    Try
    '        Dim html As New StringBuilder()
    '        Dim oConexion_ot As New Conexion
    '        Dim dt_ot As DataTable
    '        Dim str_ot As String = ""

    '        str_ot = " Select " &
    '                 " HOSP_EXAMEN_SOLICITA," &
    '                 " Isnull (CONVERT(varchar,FECHA_SOLICITA,105),'') as FECHA_SOLICITA," &
    '                 " MEDICO_NOMB_SOLICITA_OT," &
    '                 " MEDICO_RUT_SOLICITA_OT ," &
    '                 " MEDICO_DV_SOLICITA_OT ," &
    '                 " Format(MEDICO_RUT_SOLICITA_OT, '##,###.##') + ' - ' + Ltrim(Rtrim(MEDICO_DV_SOLICITA_OT)) AS RUTDV_MED," &
    '                 " HOSP_FOLIOHOSP," &
    '                 " PACIENTE_NOMBRE," &
    '                 " Format(PACIENTE_RUT, '##,###.##') + ' - ' + Ltrim(Rtrim(PACIENTE_DV)) AS RUTDV_PAC," &
    '                 " PACIENTE_CMC," &
    '                 " PACIENTE_F_NAC," &
    '                 " PACIENTE_EDAD," &
    '                 " ESTADO_ACTUAL_PACIENTE," &
    '                 " HOSP_SERVICIO," &
    '                 " HOSP_CAMA," &
    '                 " HOSP_AISLAMIENTO," &
    '                 " HOSP_MEDICO_TRATANTE," &
    '                 " HOSP_EXAMEN_SOLICITA," &
    '                 " OT_EXAMEN_SOLICITA_CONTRATE," &
    '                 " OT_DIAGNOSTICO_CLINICO," &
    '                 " OT_OBJETIVO_EXAMEN," &
    '                 " OT_ANTECEDENTE_ONCOLOGICO," &
    '                 " OT_ANTECEDENTE_ONCOLOGICO_FECHA," &
    '                 " OT_ANTECEDENTE_ONCOLOGICO_NOAPLICA," &
    '                 " OT_TRATAMIENTO_ONCOLOGICO," &
    '                 " OT_TRATAMIENTO_ONCOLOGICO_FECHA," &
    '                 " OT_TRATAMIENTO_ONCOLOGICO_RT," &
    '                 " OT_TRATAMIENTO_ONCOLOGICO_QT," &
    '                 " OT_TRATAMIENTO_ONCOLOGICO_OTROS," &
    '                 " OT_TRATAMIENTO_ONCOLOGICO_OTROS," &
    '                 " OT_TRATAMIENTO_ONCOLOGICO_OTROS_TXT," &
    '                 " OT_TRATAMIENTO_ONCOLOGICO_NOAPLICA," &
    '                 " OT_OTRAS_CIRUGIAS," &
    '                 " OT_OTRAS_CIRUGIAS_NOAPLICA" &
    '                 " From DB_CENTRAL_DISTRIBUCION.dbo.APP_IMAGENOLOGIA_SOLIC_EXAMEN_INTRA " &
    '                 " Where NUMERO_OT=" & _NUM_OT &
    '                 " And idestado =1"


    '        dt_ot = oConexion_ot.GetInsumos(str_ot)

    '        If IsNothing(dt_ot) Then
    '            html.Append("<div class=""box"">")
    '            html.Append("<div class=""box-header With-border"">")
    '            html.Append("<h3 class=""box-title"">Error</h3>")
    '            html.Append("</div>")
    '            html.Append("<div class=""box-body"">")
    '            html.Append("<strong>AL ACCEDER AL DETALLE DE LA OT NUMERO " & _NUM_OT & " ( Contactese con el Administrador )</strong>")
    '            html.Append("</div><!-- /.box-body -->")
    '            html.Append("</div><!-- /.box -->")
    '            Return (html)
    '        End If

    '        If dt_ot.Rows.Count = 0 Then
    '            Dim htmlDetRolsnDetRol As New StringBuilder()
    '            html.Append("<div class='row'>")
    '            html.Append("<div class='col-md-12'>")
    '            html.Append("<table class='table table-bordered' style='font-size:1pt'>")
    '            html.Append("<thead bgcolor='#EEEEEE'>")
    '            html.Append("<tr>")
    '            html.Append("<th class=""text-center""  style='background-color: #E0E2E9;border: 1px solid #ccc'>")
    '            html.Append("OT NUMERO :" & _NUM_OT)
    '            html.Append("</th>")
    '            html.Append("</tr>")
    '            html.Append("</thead>")
    '            html.Append("<tr>")
    '            html.Append("<td class=""text-center"">")
    '            html.Append("<strong>SIN REGISTROS</strong>")
    '            html.Append("</td>")
    '            html.Append("</tr>")
    '            html.Append("</table>")
    '            html.Append("</div>")
    '            html.Append("</div>")
    '            Return (html)
    '        End If

    '        Dim i As Integer

    '        Dim HOSP_FOLIOHOSP As String = ""
    '        Dim FECHA_SOLICITA As String = ""
    '        Dim HOSP_EXAMEN_SOLICITA As String = ""
    '        Dim PAC_NOMBRE As String = ""
    '        Dim PAC_RUT As String = ""
    '        Dim PAC_CMC As String = ""
    '        Dim PAC_FNAC As String = ""
    '        Dim PAC_EDAD As String = ""
    '        Dim PAC_ESTADO_H_A As String = ""
    '        Dim HOSP_SERVICIO As String = ""
    '        Dim HOSP_CAMA As String = ""
    '        Dim HOSP_AISLAMIENTO As String = ""
    '        Dim HOSP_MEDICO_TRATANTE As String = ""
    '        Dim OT_MEDICO_SOLICITANTE As String = ""
    '        Dim OT_MEDICO_RUT_SOLICITANTE As String = ""
    '        Dim OT_MEDICO_DV_SOLICITANTE As String = ""
    '        Dim OT_EXAMEN_SOLICITA_CONTRATE As String = ""
    '        Dim OT_DIAGNOSTICO_CLINICO As String = ""
    '        Dim OT_OBJETIVO_EXAMEN As String = ""
    '        Dim OT_ANTECEDENTE_ONCOLOGICO As String = ""
    '        Dim OT_ANTECEDENTE_ONCOLOGICO_FECHA As String = ""
    '        Dim OT_ANTECEDENTE_ONCOLOGICO_NOAPLICA As Integer = 0
    '        Dim OT_TRATAMIENTO_ONCOLOGICO As String = ""
    '        Dim OT_TRATAMIENTO_ONCOLOGICO_FECHA As String = ""
    '        Dim OT_TRATAMIENTO_ONCOLOGICO_RT As Integer = 0
    '        Dim OT_TRATAMIENTO_ONCOLOGICO_QT As Integer = 0
    '        Dim OT_TRATAMIENTO_ONCOLOGICO_OTROS As Integer = 0
    '        Dim OT_TRATAMIENTO_ONCOLOGICO_OTROS_TXT As String = ""
    '        Dim OT_TRATAMIENTO_ONCOLOGICO_NOAPLICA As Integer = 0
    '        Dim OT_OTRAS_CIRUGIAS As String = ""
    '        Dim OT_OTRAS_CIRUGIAS_NOAPLICA As Integer = 0
    '        Dim OT_RUTDV_MED As String = ""
    '        Dim OT_RUTDV_PAC As String = ""

    '        For i = 0 To dt_ot.Rows.Count - 1
    '            OT_ANTECEDENTE_ONCOLOGICO_FECHA = Trim(dt_ot.Rows(i).Item("OT_ANTECEDENTE_ONCOLOGICO_FECHA"))
    '            OT_TRATAMIENTO_ONCOLOGICO_FECHA = Trim(dt_ot.Rows(i).Item("OT_TRATAMIENTO_ONCOLOGICO_FECHA"))
    '            OT_RUTDV_MED = Trim(dt_ot.Rows(i).Item("RUTDV_MED"))
    '            OT_RUTDV_PAC = Trim(dt_ot.Rows(i).Item("RUTDV_PAC"))
    '            HOSP_FOLIOHOSP = Trim(dt_ot.Rows(i).Item("HOSP_FOLIOHOSP"))
    '            OT_MEDICO_SOLICITANTE = Trim(dt_ot.Rows(i).Item("MEDICO_NOMB_SOLICITA_OT"))
    '            FECHA_SOLICITA = Trim(dt_ot.Rows(i).Item("FECHA_SOLICITA"))
    '            PAC_NOMBRE = Trim(dt_ot.Rows(i).Item("PACIENTE_NOMBRE"))
    '            PAC_CMC = Trim(dt_ot.Rows(i).Item("PACIENTE_CMC"))
    '            PAC_FNAC = Trim(dt_ot.Rows(i).Item("PACIENTE_F_NAC"))
    '            PAC_EDAD = Trim(dt_ot.Rows(i).Item("PACIENTE_EDAD"))
    '            PAC_ESTADO_H_A = Trim(dt_ot.Rows(i).Item("ESTADO_ACTUAL_PACIENTE"))
    '            HOSP_SERVICIO = Trim(dt_ot.Rows(i).Item("HOSP_SERVICIO"))
    '            HOSP_CAMA = Trim(dt_ot.Rows(i).Item("HOSP_CAMA"))
    '            HOSP_AISLAMIENTO = Trim(dt_ot.Rows(i).Item("HOSP_AISLAMIENTO"))
    '            HOSP_MEDICO_TRATANTE = Trim(dt_ot.Rows(i).Item("HOSP_MEDICO_TRATANTE"))
    '            HOSP_EXAMEN_SOLICITA = Trim(dt_ot.Rows(i).Item("HOSP_EXAMEN_SOLICITA"))
    '            OT_EXAMEN_SOLICITA_CONTRATE = Trim(dt_ot.Rows(i).Item("OT_EXAMEN_SOLICITA_CONTRATE"))
    '            OT_DIAGNOSTICO_CLINICO = Trim(dt_ot.Rows(i).Item("OT_DIAGNOSTICO_CLINICO"))
    '            OT_OBJETIVO_EXAMEN = Trim(dt_ot.Rows(i).Item("OT_OBJETIVO_EXAMEN"))
    '            OT_ANTECEDENTE_ONCOLOGICO = Trim(dt_ot.Rows(i).Item("OT_ANTECEDENTE_ONCOLOGICO"))
    '            OT_ANTECEDENTE_ONCOLOGICO_NOAPLICA = Trim(dt_ot.Rows(i).Item("OT_ANTECEDENTE_ONCOLOGICO_NOAPLICA"))
    '            OT_TRATAMIENTO_ONCOLOGICO = Trim(dt_ot.Rows(i).Item("OT_TRATAMIENTO_ONCOLOGICO"))
    '            OT_TRATAMIENTO_ONCOLOGICO_RT = Trim(dt_ot.Rows(i).Item("OT_TRATAMIENTO_ONCOLOGICO_RT"))
    '            OT_TRATAMIENTO_ONCOLOGICO_QT = Trim(dt_ot.Rows(i).Item("OT_TRATAMIENTO_ONCOLOGICO_QT"))
    '            OT_TRATAMIENTO_ONCOLOGICO_OTROS = Trim(dt_ot.Rows(i).Item("OT_TRATAMIENTO_ONCOLOGICO_OTROS"))
    '            OT_TRATAMIENTO_ONCOLOGICO_OTROS_TXT = Trim(dt_ot.Rows(i).Item("OT_TRATAMIENTO_ONCOLOGICO_OTROS_TXT"))
    '            OT_TRATAMIENTO_ONCOLOGICO_NOAPLICA = Trim(dt_ot.Rows(i).Item("OT_TRATAMIENTO_ONCOLOGICO_NOAPLICA"))
    '            OT_OTRAS_CIRUGIAS = Trim(dt_ot.Rows(i).Item("OT_OTRAS_CIRUGIAS"))
    '            OT_OTRAS_CIRUGIAS_NOAPLICA = Trim(dt_ot.Rows(i).Item("OT_OTRAS_CIRUGIAS_NOAPLICA"))
    '        Next


    '        Dim FECHA_Antonco As String = ""

    '        If OT_OTRAS_CIRUGIAS_NOAPLICA = 1 Then
    '            OT_OTRAS_CIRUGIAS = "NO APLICA"
    '        End If

    '        If OT_ANTECEDENTE_ONCOLOGICO_NOAPLICA = 1 Then
    '            OT_ANTECEDENTE_ONCOLOGICO = "NO APLICA"
    '        Else
    '            If OT_ANTECEDENTE_ONCOLOGICO_FECHA <> "" Then
    '                FECHA_Antonco = " FECHA :" & OT_ANTECEDENTE_ONCOLOGICO_FECHA
    '            End If

    '        End If

    '        Dim OT_TRATAMIENTO_ONCOLOGICO_opc As String = ""
    '        Dim TXT_OPC_ONCO_RT As String = ""
    '        Dim TXT_OPC_ONCO_QT As String = ""
    '        Dim TXT_OPC_ONCO_OTROS As String = ""
    '        Dim _Trat_Fecha As String = ""


    '        If OT_TRATAMIENTO_ONCOLOGICO_NOAPLICA = 1 Then
    '            OT_TRATAMIENTO_ONCOLOGICO = "NO APLICA"
    '        Else
    '            If OT_TRATAMIENTO_ONCOLOGICO_FECHA <> "" Then
    '                _Trat_Fecha = " FECHA :" & OT_TRATAMIENTO_ONCOLOGICO_FECHA
    '            Else
    '                _Trat_Fecha = ""
    '            End If

    '            If OT_TRATAMIENTO_ONCOLOGICO_RT = 1 Then
    '                TXT_OPC_ONCO_RT = "RT :<img src='images/victo_SI.gif'/>"
    '            Else
    '                TXT_OPC_ONCO_RT = "RT :<img src='images/victo_NO.gif'/>"
    '            End If

    '            If OT_TRATAMIENTO_ONCOLOGICO_QT = 1 Then
    '                TXT_OPC_ONCO_QT = "QT : <img src='images/victo_SI.gif'/>"
    '            Else
    '                TXT_OPC_ONCO_RT = "RT :<img src='images/victo_NO.gif'/>"
    '            End If

    '            If OT_TRATAMIENTO_ONCOLOGICO_OTROS = 1 Then
    '                TXT_OPC_ONCO_OTROS = "OTROS :" & OT_TRATAMIENTO_ONCOLOGICO_OTROS_TXT
    '            Else
    '                TXT_OPC_ONCO_OTROS = "OTROS :<img src='images/victo_NO.gif'/>"
    '            End If

    '            OT_TRATAMIENTO_ONCOLOGICO_opc = TXT_OPC_ONCO_RT & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" & TXT_OPC_ONCO_QT & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" & TXT_OPC_ONCO_OTROS
    '        End If


    '        Dim TIT_ESTADO As String = ""

    '        If PAC_ESTADO_H_A = "H" Then
    '            TIT_ESTADO = "HOSPITALIZADO"
    '        Else
    '            TIT_ESTADO = "AMBULATORIO"
    '        End If

    '        html.Append("<div class='container frm'>")
    '        html.Append("<div class='print'>")
    '        html.Append("<img src='images/logo_head_160.png' width='200px' />")
    '        html.Append("</div>")
    '        html.Append("<div style='text-align:end;'><strong>Solicitud Nº:" & _NUM_OT & "</strong></div>")
    '        html.Append("<div style='text-align:end;'>Fecha: 03-08-2023</div>")
    '        html.Append("<br>")
    '        html.Append("<div style='text-align: center;'>")
    '        html.Append("<h5><b>SOLICITUD DE EXÁMENES DE IMAGENOLOGÍA</b></h5>")
    '        html.Append("<h5>RX | MAMOGRAFÍA | ECOGRAFÍA | SCANNER | RESONANCIA MAGNÉTICA</h5>")
    '        html.Append("</div>")
    '        html.Append("<br>")
    '        html.Append("<div class='row idpac' >")
    '        html.Append("<div class='col-md-4'>")
    '        html.Append("<div class='pac'>")
    '        html.Append("Identificación del Paciente")
    '        html.Append("</div>")
    '        html.Append("</div>")
    '        html.Append("<div class='col-md-8'>")
    '        html.Append("<div class='anc'><span>Nombre y apellidos paciente: <b> " & PAC_NOMBRE & "</b></span></div>")
    '        html.Append("<div class='anc'><span>RUN: <b>" & OT_RUTDV_MED & "</b></span><span>Edad: <b>" & PAC_EDAD & "</b></span> </div>")
    '        If PAC_ESTADO_H_A = "H" Then
    '            html.Append("<div class='anc'><span>Procedencia: <b>" & HOSP_SERVICIO & "</b></span><span>Cama: <b>" & HOSP_CAMA & "</b></span> </div>")
    '        End If

    '        html.Append("Presenta algún tipo de aislamiento ¿Cuál?: <b>" & HOSP_AISLAMIENTO & "</b>")
    '        html.Append("</div>")
    '        html.Append("</div>")
    '        html.Append("")
    '        html.Append("<div class='sep'></div>")
    '        html.Append("<div class='anc'><p>Nombre médico tratante: <b>" & HOSP_MEDICO_TRATANTE & "</b></p></div>")
    '        html.Append("<div Class='anc'><p>Examen solicitado: <b>" & HOSP_EXAMEN_SOLICITA & "</b></p><p>Medio de Contraste <b> " & OT_EXAMEN_SOLICITA_CONTRATE & "</b></p></div>")
    '        html.Append("<div class='anc'><p>Diagnóstico Clínico: <b>" & OT_DIAGNOSTICO_CLINICO & "</b></p></div>")
    '        html.Append("<div Class='anc'><p>Objetivo Principal del Examen: <b>" & OT_OBJETIVO_EXAMEN & "</b></p></div>")
    '        html.Append("<div class='anc'><p>Antecedentes Oncológicos, ¿Cuáles? ¿Fecha?</br><b>" & OT_ANTECEDENTE_ONCOLOGICO & FECHA_Antonco & "</b></p></div>")
    '        html.Append("<div class='anc'><p>Tratamientos Oncológicos: ¿Fecha? Cirugía:</br> <b>" & OT_TRATAMIENTO_ONCOLOGICO & _Trat_Fecha & "</b></p></div>")
    '        html.Append("<div class='anc'><p><b>" & OT_TRATAMIENTO_ONCOLOGICO_opc & "</b></p></div>")
    '        html.Append("<div class='anc'><p>Otras Cirugías: <b>" & OT_OTRAS_CIRUGIAS & "</b></p></div>")
    '        html.Append("<div class='sep'></div>")
    '        html.Append("<div class='sep'></div>")
    '        html.Append("<div class='firma'>")
    '        html.Append("<div class='linea'></div>")
    '        html.Append("<div>" & HOSP_MEDICO_TRATANTE & "</div>")
    '        html.Append("<div>" & OT_RUTDV_MED & "</div>")
    '        html.Append("</div>")
    '        html.Append("")
    '        html.Append("<div class='sep'></div>")
    '        html.Append("<div style='text-align:justify;' class='print'>")
    '        html.Append("Estimado(a) solicitante, con la información descrita anteriormente en el documento para la realización de los exámenes, el/la Médico Radiólogo puede realizar variaciones que serán debidamente justificadas y así optimizar la interpretación de los resultados que beneficiará oportunamente a su paciente.")
    '        html.Append("</div>")
    '        html.Append("")
    '        html.Append("<div class='uso'>")
    '        html.Append("USO EXCLUSIVO DEL SERVICIO DE IMAGENOLOGÍA")
    '        html.Append("</div>")
    '        html.Append("")
    '        html.Append("</div>")
    '        html.Append("")
    '        html.Append("<style>")
    '        html.Append("/*	Estlos visuales	*/")
    '        html.Append(":root{")
    '        html.Append("--gris: #aaa;")
    '        html.Append("}")
    '        html.Append("")
    '        html.Append(".frm {")
    '        html.Append(" width: 960px;")
    '        html.Append("background-color: #fff;")
    '        html.Append("border: 20px solid #fff;")
    '        html.Append("}")
    '        html.Append("")
    '        html.Append(".pac{")
    '        html.Append("border: 1px solid var(--gris);")
    '        html.Append("border-radius: 10px;")
    '        html.Append("height: 120px;")
    '        html.Append("font-size: .7em;")
    '        html.Append("display: flex;")
    '        html.Append("align-items: flex-end;")
    '        html.Append("justify-content: center;")
    '        html.Append("}")
    '        html.Append("")
    '        html.Append(".idpac{")
    '        html.Append("height: 150px;")
    '        html.Append("display: flex;")
    '        html.Append("align-items: center;")
    '        html.Append("}")
    '        html.Append("")
    '        html.Append(".anc{")
    '        html.Append("display: flex;")
    '        html.Append("justify-content: space-between;")
    '        html.Append("}")
    '        html.Append(".linea{")
    '        html.Append("border-bottom: 1px solid var(--gris);")
    '        html.Append("width: 300px;")
    '        html.Append("}")
    '        html.Append(".firma{")
    '        html.Append("display: flex;")
    '        html.Append("flex-direction: column;")
    '        html.Append("align-items: center;")
    '        html.Append("}")
    '        html.Append("")
    '        html.Append(".uso{")
    '        html.Append("display:none;")
    '        html.Append("}")
    '        html.Append("")
    '        html.Append(".fijo{")
    '        html.Append("padding: 20px;")
    '        html.Append("color: #545454;")
    '        html.Append("text-decoration: none;")
    '        html.Append("position: fixed;")
    '        html.Append("bottom: 50px;")
    '        html.Append("right: 30px;")
    '        html.Append("z-index: 100;")
    '        html.Append("opacity: .5;")
    '        html.Append("background-color: #eeeded;")
    '        html.Append("transition: all .5s;")
    '        html.Append("}")
    '        html.Append("")
    '        html.Append(".fijo:hover {")
    '        html.Append("color: #333;")
    '        html.Append("opacity: 1;")
    '        html.Append("transition: all .5s;")
    '        html.Append("text-decoration: none;")
    '        html.Append("}")
    '        html.Append("")
    '        html.Append(".print{")
    '        html.Append("display:none;")
    '        html.Append("}")
    '        html.Append("")
    '        html.Append("/*	Estilos  para impresión */")
    '        html.Append(" @media print{")
    '        html.Append("body{")
    '        html.Append("font-size: 1.1em !important;")
    '        html.Append("}")
    '        html.Append(".pac{")
    '        html.Append("height: 160px;")
    '        html.Append("}")
    '        html.Append(".anc{")
    '        html.Append("padding-bottom: 20px;")
    '        html.Append("}")
    '        html.Append(".btn{")
    '        html.Append("display:none;")
    '        html.Append("}")
    '        html.Append(".print{")
    '        html.Append("display:block;")
    '        html.Append("}")
    '        html.Append("h5 {")
    '        html.Append("font-size: 1.4em !important;")
    '        html.Append("}")
    '        html.Append(".sep{")
    '        html.Append("height: 50px;")
    '        html.Append("}")
    '        html.Append(".uso{")
    '        html.Append("display:block;")
    '        html.Append("border:1px solid var(--gris);")
    '        html.Append("height: 200px;")
    '        html.Append("border-radius: 10px;")
    '        html.Append("text-align: center;")
    '        html.Append("}")
    '        html.Append("}")
    '        html.Append("</style>")

    '        Return (html)

    '    Catch e As Exception
    '        'Return e.Message
    '    Finally

    '    End Try

    'End Function
End Class
