Imports System.IO
Imports System.Text
Imports SAPbobsCOM

Public Class FormSurtir
    Private Sub FormSurtir_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        XSurtirDisponibles()
    End Sub
    Private Sub DataGridViewLotesDisponibles_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridViewLotesDisponibles.CellContentClick
        If DataGridViewLotesDisponibles.Columns(e.ColumnIndex).Name = "Surtir" Then
            DataGridViewLotesDisponibles.Rows(e.RowIndex).Cells(7).Value = DataGridViewLotesDisponibles.Rows(e.RowIndex).Cells(6).Value
        End If
    End Sub
    Private Sub DataGridViewLotesDisponibles_CellValueChanged(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridViewLotesDisponibles.CellValueChanged
        Dim aux As Integer = 0
        Dim i As Integer = 0
        If DataGridViewLotesDisponibles.Columns(e.ColumnIndex).Name = "Seleccionado" Then
            ESurtirPendientes.Text = EXSurtir.Text
            While (i < DataGridViewLotesDisponibles.RowCount)
                ESurtirPendientes.Text = Val(ESurtirPendientes.Text) - DataGridViewLotesDisponibles.Rows(i).Cells(7).Value()
                i = i + 1
            End While
        End If
    End Sub
    Private Sub Actualizar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Actualizar.Click
        XSurtirDisponibles()
    End Sub
    Private Sub XSurtirDisponibles()
        Dim cadenas(4) As String
        Dim cadenas2(2) As String
        Dim i As Integer = 0
        Dim surtir As Integer = 0
        Dim aux As Integer = 0
        Me.Vw_entregaslotesdisponiblesTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entregaslotesdisponibles, EItemCode.Text)
        aux = Val(EXSurtir.Text)
        ESurtirPendientes.Text = EXSurtir.Text
        While (i < DataGridViewLotesDisponibles.RowCount)
            If (aux = 0) Then
                DataGridViewLotesDisponibles.Rows(i).Cells(6).Value = 0
            Else
                If (DataGridViewLotesDisponibles.Rows(i).Cells(3).Value > aux) Then
                    DataGridViewLotesDisponibles.Rows(i).Cells(6).Value = aux
                    aux = 0
                Else
                    DataGridViewLotesDisponibles.Rows(i).Cells(6).Value = DataGridViewLotesDisponibles.Rows(i).Cells(3).Value
                    aux = aux - DataGridViewLotesDisponibles.Rows(i).Cells(3).Value
                End If
            End If
            i = i + 1
        End While
        ColoreaVencimientos()
    End Sub
    Sub ColoreaVencimientos()
        Dim i As Integer = 0
        While (DataGridViewLotesDisponibles.RowCount > i)
            If (DataGridViewLotesDisponibles.Rows(i).Cells(9).Value <= 180) Then
                DataGridViewLotesDisponibles.Rows(i).DefaultCellStyle.BackColor = Color.Salmon
            End If
            i = i + 1
        End While
    End Sub
    Private Sub DataGridViewLotesDisponibles_ColumnHeaderMouseClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles DataGridViewLotesDisponibles.ColumnHeaderMouseClick
        XSurtirDisponibles()
    End Sub
    Private Sub ButtonSurtir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonSurtir.Click
        Dim i As Integer = 0
        Dim surtir As Integer
        surtir = 0
        If (Val(ESurtirPendientes.Text) = 0) Then
            Dim printer As New Printer
            FormPrincipal.GnResult = 0
            FormPrincipal.GstrErrString = ""
            'If (Company.Connect = False) Then
            Conectar()
            'End If
            FormPrincipal.Entregas = FormPrincipal.Company.GetBusinessObject(SAPbobsCOM.BoObjectTypes.oDeliveryNotes)
            FormPrincipal.Entregas.CardCode = ECardCode.Text
            FormPrincipal.Entregas.DocDate = Today
            FormPrincipal.Entregas.UserFields.Fields.Item("U_puerta").Value = Eu_puerta.Text
            FormPrincipal.Entregas.Lines.ItemCode = EItemCode.Text
            FormPrincipal.Entregas.Lines.Quantity = Val(EXSurtir.Text)
            FormPrincipal.Entregas.Lines.UserFields.Fields.Item("U_baseentry").Value = (EDocEntry.Text)
            FormPrincipal.Entregas.Lines.UserFields.Fields.Item("U_baseline").Value = (EU_Linenum.Text)
            FormPrincipal.Entregas.Lines.UserFields.Fields.Item("U_cempaque").Value = Val(Eu_cempaque.Text)
            FormPrincipal.Entregas.Lines.UserFields.Fields.Item("U_punitario").Value = Val(EU_punitario.Text)
            FormPrincipal.Entregas.Lines.UserFields.Fields.Item("U_dpromocion").Value = EU_dpromocion.Text
            FormPrincipal.Entregas.Lines.UserFields.Fields.Item("U_apromocion").Value = EU_apromocion.Text
            FormPrincipal.Entregas.Lines.Price = Val(EU_price.Text)
            FormPrincipal.Entregas.Lines.UnitPrice = Val(EU_price.Text)
            FormPrincipal.Entregas.Lines.UserFields.Fields.Item("U_pmanual").Value = EU_pmanual.Text
            FormPrincipal.Entregas.Lines.UserFields.Fields.Item("U_promocionsn").Value = EU_promocionsn.Text
            If (Elinestatus.Text = "O") Then
                FormPrincipal.Entregas.Lines.BaseEntry = Val(EDocEntry.Text)
                FormPrincipal.Entregas.Lines.BaseLine = Val(EU_Linenum.Text)
                FormPrincipal.Entregas.Lines.BaseType = "17"
            Else
                FormPrincipal.Entregas.Comments = "Basado en Pedidos de clientes " + EDocEntry.Text
            End If
            While (i < DataGridViewLotesDisponibles.RowCount)
                If (Val(DataGridViewLotesDisponibles.Rows(i).Cells(7).Value()) > 0) Then
                    FormPrincipal.Entregas.Lines.BatchNumbers.BaseLineNumber = 0
                    FormPrincipal.Entregas.Lines.BatchNumbers.BatchNumber = DataGridViewLotesDisponibles.Rows(i).Cells(2).Value()
                    FormPrincipal.Entregas.Lines.BatchNumbers.Quantity = Val(DataGridViewLotesDisponibles.Rows(i).Cells(7).Value())
                    FormPrincipal.Entregas.Lines.BatchNumbers.Add()
                End If
                i = i + 1
            End While
            FormPrincipal.GnResult = FormPrincipal.Entregas.Add()
            If FormPrincipal.GnResult <> 0 Then
                FormPrincipal.Company.GetLastError(FormPrincipal.GnResult, FormPrincipal.GstrErrString)
                MsgBox(FormPrincipal.GnResult & " " & FormPrincipal.GstrErrString)
            Else
                printer.FontName = FormPrincipal.fuente
                printer.FontSize = 10
                printer.Print((ECardName.Text + "                -").Substring(0, 20))
                printer.Print(" Puerta:" + Eu_puerta.Text)
                printer.Print(ECardCode.Text + " " + String.Format("{0:dd/MM/yyyy}", Today()) + " " + TimeOfDay() + " " + EDocNum.Text)
                printer.Print(EItemCode.Text + "   " + EItemName.Text)
                i = 0
                While (i < DataGridViewLotesDisponibles.RowCount)
                    If (Val(DataGridViewLotesDisponibles.Rows(i).Cells(7).Value()) > 0) Then
                        printer.Print(DataGridViewLotesDisponibles.Rows(i).Cells(2).Value() + "   " + Format(Val(DataGridViewLotesDisponibles.Rows(i).Cells(7).Value()), "####").ToString)
                    End If
                    i = i + 1
                End While
                printer.Print("Total:   " + Format(Val(EXSurtir.Text), "####").ToString)
                printer.Print("----------------------------------------------------")
                printer.EndDoc()
            End If
            i = 0
            Me.Close()
            FormPrincipal.Company.Disconnect()
        Else
            MsgBox("La cantidad seleccionada no es igual a la cantidad seleccionada para surtir")
        End If
        i = 0
        SXSurtir()
    End Sub
End Class