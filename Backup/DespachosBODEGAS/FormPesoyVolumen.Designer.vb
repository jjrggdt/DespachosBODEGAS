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
        Me.components = New System.ComponentModel.Container
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.DataGridViewPesoVolumen = New System.Windows.Forms.DataGridView
        Me.LabelVolumen = New System.Windows.Forms.Label
        Me.LabelPeso = New System.Windows.Forms.Label
        Me.LabelBultos = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.ComboBoxPuerta = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.Button1 = New System.Windows.Forms.Button
        Me.VwentradaspesovolumenBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SBO_BOTASADataSet = New DespachosBodegas.SBO_BOTASADataSet
        Me.Vw_entradaspesovolumenTableAdapter = New DespachosBodegas.SBO_BOTASADataSetTableAdapters.vw_entradaspesovolumenTableAdapter
        Me.UpuertaDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocNumDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocDateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CardCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CardNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.BultosDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.SurtidoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.PesoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.VolumenDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DocEntryDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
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
        Me.DataGridViewPesoVolumen.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.UpuertaDataGridViewTextBoxColumn, Me.DocNumDataGridViewTextBoxColumn, Me.DocDateDataGridViewTextBoxColumn, Me.CardCodeDataGridViewTextBoxColumn, Me.CardNameDataGridViewTextBoxColumn, Me.BultosDataGridViewTextBoxColumn, Me.SurtidoDataGridViewTextBoxColumn, Me.PesoDataGridViewTextBoxColumn, Me.VolumenDataGridViewTextBoxColumn, Me.DocEntryDataGridViewTextBoxColumn})
        Me.DataGridViewPesoVolumen.DataSource = Me.VwentradaspesovolumenBindingSource
        Me.DataGridViewPesoVolumen.Location = New System.Drawing.Point(12, 65)
        Me.DataGridViewPesoVolumen.Name = "DataGridViewPesoVolumen"
        Me.DataGridViewPesoVolumen.ReadOnly = True
        Me.DataGridViewPesoVolumen.Size = New System.Drawing.Size(935, 171)
        Me.DataGridViewPesoVolumen.TabIndex = 0
        '
        'LabelVolumen
        '
        Me.LabelVolumen.AutoSize = True
        Me.LabelVolumen.Location = New System.Drawing.Point(618, 17)
        Me.LabelVolumen.Name = "LabelVolumen"
        Me.LabelVolumen.Size = New System.Drawing.Size(13, 13)
        Me.LabelVolumen.TabIndex = 34
        Me.LabelVolumen.Text = "0"
        '
        'LabelPeso
        '
        Me.LabelPeso.AutoSize = True
        Me.LabelPeso.Location = New System.Drawing.Point(490, 17)
        Me.LabelPeso.Name = "LabelPeso"
        Me.LabelPeso.Size = New System.Drawing.Size(13, 13)
        Me.LabelPeso.TabIndex = 33
        Me.LabelPeso.Text = "0"
        '
        'LabelBultos
        '
        Me.LabelBultos.AutoSize = True
        Me.LabelBultos.Location = New System.Drawing.Point(391, 17)
        Me.LabelBultos.Name = "LabelBultos"
        Me.LabelBultos.Size = New System.Drawing.Size(13, 13)
        Me.LabelBultos.TabIndex = 32
        Me.LabelBultos.Text = "0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(561, 17)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(51, 13)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "Volumen:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(450, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(34, 13)
        Me.Label3.TabIndex = 30
        Me.Label3.Text = "Peso:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(346, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(39, 13)
        Me.Label2.TabIndex = 29
        Me.Label2.Text = "Bultos:"
        '
        'ComboBoxPuerta
        '
        Me.ComboBoxPuerta.FormattingEnabled = True
        Me.ComboBoxPuerta.Items.AddRange(New Object() {"01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20"})
        Me.ComboBoxPuerta.Location = New System.Drawing.Point(12, 38)
        Me.ComboBoxPuerta.Name = "ComboBoxPuerta"
        Me.ComboBoxPuerta.Size = New System.Drawing.Size(92, 21)
        Me.ComboBoxPuerta.TabIndex = 28
        Me.ComboBoxPuerta.Text = "01"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(38, 13)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "Puerta"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(142, 36)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(183, 23)
        Me.Button1.TabIndex = 26
        Me.Button1.Text = "Calcula peso y volumen"
        Me.Button1.UseVisualStyleBackColor = True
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
        'Vw_entradaspesovolumenTableAdapter
        '
        Me.Vw_entradaspesovolumenTableAdapter.ClearBeforeFill = True
        '
        'UpuertaDataGridViewTextBoxColumn
        '
        Me.UpuertaDataGridViewTextBoxColumn.DataPropertyName = "U_puerta"
        Me.UpuertaDataGridViewTextBoxColumn.HeaderText = "Puerta"
        Me.UpuertaDataGridViewTextBoxColumn.Name = "UpuertaDataGridViewTextBoxColumn"
        Me.UpuertaDataGridViewTextBoxColumn.ReadOnly = True
        Me.UpuertaDataGridViewTextBoxColumn.Width = 70
        '
        'DocNumDataGridViewTextBoxColumn
        '
        Me.DocNumDataGridViewTextBoxColumn.DataPropertyName = "DocNum"
        Me.DocNumDataGridViewTextBoxColumn.HeaderText = "No. SAP"
        Me.DocNumDataGridViewTextBoxColumn.Name = "DocNumDataGridViewTextBoxColumn"
        Me.DocNumDataGridViewTextBoxColumn.ReadOnly = True
        Me.DocNumDataGridViewTextBoxColumn.Width = 80
        '
        'DocDateDataGridViewTextBoxColumn
        '
        Me.DocDateDataGridViewTextBoxColumn.DataPropertyName = "DocDate"
        Me.DocDateDataGridViewTextBoxColumn.HeaderText = "Fecha"
        Me.DocDateDataGridViewTextBoxColumn.Name = "DocDateDataGridViewTextBoxColumn"
        Me.DocDateDataGridViewTextBoxColumn.ReadOnly = True
        Me.DocDateDataGridViewTextBoxColumn.Width = 70
        '
        'CardCodeDataGridViewTextBoxColumn
        '
        Me.CardCodeDataGridViewTextBoxColumn.DataPropertyName = "CardCode"
        Me.CardCodeDataGridViewTextBoxColumn.HeaderText = "Codigo"
        Me.CardCodeDataGridViewTextBoxColumn.Name = "CardCodeDataGridViewTextBoxColumn"
        Me.CardCodeDataGridViewTextBoxColumn.ReadOnly = True
        Me.CardCodeDataGridViewTextBoxColumn.Width = 70
        '
        'CardNameDataGridViewTextBoxColumn
        '
        Me.CardNameDataGridViewTextBoxColumn.DataPropertyName = "CardName"
        Me.CardNameDataGridViewTextBoxColumn.HeaderText = "Nombre"
        Me.CardNameDataGridViewTextBoxColumn.Name = "CardNameDataGridViewTextBoxColumn"
        Me.CardNameDataGridViewTextBoxColumn.ReadOnly = True
        Me.CardNameDataGridViewTextBoxColumn.Width = 200
        '
        'BultosDataGridViewTextBoxColumn
        '
        Me.BultosDataGridViewTextBoxColumn.DataPropertyName = "Bultos"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N0"
        Me.BultosDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle1
        Me.BultosDataGridViewTextBoxColumn.HeaderText = "Bultos"
        Me.BultosDataGridViewTextBoxColumn.Name = "BultosDataGridViewTextBoxColumn"
        Me.BultosDataGridViewTextBoxColumn.ReadOnly = True
        Me.BultosDataGridViewTextBoxColumn.Width = 70
        '
        'SurtidoDataGridViewTextBoxColumn
        '
        Me.SurtidoDataGridViewTextBoxColumn.DataPropertyName = "Surtido"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N0"
        Me.SurtidoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle2
        Me.SurtidoDataGridViewTextBoxColumn.HeaderText = "Surtido"
        Me.SurtidoDataGridViewTextBoxColumn.Name = "SurtidoDataGridViewTextBoxColumn"
        Me.SurtidoDataGridViewTextBoxColumn.ReadOnly = True
        Me.SurtidoDataGridViewTextBoxColumn.Width = 70
        '
        'PesoDataGridViewTextBoxColumn
        '
        Me.PesoDataGridViewTextBoxColumn.DataPropertyName = "peso"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N0"
        Me.PesoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle3
        Me.PesoDataGridViewTextBoxColumn.HeaderText = "Peso"
        Me.PesoDataGridViewTextBoxColumn.Name = "PesoDataGridViewTextBoxColumn"
        Me.PesoDataGridViewTextBoxColumn.ReadOnly = True
        Me.PesoDataGridViewTextBoxColumn.Width = 80
        '
        'VolumenDataGridViewTextBoxColumn
        '
        Me.VolumenDataGridViewTextBoxColumn.DataPropertyName = "volumen"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N0"
        Me.VolumenDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle4
        Me.VolumenDataGridViewTextBoxColumn.HeaderText = "Volumen"
        Me.VolumenDataGridViewTextBoxColumn.Name = "VolumenDataGridViewTextBoxColumn"
        Me.VolumenDataGridViewTextBoxColumn.ReadOnly = True
        Me.VolumenDataGridViewTextBoxColumn.Width = 80
        '
        'DocEntryDataGridViewTextBoxColumn
        '
        Me.DocEntryDataGridViewTextBoxColumn.DataPropertyName = "DocEntry"
        Me.DocEntryDataGridViewTextBoxColumn.HeaderText = "DocEntry"
        Me.DocEntryDataGridViewTextBoxColumn.Name = "DocEntryDataGridViewTextBoxColumn"
        Me.DocEntryDataGridViewTextBoxColumn.ReadOnly = True
        Me.DocEntryDataGridViewTextBoxColumn.Visible = False
        '
        'FormPesoyVolumen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(959, 248)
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
    Friend WithEvents UpuertaDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocNumDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocDateDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CardCodeDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CardNameDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents BultosDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents SurtidoDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents PesoDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents VolumenDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DocEntryDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
