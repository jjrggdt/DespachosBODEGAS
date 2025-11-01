<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormSurtir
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
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.ECardCode = New System.Windows.Forms.Label
        Me.EDocNum = New System.Windows.Forms.Label
        Me.Elinestatus = New System.Windows.Forms.Label
        Me.EU_promocionsn = New System.Windows.Forms.Label
        Me.EU_pmanual = New System.Windows.Forms.Label
        Me.EU_price = New System.Windows.Forms.Label
        Me.EU_apromocion = New System.Windows.Forms.Label
        Me.EU_dpromocion = New System.Windows.Forms.Label
        Me.EU_punitario = New System.Windows.Forms.Label
        Me.Eu_cempaque = New System.Windows.Forms.Label
        Me.EDocEntry = New System.Windows.Forms.Label
        Me.Epuerta = New System.Windows.Forms.Label
        Me.EXSurtir = New System.Windows.Forms.Label
        Me.EItemName = New System.Windows.Forms.Label
        Me.EItemCode = New System.Windows.Forms.Label
        Me.ButtonSurtir = New System.Windows.Forms.Button
        Me.Actualizar = New System.Windows.Forms.Button
        Me.ECardName = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Eu_puerta = New System.Windows.Forms.Label
        Me.DataGridViewLotesDisponibles = New System.Windows.Forms.DataGridView
        Me.ESurtirPendientes = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.EU_Linenum = New System.Windows.Forms.Label
        Me.VwentregaslotesdisponiblesBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.SBO_BOTASADataSet = New DespachosBodegas.SBO_BOTASADataSet
        Me.Vw_entregaslotesdisponiblesTableAdapter = New DespachosBodegas.SBO_BOTASADataSetTableAdapters.vw_entregaslotesdisponiblesTableAdapter
        Me.CodigoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.DescripcionDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.LoteDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.CantidadDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.FechaVencimientoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.FechaIngresoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.ASurtir = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Seleccionado = New System.Windows.Forms.DataGridViewTextBoxColumn
        Me.Surtir = New System.Windows.Forms.DataGridViewButtonColumn
        Me.dias = New System.Windows.Forms.DataGridViewTextBoxColumn
        CType(Me.DataGridViewLotesDisponibles, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.VwentregaslotesdisponiblesBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SBO_BOTASADataSet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ECardCode
        '
        Me.ECardCode.AutoSize = True
        Me.ECardCode.Location = New System.Drawing.Point(781, 359)
        Me.ECardCode.Name = "ECardCode"
        Me.ECardCode.Size = New System.Drawing.Size(61, 13)
        Me.ECardCode.TabIndex = 37
        Me.ECardCode.Text = "ECardCode"
        Me.ECardCode.Visible = False
        '
        'EDocNum
        '
        Me.EDocNum.AutoSize = True
        Me.EDocNum.Location = New System.Drawing.Point(725, 359)
        Me.EDocNum.Name = "EDocNum"
        Me.EDocNum.Size = New System.Drawing.Size(56, 13)
        Me.EDocNum.TabIndex = 36
        Me.EDocNum.Text = "EDocNum"
        Me.EDocNum.Visible = False
        '
        'Elinestatus
        '
        Me.Elinestatus.AutoSize = True
        Me.Elinestatus.Location = New System.Drawing.Point(725, 346)
        Me.Elinestatus.Name = "Elinestatus"
        Me.Elinestatus.Size = New System.Drawing.Size(58, 13)
        Me.Elinestatus.TabIndex = 35
        Me.Elinestatus.Text = "Elinestatus"
        Me.Elinestatus.Visible = False
        '
        'EU_promocionsn
        '
        Me.EU_promocionsn.AutoSize = True
        Me.EU_promocionsn.Location = New System.Drawing.Point(725, 333)
        Me.EU_promocionsn.Name = "EU_promocionsn"
        Me.EU_promocionsn.Size = New System.Drawing.Size(88, 13)
        Me.EU_promocionsn.TabIndex = 34
        Me.EU_promocionsn.Text = "EU_promocionsn"
        Me.EU_promocionsn.Visible = False
        '
        'EU_pmanual
        '
        Me.EU_pmanual.AutoSize = True
        Me.EU_pmanual.Location = New System.Drawing.Point(725, 320)
        Me.EU_pmanual.Name = "EU_pmanual"
        Me.EU_pmanual.Size = New System.Drawing.Size(68, 13)
        Me.EU_pmanual.TabIndex = 33
        Me.EU_pmanual.Text = "EU_pmanual"
        Me.EU_pmanual.Visible = False
        '
        'EU_price
        '
        Me.EU_price.AutoSize = True
        Me.EU_price.Location = New System.Drawing.Point(725, 307)
        Me.EU_price.Name = "EU_price"
        Me.EU_price.Size = New System.Drawing.Size(51, 13)
        Me.EU_price.TabIndex = 32
        Me.EU_price.Text = "EU_price"
        Me.EU_price.Visible = False
        '
        'EU_apromocion
        '
        Me.EU_apromocion.AutoSize = True
        Me.EU_apromocion.Location = New System.Drawing.Point(725, 294)
        Me.EU_apromocion.Name = "EU_apromocion"
        Me.EU_apromocion.Size = New System.Drawing.Size(83, 13)
        Me.EU_apromocion.TabIndex = 31
        Me.EU_apromocion.Text = "EU_apromocion"
        Me.EU_apromocion.Visible = False
        '
        'EU_dpromocion
        '
        Me.EU_dpromocion.AutoSize = True
        Me.EU_dpromocion.Location = New System.Drawing.Point(725, 281)
        Me.EU_dpromocion.Name = "EU_dpromocion"
        Me.EU_dpromocion.Size = New System.Drawing.Size(83, 13)
        Me.EU_dpromocion.TabIndex = 30
        Me.EU_dpromocion.Text = "EU_dpromocion"
        Me.EU_dpromocion.Visible = False
        '
        'EU_punitario
        '
        Me.EU_punitario.AutoSize = True
        Me.EU_punitario.Location = New System.Drawing.Point(725, 268)
        Me.EU_punitario.Name = "EU_punitario"
        Me.EU_punitario.Size = New System.Drawing.Size(68, 13)
        Me.EU_punitario.TabIndex = 29
        Me.EU_punitario.Text = "EU_punitario"
        Me.EU_punitario.Visible = False
        '
        'Eu_cempaque
        '
        Me.Eu_cempaque.AutoSize = True
        Me.Eu_cempaque.Location = New System.Drawing.Point(725, 255)
        Me.Eu_cempaque.Name = "Eu_cempaque"
        Me.Eu_cempaque.Size = New System.Drawing.Size(76, 13)
        Me.Eu_cempaque.TabIndex = 28
        Me.Eu_cempaque.Text = "Eu_cempaque"
        Me.Eu_cempaque.Visible = False
        '
        'EDocEntry
        '
        Me.EDocEntry.AutoSize = True
        Me.EDocEntry.Location = New System.Drawing.Point(725, 242)
        Me.EDocEntry.Name = "EDocEntry"
        Me.EDocEntry.Size = New System.Drawing.Size(58, 13)
        Me.EDocEntry.TabIndex = 27
        Me.EDocEntry.Text = "EDocEntry"
        Me.EDocEntry.Visible = False
        '
        'Epuerta
        '
        Me.Epuerta.AutoSize = True
        Me.Epuerta.Location = New System.Drawing.Point(725, 229)
        Me.Epuerta.Name = "Epuerta"
        Me.Epuerta.Size = New System.Drawing.Size(44, 13)
        Me.Epuerta.TabIndex = 26
        Me.Epuerta.Text = "Epuerta"
        Me.Epuerta.Visible = False
        '
        'EXSurtir
        '
        Me.EXSurtir.AutoSize = True
        Me.EXSurtir.Location = New System.Drawing.Point(464, 13)
        Me.EXSurtir.Name = "EXSurtir"
        Me.EXSurtir.Size = New System.Drawing.Size(45, 13)
        Me.EXSurtir.TabIndex = 25
        Me.EXSurtir.Text = "EXSurtir"
        '
        'EItemName
        '
        Me.EItemName.AutoSize = True
        Me.EItemName.Location = New System.Drawing.Point(77, 13)
        Me.EItemName.Name = "EItemName"
        Me.EItemName.Size = New System.Drawing.Size(62, 13)
        Me.EItemName.TabIndex = 24
        Me.EItemName.Text = "EItemName"
        '
        'EItemCode
        '
        Me.EItemCode.AutoSize = True
        Me.EItemCode.Location = New System.Drawing.Point(12, 13)
        Me.EItemCode.Name = "EItemCode"
        Me.EItemCode.Size = New System.Drawing.Size(59, 13)
        Me.EItemCode.TabIndex = 23
        Me.EItemCode.Text = "EItemCode"
        '
        'ButtonSurtir
        '
        Me.ButtonSurtir.Location = New System.Drawing.Point(725, 126)
        Me.ButtonSurtir.Name = "ButtonSurtir"
        Me.ButtonSurtir.Size = New System.Drawing.Size(95, 69)
        Me.ButtonSurtir.TabIndex = 45
        Me.ButtonSurtir.Text = "Finalizar e imprimir"
        Me.ButtonSurtir.UseVisualStyleBackColor = True
        '
        'Actualizar
        '
        Me.Actualizar.Location = New System.Drawing.Point(728, 3)
        Me.Actualizar.Name = "Actualizar"
        Me.Actualizar.Size = New System.Drawing.Size(92, 23)
        Me.Actualizar.TabIndex = 44
        Me.Actualizar.Text = "X Surtir"
        Me.Actualizar.UseVisualStyleBackColor = True
        '
        'ECardName
        '
        Me.ECardName.AutoSize = True
        Me.ECardName.Location = New System.Drawing.Point(322, 13)
        Me.ECardName.Name = "ECardName"
        Me.ECardName.Size = New System.Drawing.Size(64, 13)
        Me.ECardName.TabIndex = 43
        Me.ECardName.Text = "ECardName"
        Me.ECardName.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(725, 52)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(63, 13)
        Me.Label3.TabIndex = 41
        Me.Label3.Text = "Pendientes:"
        '
        'Eu_puerta
        '
        Me.Eu_puerta.AutoSize = True
        Me.Eu_puerta.Location = New System.Drawing.Point(725, 372)
        Me.Eu_puerta.Name = "Eu_puerta"
        Me.Eu_puerta.Size = New System.Drawing.Size(56, 13)
        Me.Eu_puerta.TabIndex = 40
        Me.Eu_puerta.Text = "Eu_puerta"
        Me.Eu_puerta.Visible = False
        '
        'DataGridViewLotesDisponibles
        '
        Me.DataGridViewLotesDisponibles.AllowUserToAddRows = False
        Me.DataGridViewLotesDisponibles.AllowUserToDeleteRows = False
        Me.DataGridViewLotesDisponibles.AutoGenerateColumns = False
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewLotesDisponibles.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridViewLotesDisponibles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridViewLotesDisponibles.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CodigoDataGridViewTextBoxColumn, Me.DescripcionDataGridViewTextBoxColumn, Me.LoteDataGridViewTextBoxColumn, Me.CantidadDataGridViewTextBoxColumn, Me.FechaVencimientoDataGridViewTextBoxColumn, Me.FechaIngresoDataGridViewTextBoxColumn, Me.ASurtir, Me.Seleccionado, Me.Surtir, Me.dias})
        Me.DataGridViewLotesDisponibles.DataSource = Me.VwentregaslotesdisponiblesBindingSource
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridViewLotesDisponibles.DefaultCellStyle = DataGridViewCellStyle7
        Me.DataGridViewLotesDisponibles.Location = New System.Drawing.Point(12, 39)
        Me.DataGridViewLotesDisponibles.Name = "DataGridViewLotesDisponibles"
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewLotesDisponibles.RowHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.DataGridViewLotesDisponibles.Size = New System.Drawing.Size(694, 360)
        Me.DataGridViewLotesDisponibles.TabIndex = 38
        '
        'ESurtirPendientes
        '
        Me.ESurtirPendientes.AutoSize = True
        Me.ESurtirPendientes.Location = New System.Drawing.Point(725, 86)
        Me.ESurtirPendientes.Name = "ESurtirPendientes"
        Me.ESurtirPendientes.Size = New System.Drawing.Size(91, 13)
        Me.ESurtirPendientes.TabIndex = 46
        Me.ESurtirPendientes.Text = "ESurtirPendientes"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(410, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(48, 13)
        Me.Label1.TabIndex = 47
        Me.Label1.Text = "Pedidos:"
        '
        'EU_Linenum
        '
        Me.EU_Linenum.AutoSize = True
        Me.EU_Linenum.Location = New System.Drawing.Point(725, 386)
        Me.EU_Linenum.Name = "EU_Linenum"
        Me.EU_Linenum.Size = New System.Drawing.Size(68, 13)
        Me.EU_Linenum.TabIndex = 48
        Me.EU_Linenum.Text = "EU_Linenum"
        Me.EU_Linenum.Visible = False
        '
        'VwentregaslotesdisponiblesBindingSource
        '
        Me.VwentregaslotesdisponiblesBindingSource.DataMember = "vw_entregaslotesdisponibles"
        Me.VwentregaslotesdisponiblesBindingSource.DataSource = Me.SBO_BOTASADataSet
        '
        'SBO_BOTASADataSet
        '
        Me.SBO_BOTASADataSet.DataSetName = "SBO_BOTASADataSet"
        Me.SBO_BOTASADataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Vw_entregaslotesdisponiblesTableAdapter
        '
        Me.Vw_entregaslotesdisponiblesTableAdapter.ClearBeforeFill = True
        '
        'CodigoDataGridViewTextBoxColumn
        '
        Me.CodigoDataGridViewTextBoxColumn.DataPropertyName = "Codigo"
        Me.CodigoDataGridViewTextBoxColumn.HeaderText = "Codigo"
        Me.CodigoDataGridViewTextBoxColumn.Name = "CodigoDataGridViewTextBoxColumn"
        Me.CodigoDataGridViewTextBoxColumn.Visible = False
        Me.CodigoDataGridViewTextBoxColumn.Width = 80
        '
        'DescripcionDataGridViewTextBoxColumn
        '
        Me.DescripcionDataGridViewTextBoxColumn.DataPropertyName = "Descripcion"
        Me.DescripcionDataGridViewTextBoxColumn.HeaderText = "Descripcion"
        Me.DescripcionDataGridViewTextBoxColumn.Name = "DescripcionDataGridViewTextBoxColumn"
        Me.DescripcionDataGridViewTextBoxColumn.Visible = False
        '
        'LoteDataGridViewTextBoxColumn
        '
        Me.LoteDataGridViewTextBoxColumn.DataPropertyName = "Lote"
        Me.LoteDataGridViewTextBoxColumn.HeaderText = "Lote"
        Me.LoteDataGridViewTextBoxColumn.Name = "LoteDataGridViewTextBoxColumn"
        Me.LoteDataGridViewTextBoxColumn.Width = 60
        '
        'CantidadDataGridViewTextBoxColumn
        '
        Me.CantidadDataGridViewTextBoxColumn.DataPropertyName = "Cantidad"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.Format = "N0"
        Me.CantidadDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle2
        Me.CantidadDataGridViewTextBoxColumn.HeaderText = "Cantidad"
        Me.CantidadDataGridViewTextBoxColumn.Name = "CantidadDataGridViewTextBoxColumn"
        Me.CantidadDataGridViewTextBoxColumn.Width = 80
        '
        'FechaVencimientoDataGridViewTextBoxColumn
        '
        Me.FechaVencimientoDataGridViewTextBoxColumn.DataPropertyName = "FechaVencimiento"
        DataGridViewCellStyle3.Format = "d"
        DataGridViewCellStyle3.NullValue = Nothing
        Me.FechaVencimientoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle3
        Me.FechaVencimientoDataGridViewTextBoxColumn.HeaderText = "FechaVencimiento"
        Me.FechaVencimientoDataGridViewTextBoxColumn.Name = "FechaVencimientoDataGridViewTextBoxColumn"
        Me.FechaVencimientoDataGridViewTextBoxColumn.ReadOnly = True
        '
        'FechaIngresoDataGridViewTextBoxColumn
        '
        Me.FechaIngresoDataGridViewTextBoxColumn.DataPropertyName = "FechaIngreso"
        Me.FechaIngresoDataGridViewTextBoxColumn.HeaderText = "FechaIngreso"
        Me.FechaIngresoDataGridViewTextBoxColumn.Name = "FechaIngresoDataGridViewTextBoxColumn"
        Me.FechaIngresoDataGridViewTextBoxColumn.ReadOnly = True
        '
        'ASurtir
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle4.Format = "N0"
        Me.ASurtir.DefaultCellStyle = DataGridViewCellStyle4
        Me.ASurtir.HeaderText = "Surtir"
        Me.ASurtir.Name = "ASurtir"
        Me.ASurtir.Width = 70
        '
        'Seleccionado
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N0"
        DataGridViewCellStyle5.NullValue = Nothing
        Me.Seleccionado.DefaultCellStyle = DataGridViewCellStyle5
        Me.Seleccionado.HeaderText = "Seleccionado"
        Me.Seleccionado.Name = "Seleccionado"
        Me.Seleccionado.Width = 80
        '
        'Surtir
        '
        Me.Surtir.DataPropertyName = "Lote"
        Me.Surtir.HeaderText = "Surtir"
        Me.Surtir.Name = "Surtir"
        Me.Surtir.Width = 70
        '
        'dias
        '
        Me.dias.DataPropertyName = "dias"
        DataGridViewCellStyle6.Format = "N0"
        DataGridViewCellStyle6.NullValue = Nothing
        Me.dias.DefaultCellStyle = DataGridViewCellStyle6
        Me.dias.HeaderText = "Dias"
        Me.dias.Name = "dias"
        Me.dias.ReadOnly = True
        Me.dias.Width = 60
        '
        'FormSurtir
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.ClientSize = New System.Drawing.Size(853, 417)
        Me.Controls.Add(Me.EU_Linenum)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ESurtirPendientes)
        Me.Controls.Add(Me.ButtonSurtir)
        Me.Controls.Add(Me.Actualizar)
        Me.Controls.Add(Me.ECardName)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Eu_puerta)
        Me.Controls.Add(Me.DataGridViewLotesDisponibles)
        Me.Controls.Add(Me.ECardCode)
        Me.Controls.Add(Me.EDocNum)
        Me.Controls.Add(Me.Elinestatus)
        Me.Controls.Add(Me.EU_promocionsn)
        Me.Controls.Add(Me.EU_pmanual)
        Me.Controls.Add(Me.EU_price)
        Me.Controls.Add(Me.EU_apromocion)
        Me.Controls.Add(Me.EU_dpromocion)
        Me.Controls.Add(Me.EU_punitario)
        Me.Controls.Add(Me.Eu_cempaque)
        Me.Controls.Add(Me.EDocEntry)
        Me.Controls.Add(Me.Epuerta)
        Me.Controls.Add(Me.EXSurtir)
        Me.Controls.Add(Me.EItemName)
        Me.Controls.Add(Me.EItemCode)
        Me.Name = "FormSurtir"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Surtir"
        CType(Me.DataGridViewLotesDisponibles, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.VwentregaslotesdisponiblesBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SBO_BOTASADataSet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ECardCode As System.Windows.Forms.Label
    Friend WithEvents EDocNum As System.Windows.Forms.Label
    Friend WithEvents Elinestatus As System.Windows.Forms.Label
    Friend WithEvents EU_promocionsn As System.Windows.Forms.Label
    Friend WithEvents EU_pmanual As System.Windows.Forms.Label
    Friend WithEvents EU_price As System.Windows.Forms.Label
    Friend WithEvents EU_apromocion As System.Windows.Forms.Label
    Friend WithEvents EU_dpromocion As System.Windows.Forms.Label
    Friend WithEvents EU_punitario As System.Windows.Forms.Label
    Friend WithEvents Eu_cempaque As System.Windows.Forms.Label
    Friend WithEvents EDocEntry As System.Windows.Forms.Label
    Friend WithEvents Epuerta As System.Windows.Forms.Label
    Friend WithEvents EXSurtir As System.Windows.Forms.Label
    Friend WithEvents EItemName As System.Windows.Forms.Label
    Friend WithEvents EItemCode As System.Windows.Forms.Label
    Friend WithEvents ButtonSurtir As System.Windows.Forms.Button
    Friend WithEvents Actualizar As System.Windows.Forms.Button
    Friend WithEvents ECardName As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Eu_puerta As System.Windows.Forms.Label
    Friend WithEvents DataGridViewLotesDisponibles As System.Windows.Forms.DataGridView
    Friend WithEvents SBO_BOTASADataSet As DespachosBodegas.SBO_BOTASADataSet
    Friend WithEvents VwentregaslotesdisponiblesBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents Vw_entregaslotesdisponiblesTableAdapter As DespachosBodegas.SBO_BOTASADataSetTableAdapters.vw_entregaslotesdisponiblesTableAdapter
    Friend WithEvents ESurtirPendientes As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents EU_Linenum As System.Windows.Forms.Label
    Friend WithEvents CodigoDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents DescripcionDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents LoteDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CantidadDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FechaVencimientoDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents FechaIngresoDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ASurtir As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Seleccionado As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Surtir As System.Windows.Forms.DataGridViewButtonColumn
    Friend WithEvents dias As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
