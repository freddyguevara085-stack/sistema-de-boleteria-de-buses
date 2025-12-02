namespace WindowsFormsApp2
{
    partial class BusForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridViewBuses = new System.Windows.Forms.DataGridView();
            this.dataGridViewSeats = new System.Windows.Forms.DataGridView();
            this.btnDeleteSeat = new System.Windows.Forms.Button();
            this.btnAddSeat = new System.Windows.Forms.Button();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.txtAsientoNumero = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblAsientoNumero = new System.Windows.Forms.Label();
            this.btnRefreshBus = new System.Windows.Forms.Button();
            this.btnDeleteBus = new System.Windows.Forms.Button();
            this.btnEditBus = new System.Windows.Forms.Button();
            this.btnAddBus = new System.Windows.Forms.Button();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.txtCapacidad = new System.Windows.Forms.TextBox();
            this.txtNumeroUnidad = new System.Windows.Forms.TextBox();
            this.txtPlaca = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.lblNumeroUnidad = new System.Windows.Forms.Label();
            this.lblPlaca = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBuses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSeats)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewBuses
            // 
            this.dataGridViewBuses.AllowUserToAddRows = false;
            this.dataGridViewBuses.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.dataGridViewBuses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewBuses.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewBuses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewBuses.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewBuses.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewBuses.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridViewBuses.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(217)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewBuses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewBuses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel1.SetColumnSpan(this.dataGridViewBuses, 4);
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewBuses.DefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridViewBuses.EnableHeadersVisualStyles = false;
            this.dataGridViewBuses.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(226)))), ((int)(((byte)(230)))));
            this.dataGridViewBuses.Location = new System.Drawing.Point(18, 18);
            this.dataGridViewBuses.MultiSelect = false;
            this.dataGridViewBuses.Name = "dataGridViewBuses";
            this.dataGridViewBuses.ReadOnly = true;
            this.dataGridViewBuses.RowHeadersVisible = false;
            this.dataGridViewBuses.RowTemplate.Height = 24;
            this.dataGridViewBuses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewBuses.Size = new System.Drawing.Size(544, 75);
            this.dataGridViewBuses.TabIndex = 0;
            // 
            // dataGridViewSeats
            // 
            this.dataGridViewSeats.AllowUserToAddRows = false;
            this.dataGridViewSeats.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            this.dataGridViewSeats.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewSeats.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewSeats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSeats.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewSeats.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewSeats.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridViewSeats.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(217)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewSeats.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridViewSeats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel1.SetColumnSpan(this.dataGridViewSeats, 4);
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewSeats.DefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridViewSeats.EnableHeadersVisualStyles = false;
            this.dataGridViewSeats.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(226)))), ((int)(((byte)(230)))));
            this.dataGridViewSeats.Location = new System.Drawing.Point(18, 279);
            this.dataGridViewSeats.MultiSelect = false;
            this.dataGridViewSeats.Name = "dataGridViewSeats";
            this.dataGridViewSeats.ReadOnly = true;
            this.dataGridViewSeats.RowHeadersVisible = false;
            this.dataGridViewSeats.RowTemplate.Height = 24;
            this.dataGridViewSeats.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewSeats.Size = new System.Drawing.Size(544, 75);
            this.dataGridViewSeats.TabIndex = 1;
            // 
            // btnDeleteSeat
            // 
            this.btnDeleteSeat.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeleteSeat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteSeat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSeat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteSeat.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSeat.Location = new System.Drawing.Point(180, 425);
            this.btnDeleteSeat.Name = "btnDeleteSeat";
            this.btnDeleteSeat.Size = new System.Drawing.Size(80, 35);
            this.btnDeleteSeat.TabIndex = 19;
            this.btnDeleteSeat.Text = "Eliminar Asiento";
            this.btnDeleteSeat.UseVisualStyleBackColor = false;
            this.btnDeleteSeat.Click += new System.EventHandler(this.btnDeleteSeat_Click);
            // 
            // btnAddSeat
            // 
            this.btnAddSeat.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddSeat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAddSeat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSeat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSeat.ForeColor = System.Drawing.Color.White;
            this.btnAddSeat.Location = new System.Drawing.Point(43, 425);
            this.btnAddSeat.Name = "btnAddSeat";
            this.btnAddSeat.Size = new System.Drawing.Size(80, 35);
            this.btnAddSeat.TabIndex = 18;
            this.btnAddSeat.Text = "Agregar Asiento";
            this.btnAddSeat.UseVisualStyleBackColor = false;
            this.btnAddSeat.Click += new System.EventHandler(this.btnAddSeat_Click);
            // 
            // cmbTipo
            // 
            this.cmbTipo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Items.AddRange(new object[] {
            "Estandar",
            "Preferencial"});
            this.cmbTipo.Location = new System.Drawing.Point(155, 392);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(131, 25);
            this.cmbTipo.TabIndex = 17;
            // 
            // txtAsientoNumero
            // 
            this.txtAsientoNumero.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAsientoNumero.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAsientoNumero.Location = new System.Drawing.Point(155, 360);
            this.txtAsientoNumero.Name = "txtAsientoNumero";
            this.txtAsientoNumero.Size = new System.Drawing.Size(131, 25);
            this.txtAsientoNumero.TabIndex = 16;
            // 
            // lblTipo
            // 
            this.lblTipo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipo.Location = new System.Drawing.Point(18, 395);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(38, 19);
            this.lblTipo.TabIndex = 15;
            this.lblTipo.Text = "Tipo:";
            // 
            // lblAsientoNumero
            // 
            this.lblAsientoNumero.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAsientoNumero.AutoSize = true;
            this.lblAsientoNumero.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAsientoNumero.Location = new System.Drawing.Point(18, 363);
            this.lblAsientoNumero.Name = "lblAsientoNumero";
            this.lblAsientoNumero.Size = new System.Drawing.Size(112, 19);
            this.lblAsientoNumero.TabIndex = 14;
            this.lblAsientoNumero.Text = "Asiento Número:";
            // 
            // btnRefreshBus
            // 
            this.btnRefreshBus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRefreshBus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnRefreshBus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshBus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshBus.ForeColor = System.Drawing.Color.White;
            this.btnRefreshBus.Location = new System.Drawing.Point(455, 247);
            this.btnRefreshBus.Name = "btnRefreshBus";
            this.btnRefreshBus.Size = new System.Drawing.Size(80, 26);
            this.btnRefreshBus.TabIndex = 13;
            this.btnRefreshBus.Text = "Actualizar";
            this.btnRefreshBus.UseVisualStyleBackColor = false;
            this.btnRefreshBus.Click += new System.EventHandler(this.btnRefreshBus_Click);
            // 
            // btnDeleteBus
            // 
            this.btnDeleteBus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeleteBus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteBus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteBus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteBus.ForeColor = System.Drawing.Color.White;
            this.btnDeleteBus.Location = new System.Drawing.Point(317, 247);
            this.btnDeleteBus.Name = "btnDeleteBus";
            this.btnDeleteBus.Size = new System.Drawing.Size(80, 26);
            this.btnDeleteBus.TabIndex = 12;
            this.btnDeleteBus.Text = "Eliminar Bus";
            this.btnDeleteBus.UseVisualStyleBackColor = false;
            this.btnDeleteBus.Click += new System.EventHandler(this.btnDeleteBus_Click);
            // 
            // btnEditBus
            // 
            this.btnEditBus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnEditBus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnEditBus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditBus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditBus.ForeColor = System.Drawing.Color.Black;
            this.btnEditBus.Location = new System.Drawing.Point(180, 247);
            this.btnEditBus.Name = "btnEditBus";
            this.btnEditBus.Size = new System.Drawing.Size(80, 26);
            this.btnEditBus.TabIndex = 11;
            this.btnEditBus.Text = "Editar Bus";
            this.btnEditBus.UseVisualStyleBackColor = false;
            this.btnEditBus.Click += new System.EventHandler(this.btnEditBus_Click);
            // 
            // btnAddBus
            // 
            this.btnAddBus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddBus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAddBus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBus.ForeColor = System.Drawing.Color.White;
            this.btnAddBus.Location = new System.Drawing.Point(43, 247);
            this.btnAddBus.Name = "btnAddBus";
            this.btnAddBus.Size = new System.Drawing.Size(80, 26);
            this.btnAddBus.TabIndex = 10;
            this.btnAddBus.Text = "Agregar Bus";
            this.btnAddBus.UseVisualStyleBackColor = false;
            this.btnAddBus.Click += new System.EventHandler(this.btnAddBus_Click);
            // 
            // cmbEstado
            // 
            this.cmbEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Items.AddRange(new object[] {
            "Activo",
            "Mantenimiento",
            "Inactivo"});
            this.cmbEstado.Location = new System.Drawing.Point(155, 215);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(131, 25);
            this.cmbEstado.TabIndex = 9;
            // 
            // txtCapacidad
            // 
            this.txtCapacidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCapacidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCapacidad.Location = new System.Drawing.Point(155, 183);
            this.txtCapacidad.Name = "txtCapacidad";
            this.txtCapacidad.Size = new System.Drawing.Size(131, 25);
            this.txtCapacidad.TabIndex = 8;
            // 
            // txtNumeroUnidad
            // 
            this.txtNumeroUnidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNumeroUnidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumeroUnidad.Location = new System.Drawing.Point(155, 151);
            this.txtNumeroUnidad.Name = "txtNumeroUnidad";
            this.txtNumeroUnidad.Size = new System.Drawing.Size(131, 25);
            this.txtNumeroUnidad.TabIndex = 7;
            // 
            // txtPlaca
            // 
            this.txtPlaca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPlaca.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlaca.Location = new System.Drawing.Point(155, 119);
            this.txtPlaca.Name = "txtPlaca";
            this.txtPlaca.Size = new System.Drawing.Size(131, 25);
            this.txtPlaca.TabIndex = 6;
            // 
            // lblEstado
            // 
            this.lblEstado.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(18, 218);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(53, 19);
            this.lblEstado.TabIndex = 5;
            this.lblEstado.Text = "Estado:";
            // 
            // lblCapacidad
            // 
            this.lblCapacidad.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCapacidad.AutoSize = true;
            this.lblCapacidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCapacidad.Location = new System.Drawing.Point(18, 186);
            this.lblCapacidad.Name = "lblCapacidad";
            this.lblCapacidad.Size = new System.Drawing.Size(75, 19);
            this.lblCapacidad.TabIndex = 4;
            this.lblCapacidad.Text = "Capacidad:";
            // 
            // lblNumeroUnidad
            // 
            this.lblNumeroUnidad.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNumeroUnidad.AutoSize = true;
            this.lblNumeroUnidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroUnidad.Location = new System.Drawing.Point(18, 154);
            this.lblNumeroUnidad.Name = "lblNumeroUnidad";
            this.lblNumeroUnidad.Size = new System.Drawing.Size(110, 19);
            this.lblNumeroUnidad.TabIndex = 3;
            this.lblNumeroUnidad.Text = "Número Unidad:";
            // 
            // lblPlaca
            // 
            this.lblPlaca.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPlaca.AutoSize = true;
            this.lblPlaca.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlaca.Location = new System.Drawing.Point(18, 122);
            this.lblPlaca.Name = "lblPlaca";
            this.lblPlaca.Size = new System.Drawing.Size(43, 19);
            this.lblPlaca.TabIndex = 2;
            this.lblPlaca.Text = "Placa:";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.lblPlaca, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblNumeroUnidad, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblCapacidad, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblEstado, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.txtPlaca, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtNumeroUnidad, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtCapacidad, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.cmbEstado, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.btnAddBus, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.btnEditBus, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.btnDeleteBus, 2, 6);
            this.tableLayoutPanel1.Controls.Add(this.btnRefreshBus, 3, 6);
            this.tableLayoutPanel1.Controls.Add(this.lblAsientoNumero, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.lblTipo, 0, 9);
            this.tableLayoutPanel1.Controls.Add(this.txtAsientoNumero, 1, 8);
            this.tableLayoutPanel1.Controls.Add(this.cmbTipo, 1, 9);
            this.tableLayoutPanel1.Controls.Add(this.btnAddSeat, 0, 10);
            this.tableLayoutPanel1.Controls.Add(this.btnDeleteSeat, 1, 10);
            this.tableLayoutPanel1.Controls.Add(this.dataGridViewSeats, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.dataGridViewBuses, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(15);
            this.tableLayoutPanel1.RowCount = 11;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(580, 480);
            this.tableLayoutPanel1.TabIndex = 20;
            // 
            // BusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "BusForm";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestionar Buses - BoletoExpress";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBuses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSeats)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewBuses;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.Label lblNumeroUnidad;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.TextBox txtNumeroUnidad;
        private System.Windows.Forms.TextBox txtCapacidad;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnAddBus;
        private System.Windows.Forms.Button btnEditBus;
        private System.Windows.Forms.Button btnDeleteBus;
        private System.Windows.Forms.Button btnRefreshBus;
        private System.Windows.Forms.Label lblAsientoNumero;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.TextBox txtAsientoNumero;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Button btnAddSeat;
        private System.Windows.Forms.Button btnDeleteSeat;
        private System.Windows.Forms.DataGridView dataGridViewSeats;
    }
}
