<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormComprometidos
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.DataGridViewComprometidos = New System.Windows.Forms.DataGridView()
        Me.DocNumDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CardCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CardNameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemCodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DscriptionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QuantityDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OpenQtyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.VwentregaspartidasabiertasBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SBO_BOTASADataSet = New DespachosBodegas.SBO_BOTASADataSet()
        Me.Vw_entregaspartidasabiertasTableAdapter = New DespachosBodegas.SBO_BOTASADataSetTableAdapters.vw_entregaspartidasabiertasTableAdapter()
        CType(Me.DataGridViewComprometidos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VwentregaspartidasabiertasBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SBO_BOTASADataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridViewComprometidos
        '
        Me.DataGridViewComprometidos.AllowUserToAddRows = False
        Me.DataGridViewComprometidos.AllowUserToDeleteRows = False
        Me.DataGridViewComprometidos.AutoGenerateColumns = False
        Me.DataGridViewComprometidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewComprometidos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DocNumDataGridViewTextBoxColumn, Me.CardCodeDataGridViewTextBoxColumn, Me.CardNameDataGridViewTextBoxColumn, Me.ItemCodeDataGridViewTextBoxColumn, Me.DscriptionDataGridViewTextBoxColumn, Me.QuantityDataGridViewTextBoxColumn, Me.OpenQtyDataGridViewTextBoxColumn})
        Me.DataGridViewComprometidos.DataSource = Me.VwentregaspartidasabiertasBindingSource
        Me.DataGridViewComprometidos.Location = New System.Drawing.Point(12, 12)
        Me.DataGridViewComprometidos.Name = "DataGridViewComprometidos"
        Me.DataGridViewComprometidos.ReadOnly = True
        Me.DataGridViewComprometidos.Size = New System.Drawing.Size(840, 254)
        Me.DataGridViewComprometidos.TabIndex = 0
        '
        'DocNumDataGridViewTextBoxColumn
        '
        Me.DocNumDataGridViewTextBoxColumn.DataPropertyName = "DocNum"
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle1.Format = "N0"
        Me.DocNumDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle1
        Me.DocNumDataGridViewTextBoxColumn.HeaderText = "No. SAP"
        Me.DocNumDataGridViewTextBoxColumn.Name = "DocNumDataGridViewTextBoxColumn"
        Me.DocNumDataGridViewTextBoxColumn.ReadOnly = True
        Me.DocNumDataGridViewTextBoxColumn.Width = 80
        '
        'CardCodeDataGridViewTextBoxColumn
        '
        Me.CardCodeDataGridViewTextBoxColumn.DataPropertyName = "CardCode"
        Me.CardCodeDataGridViewTextBoxColumn.HeaderText = "Cliente"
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
        'ItemCodeDataGridViewTextBoxColumn
        '
        Me.ItemCodeDataGridViewTextBoxColumn.DataPropertyName = "ItemCode"
        Me.ItemCodeDataGridViewTextBoxColumn.HeaderText = "Codigo"
        Me.ItemCodeDataGridViewTextBoxColumn.Name = "ItemCodeDataGridViewTextBoxColumn"
        Me.ItemCodeDataGridViewTextBoxColumn.ReadOnly = True
        Me.ItemCodeDataGridViewTextBoxColumn.Width = 70
        '
        'DscriptionDataGridViewTextBoxColumn
        '
        Me.DscriptionDataGridViewTextBoxColumn.DataPropertyName = "Dscription"
        Me.DscriptionDataGridViewTextBoxColumn.HeaderText = "Descripcion"
        Me.DscriptionDataGridViewTextBoxColumn.Name = "DscriptionDataGridViewTextBoxColumn"
        Me.DscriptionDataGridViewTextBoxColumn.ReadOnly = True
        Me.DscriptionDataGridViewTextBoxColumn.Width = 200
        '
        'QuantityDataGridViewTextBoxColumn
        '
        Me.QuantityDataGridViewTextBoxColumn.DataPropertyName = "Quantity"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N0"
        Me.QuantityDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle2
        Me.QuantityDataGridViewTextBoxColumn.HeaderText = "Cantidad"
        Me.QuantityDataGridViewTextBoxColumn.Name = "QuantityDataGridViewTextBoxColumn"
        Me.QuantityDataGridViewTextBoxColumn.ReadOnly = True
        Me.QuantityDataGridViewTextBoxColumn.Width = 70
        '
        'OpenQtyDataGridViewTextBoxColumn
        '
        Me.OpenQtyDataGridViewTextBoxColumn.DataPropertyName = "OpenQty"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N0"
        Me.OpenQtyDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle3
        Me.OpenQtyDataGridViewTextBoxColumn.HeaderText = "X Surtir"
        Me.OpenQtyDataGridViewTextBoxColumn.Name = "OpenQtyDataGridViewTextBoxColumn"
        Me.OpenQtyDataGridViewTextBoxColumn.ReadOnly = True
        Me.OpenQtyDataGridViewTextBoxColumn.Width = 70
        '
        'VwentregaspartidasabiertasBindingSource
        '
        Me.VwentregaspartidasabiertasBindingSource.DataMember = "vw_entregaspartidasabiertas"
        Me.VwentregaspartidasabiertasBindingSource.DataSource = Me.SBO_BOTASADataSet
        '
        'SBO_BOTASADataSet
        '
        Me.SBO_BOTASADataSet.DataSetName = "SBO_BOTASADataSet"
        Me.SBO_BOTASADataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Vw_entregaspartidasabiertasTableAdapter
        '
        Me.Vw_entregaspartidasabiertasTableAdapter.ClearBeforeFill = True
        '
        'FormComprometidos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(864, 278)
        Me.Controls.Add(Me.DataGridViewComprometidos)
        Me.Name = "FormComprometidos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Comprometidos"
        CType(Me.DataGridViewComprometidos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VwentregaspartidasabiertasBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SBO_BOTASADataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DataGridViewComprometidos As System.Windows.Forms.DataGridView
    Friend WithEvents VwentregaspartidasabiertasBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents SBO_BOTASADataSet As DespachosBodegas.SBO_BOTASADataSet
    Friend WithEvents Vw_entregaspartidasabiertasTableAdapter As DespachosBodegas.SBO_BOTASADataSetTableAdapters.vw_entregaspartidasabiertasTableAdapter
    Friend WithEvents DocNumDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CardCodeDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CardNameDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ItemCodeDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DscriptionDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents QuantityDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents OpenQtyDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
