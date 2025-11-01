Public Class FormPesoyVolumen
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Vw_entradaspesovolumenTableAdapter.Fill(Me.SBO_BOTASADataSet.vw_entradaspesovolumen, ComboBoxPuerta.Text)
        LabelBultos.Text = QueryRegresaEntero("select isnull(sum(surtido),0) from vw_entradaspesovolumen where u_puerta='" + ComboBoxPuerta.Text + "'")
        LabelPeso.Text = QueryRegresaEntero("select isnull(sum(peso),0) from vw_entradaspesovolumen where u_puerta='" + ComboBoxPuerta.Text + "'")
        LabelVolumen.Text = QueryRegresaEntero("select isnull(sum(volumen),0) from vw_entradaspesovolumen where u_puerta='" + ComboBoxPuerta.Text + "'")
        LabelImporte.Text = QueryRegresaDecimal("select isnull(sum(importe),0) from vw_entradaspesovolumen where u_puerta='" + ComboBoxPuerta.Text + "'").ToString("c2")
    End Sub

    Private Sub FormPesoyVolumen_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class