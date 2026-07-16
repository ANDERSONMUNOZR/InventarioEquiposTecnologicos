namespace InventarioEquiposTecnologicos;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;

    private GroupBox grpDatos = null!;
    private GroupBox grpListado = null!;
    private Panel pnlCampos = null!;
    private Label lblModo = null!;
    private Label lblCodigo = null!;
    private Label lblNombre = null!;
    private Label lblCategoria = null!;
    private Label lblMarca = null!;
    private Label lblModelo = null!;
    private Label lblSerie = null!;
    private Label lblCompra = null!;
    private Label lblEstado = null!;
    private Label lblUbicacion = null!;
    private Label lblResponsable = null!;
    private Label lblProveedor = null!;
    private Label lblCosto = null!;
    private Label lblVidaUtil = null!;
    private Label lblMantenimiento = null!;
    private Label lblObservaciones = null!;
    private Label lblBuscar = null!;
    private Label lblTotal = null!;
    private TextBox txtCodigo = null!;
    private TextBox txtNombre = null!;
    private ComboBox cmbCategoria = null!;
    private TextBox txtMarca = null!;
    private TextBox txtModelo = null!;
    private TextBox txtSerie = null!;
    private DateTimePicker dtpCompra = null!;
    private ComboBox cmbEstado = null!;
    private TextBox txtUbicacion = null!;
    private TextBox txtResponsable = null!;
    private TextBox txtProveedor = null!;
    private NumericUpDown nudCosto = null!;
    private NumericUpDown nudVidaUtil = null!;
    private CheckBox chkMantenimiento = null!;
    private TextBox txtObservaciones = null!;
    private TextBox txtBuscar = null!;
    private Button btnNuevo = null!;
    private Button btnGuardar = null!;
    private Button btnEditar = null!;
    private Button btnEliminar = null!;
    private Button btnSalir = null!;
    private DataGridView dgvEquipos = null!;
    private DataGridViewTextBoxColumn colCodigo = null!;
    private DataGridViewTextBoxColumn colNombre = null!;
    private DataGridViewTextBoxColumn colCategoria = null!;
    private DataGridViewTextBoxColumn colMarca = null!;
    private DataGridViewTextBoxColumn colEstado = null!;
    private DataGridViewTextBoxColumn colUbicacion = null!;
    private DataGridViewTextBoxColumn colCosto = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        grpDatos = new GroupBox();
        pnlCampos = new Panel();
        lblCodigo = new Label();
        txtCodigo = new TextBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblCategoria = new Label();
        cmbCategoria = new ComboBox();
        lblMarca = new Label();
        txtMarca = new TextBox();
        lblModelo = new Label();
        txtModelo = new TextBox();
        lblSerie = new Label();
        txtSerie = new TextBox();
        lblCompra = new Label();
        dtpCompra = new DateTimePicker();
        lblEstado = new Label();
        cmbEstado = new ComboBox();
        lblUbicacion = new Label();
        txtUbicacion = new TextBox();
        lblResponsable = new Label();
        txtResponsable = new TextBox();
        lblProveedor = new Label();
        txtProveedor = new TextBox();
        lblCosto = new Label();
        nudCosto = new NumericUpDown();
        lblVidaUtil = new Label();
        nudVidaUtil = new NumericUpDown();
        lblMantenimiento = new Label();
        chkMantenimiento = new CheckBox();
        lblObservaciones = new Label();
        txtObservaciones = new TextBox();
        lblModo = new Label();
        btnNuevo = new Button();
        btnGuardar = new Button();
        grpListado = new GroupBox();
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        dgvEquipos = new DataGridView();
        lblTotal = new Label();
        btnEditar = new Button();
        btnEliminar = new Button();
        btnSalir = new Button();
        grpDatos.SuspendLayout();
        pnlCampos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudCosto).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudVidaUtil).BeginInit();
        grpListado.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
        SuspendLayout();
        // 
        // grpDatos
        // 
        grpDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        grpDatos.Controls.Add(pnlCampos);
        grpDatos.Controls.Add(lblModo);
        grpDatos.Controls.Add(btnNuevo);
        grpDatos.Controls.Add(btnGuardar);
        grpDatos.Location = new Point(14, 16);
        grpDatos.Margin = new Padding(3, 4, 3, 4);
        grpDatos.Name = "grpDatos";
        grpDatos.Padding = new Padding(3, 4, 3, 4);
        grpDatos.Size = new Size(531, 890);
        grpDatos.TabIndex = 0;
        grpDatos.TabStop = false;
        grpDatos.Text = "Datos del equipo tecnológico";
        // 
        // pnlCampos
        // 
        pnlCampos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlCampos.AutoScroll = true;
        pnlCampos.AutoScrollMinSize = new Size(420, 585);
        pnlCampos.BorderStyle = BorderStyle.FixedSingle;
        pnlCampos.Controls.Add(lblCodigo);
        pnlCampos.Controls.Add(txtCodigo);
        pnlCampos.Controls.Add(lblNombre);
        pnlCampos.Controls.Add(txtNombre);
        pnlCampos.Controls.Add(lblCategoria);
        pnlCampos.Controls.Add(cmbCategoria);
        pnlCampos.Controls.Add(lblMarca);
        pnlCampos.Controls.Add(txtMarca);
        pnlCampos.Controls.Add(lblModelo);
        pnlCampos.Controls.Add(txtModelo);
        pnlCampos.Controls.Add(lblSerie);
        pnlCampos.Controls.Add(txtSerie);
        pnlCampos.Controls.Add(lblCompra);
        pnlCampos.Controls.Add(dtpCompra);
        pnlCampos.Controls.Add(lblEstado);
        pnlCampos.Controls.Add(cmbEstado);
        pnlCampos.Controls.Add(lblUbicacion);
        pnlCampos.Controls.Add(txtUbicacion);
        pnlCampos.Controls.Add(lblResponsable);
        pnlCampos.Controls.Add(txtResponsable);
        pnlCampos.Controls.Add(lblProveedor);
        pnlCampos.Controls.Add(txtProveedor);
        pnlCampos.Controls.Add(lblCosto);
        pnlCampos.Controls.Add(nudCosto);
        pnlCampos.Controls.Add(lblVidaUtil);
        pnlCampos.Controls.Add(nudVidaUtil);
        pnlCampos.Controls.Add(lblMantenimiento);
        pnlCampos.Controls.Add(chkMantenimiento);
        pnlCampos.Controls.Add(lblObservaciones);
        pnlCampos.Controls.Add(txtObservaciones);
        pnlCampos.Location = new Point(17, 67);
        pnlCampos.Margin = new Padding(3, 4, 3, 4);
        pnlCampos.Name = "pnlCampos";
        pnlCampos.Size = new Size(497, 742);
        pnlCampos.TabIndex = 1;
        // 
        // lblCodigo
        // 
        lblCodigo.Location = new Point(11, 16);
        lblCodigo.Name = "lblCodigo";
        lblCodigo.Size = new Size(166, 31);
        lblCodigo.TabIndex = 0;
        lblCodigo.Text = "1. Código (*):";
        lblCodigo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtCodigo
        // 
        txtCodigo.Location = new Point(183, 16);
        txtCodigo.Margin = new Padding(3, 4, 3, 4);
        txtCodigo.Name = "txtCodigo";
        txtCodigo.Size = new Size(279, 27);
        txtCodigo.TabIndex = 1;
        // 
        // lblNombre
        // 
        lblNombre.Location = new Point(11, 63);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(166, 31);
        lblNombre.TabIndex = 2;
        lblNombre.Text = "2. Nombre (*):";
        lblNombre.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(183, 63);
        txtNombre.Margin = new Padding(3, 4, 3, 4);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(279, 27);
        txtNombre.TabIndex = 3;
        // 
        // lblCategoria
        // 
        lblCategoria.Location = new Point(11, 109);
        lblCategoria.Name = "lblCategoria";
        lblCategoria.Size = new Size(166, 31);
        lblCategoria.TabIndex = 4;
        lblCategoria.Text = "3. Categoría (*):";
        lblCategoria.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cmbCategoria
        // 
        cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoria.FormattingEnabled = true;
        cmbCategoria.Items.AddRange(new object[] { "Computador", "Laptop", "Monitor", "Impresora", "Redes", "Telefonía", "Accesorio", "Otro" });
        cmbCategoria.Location = new Point(183, 109);
        cmbCategoria.Margin = new Padding(3, 4, 3, 4);
        cmbCategoria.Name = "cmbCategoria";
        cmbCategoria.Size = new Size(279, 28);
        cmbCategoria.TabIndex = 5;
        // 
        // lblMarca
        // 
        lblMarca.Location = new Point(11, 156);
        lblMarca.Name = "lblMarca";
        lblMarca.Size = new Size(166, 31);
        lblMarca.TabIndex = 6;
        lblMarca.Text = "4. Marca (*):";
        lblMarca.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtMarca
        // 
        txtMarca.Location = new Point(183, 156);
        txtMarca.Margin = new Padding(3, 4, 3, 4);
        txtMarca.Name = "txtMarca";
        txtMarca.Size = new Size(279, 27);
        txtMarca.TabIndex = 7;
        // 
        // lblModelo
        // 
        lblModelo.Location = new Point(11, 203);
        lblModelo.Name = "lblModelo";
        lblModelo.Size = new Size(166, 31);
        lblModelo.TabIndex = 8;
        lblModelo.Text = "5. Modelo:";
        lblModelo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtModelo
        // 
        txtModelo.Location = new Point(183, 203);
        txtModelo.Margin = new Padding(3, 4, 3, 4);
        txtModelo.Name = "txtModelo";
        txtModelo.Size = new Size(279, 27);
        txtModelo.TabIndex = 9;
        // 
        // lblSerie
        // 
        lblSerie.Location = new Point(11, 249);
        lblSerie.Name = "lblSerie";
        lblSerie.Size = new Size(166, 31);
        lblSerie.TabIndex = 10;
        lblSerie.Text = "6. Número de serie (*):";
        lblSerie.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtSerie
        // 
        txtSerie.Location = new Point(183, 249);
        txtSerie.Margin = new Padding(3, 4, 3, 4);
        txtSerie.Name = "txtSerie";
        txtSerie.Size = new Size(279, 27);
        txtSerie.TabIndex = 11;
        // 
        // lblCompra
        // 
        lblCompra.Location = new Point(11, 296);
        lblCompra.Name = "lblCompra";
        lblCompra.Size = new Size(166, 31);
        lblCompra.TabIndex = 12;
        lblCompra.Text = "7. Fecha de compra:";
        lblCompra.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtpCompra
        // 
        dtpCompra.CustomFormat = "dd/MM/yyyy";
        dtpCompra.Format = DateTimePickerFormat.Custom;
        dtpCompra.Location = new Point(183, 296);
        dtpCompra.Margin = new Padding(3, 4, 3, 4);
        dtpCompra.Name = "dtpCompra";
        dtpCompra.Size = new Size(279, 27);
        dtpCompra.TabIndex = 13;
        // 
        // lblEstado
        // 
        lblEstado.Location = new Point(11, 343);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(166, 31);
        lblEstado.TabIndex = 14;
        lblEstado.Text = "8. Estado (*):";
        lblEstado.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cmbEstado
        // 
        cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstado.FormattingEnabled = true;
        cmbEstado.Items.AddRange(new object[] { "Nuevo", "Operativo", "En mantenimiento", "Dañado", "Dado de baja" });
        cmbEstado.Location = new Point(183, 343);
        cmbEstado.Margin = new Padding(3, 4, 3, 4);
        cmbEstado.Name = "cmbEstado";
        cmbEstado.Size = new Size(279, 28);
        cmbEstado.TabIndex = 15;
        // 
        // lblUbicacion
        // 
        lblUbicacion.Location = new Point(11, 389);
        lblUbicacion.Name = "lblUbicacion";
        lblUbicacion.Size = new Size(166, 31);
        lblUbicacion.TabIndex = 16;
        lblUbicacion.Text = "9. Ubicación (*):";
        lblUbicacion.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtUbicacion
        // 
        txtUbicacion.Location = new Point(183, 389);
        txtUbicacion.Margin = new Padding(3, 4, 3, 4);
        txtUbicacion.Name = "txtUbicacion";
        txtUbicacion.Size = new Size(279, 27);
        txtUbicacion.TabIndex = 17;
        // 
        // lblResponsable
        // 
        lblResponsable.Location = new Point(11, 436);
        lblResponsable.Name = "lblResponsable";
        lblResponsable.Size = new Size(166, 31);
        lblResponsable.TabIndex = 18;
        lblResponsable.Text = "10. Responsable (*):";
        lblResponsable.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtResponsable
        // 
        txtResponsable.Location = new Point(183, 436);
        txtResponsable.Margin = new Padding(3, 4, 3, 4);
        txtResponsable.Name = "txtResponsable";
        txtResponsable.Size = new Size(279, 27);
        txtResponsable.TabIndex = 19;
        // 
        // lblProveedor
        // 
        lblProveedor.Location = new Point(11, 483);
        lblProveedor.Name = "lblProveedor";
        lblProveedor.Size = new Size(166, 31);
        lblProveedor.TabIndex = 20;
        lblProveedor.Text = "11. Proveedor (*):";
        lblProveedor.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtProveedor
        // 
        txtProveedor.Location = new Point(183, 483);
        txtProveedor.Margin = new Padding(3, 4, 3, 4);
        txtProveedor.Name = "txtProveedor";
        txtProveedor.Size = new Size(279, 27);
        txtProveedor.TabIndex = 21;
        // 
        // lblCosto
        // 
        lblCosto.Location = new Point(11, 529);
        lblCosto.Name = "lblCosto";
        lblCosto.Size = new Size(166, 31);
        lblCosto.TabIndex = 22;
        lblCosto.Text = "12. Costo (*):";
        lblCosto.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nudCosto
        // 
        nudCosto.DecimalPlaces = 2;
        nudCosto.Location = new Point(183, 529);
        nudCosto.Margin = new Padding(3, 4, 3, 4);
        nudCosto.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        nudCosto.Name = "nudCosto";
        nudCosto.Size = new Size(280, 27);
        nudCosto.TabIndex = 23;
        nudCosto.ThousandsSeparator = true;
        // 
        // lblVidaUtil
        // 
        lblVidaUtil.Location = new Point(11, 576);
        lblVidaUtil.Name = "lblVidaUtil";
        lblVidaUtil.Size = new Size(166, 31);
        lblVidaUtil.TabIndex = 24;
        lblVidaUtil.Text = "13. Vida útil (meses):";
        lblVidaUtil.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nudVidaUtil
        // 
        nudVidaUtil.Location = new Point(183, 576);
        nudVidaUtil.Margin = new Padding(3, 4, 3, 4);
        nudVidaUtil.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
        nudVidaUtil.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudVidaUtil.Name = "nudVidaUtil";
        nudVidaUtil.Size = new Size(280, 27);
        nudVidaUtil.TabIndex = 25;
        nudVidaUtil.Value = new decimal(new int[] { 36, 0, 0, 0 });
        // 
        // lblMantenimiento
        // 
        lblMantenimiento.Location = new Point(11, 623);
        lblMantenimiento.Name = "lblMantenimiento";
        lblMantenimiento.Size = new Size(166, 31);
        lblMantenimiento.TabIndex = 26;
        lblMantenimiento.Text = "14. Mantenimiento:";
        lblMantenimiento.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chkMantenimiento
        // 
        chkMantenimiento.AutoSize = true;
        chkMantenimiento.Location = new Point(183, 627);
        chkMantenimiento.Margin = new Padding(3, 4, 3, 4);
        chkMantenimiento.Name = "chkMantenimiento";
        chkMantenimiento.Size = new Size(195, 24);
        chkMantenimiento.TabIndex = 27;
        chkMantenimiento.Text = "Requiere mantenimiento";
        // 
        // lblObservaciones
        // 
        lblObservaciones.Location = new Point(11, 669);
        lblObservaciones.Name = "lblObservaciones";
        lblObservaciones.Size = new Size(166, 31);
        lblObservaciones.TabIndex = 28;
        lblObservaciones.Text = "15. Observaciones:";
        lblObservaciones.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtObservaciones
        // 
        txtObservaciones.Location = new Point(183, 669);
        txtObservaciones.Margin = new Padding(3, 4, 3, 4);
        txtObservaciones.Multiline = true;
        txtObservaciones.Name = "txtObservaciones";
        txtObservaciones.ScrollBars = ScrollBars.Vertical;
        txtObservaciones.Size = new Size(279, 79);
        txtObservaciones.TabIndex = 29;
        // 
        // lblModo
        // 
        lblModo.AutoSize = true;
        lblModo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblModo.Location = new Point(21, 36);
        lblModo.Name = "lblModo";
        lblModo.Size = new Size(137, 20);
        lblModo.TabIndex = 0;
        lblModo.Text = "NUEVO REGISTRO";
        // 
        // btnNuevo
        // 
        btnNuevo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnNuevo.Location = new Point(17, 829);
        btnNuevo.Margin = new Padding(3, 4, 3, 4);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(137, 43);
        btnNuevo.TabIndex = 2;
        btnNuevo.Text = "Nuevo";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click += btnNuevo_Click;
        // 
        // btnGuardar
        // 
        btnGuardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnGuardar.Location = new Point(166, 829);
        btnGuardar.Margin = new Padding(3, 4, 3, 4);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(349, 43);
        btnGuardar.TabIndex = 3;
        btnGuardar.Text = "Guardar equipo";
        btnGuardar.UseVisualStyleBackColor = true;
        btnGuardar.Click += btnGuardar_Click;
        // 
        // grpListado
        // 
        grpListado.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpListado.Controls.Add(lblBuscar);
        grpListado.Controls.Add(txtBuscar);
        grpListado.Controls.Add(dgvEquipos);
        grpListado.Controls.Add(lblTotal);
        grpListado.Controls.Add(btnEditar);
        grpListado.Controls.Add(btnEliminar);
        grpListado.Controls.Add(btnSalir);
        grpListado.Location = new Point(559, 16);
        grpListado.Margin = new Padding(3, 4, 3, 4);
        grpListado.Name = "grpListado";
        grpListado.Padding = new Padding(3, 4, 3, 4);
        grpListado.Size = new Size(845, 890);
        grpListado.TabIndex = 1;
        grpListado.TabStop = false;
        grpListado.Text = "Listado de equipos registrados";
        // 
        // lblBuscar
        // 
        lblBuscar.AutoSize = true;
        lblBuscar.Location = new Point(21, 41);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Size = new Size(55, 20);
        lblBuscar.TabIndex = 0;
        lblBuscar.Text = "Buscar:";
        // 
        // txtBuscar
        // 
        txtBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtBuscar.Location = new Point(86, 36);
        txtBuscar.Margin = new Padding(3, 4, 3, 4);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.PlaceholderText = "Código, nombre, marca, categoría o responsable";
        txtBuscar.Size = new Size(731, 27);
        txtBuscar.TabIndex = 1;
        txtBuscar.TextChanged += txtBuscar_TextChanged;
        // 
        // dgvEquipos
        // 
        dgvEquipos.AllowUserToAddRows = false;
        dgvEquipos.AllowUserToDeleteRows = false;
        dgvEquipos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvEquipos.BackgroundColor = SystemColors.Window;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.Control;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvEquipos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = SystemColors.Window;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
        dgvEquipos.DefaultCellStyle = dataGridViewCellStyle2;
        dgvEquipos.Location = new Point(21, 83);
        dgvEquipos.Margin = new Padding(3, 4, 3, 4);
        dgvEquipos.MultiSelect = false;
        dgvEquipos.Name = "dgvEquipos";
        dgvEquipos.ReadOnly = true;
        dgvEquipos.RowHeadersVisible = false;
        dgvEquipos.RowHeadersWidth = 51;
        dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvEquipos.Size = new Size(797, 716);
        dgvEquipos.TabIndex = 2;
        dgvEquipos.CellDoubleClick += dgvEquipos_CellDoubleClick;
        // 
        // lblTotal
        // 
        lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblTotal.AutoSize = true;
        lblTotal.Location = new Point(21, 829);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(85, 20);
        lblTotal.TabIndex = 3;
        lblTotal.Text = "Registros: 0";
        // 
        // btnEditar
        // 
        btnEditar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnEditar.Location = new Point(440, 821);
        btnEditar.Margin = new Padding(3, 4, 3, 4);
        btnEditar.Name = "btnEditar";
        btnEditar.Size = new Size(114, 43);
        btnEditar.TabIndex = 4;
        btnEditar.Text = "Editar";
        btnEditar.UseVisualStyleBackColor = true;
        btnEditar.Click += btnEditar_Click;
        // 
        // btnEliminar
        // 
        btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnEliminar.Location = new Point(566, 821);
        btnEliminar.Margin = new Padding(3, 4, 3, 4);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(114, 43);
        btnEliminar.TabIndex = 5;
        btnEliminar.Text = "Eliminar";
        btnEliminar.UseVisualStyleBackColor = true;
        btnEliminar.Click += btnEliminar_Click;
        // 
        // btnSalir
        // 
        btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSalir.Location = new Point(691, 821);
        btnSalir.Margin = new Padding(3, 4, 3, 4);
        btnSalir.Name = "btnSalir";
        btnSalir.Size = new Size(126, 43);
        btnSalir.TabIndex = 6;
        btnSalir.Text = "Salir";
        btnSalir.UseVisualStyleBackColor = true;
        btnSalir.Click += btnSalir_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1417, 922);
        Controls.Add(grpListado);
        Controls.Add(grpDatos);
        Font = new Font("Segoe UI", 9F);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1197, 851);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Inventario de equipos tecnológicos";
        grpDatos.ResumeLayout(false);
        grpDatos.PerformLayout();
        pnlCampos.ResumeLayout(false);
        pnlCampos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudCosto).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudVidaUtil).EndInit();
        grpListado.ResumeLayout(false);
        grpListado.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
        ResumeLayout(false);
    }
}
