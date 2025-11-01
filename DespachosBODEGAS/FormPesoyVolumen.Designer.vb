<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormPesoyVolumen
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataGridViewPesoVolumen = New System.Windows.Forms.DataGridView()
        Me.UpuertaDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DocNumDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DocDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CardCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CardNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BultosDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SurtidoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PesoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VolumenDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DocEntryDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Importe = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VwentradaspesovolumenBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SBO_BOTASADataSet = New DespachosBodegas.SBO_BOTASADataSet()
        Me.LabelVolumen = New System.Windows.Forms.Label()
        Me.LabelPeso = New System.Windows.Forms.Label()
        Me.LabelBultos = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ComboBoxPuerta = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Vw_entradaspesovolumenTableAdapter = New DespachosBodegas.SBO_BOTASADataSetTableAdapters.vw_entradaspesovolumenTableAdapter()
        Me.LabelImporte = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.DataGridViewPesoVolumen, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VwentradaspesovolumenBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SBO_BOTASADataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridViewPesoVolumen
        '
        Me.DataGridViewPesoVolumen.AllowUserToAddRows = False
        Me.DataGridViewPesoVolumen.AllowUserToDeleteRows = False
        Me.DataGridViewPesoVolumen.AutoGenerateColumns = False
        Me.DataGridViewPesoVolumen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewPesoVolumen.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.UpuertaDataGridViewTextBoxColumn, Me.DocNumDataGridViewTextBoxColumn, Me.DocDateDataGridViewTextBoxColumn, Me.CardCodeDataGridViewTextBoxColumn, Me.CardNameDataGridViewTextBoxColumn, Me.BultosDataGridViewTextBoxColumn, Me.SurtidoDataGridViewTextBoxColumn, Me.PesoDataGridViewTextBoxColumn, Me.VolumenDataGridViewTextBoxColumn, Me.DocEntryDataGridViewTextBoxColumn, Me.Importe})
        Me.DataGridViewPesoVolumen.DataSource = Me.VwentradaspesovolumenBindingSource
        Me.DataGridViewPesoVolumen.Location = New System.Drawing.Point(16, 80)
        Me.DataGridViewPesoVolumen.Margin = New System.Windows.Forms.Padding(4)
        Me.DataGridViewPesoVolumen.Name = "DataGridViewPesoVolumen"
        Me.DataGridViewPesoVolumen.ReadOnly = True
        Me.DataGridViewPesoVolumen.RowHeadersWidth = 51
        Me.DataGridViewPesoVolumen.Size = New System.Drawing.Size(1247, 210)
        Me.DataGridViewPesoVolumen.TabIndex = 0
        '
        'UpuertaDataGridViewTextBoxColumn
        '
        Me.UpuertaDataGridViewTextBoxColumn.DataPropertyName = "U_puerta"
        Me.UpuertaDataGridViewTextBoxColumn.HeaderText = "Puerta"
        Me.UpuertaDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.UpuertaDataGridViewTextBoxColumn.Name = "UpuertaDataGridViewTextBoxColumn"
        Me.UpuertaDataGridViewTextBoxColumn.ReadOnly = True
        Me.UpuertaDataGridViewTextBoxColumn.Width = 70
        '
        'DocNumDataGridViewTextBoxColumn
        '
        Me.DocNumDataGridViewTextBoxColumn.DataPropertyName = "DocNum"
        Me.DocNumDataGridViewTextBoxColumn.HeaderText = "No. SAP"
        Me.DocNumDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.DocNumDataGridViewTextBoxColumn.Name = "DocNumDataGridViewTextBoxColumn"
        Me.DocNumDataGridViewTextBoxColumn.ReadOnly = True
        Me.DocNumDataGridViewTextBoxColumn.Width = 80
        '
        'DocDateDataGridViewTextBoxColumn
        '
        Me.DocDateDataGridViewTextBoxColumn.DataPropertyName = "DocDate"
        Me.DocDateDataGridViewTextBoxColumn.HeaderText = "Fecha"
        Me.DocDateDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.DocDateDataGridViewTextBoxColumn.Name = "DocDateDataGridViewTextBoxColumn"
        Me.DocDateDataGridViewTextBoxColumn.ReadOnly = True
        Me.DocDateDataGridViewTextBoxColumn.Width = 70
        '
        'CardCodeDataGridViewTextBoxColumn
        '
        Me.CardCodeDataGridViewTextBoxColumn.DataPropertyName = "CardCode"
        Me.CardCodeDataGridViewTextBoxColumn.HeaderText = "Codigo"
        Me.CardCodeDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.CardCodeDataGridViewTextBoxColumn.Name = "CardCodeDataGridViewTextBoxColumn"
        Me.CardCodeDataGridViewTextBoxColumn.ReadOnly = True
        Me.CardCodeDataGridViewTextBoxColumn.Width = 70
        '
        'CardNameDataGridViewTextBoxColumn
        '
        Me.CardNameDataGridViewTextBoxColumn.DataPropertyName = "CardName"
        Me.CardNameDataGridViewTextBoxColumn.HeaderText = "Nombre"
        Me.CardNameDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.CardNameDataGridViewTextBoxColumn.Name = "CardNameDataGridViewTextBoxColumn"
        Me.CardNameDataGridViewTextBoxColumn.ReadOnly = True
        Me.CardNameDataGridViewTextBoxColumn.Width = 200
        '
        'BultosDataGridViewTextBoxColumn
        '
        Me.BultosDataGridViewTextBoxColumn.DataPropertyName = "Bultos"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N0"
        Me.BultosDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle6
        Me.BultosDataGridViewTextBoxColumn.HeaderText = "Bultos"
        Me.BultosDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.BultosDataGridViewTextBoxColumn.Name = "BultosDataGridViewTextBoxColumn"
        Me.BultosDataGridViewTextBoxColumn.ReadOnly = True
        Me.BultosDataGridViewTextBoxColumn.Width = 70
        '
        'SurtidoDataGridViewTextBoxColumn
        '
        Me.SurtidoDataGridViewTextBoxColumn.DataPropertyName = "Surtido"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle7.Format = "N0"
        Me.SurtidoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle7
        Me.SurtidoDataGridViewTextBoxColumn.HeaderText = "Surtido"
        Me.SurtidoDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.SurtidoDataGridViewTextBoxColumn.Name = "SurtidoDataGridViewTextBoxColumn"
        Me.SurtidoDataGridViewTextBoxColumn.ReadOnly = True
        Me.SurtidoDataGridViewTextBoxColumn.Width = 70
        '
        'PesoDataGridViewTextBoxColumn
        '
        Me.PesoDataGridViewTextBoxColumn.DataPropertyName = "peso"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle8.Format = "N0"
        Me.PesoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle8
        Me.PesoDataGridViewTextBoxColumn.HeaderText = "Peso"
        Me.PesoDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.PesoDataGridViewTextBoxColumn.Name = "PesoDataGridViewTextBoxColumn"
        Me.PesoDataGridViewTextBoxColumn.ReadOnly = True
        Me.PesoDataGridViewTextBoxColumn.Width = 80
        '
        'VolumenDataGridViewTextBoxColumn
        '
        Me.VolumenDataGridViewTextBoxColumn.DataPropertyName = "volumen"
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle9.Format = "N0"
        Me.VolumenDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle9
        Me.VolumenDataGridViewTextBoxColumn.HeaderText = "Volumen"
        Me.VolumenDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.VolumenDataGridViewTextBoxColumn.Name = "VolumenDataGridViewTextBoxColumn"
        Me.VolumenDataGridViewTextBoxColumn.ReadOnly = True
        Me.VolumenDataGridViewTextBoxColumn.Width = 80
        '
        'DocEntryDataGridViewTextBoxColumn
        '
        Me.DocEntryDataGridViewTextBoxColumn.DataPropertyName = "DocEntry"
        Me.DocEntryDataGridViewTextBoxColumn.HeaderText = "DocEntry"
        Me.DocEntryDataGridViewTextBoxColumn.MinimumWidth = 6
        Me.DocEntryDataGridViewTextBoxColumn.Name = "DocEntryDataGridViewTextBoxColumn"
        Me.DocEntryDataGridViewTextBoxColumn.ReadOnly = True
        Me.DocEntryDataGridViewTextBoxColumn.Visible = False
        Me.DocEntryDataGridViewTextBoxColumn.Width = 125
        '
        'Importe
        '
        Me.Importe.DataPropertyName = "Importe"
        DataGridViewCellStyle10.Format = "C2"
        Me.Importe.DefaultCellStyle = DataGridViewCellStyle10
        Me.Importe.HeaderText = "Importe"
        Me.Importe.MinimumWidth = 6
        Me.Importe.Name = "Importe"
        Me.Importe.ReadOnly = True
        Me.Importe.Width = 125
        '
        'VwentradaspesovolumenBindingSource
        '
        Me.VwentradaspesovolumenBindingSource.DataMember = "vw_entradaspesovolumen"
        Me.VwentradaspesovolumenBindingSource.DataSource = Me.SBO_BOTASADataSet
        '
        'SBO_BOTASADataSet
        '
        Me.SBO_BOTASADataSet.DataSetName = "SBO_BOTASADataSet"
        Me.SBO_BOTASADataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'LabelVolumen
        '
        Me.LabelVolumen.AutoSize = True
        Me.LabelVolumen.Location = New System.Drawing.Point(824, 21)
        Me.LabelVolumen.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelVolumen.Name = "LabelVolumen"
        Me.LabelVolumen.Size = New System.Drawing.Size(14, 16)
        Me.LabelVolumen.TabIndex = 34
        Me.LabelVolumen.Text = "0"
        '
        'LabelPeso
        '
        Me.LabelPeso.AutoSize = True
        Me.LabelPeso.Location = New System.Drawing.Point(653, 21)
        Me.LabelPeso.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelPeso.Name = "LabelPeso"
        Me.LabelPeso.Size = New System.Drawing.Size(14, 16)
        Me.LabelPeso.TabIndex = 33
        Me.LabelPeso.Text = "0"
        '
        'LabelBultos
        '
        Me.LabelBultos.AutoSize = True
        Me.LabelBultos.Location = New System.Drawing.Point(521, 21)
        Me.LabelBultos.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelBultos.Name = "LabelBultos"
        Me.LabelBultos.Size = New System.Drawing.Size(14, 16)
        Me.LabelBultos.TabIndex = 32
        Me.LabelBultos.Text = "0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(748, 21)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(63, 16)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "Volumen:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(600, 21)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(42, 16)
        Me.Label3.TabIndex = 30
        Me.Label3.Text = "Peso:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(461, 21)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 16)
        Me.Label2.TabIndex = 29
        Me.Label2.Text = "Bultos:"
        '
        'ComboBoxPuerta
        '
        Me.ComboBoxPuerta.FormattingEnabled = True
        Me.ComboBoxPuerta.Items.AddRange(New Object() {"01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20"})
        Me.ComboBoxPuerta.Location = New System.Drawing.Point(16, 47)
        Me.ComboBoxPuerta.Margin = New System.Windows.Forms.Padding(4)
        Me.ComboBoxPuerta.Name = "ComboBoxPuerta"
        Me.ComboBoxPuerta.Size = New System.Drawing.Size(121, 24)
        Me.ComboBoxPuerta.TabIndex = 28
        Me.ComboBoxPuerta.Text = "01"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 21)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(46, 16)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "Puerta"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(189, 44)
        Me.Button1.Margin = New System.Windows.Forms.Padding(4)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(244, 28)
        Me.Button1.TabIndex = 26
        Me.Button1.Text = "Calcula peso y volumen"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Vw_entradaspesovolumenTableAdapter
        '
        Me.Vw_entradaspesovolumenTableAdapter.ClearBeforeFill = True
        '
        'LabelImporte
        '
        Me.LabelImporte.AutoSize = True
        Me.LabelImporte.Location = New System.Drawing.Point(949, 21)
        Me.LabelImporte.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LabelImporte.Name = "LabelImporte"
        Me.LabelImporte.Size = New System.Drawing.Size(14, 16)
        Me.LabelImporte.TabIndex = 36
        Me.LabelImporte.Text = "0"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(873, 21)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(69, 20)
        Me.Label6.TabIndex = 35
        Me.Label6.Text = "Importe:"
        '
        'FormPesoyVolumen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(1279, 305)
        Me.Controls.Add(Me.LabelImporte)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.LabelVolumen)
        Me.Controls.Add(Me.LabelPeso)
        Me.Controls.Add(Me.LabelBultos)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ComboBoxPuerta)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.DataGridViewPesoVolumen)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FormPesoyVolumen"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FormPesoyVolumen"
        CType(Me.DataGridViewPesoVolumen, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VwentradaspesovolumenBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SBO_BOTASADataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DataGridViewPesoVolumen As System.Windows.Forms.DataGridView
    Friend WithEvents VwentradaspesovolumenBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SBO_BOTASADataSet As DespachosBodegas.SBO_BOTASADataSet
    Friend WithEvents Vw_entradaspesovolumenTableAdapter As DespachosBodegas.SBO_BOTASADataSetTableAdapters.vw_entradaspesovolumenTableAdapter
    Friend WithEvents LabelVolumen As System.Windows.Forms.Label
    Friend WithEvents LabelPeso As System.Windows.Forms.Label
    Friend WithEvents LabelBultos As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ComboBoxPuerta As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents UpuertaDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DocNumDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DocDateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CardCodeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CardNameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BultosDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SurtidoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PesoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents VolumenDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DocEntryDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Importe As DataGridViewTextBoxColumn
    Friend WithEvents LabelImporte As Label
    Friend WithEvents Label6 As Label
End Class
