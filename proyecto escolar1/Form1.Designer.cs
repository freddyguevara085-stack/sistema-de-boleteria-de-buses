namespace proyecto_escolar1
{
    partial class FormPrincipal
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnInicio = new System.Windows.Forms.Button();
            this.btnAsignatura = new System.Windows.Forms.Button();
            this.btnDocente = new System.Windows.Forms.Button();
            this.btnNotas = new System.Windows.Forms.Button();
            this.btnestudiante = new System.Windows.Forms.Button();
            this.btnperiodo = new System.Windows.Forms.Button();
            this.flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.panelHijo = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(214)))));
            this.flowLayoutPanel1.Controls.Add(this.flowLayoutPanel2);
            this.flowLayoutPanel1.Controls.Add(this.btnInicio);
            this.flowLayoutPanel1.Controls.Add(this.btnAsignatura);
            this.flowLayoutPanel1.Controls.Add(this.btnDocente);
            this.flowLayoutPanel1.Controls.Add(this.btnNotas);
            this.flowLayoutPanel1.Controls.Add(this.btnestudiante);
            this.flowLayoutPanel1.Controls.Add(this.btnperiodo);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.flowLayoutPanel1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.flowLayoutPanel1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(193, 450);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("flowLayoutPanel2.BackgroundImage")));
            this.flowLayoutPanel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(190, 52);
            this.flowLayoutPanel2.TabIndex = 0;
            // 
            // btnInicio
            // 
            this.btnInicio.FlatAppearance.BorderSize = 0;
            this.btnInicio.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnInicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInicio.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInicio.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnInicio.Image = ((System.Drawing.Image)(resources.GetObject("btnInicio.Image")));
            this.btnInicio.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInicio.Location = new System.Drawing.Point(3, 61);
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.Size = new System.Drawing.Size(190, 36);
            this.btnInicio.TabIndex = 1;
            this.btnInicio.Text = "   Inicio";
            this.btnInicio.UseVisualStyleBackColor = true;
            this.btnInicio.Click += new System.EventHandler(this.btnInicio_Click);
            this.btnInicio.MouseCaptureChanged += new System.EventHandler(this.btnInicio_Click);
            // 
            // btnAsignatura
            // 
            this.btnAsignatura.FlatAppearance.BorderSize = 0;
            this.btnAsignatura.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAsignatura.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnAsignatura.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAsignatura.Image = ((System.Drawing.Image)(resources.GetObject("btnAsignatura.Image")));
            this.btnAsignatura.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAsignatura.Location = new System.Drawing.Point(3, 108);
            this.btnAsignatura.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.btnAsignatura.Name = "btnAsignatura";
            this.btnAsignatura.Size = new System.Drawing.Size(184, 36);
            this.btnAsignatura.TabIndex = 2;
            this.btnAsignatura.Text = "      Asignatura";
            this.btnAsignatura.UseVisualStyleBackColor = true;
            this.btnAsignatura.Click += new System.EventHandler(this.btnAsignatura_Click);
            // 
            // btnDocente
            // 
            this.btnDocente.FlatAppearance.BorderSize = 0;
            this.btnDocente.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnDocente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnDocente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDocente.Image = ((System.Drawing.Image)(resources.GetObject("btnDocente.Image")));
            this.btnDocente.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDocente.Location = new System.Drawing.Point(3, 155);
            this.btnDocente.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.btnDocente.Name = "btnDocente";
            this.btnDocente.Size = new System.Drawing.Size(190, 36);
            this.btnDocente.TabIndex = 3;
            this.btnDocente.Text = "Docente";
            this.btnDocente.UseVisualStyleBackColor = true;
            this.btnDocente.Click += new System.EventHandler(this.btnDocente_Click);
            // 
            // btnNotas
            // 
            this.btnNotas.FlatAppearance.BorderSize = 0;
            this.btnNotas.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnNotas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnNotas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotas.Image = ((System.Drawing.Image)(resources.GetObject("btnNotas.Image")));
            this.btnNotas.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNotas.Location = new System.Drawing.Point(3, 202);
            this.btnNotas.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.btnNotas.Name = "btnNotas";
            this.btnNotas.Size = new System.Drawing.Size(184, 36);
            this.btnNotas.TabIndex = 4;
            this.btnNotas.Text = "Notas";
            this.btnNotas.UseVisualStyleBackColor = true;
            this.btnNotas.Click += new System.EventHandler(this.btnNotas_Click);
            // 
            // btnestudiante
            // 
            this.btnestudiante.FlatAppearance.BorderSize = 0;
            this.btnestudiante.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnestudiante.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnestudiante.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnestudiante.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnestudiante.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnestudiante.Image = ((System.Drawing.Image)(resources.GetObject("btnestudiante.Image")));
            this.btnestudiante.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnestudiante.Location = new System.Drawing.Point(3, 244);
            this.btnestudiante.Name = "btnestudiante";
            this.btnestudiante.Size = new System.Drawing.Size(184, 36);
            this.btnestudiante.TabIndex = 5;
            this.btnestudiante.Text = "Estudiante";
            this.btnestudiante.UseVisualStyleBackColor = true;
            this.btnestudiante.Click += new System.EventHandler(this.btnestudiante_Click);
            // 
            // btnperiodo
            // 
            this.btnperiodo.FlatAppearance.BorderSize = 0;
            this.btnperiodo.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnperiodo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnperiodo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnperiodo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnperiodo.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnperiodo.Location = new System.Drawing.Point(3, 286);
            this.btnperiodo.Name = "btnperiodo";
            this.btnperiodo.Size = new System.Drawing.Size(190, 36);
            this.btnperiodo.TabIndex = 6;
            this.btnperiodo.Text = "Periodo";
            this.btnperiodo.UseVisualStyleBackColor = true;
            this.btnperiodo.Click += new System.EventHandler(this.btnperiodo_Click);
            // 
            // flowLayoutPanel3
            // 
            this.flowLayoutPanel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(214)))));
            this.flowLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel3.Location = new System.Drawing.Point(193, 0);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.flowLayoutPanel3.Size = new System.Drawing.Size(607, 55);
            this.flowLayoutPanel3.TabIndex = 1;
            // 
            // panelHijo
            // 
            this.panelHijo.BackColor = System.Drawing.Color.White;
            this.panelHijo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHijo.Location = new System.Drawing.Point(193, 55);
            this.panelHijo.Name = "panelHijo";
            this.panelHijo.Size = new System.Drawing.Size(607, 395);
            this.panelHijo.TabIndex = 2;
            this.panelHijo.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHijo_Paint);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelHijo);
            this.Controls.Add(this.flowLayoutPanel3);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "FormPrincipal";
            this.Text = "FormPrincipal";
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        protected System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Button btnAsignatura;
        private System.Windows.Forms.Button btnDocente;
        private System.Windows.Forms.Button btnNotas;
        private System.Windows.Forms.Panel panelHijo;
        private System.Windows.Forms.Button btnestudiante;
        private System.Windows.Forms.Button btnperiodo;
    }
}

