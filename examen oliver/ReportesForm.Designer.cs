namespace ExamenOliver
{
    partial class ReportesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblEstudiantesTitle = new System.Windows.Forms.Label();
            this.lblTotalEstudiantes = new System.Windows.Forms.Label();
            this.lblMateriasTitle = new System.Windows.Forms.Label();
            this.lblTotalMaterias = new System.Windows.Forms.Label();
            this.lblInscripcionesTitle = new System.Windows.Forms.Label();
            this.lblTotalInscripciones = new System.Windows.Forms.Label();
            this.lblInscripcionesGrid = new System.Windows.Forms.Label();
            this.dgvInscripciones = new System.Windows.Forms.DataGridView();
            this.panelStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInscripciones)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Reportes del Sistema";
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelStats.Controls.Add(this.lblEstudiantesTitle);
            this.panelStats.Controls.Add(this.lblTotalEstudiantes);
            this.panelStats.Controls.Add(this.lblMateriasTitle);
            this.panelStats.Controls.Add(this.lblTotalMaterias);
            this.panelStats.Controls.Add(this.lblInscripcionesTitle);
            this.panelStats.Controls.Add(this.lblTotalInscripciones);
            this.panelStats.Location = new System.Drawing.Point(20, 70);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(940, 120);
            this.panelStats.TabIndex = 1;
            // 
            // lblEstudiantesTitle
            // 
            this.lblEstudiantesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblEstudiantesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblEstudiantesTitle.Location = new System.Drawing.Point(50, 20);
            this.lblEstudiantesTitle.Name = "lblEstudiantesTitle";
            this.lblEstudiantesTitle.Size = new System.Drawing.Size(200, 25);
            this.lblEstudiantesTitle.TabIndex = 0;
            this.lblEstudiantesTitle.Text = "Total Estudiantes";
            // 
            // lblTotalEstudiantes
            // 
            this.lblTotalEstudiantes.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalEstudiantes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblTotalEstudiantes.Location = new System.Drawing.Point(50, 50);
            this.lblTotalEstudiantes.Name = "lblTotalEstudiantes";
            this.lblTotalEstudiantes.Size = new System.Drawing.Size(200, 35);
            this.lblTotalEstudiantes.TabIndex = 1;
            this.lblTotalEstudiantes.Text = "0";
            // 
            // lblMateriasTitle
            // 
            this.lblMateriasTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMateriasTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.lblMateriasTitle.Location = new System.Drawing.Point(320, 20);
            this.lblMateriasTitle.Name = "lblMateriasTitle";
            this.lblMateriasTitle.Size = new System.Drawing.Size(200, 25);
            this.lblMateriasTitle.TabIndex = 2;
            this.lblMateriasTitle.Text = "Total Materias";
            // 
            // lblTotalMaterias
            // 
            this.lblTotalMaterias.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalMaterias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblTotalMaterias.Location = new System.Drawing.Point(320, 50);
            this.lblTotalMaterias.Name = "lblTotalMaterias";
            this.lblTotalMaterias.Size = new System.Drawing.Size(200, 35);
            this.lblTotalMaterias.TabIndex = 3;
            this.lblTotalMaterias.Text = "0";
            // 
            // lblInscripcionesTitle
            // 
            this.lblInscripcionesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblInscripcionesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.lblInscripcionesTitle.Location = new System.Drawing.Point(590, 20);
            this.lblInscripcionesTitle.Name = "lblInscripcionesTitle";
            this.lblInscripcionesTitle.Size = new System.Drawing.Size(250, 25);
            this.lblInscripcionesTitle.TabIndex = 4;
            this.lblInscripcionesTitle.Text = "Total Inscripciones";
            // 
            // lblTotalInscripciones
            // 
            this.lblTotalInscripciones.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotalInscripciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblTotalInscripciones.Location = new System.Drawing.Point(590, 50);
            this.lblTotalInscripciones.Name = "lblTotalInscripciones";
            this.lblTotalInscripciones.Size = new System.Drawing.Size(200, 35);
            this.lblTotalInscripciones.TabIndex = 5;
            this.lblTotalInscripciones.Text = "0";
            // 
            // lblInscripcionesGrid
            // 
            this.lblInscripcionesGrid.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblInscripcionesGrid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblInscripcionesGrid.Location = new System.Drawing.Point(20, 210);
            this.lblInscripcionesGrid.Name = "lblInscripcionesGrid";
            this.lblInscripcionesGrid.Size = new System.Drawing.Size(300, 25);
            this.lblInscripcionesGrid.TabIndex = 2;
            this.lblInscripcionesGrid.Text = "Listado de Inscripciones";
            // 
            // dgvInscripciones
            // 
            this.dgvInscripciones.AllowUserToAddRows = false;
            this.dgvInscripciones.AllowUserToDeleteRows = false;
            this.dgvInscripciones.BackgroundColor = System.Drawing.Color.White;
            this.dgvInscripciones.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvInscripciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvInscripciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInscripciones.Location = new System.Drawing.Point(20, 245);
            this.dgvInscripciones.Name = "dgvInscripciones";
            this.dgvInscripciones.ReadOnly = true;
            this.dgvInscripciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInscripciones.Size = new System.Drawing.Size(940, 350);
            this.dgvInscripciones.TabIndex = 3;
            // 
            // ReportesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(980, 650);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.lblInscripcionesGrid);
            this.Controls.Add(this.dgvInscripciones);
            this.Name = "ReportesForm";
            this.Text = "Reportes del Sistema";
            this.panelStats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInscripciones)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblEstudiantesTitle;
        private System.Windows.Forms.Label lblTotalEstudiantes;
        private System.Windows.Forms.Label lblMateriasTitle;
        private System.Windows.Forms.Label lblTotalMaterias;
        private System.Windows.Forms.Label lblInscripcionesTitle;
        private System.Windows.Forms.Label lblTotalInscripciones;
        private System.Windows.Forms.Label lblInscripcionesGrid;
        private System.Windows.Forms.DataGridView dgvInscripciones;
    }
}
