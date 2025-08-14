Imports System.Data.SqlClient
Public Class ClsCursos
    Public Function InsertaExamen(_PREGUNTA As String, _RESP1 As String, _RESP2 As String, _RESP3 As String, _RESP4 As String,
                              _CHECK1 As Boolean, _CHECK2 As Boolean, _CHECK3 As Boolean, _CHECK4 As Boolean, _IDCURSO As Integer) As Integer
        Dim retorno As Integer = 0
        Dim connectionString As String = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString

        Try
            Using cnx As New SqlConnection(connectionString)
                Using Cmd As New SqlCommand("DB_CAPACITACION.DBO.SP_INSERTAR_PREGUNTAS", cnx)
                    Cmd.CommandType = CommandType.StoredProcedure

                    ' Agregar parámetros con seguridad
                    Cmd.Parameters.Add("@PREGUNTA", SqlDbType.NVarChar, 500).Value = _PREGUNTA
                    Cmd.Parameters.Add("@RESP1", SqlDbType.NVarChar, 500).Value = _RESP1
                    Cmd.Parameters.Add("@RESP2", SqlDbType.NVarChar, 500).Value = _RESP2
                    Cmd.Parameters.Add("@RESP3", SqlDbType.NVarChar, 500).Value = _RESP3
                    Cmd.Parameters.Add("@RESP4", SqlDbType.NVarChar, 500).Value = _RESP4
                    Cmd.Parameters.Add("@CHECK1", SqlDbType.Bit).Value = _CHECK1
                    Cmd.Parameters.Add("@CHECK2", SqlDbType.Bit).Value = _CHECK2
                    Cmd.Parameters.Add("@CHECK3", SqlDbType.Bit).Value = _CHECK3
                    Cmd.Parameters.Add("@CHECK4", SqlDbType.Bit).Value = _CHECK4
                    Cmd.Parameters.Add("@IDCURSO", SqlDbType.Int).Value = _IDCURSO

                    ' Parámetro de salida
                    Dim paramRetorno As New SqlParameter("@RESULTADO", SqlDbType.Int)
                    paramRetorno.Direction = ParameterDirection.Output
                    Cmd.Parameters.Add(paramRetorno)

                    cnx.Open()
                    Cmd.ExecuteNonQuery()
                    retorno = Convert.ToInt32(paramRetorno.Value)
                End Using
            End Using
        Catch ex As Exception
            Throw New ApplicationException("Error al insertar examen.", ex)
        End Try

        Return retorno
    End Function



End Class
