Imports System.IO
Imports System.Text
Imports System.Data.SqlClient
Module funciones
    Sub Conectar()
        Dim aux As String = ""
        'MSSQL2000=1
        'MSSQL2005=4
        'MSSQL2008=6
        aux = "8"
        FormPrincipal.Company = New SAPbobsCOM.Company
        FormPrincipal.Company.Server = "192.168.0.100"
        FormPrincipal.Company.CompanyDB = "SBO_MAYOREO"
        FormPrincipal.Company.UserName = "manager"
        FormPrincipal.Company.Password = "Pa55word"
        FormPrincipal.Company.DbUserName = "sa"
        FormPrincipal.Company.DbPassword = "Pa55word"
        FormPrincipal.Company.DbServerType = aux
        FormPrincipal.Company.language = SAPbobsCOM.BoSuppLangs.ln_Spanish_La
        FormPrincipal.Company.LicenseServer = "192.168.0.100:30000"
        Try
            FormPrincipal.GnResult = FormPrincipal.Company.Connect
            If (FormPrincipal.GnResult <> 0) Then
                Call FormPrincipal.Company.GetLastError(FormPrincipal.GnResult, FormPrincipal.GstrErrString)
                MsgBox(FormPrincipal.GstrErrString)
            End If
        Catch ex As Exception
            MsgBox(TimeOfDay + " Error al conectar a la BD Destino GetLastError(" + Str(FormPrincipal.GnResult) + ", " + FormPrincipal.GstrErrString + ")")
        End Try
    End Sub
    Sub SXSurtir()
        Dim i As Integer = 0
        Dim surtir As Integer
        FormPrincipal.Vw_entregasingresopedidosTableAdapter.Fill(FormPrincipal.SBO_BOTASADataSet.vw_entregasingresopedidos, FormPrincipal.DocEntry.Text)
        PintaRojo()
        While (i < FormPrincipal.DataGridViewPartidas.RowCount)
            surtir = FormPrincipal.DataGridViewPartidas.Rows(i).Cells(5).Value - FormPrincipal.DataGridViewPartidas.Rows(i).Cells(7).Value
            If (surtir > FormPrincipal.DataGridViewPartidas.Rows(i).Cells(6).Value) Then
                surtir = FormPrincipal.DataGridViewPartidas.Rows(i).Cells(6).Value
            End If
            If (surtir < 0) Then
                surtir = 0
            End If
            FormPrincipal.DataGridViewPartidas.Rows(i).Cells(8).Value = surtir
            i = i + 1
        End While
    End Sub

    Sub PintaRojo()
        Dim i As Integer = 0
        While (FormPrincipal.DataGridViewPartidas.RowCount > i)
            If (FormPrincipal.DataGridViewPartidas.Rows(i).Cells(6).Value = 0) Then
                FormPrincipal.DataGridViewPartidas.Rows(i).DefaultCellStyle.BackColor = Color.Salmon
            End If
            i = i + 1
        End While
    End Sub
    Function QueryRegresaEntero(ByVal query As String) As Decimal
        Dim queryString As String = query
        Dim Valor As Integer
        Using connection As New SqlConnection(CadenaConexion())
            Dim command As New SqlCommand(queryString, connection)
            connection.Open()
            Valor = command.ExecuteScalar()
            connection.Close()
        End Using
        Return (Valor)
    End Function
    Function CadenaConexion() As String
        Return DespachosBodegas.My.MySettings.Default.SBO_BOTASAConnectionString
    End Function
    Function ExisteUbicacion(ByVal ubicacion As String) As String
        Dim queryString As String = "select code from [@DID08] where code='" + ubicacion + "'"
        Dim resultado As String
        Using connection As New SqlConnection(CadenaConexion())
            Dim command As New SqlCommand(queryString, connection)
            connection.Open()
            resultado = command.ExecuteScalar()
            If resultado <> "" Then
                resultado = "S"
            Else
                resultado = "N"
            End If
        End Using
        Return (resultado)
    End Function
    Sub InsertaVencimiento(ByVal itemcode As String, ByVal batchnumber As String, ByVal docduedate As Date)
        Dim queryString As String
        Using connection As New SqlConnection(CadenaConexion())
            queryString = "delete vencimientos where itemcode='" + Trim(itemcode) + "' and batchnumber='" + Trim(batchnumber) + "'"
            Dim command As New SqlCommand(queryString, connection)
            connection.Open()
            command.ExecuteScalar()
            connection.Close()
            queryString = "insert into vencimientos (itemcode,batchnumber,docduedate) values ('" + Trim(itemcode) + "','" + Trim(batchnumber) + "','" + Format(docduedate, "yyyyMMdd") + "')"
            Dim command2 As New SqlCommand(queryString, connection)
            connection.Open()
            command2.ExecuteScalar()
            connection.Close()
        End Using
    End Sub
End Module
