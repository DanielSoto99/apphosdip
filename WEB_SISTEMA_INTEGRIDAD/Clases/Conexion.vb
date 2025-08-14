Imports System.Data.SqlClient
Imports System.Data

Public Class Conexion
    Public Function Consultas(ByVal _Sql As String) As DataTable

        '************Base de datos Desarrollo

        Dim conn As New SqlConnection()
        Dim cmd As New SqlCommand
        Dim dt As New DataTable
        Dim adapter As New SqlDataAdapter

        Try
            conn.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString
            cmd.CommandType = CommandType.Text
            cmd.CommandText = _Sql
            cmd.Connection = conn
            adapter.SelectCommand = cmd
            adapter.Fill(dt)

            Return dt

        Catch ex As Exception
            Return Nothing
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
                conn.Dispose()
            End If
        End Try

    End Function


    Public Function GetInsumos(ByVal _Sql As String) As DataTable
        Dim conn As New SqlConnection()
        Dim cmd As New SqlCommand
        Dim dt As New DataTable
        Dim adapter As New SqlDataAdapter

        Try
            conn.ConnectionString = ConfigurationManager.ConnectionStrings("Str_conexion").ConnectionString
            cmd.CommandType = CommandType.Text
            cmd.CommandText = _Sql
            cmd.Connection = conn
            adapter.SelectCommand = cmd
            adapter.Fill(dt)

            Return dt

        Catch ex As Exception
            Return Nothing
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
                conn.Dispose()
            End If
        End Try

    End Function
End Class
