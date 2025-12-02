namespace WindowsFormsApp2
{
    partial class TripForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridViewTrips = new System.Windows.Forms.DataGridView();
            this.lblRutaId = new System.Windows.Forms.Label();
            this.lblBusId = new System.Windows.Forms.Label();
            this.lblConductorId = new System.Windows.Forms.Label();
            this.lblSalidaProgramada = new System.Windows.Forms.Label();
            this.lblLlegadaEstimada = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblPrecioBaseOverride = new System.Windows.Forms.Label();
            this.cmbRutaId = new System.Windows.Forms.ComboBox();
            this.cmbBusId = new System.Windows.Forms.ComboBox();
            this.cmbConductorId = new System.Windows.Forms.ComboBox();
            this.dtpSalidaProgramada = new System.Windows.Forms.DateTimePicker();
            this.dtpLlegadaEstimada = new System.Windows.Forms.DateTimePicker();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.txtPrecioBaseOverride = new System.Windows.Forms.TextBox();
            this.btnAddTrip = new System.Windows.Forms.Button();
            this.btnEditTrip = new System.Windows.Forms.Button();
            this.btnDeleteTrip = new System.Windows.Forms.Button();
            this.btnRefreshTrip = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTrips)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewTrips
            // 
            this.dataGridViewTrips.AllowUserToAddRows = false;
            this.dataGridViewTrips.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.dataGridViewTrips.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewTrips.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewTrips.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewTrips.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewTrips.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewTrips.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridViewTrips.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(217)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTrips.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableLayoutPanel1.SetColumnSpan(this.dataGridViewTrips, 4);
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTrips.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewTrips.EnableHeadersVisualStyles = false;
            this.dataGridViewTrips.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(226)))), ((int)(((byte)(230)))));
            this.dataGridViewTrips.Location = new System.Drawing.Point(18, 18);
            this.dataGridViewTrips.MultiSelect = false;
            this.dataGridViewTrips.Name = "dataGridViewTrips";
            this.dataGridViewTrips.ReadOnly = true;
            this.dataGridViewTrips.RowHeadersVisible = false;
            this.dataGridViewTrips.RowTemplate.Height = 24;
            this.dataGridViewTrips.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewTrips.Size = new System.Drawing.Size(544, 119);
            this.dataGridViewTrips.TabIndex = 0;
            // 
            // lblRutaId
            // 
            this.lblRutaId.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRutaId.AutoSize = true;
            this.lblRutaId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRutaId.Location = new System.Drawing.Point(18, 147);
            this.lblRutaId.Name = "lblRutaId";
            this.lblRutaId.Size = new System.Drawing.Size(40, 19);
            this.lblRutaId.TabIndex = 1;
            this.lblRutaId.Text = "Ruta:";
            // 
            // lblBusId
            // 
            this.lblBusId.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBusId.AutoSize = true;
            this.lblBusId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBusId.Location = new System.Drawing.Point(18, 180);
            this.lblBusId.Name = "lblBusId";
            this.lblBusId.Size = new System.Drawing.Size(34, 19);
            this.lblBusId.TabIndex = 2;
            this.lblBusId.Text = "Bus:";
            // 
            // lblConductorId
            // 
            this.lblConductorId.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblConductorId.AutoSize = true;
            this.lblConductorId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConductorId.Location = new System.Drawing.Point(18, 213);
            this.lblConductorId.Name = "lblConductorId";
            this.lblConductorId.Size = new System.Drawing.Size(77, 19);
            this.lblConductorId.TabIndex = 3;
            this.lblConductorId.Text = "Conductor:";
            // 
            // lblSalidaProgramada
            // 
            this.lblSalidaProgramada.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSalidaProgramada.AutoSize = true;
            this.lblSalidaProgramada.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalidaProgramada.Location = new System.Drawing.Point(18, 246);
            this.lblSalidaProgramada.Name = "lblSalidaProgramada";
            this.lblSalidaProgramada.Size = new System.Drawing.Size(126, 19);
            this.lblSalidaProgramada.TabIndex = 4;
            this.lblSalidaProgramada.Text = "Salida Programada:";
            // 
            // lblLlegadaEstimada
            // 
            this.lblLlegadaEstimada.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLlegadaEstimada.AutoSize = true;
            this.lblLlegadaEstimada.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLlegadaEstimada.Location = new System.Drawing.Point(18, 279);
            this.lblLlegadaEstimada.Name = "lblLlegadaEstimada";
            this.lblLlegadaEstimada.Size = new System.Drawing.Size(118, 19);
            this.lblLlegadaEstimada.TabIndex = 5;
            this.lblLlegadaEstimada.Text = "Llegada Estimada:";
            // 
            // lblEstado
            // 
            this.lblEstado.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstado.Location = new System.Drawing.Point(18, 312);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(53, 19);
            this.lblEstado.TabIndex = 6;
            this.lblEstado.Text = "Estado:";
            // 
            // lblPrecioBaseOverride
            // 
            this.lblPrecioBaseOverride.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPrecioBaseOverride.AutoSize = true;
            this.lblPrecioBaseOverride.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecioBaseOverride.Location = new System.Drawing.Point(18, 338);
            this.lblPrecioBaseOverride.Name = "lblPrecioBaseOverride";
            this.lblPrecioBaseOverride.Size = new System.Drawing.Size(111, 33);
            this.lblPrecioBaseOverride.TabIndex = 7;
            this.lblPrecioBaseOverride.Text = "Ajuste de Precio Base:";
            // 
            // cmbRutaId
            // 
            this.cmbRutaId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbRutaId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRutaId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRutaId.FormattingEnabled = true;
            this.cmbRutaId.Location = new System.Drawing.Point(155, 143);
            this.cmbRutaId.Name = "cmbRutaId";
            this.cmbRutaId.Size = new System.Drawing.Size(131, 25);
            this.cmbRutaId.TabIndex = 8;
            // 
            // cmbBusId
            // 
            this.cmbBusId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBusId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBusId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBusId.FormattingEnabled = true;
            this.cmbBusId.Location = new System.Drawing.Point(155, 176);
            this.cmbBusId.Name = "cmbBusId";
            this.cmbBusId.Size = new System.Drawing.Size(131, 25);
            this.cmbBusId.TabIndex = 9;
            // 
            // cmbConductorId
            // 
            this.cmbConductorId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbConductorId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConductorId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbConductorId.FormattingEnabled = true;
            this.cmbConductorId.Location = new System.Drawing.Point(155, 209);
            this.cmbConductorId.Name = "cmbConductorId";
            this.cmbConductorId.Size = new System.Drawing.Size(131, 25);
            this.cmbConductorId.TabIndex = 10;
            // 
            // dtpSalidaProgramada
            // 
            this.dtpSalidaProgramada.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpSalidaProgramada.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpSalidaProgramada.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpSalidaProgramada.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSalidaProgramada.Location = new System.Drawing.Point(155, 243);
            this.dtpSalidaProgramada.Name = "dtpSalidaProgramada";
            this.dtpSalidaProgramada.Size = new System.Drawing.Size(131, 25);
            this.dtpSalidaProgramada.TabIndex = 11;
            // 
            // dtpLlegadaEstimada
            // 
            this.dtpLlegadaEstimada.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpLlegadaEstimada.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpLlegadaEstimada.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpLlegadaEstimada.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpLlegadaEstimada.Location = new System.Drawing.Point(155, 276);
            this.dtpLlegadaEstimada.Name = "dtpLlegadaEstimada";
            this.dtpLlegadaEstimada.Size = new System.Drawing.Size(131, 25);
            this.dtpLlegadaEstimada.TabIndex = 12;
            // 
            // cmbEstado
            // 
            this.cmbEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Items.AddRange(new object[] {
            "Programado",
            "EnCurso",
            "Finalizado",
            "Cancelado"});
            this.cmbEstado.Location = new System.Drawing.Point(155, 308);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(131, 25);
            this.cmbEstado.TabIndex = 13;
            // 
            // txtPrecioBaseOverride
            // 
            this.txtPrecioBaseOverride.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrecioBaseOverride.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrecioBaseOverride.Location = new System.Drawing.Point(155, 342);
            this.txtPrecioBaseOverride.Name = "txtPrecioBaseOverride";
            this.txtPrecioBaseOverride.Size = new System.Drawing.Size(131, 25);
            this.txtPrecioBaseOverride.TabIndex = 14;
            // 
            // btnAddTrip
            // 
            this.btnAddTrip.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddTrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAddTrip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddTrip.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddTrip.ForeColor = System.Drawing.Color.White;
            this.btnAddTrip.Location = new System.Drawing.Point(43, 375);
            this.btnAddTrip.Name = "btnAddTrip";
            this.btnAddTrip.Size = new System.Drawing.Size(80, 35);
            this.btnAddTrip.TabIndex = 15;
            this.btnAddTrip.Text = "Agregar";
            this.btnAddTrip.UseVisualStyleBackColor = false;
            this.btnAddTrip.Click += new System.EventHandler(this.btnAddTrip_Click);
            // 
            // btnEditTrip
            // 
            this.btnEditTrip.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnEditTrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnEditTrip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditTrip.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditTrip.ForeColor = System.Drawing.Color.Black;
            this.btnEditTrip.Location = new System.Drawing.Point(180, 375);
            this.btnEditTrip.Name = "btnEditTrip";
            this.btnEditTrip.Size = new System.Drawing.Size(80, 35);
            this.btnEditTrip.TabIndex = 16;
            this.btnEditTrip.Text = "Editar";
            this.btnEditTrip.UseVisualStyleBackColor = false;
            this.btnEditTrip.Click += new System.EventHandler(this.btnEditTrip_Click);
            // 
            // btnDeleteTrip
            // 
            this.btnDeleteTrip.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDeleteTrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteTrip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteTrip.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteTrip.ForeColor = System.Drawing.Color.White;
            this.btnDeleteTrip.Location = new System.Drawing.Point(317, 375);
            this.btnDeleteTrip.Name = "btnDeleteTrip";
            this.btnDeleteTrip.Size = new System.Drawing.Size(80, 35);
            this.btnDeleteTrip.TabIndex = 17;
            this.btnDeleteTrip.Text = "Eliminar";
            this.btnDeleteTrip.UseVisualStyleBackColor = false;
            this.btnDeleteTrip.Click += new System.EventHandler(this.btnDeleteTrip_Click);
            // 
            // btnRefreshTrip
            // 
            this.btnRefreshTrip.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRefreshTrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnRefreshTrip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshTrip.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshTrip.ForeColor = System.Drawing.Color.White;
            this.btnRefreshTrip.Location = new System.Drawing.Point(455, 375);
            this.btnRefreshTrip.Name = "btnRefreshTrip";
            this.btnRefreshTrip.Size = new System.Drawing.Size(80, 35);
            this.btnRefreshTrip.TabIndex = 18;
            this.btnRefreshTrip.Text = "Actualizar";
            this.btnRefreshTrip.UseVisualStyleBackColor = false;
            this.btnRefreshTrip.Click += new System.EventHandler(this.btnRefreshTrip_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.lblRutaId, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblBusId, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblConductorId, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblSalidaProgramada, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblLlegadaEstimada, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.lblEstado, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.lblPrecioBaseOverride, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.cmbRutaId, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.cmbBusId, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.cmbConductorId, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.dtpSalidaProgramada, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.dtpLlegadaEstimada, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.cmbEstado, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.txtPrecioBaseOverride, 1, 7);
            this.tableLayoutPanel1.Controls.Add(this.btnAddTrip, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.btnEditTrip, 1, 8);
            this.tableLayoutPanel1.Controls.Add(this.btnDeleteTrip, 2, 8);
            this.tableLayoutPanel1.Controls.Add(this.btnRefreshTrip, 3, 8);
            this.tableLayoutPanel1.Controls.Add(this.dataGridViewTrips, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(15);
            this.tableLayoutPanel1.RowCount = 9;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(580, 430);
            this.tableLayoutPanel1.TabIndex = 19;
            // 
            // TripForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "TripForm";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestionar Viajes - BoletoExpress";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTrips)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewTrips;
        private System.Windows.Forms.Label lblRutaId;
        private System.Windows.Forms.Label lblBusId;
        private System.Windows.Forms.Label lblConductorId;
        private System.Windows.Forms.Label lblSalidaProgramada;
        private System.Windows.Forms.Label lblLlegadaEstimada;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblPrecioBaseOverride;
        private System.Windows.Forms.ComboBox cmbRutaId;
        private System.Windows.Forms.ComboBox cmbBusId;
        private System.Windows.Forms.ComboBox cmbConductorId;
        private System.Windows.Forms.DateTimePicker dtpSalidaProgramada;
        private System.Windows.Forms.DateTimePicker dtpLlegadaEstimada;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.TextBox txtPrecioBaseOverride;
        private System.Windows.Forms.Button btnAddTrip;
        private System.Windows.Forms.Button btnEditTrip;
        private System.Windows.Forms.Button btnDeleteTrip;
        private System.Windows.Forms.Button btnRefreshTrip;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
