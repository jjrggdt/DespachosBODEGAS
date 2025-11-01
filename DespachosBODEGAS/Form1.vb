Imports System.IO
Imports System.Text
Imports System.Data.SqlClient

Public Class FormPrincipal
    Public Company As SAPbobsCOM.Company
    Public Entregas As SAPbobsCOM.Documents
    Public Pedidos As SAPbobsCOM.Documents
    Public Devoluciones As SAPbobsCOM.Documents
    Public AjusteEntrada As SAPbobsCOM.Documents
    Public AjusteSalidas As SAPbobsCOM.Documents
    Public GnResult As Long
    Public GstrErrString As String
    Public fuente As String = "Arial"
    Public x As Integer = 0
    Public y As Integer = 0


    Private Sub FormPrincipal_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Conectar()
        'TODO: This line of code loads data into the 'SBO_BOTASADataSet.__DID08' table. You can move, or remove it, as needed.
        Me._DID08TableAdapter.Fill(Me.SBO_BOTASADataSet.__DID08)
        Me.Vw_entregasoitmTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasoitm)
        Me.Vw_entregasnotasdeingresoTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasnotasdeingreso)
        Me.Vw_entregaspedidosTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregaspedidos)
    End Sub
    Private Sub ButtonIngresarPedido_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonIngresarPedido.Click
        Dim i As Integer
        If (Company.Connected = False) Then
            Conectar()
        End If
        i = 0
        While (i < DataGridViewPedidosPendientes.RowCount)
            If (DataGridViewPedidosPendientes.Rows(i).Cells(0).Value = True) Then
                Pedidos = Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders)
                Pedidos.GetByKey(Val(DataGridViewPedidosPendientes.Rows(i).Cells(2).Value))
                Pedidos.UserFields.Fields.Item("U_puerta").Value = ComboBox6.Text.Substring(0, 2)
                Pedidos.UserFields.Fields.Item("U_ingreso").Value = "S"
                GnResult = Pedidos.Update()
                If (GnResult <> 0) Then
                    MsgBox("result is " + Str(GnResult))
                    Call Company.GetLastError(GnResult, GstrErrString)
                    MsgBox("GetLastError(" + Str(GnResult) + ", " + GstrErrString + ")")
                End If
            End If
            i = i + 1
        End While
        Me.Vw_entregasnotasdeingresoTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasnotasdeingreso)
        Me.Vw_entregaspedidosTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregaspedidos)
    End Sub
    Private Sub ButtonRegresar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonRegresar.Click
        Dim i As Integer
        If (Company.Connected = False) Then
            Conectar()
        End If

        i = 0
        While (i < DataGridViewNotasIngreso.RowCount)
            If (DataGridViewNotasIngreso.Rows(i).Cells(0).Value = True) Then
                Pedidos = Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oOrders)
                Pedidos.GetByKey(Val(DataGridViewNotasIngreso.Rows(i).Cells(7).Value))
                Pedidos.UserFields.Fields.Item("U_ingreso").Value = "N"
                GnResult = Pedidos.Update()
                If (GnResult <> 0) Then
                    MsgBox("result is " + Str(GnResult))
                    Call Company.GetLastError(GnResult, GstrErrString)
                    MsgBox("GetLastError(" + Str(GnResult) + ", " + GstrErrString + ")")

                End If
            End If
            i = i + 1
        End While

        Me.Vw_entregasnotasdeingresoTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasnotasdeingreso)
        Me.Vw_entregaspedidosTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregaspedidos)
    End Sub
    Private Sub DocEntry_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DocEntry.TextChanged
        If (Val(DocEntry.Text) > 0) Then
            Me.Vw_entregasingresopedidosTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasingresopedidos, DocEntry.Text)
            Me.Vw_entregasdevolucionesTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasdevoluciones, DocEntry.Text)
        End If

    End Sub
    Private Sub ButtonXSurtir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonXSurtir.Click
        x = DataGridViewPartidas.CurrentRow.Index
        SXSurtir()
        DataGridViewPartidas.CurrentCell = DataGridViewPartidas(0, x)
    End Sub
    Private Sub DataGridViewPartidas_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridViewPartidas.CellContentClick
        Dim Resultado, i As String
        Resultado = ""
        i = 0
        If e.ColumnIndex = 9 Then
            Dim NewMDIChild As New FormSurtir()
            NewMDIChild.EItemCode.Text = DataGridViewPartidas.Rows(e.RowIndex).Cells(3).Value
            NewMDIChild.EItemName.Text = DataGridViewPartidas.Rows(e.RowIndex).Cells(4).Value
            NewMDIChild.EXSurtir.Text = DataGridViewPartidas.Rows(e.RowIndex).Cells(8).Value
            NewMDIChild.Epuerta.Text = Eu_puerta.Text
            NewMDIChild.EDocEntry.Text = VwentregasingresopedidosBindingSource.Current("docentry").ToString
            NewMDIChild.EU_Linenum.Text = VwentregasingresopedidosBindingSource.Current("linenum").ToString
            NewMDIChild.Eu_cempaque.Text = VwentregasingresopedidosBindingSource.Current("U_cempaque").ToString
            NewMDIChild.EU_punitario.Text = VwentregasingresopedidosBindingSource.Current("U_punitario").ToString
            NewMDIChild.EU_dpromocion.Text = VwentregasingresopedidosBindingSource.Current("U_dpromocion").ToString
            NewMDIChild.EU_apromocion.Text = VwentregasingresopedidosBindingSource.Current("U_apromocion").ToString
            NewMDIChild.EU_price.Text = VwentregasingresopedidosBindingSource.Current("price").ToString
            NewMDIChild.EU_pmanual.Text = VwentregasingresopedidosBindingSource.Current("U_pmanual").ToString
            NewMDIChild.EU_promocionsn.Text = VwentregasingresopedidosBindingSource.Current("U_promocionsn").ToString
            NewMDIChild.Elinestatus.Text = VwentregasingresopedidosBindingSource.Current("linestatus").ToString
            NewMDIChild.EDocNum.Text = EDocNum.Text
            NewMDIChild.ECardCode.Text = ECardCode.Text
            NewMDIChild.ECardName.Text = ECardName.Text
            NewMDIChild.Eu_puerta.Text = Eu_puerta.Text
            x = DataGridViewPartidas.CurrentRow.Index
            NewMDIChild.ShowDialog()
            Vw_entregasdevolucionesTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasdevoluciones, DocEntry.Text)
            DataGridViewPartidas.CurrentCell = DataGridViewPartidas(0, x)
        End If
        If e.ColumnIndex = 10 Then
            FormComprometidos.Vw_entregaspartidasabiertasTableAdapter.Fill(FormComprometidos.SBO_BOTASADataSet.vw_entregaspartidasabiertas, DataGridViewPartidas.Rows(e.RowIndex).Cells(3).Value)
            FormComprometidos.ShowDialog()
        End If
        If e.ColumnIndex = 18 Then
            Dim queryString As String = "select name from vw_entregasdetalles where itemcode='" + DataGridViewPartidas.Rows(e.RowIndex).Cells(3).Value + "' order by orden"
            Using connection As New SqlConnection(CadenaConexion())
                Dim command As New SqlCommand(queryString, connection)
                connection.Open()
                Dim reader As SqlDataReader = command.ExecuteReader()
                While reader.Read()
                    Resultado = Resultado & vbNewLine + reader(0)
                End While
                reader.Close()
            End Using
            MsgBox(Resultado, MsgBoxStyle.Information, "Detalle del Articulo")
        End If
    End Sub
    Private Sub ButtonActualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonActualizar.Click
        Me.Vw_entregasnotasdeingresoTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasnotasdeingreso)
        Me.Vw_entregaspedidosTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregaspedidos)
    End Sub
    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridViewDevoluciones.CellContentClick
        If e.ColumnIndex = 8 Then
            Dim i As Integer = e.RowIndex
            Dim printer As New Printer
            If (Company.Connected = False) Then
                Conectar()
            End If
            GnResult = 0
                GstrErrString = ""
            If (Val(DataGridViewDevoluciones.Rows(i).Cells(7).Value()) > 0) Then
                Devoluciones = Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oReturns)
                Devoluciones.CardCode = ECardCode.Text
                Devoluciones.DocDate = Today
                Devoluciones.UserFields.Fields.Item("U_puerta").Value = Eu_puerta.Text
                Devoluciones.Lines.ItemCode = DataGridViewDevoluciones.Rows(e.RowIndex).Cells(3).Value
                Devoluciones.Lines.Quantity = Val(DataGridViewDevoluciones.Rows(i).Cells(7).Value())
                Devoluciones.Lines.UserFields.Fields.Item("U_baseentry").Value = DataGridViewDevoluciones.Rows(e.RowIndex).Cells(9).Value
                Devoluciones.Lines.UserFields.Fields.Item("U_baseline").Value = DataGridViewDevoluciones.Rows(e.RowIndex).Cells(10).Value
                Devoluciones.Lines.BaseEntry = DataGridViewDevoluciones.Rows(e.RowIndex).Cells(0).Value
                Devoluciones.Lines.BaseLine = DataGridViewDevoluciones.Rows(e.RowIndex).Cells(1).Value
                Devoluciones.Lines.BaseType = "15"
                Devoluciones.Lines.BatchNumbers.BaseLineNumber = 0
                Devoluciones.Lines.BatchNumbers.BatchNumber = "DEV-11"
                Devoluciones.Lines.BatchNumbers.Quantity = Val(DataGridViewDevoluciones.Rows(i).Cells(7).Value())
                Devoluciones.Lines.BatchNumbers.Add()
                GnResult = Devoluciones.Add()
                If GnResult <> 0 Then
                    Company.GetLastError(GnResult, GstrErrString)
                    MsgBox(GnResult & " " & GstrErrString)
                Else
                    printer.FontName = fuente
                    printer.FontSize = 10
                    printer.Print("Devolucion")
                    printer.Print(ECardCode.Text + " " + String.Format("{0:dd/MM/yyyy}", Today()) + " " + TimeOfDay() + " " + EDocNum.Text)
                    printer.Print(DataGridViewDevoluciones.Rows(i).Cells(3).Value() + "   " + DataGridViewDevoluciones.Rows(i).Cells(4).Value())
                    printer.Print("DEV-11" + "   " + Format(Val(DataGridViewDevoluciones.Rows(i).Cells(7).Value()), "####").ToString)
                    printer.Print("Total:   " + Format(Val(DataGridViewDevoluciones.Rows(i).Cells(7).Value()), "####").ToString)
                    printer.Print("----------------------------------------------------")
                    printer.EndDoc()
                End If
                i = 0
                Dim devolver As Integer
                y = DataGridViewDevoluciones.CurrentRow.Index
                Vw_entregasdevolucionesTableAdapter.Fill(SBO_BOTASADataSet.vw_entregasdevoluciones, EDocNum.Text)
                Vw_entregasingresopedidosTableAdapter.Fill(SBO_BOTASADataSet.vw_entregasingresopedidos, Val(EDocNum.Text))
                If (y > 0) Then
                    DataGridViewDevoluciones.CurrentCell = DataGridViewDevoluciones(0, y)
                End If
                PintaRojo()
                While (i < DataGridViewDevoluciones.RowCount)
                    devolver = DataGridViewDevoluciones.Rows(i).Cells(5).Value - DataGridViewDevoluciones.Rows(i).Cells(6).Value
                    If (devolver < 0) Then
                        devolver = 0
                    End If
                    DataGridViewDevoluciones.Rows(i).Cells(7).Value = devolver
                    i = i + 1
                End While
            Else
                MsgBox("No se creeara la devolucion cantidad a devolver 0")
            End If
        End If
    End Sub
    Private Sub ButtonImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonImprimir.Click
        Dim printer As New Printer
        Dim i As Integer = 0
        printer.FontName = fuente
        printer.FontSize = 10
        SXSurtir()
        printer.Print("Pendiente de surtir " + EDocNum.Text)
        printer.Print(Label10.Text + " " + ECardName.Text)
        Dim descripcion As String
        While (i < DataGridViewPartidas.RowCount)
            If ((DataGridViewPartidas.Rows(i).Cells(5).Value - DataGridViewPartidas.Rows(i).Cells(7).Value) > 0) Then
                descripcion = Format((DataGridViewPartidas.Rows(i).Cells(5).Value - DataGridViewPartidas.Rows(i).Cells(7).Value), "####").ToString + "      " + DataGridViewPartidas.Rows(i).Cells(4).Value
                printer.Print(DataGridViewPartidas.Rows(i).Cells(3).Value + "     " + descripcion)
            End If
            i = i + 1
        End While
        printer.Print("---------------------------------------------")
        printer.EndDoc()
        i = 0
    End Sub
    Private Sub ButtonFiltrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonFiltrar.Click
        Filtros()
    End Sub
    Private Sub Filtros()
        If (ComboBoxFiltro.Text = "Codigo") Then
            Me.Vw_entregasoitmTableAdapter.Adapter.SelectCommand.CommandText = "SELECT ItemCode, ItemName, PurpackUn, BuyUnitMsr, Bvolume, BWeight1, Cardcode, LstEvlPric, cuenta, Proveedor, BatchNum, Quantity, expdate FROM vw_entregasoitm where itemcode like '%" + TextBoxFiltro.Text + "%' order by itemcode,batchnum"
            Me.Vw_entregasoitmTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasoitm)
            TextBoxTotalBultos.Text = Math.Round(QueryRegresaEntero("select isnull(sum(quantity),0) from vw_entregasoitm where itemcode like '%" + TextBoxFiltro.Text + "%'"), 0)
        End If
        If (ComboBoxFiltro.Text = "Descripcion") Then
            Me.Vw_entregasoitmTableAdapter.Adapter.SelectCommand.CommandText = "SELECT ItemCode, ItemName, PurpackUn, BuyUnitMsr, Bvolume, BWeight1, Cardcode, LstEvlPric, cuenta, Proveedor, BatchNum, Quantity, expdate FROM vw_entregasoitm where ItemName like '%" + TextBoxFiltro.Text + "%' order by itemcode,batchnum"
            Me.Vw_entregasoitmTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasoitm)
            TextBoxTotalBultos.Text = Math.Round(QueryRegresaEntero("select isnull(sum(quantity),0) from vw_entregasoitm where ItemName like '%" + TextBoxFiltro.Text + "%'"), 0)
        End If
        If (ComboBoxFiltro.Text = "Ubicacion") Then
            Me.Vw_entregasoitmTableAdapter.Adapter.SelectCommand.CommandText = "SELECT ItemCode, ItemName, PurpackUn, BuyUnitMsr, Bvolume, BWeight1, Cardcode, LstEvlPric, cuenta, Proveedor, BatchNum, Quantity, expdate FROM vw_entregasoitm where BatchNum like '%" + TextBoxFiltro.Text + "%' order by itemcode,batchnum"
            Me.Vw_entregasoitmTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasoitm)
            TextBoxTotalBultos.Text = Math.Round(QueryRegresaEntero("select isnull(sum(quantity),0) from vw_entregasoitm where BatchNum like '%" + TextBoxFiltro.Text + "%'"), 0)
        End If
        If (ComboBoxFiltro.Text = "Proveedor") Then
            Me.Vw_entregasoitmTableAdapter.Adapter.SelectCommand.CommandText = "SELECT ItemCode, ItemName, PurpackUn, BuyUnitMsr, Bvolume, BWeight1, Cardcode, LstEvlPric, cuenta, Proveedor, BatchNum, Quantity, expdate FROM vw_entregasoitm where Proveedor like '%" + TextBoxFiltro.Text + "%' order by itemcode,batchnum"
            Me.Vw_entregasoitmTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregasoitm)
            TextBoxTotalBultos.Text = Math.Round(QueryRegresaEntero("select isnull(sum(quantity),0) from vw_entregasoitm where Proveedor like '%" + TextBoxFiltro.Text + "%'"), 0)
        End If
    End Sub
    Private Sub ButtonTransferir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonTransferir.Click
        Dim printer As New Printer
        If (Company.Connected = False) Then
            Conectar()
        End If
        AjusteSalidas = Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenExit)
        AjusteEntrada = Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oInventoryGenEntry)
        AjusteSalidas.DocDate = Today
        AjusteSalidas.Comments = "Transferencia"
        AjusteSalidas.JournalMemo = "Transferencia Salida de Mercancias"
        AjusteSalidas.Lines.ItemCode = LabelItemCode.Text
        AjusteSalidas.Lines.Quantity = Val(TextBoxCantidadTransferir.Text)
        AjusteSalidas.Lines.AccountCode = LabelCuenta.Text
        AjusteSalidas.Lines.WarehouseCode = "01"
        AjusteSalidas.Lines.BatchNumbers.BaseLineNumber = 0
        AjusteSalidas.Lines.BatchNumbers.BatchNumber = TextBoxOrigen.Text
        AjusteSalidas.Lines.BatchNumbers.Quantity = Val(TextBoxCantidadTransferir.Text)
        AjusteEntrada.DocDate = Today
        AjusteEntrada.Comments = "Transferencia"
        AjusteEntrada.JournalMemo = "Transferencia Salida de Mercancias"
        AjusteEntrada.Lines.ItemCode = LabelItemCode.Text
        AjusteEntrada.Lines.Quantity = Val(TextBoxCantidadTransferir.Text)
        AjusteEntrada.Lines.WarehouseCode = "01"
        AjusteEntrada.Lines.Currency = "MXP"
        If ((Math.Round((Val(LabelCosto.Text) * Val(TextBoxCantidadTransferir.Text)), 4)) > 0) Then
            AjusteEntrada.Lines.LineTotal = Math.Round((Val(LabelCosto.Text) * Val(TextBoxCantidadTransferir.Text)), 4)
        Else
            MsgBox("Error Sin Costo, Realizar Operacion desde el modulo de SAP")
        End If
        AjusteEntrada.Lines.AccountCode = LabelCuenta.Text
        AjusteEntrada.Lines.BatchNumbers.BaseLineNumber = 0
        AjusteEntrada.Lines.BatchNumbers.BatchNumber = ComboBoxDestino.Text
        AjusteEntrada.Lines.BatchNumbers.Quantity = Val(TextBoxCantidadTransferir.Text)
        If (LabelExpDate.Text <> "") Then
            AjusteEntrada.Lines.BatchNumbers.ExpiryDate = LabelExpDate.Text
        End If
        AjusteEntrada.Lines.BatchNumbers.AddmisionDate = Today
        If (ExisteUbicacion(ComboBoxDestino.Text) = "S") Then
            GstrErrString = AjusteSalidas.Add()
            If GnResult <> 0 Then
                Company.GetLastError(GnResult, GstrErrString)
                MsgBox(GnResult & " Salida" & GstrErrString)
            Else
                GnResult = AjusteEntrada.Add()
                If GnResult <> 0 Then
                    Company.GetLastError(GnResult, GstrErrString)
                    MsgBox(GstrErrString & " Entrada: " & GstrErrString)
                Else
                    printer.FontName = fuente
                    printer.FontSize = 10
                    printer.Print("Transferencias" + String.Format("{0:dd/MM/yyyy}", Today()) + " " + TimeOfDay() + " " + LabelItemCode.Text)
                    printer.Print(LabelItemCode.Text + " Transferido: " + TextBoxCantidadTransferir.Text)
                    printer.Print("De: " + TextBoxOrigen.Text + " a: " + ComboBoxDestino.Text)
                    printer.Print(LabelItemName.Text)
                    printer.Print("----------------------------------------------------")
                    printer.EndDoc()
                End If
            End If
            Filtros()
        Else
            MsgBox("Ubicacion No Existe Verificar")
        End If
    End Sub
    Private Sub ButtonVolumenPeso_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonVolumenPeso.Click
        FormPesoyVolumen.ShowDialog()
    End Sub
    Private Sub ButtonCambiaFecha_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonCambiaFecha.Click
        InsertaVencimiento(LabelItemCode.Text, TextBoxOrigen.Text, Convert.ToDateTime(DateTimePickerVencimiento.Value))
        Filtros()
    End Sub
    Private Sub ButtonImprimirResumen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonImprimirResumen.Click
        Dim i As Integer
        Dim printer As New Printer
        i = 0
        printer.FontSize = 10
        printer.FontName = fuente
        printer.Print("----------------------------------------------------")
        printer.Print("Reporte de inventario" + String.Format("{0:dd/MM/yyyy}", Today()))
        printer.Print(LabelItemCode.Text)
        printer.Print(LabelItemName.Text)
        printer.Print("Reporte de inventario" + String.Format("{0:dd/MM/yyyy}", Today()))
        printer.Print("Local.    Exist.           P")
        printer.Print("----------------------------------------------------")
        While (i < DataGridViewTransferencias.RowCount)
            printer.Print(DataGridViewTransferencias.Item(2, i).Value + "  " + Format(Val(DataGridViewTransferencias.Item(3, i).Value), "####").ToString)
            i = i + 1
        End While
        printer.Print("Total Bultos..: " + TextBoxTotalBultos.Text)
        printer.Print("----------------------------------------------------")
        printer.EndDoc()
    End Sub
End Class
