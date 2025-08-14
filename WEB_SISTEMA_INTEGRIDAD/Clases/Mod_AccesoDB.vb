Imports System.Data.SqlClient
Module Mod_AccesoDB
    ' Variable para conectar 

    Dim cnn As SqlConnection
    Dim cmd As SqlCommand
    Public dr As SqlDataReader
    Event Err(desc As String)

    Public Function conectar() As Boolean
        Try
            conectar = False
            cnn = New SqlConnection
            cnn.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString

            If cnn.State = ConnectionState.Closed Then
                cnn.Open()
            End If

            conectar = True

        Catch ex As Exception
            conectar = False
        End Try

    End Function

    Public Function Desconectar() As Boolean
        Try
            Desconectar = False

            If cnn.State = ConnectionState.Open Then
                cnn.Close()
                cnn = Nothing
                Desconectar = True
            End If

        Catch ex As Exception
            Desconectar = False
            MsgBox(ex.Message)
        End Try

    End Function

    Public Function CerrarConect()
        If cnn.State = ConnectionState.Open Then
            cnn.Close()
            cnn = Nothing
        End If

        Return Nothing
    End Function
    Public Function fun_ExecuteReader(ByVal cadenasql As String, Optional i As Integer = 0) As SqlDataReader

        Try
            cmd = New SqlCommand
            cmd.CommandText = cadenasql

            If i = 0 Then
                cmd.CommandType = CommandType.Text
            Else
                cmd.CommandType = CommandType.StoredProcedure
            End If

            cmd.Connection = cnn
            Return cmd.ExecuteReader()

        Catch ex As Exception
            MsgBox(ex.Message)
            Return Nothing

        End Try

    End Function


    Public Function Sql_Read(query)
        Try
            conectar()
            Dim Cmd As New SqlCommand(query, cnn) ' With {
            '.CommandType = CommandType.Text
            '}
            Cmd.CommandType = CommandType.Text
            Dim dr As SqlDataReader = Cmd.ExecuteReader()
            Dim t As DataTable = New DataTable()
            t.Load(dr)
            Return t
        Catch ex As Exception
            RaiseEvent Err(ex.Message)
            Console.WriteLine("Exception Message Sql_dt: SQL:", query)
            Console.WriteLine("Exception Message Sql_dt: {0}", ex.Message)
            Return Nothing
        Finally
            Desconectar()
        End Try
    End Function


End Module

