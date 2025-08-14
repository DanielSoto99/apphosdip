Imports System.Data.SqlClient

Public Class Login
    Protected conn As New SqlConnection
    Event Err(desc As String)

    ' *************************************

    ' FUNCIONES PARA CONEXIÓN Y DESCONEXIÓN

    ' *************************************

    Public Function Conectar()
        Dim st As String = ConfigurationManager.ConnectionStrings("DB_INTERNETConnectionString").ConnectionString
        Try
            conn = New SqlConnection(st)
            conn.Open()
            Return True
        Catch ex As Exception
            RaiseEvent Err(ex.Message)
            Return False
        End Try
    End Function


    Public Function Desconectar()
        Try
            If conn.State = ConnectionState.Open Then
                conn.Close()
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            RaiseEvent Err(ex.Message)
            Return False
        End Try
    End Function


    ' *************************************

    ' Recuperación de los datos del usuario

    ' *************************************

    ' Obtiene los datos del Usuario desde M_Personal por IDUSUARIO
    Public Function UserPersonal(idUs)
        Dim q As String = "SELECT * FROM [DB_PERSONAL].[dbo].[M_PERSONAL] where IDUSUARIO = " & idUs
        Try
            Conectar()
            Dim Cmd As New SqlCommand(q, conn) With {
                .CommandType = CommandType.Text
            }
            Dim dr As SqlDataReader = Cmd.ExecuteReader()
            Dim t As DataTable = New DataTable()
            t.Load(dr)
            Return t
        Catch ex As Exception
            RaiseEvent Err(ex.Message)
            Return Nothing
        Finally
            Desconectar()
        End Try
    End Function
End Class
