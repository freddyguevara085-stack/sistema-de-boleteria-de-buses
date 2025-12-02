namespace proyecto_escolar1
{
    partial class Asignatura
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label idAsignaturaLabel;
            System.Windows.Forms.Label nombreLabel;
            System.Windows.Forms.Label codigoLabel;
            System.Windows.Forms.Label creditosLabel;
            System.Windows.Forms.Label activoLabel;
            this.proyecto_EscolarDataSet = new proyecto_escolar1.Proyecto_EscolarDataSet();
            this.asignaturaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.asignaturaTableAdapter = new proyecto_escolar1.Proyecto_EscolarDataSetTableAdapters.AsignaturaTableAdapter();
            this.tableAdapterManager = new proyecto_escolar1.Proyecto_EscolarDataSetTableAdapters.TableAdapterManager();
            this.idAsignaturaTextBox = new System.Windows.Forms.TextBox();
            this.nombreTextBox = new System.Windows.Forms.TextBox();
            this.codigoTextBox = new System.Windows.Forms.TextBox();
            this.creditosTextBox = new System.Windows.Forms.TextBox();
            this.activoCheckBox = new System.Windows.Forms.CheckBox();
            idAsignaturaLabel = new System.Windows.Forms.Label();
            nombreLabel = new System.Windows.Forms.Label();
            codigoLabel = new System.Windows.Forms.Label();
            creditosLabel = new System.Windows.Forms.Label();
            activoLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.proyecto_EscolarDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.asignaturaBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // proyecto_EscolarDataSet
            // 
            this.proyecto_EscolarDataSet.DataSetName = "Proyecto_EscolarDataSet";
            this.proyecto_EscolarDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // asignaturaBindingSource
            // 
            this.asignaturaBindingSource.DataMember = "Asignatura";
            this.asignaturaBindingSource.DataSource = this.proyecto_EscolarDataSet;
            // 
            // asignaturaTableAdapter
            // 
            this.asignaturaTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AsignaturaTableAdapter = this.asignaturaTableAdapter;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.DocenteTableAdapter = null;
            this.tableAdapterManager.EstudianteTableAdapter = null;
            this.tableAdapterManager.ImparticionTableAdapter = null;
            this.tableAdapterManager.InscripcionTableAdapter = null;
            this.tableAdapterManager.NotaTableAdapter = null;
            this.tableAdapterManager.PeriodoTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = proyecto_escolar1.Proyecto_EscolarDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // idAsignaturaLabel
            // 
            idAsignaturaLabel.AutoSize = true;
            idAsignaturaLabel.Location = new System.Drawing.Point(123, 36);
            idAsignaturaLabel.Name = "idAsignaturaLabel";
            idAsignaturaLabel.Size = new System.Drawing.Size(72, 13);
            idAsignaturaLabel.TabIndex = 0;
            idAsignaturaLabel.Text = "Id Asignatura:";
            // 
            // idAsignaturaTextBox
            // 
            this.idAsignaturaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.asignaturaBindingSource, "IdAsignatura", true));
            this.idAsignaturaTextBox.Location = new System.Drawing.Point(201, 33);
            this.idAsignaturaTextBox.Name = "idAsignaturaTextBox";
            this.idAsignaturaTextBox.Size = new System.Drawing.Size(104, 20);
            this.idAsignaturaTextBox.TabIndex = 1;
            // 
            // nombreLabel
            // 
            nombreLabel.AutoSize = true;
            nombreLabel.Location = new System.Drawing.Point(123, 62);
            nombreLabel.Name = "nombreLabel";
            nombreLabel.Size = new System.Drawing.Size(47, 13);
            nombreLabel.TabIndex = 2;
            nombreLabel.Text = "Nombre:";
            // 
            // nombreTextBox
            // 
            this.nombreTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.asignaturaBindingSource, "Nombre", true));
            this.nombreTextBox.Location = new System.Drawing.Point(201, 59);
            this.nombreTextBox.Name = "nombreTextBox";
            this.nombreTextBox.Size = new System.Drawing.Size(104, 20);
            this.nombreTextBox.TabIndex = 3;
            // 
            // codigoLabel
            // 
            codigoLabel.AutoSize = true;
            codigoLabel.Location = new System.Drawing.Point(123, 88);
            codigoLabel.Name = "codigoLabel";
            codigoLabel.Size = new System.Drawing.Size(43, 13);
            codigoLabel.TabIndex = 4;
            codigoLabel.Text = "Codigo:";
            // 
            // codigoTextBox
            // 
            this.codigoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.asignaturaBindingSource, "Codigo", true));
            this.codigoTextBox.Location = new System.Drawing.Point(201, 85);
            this.codigoTextBox.Name = "codigoTextBox";
            this.codigoTextBox.Size = new System.Drawing.Size(104, 20);
            this.codigoTextBox.TabIndex = 5;
            // 
            // creditosLabel
            // 
            creditosLabel.AutoSize = true;
            creditosLabel.Location = new System.Drawing.Point(123, 114);
            creditosLabel.Name = "creditosLabel";
            creditosLabel.Size = new System.Drawing.Size(48, 13);
            creditosLabel.TabIndex = 6;
            creditosLabel.Text = "Creditos:";
            // 
            // creditosTextBox
            // 
            this.creditosTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.asignaturaBindingSource, "Creditos", true));
            this.creditosTextBox.Location = new System.Drawing.Point(201, 111);
            this.creditosTextBox.Name = "creditosTextBox";
            this.creditosTextBox.Size = new System.Drawing.Size(104, 20);
            this.creditosTextBox.TabIndex = 7;
            // 
            // activoLabel
            // 
            activoLabel.AutoSize = true;
            activoLabel.Location = new System.Drawing.Point(123, 142);
            activoLabel.Name = "activoLabel";
            activoLabel.Size = new System.Drawing.Size(40, 13);
            activoLabel.TabIndex = 8;
            activoLabel.Text = "Activo:";
            // 
            // activoCheckBox
            // 
            this.activoCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("CheckState", this.asignaturaBindingSource, "Activo", true));
            this.activoCheckBox.Location = new System.Drawing.Point(201, 137);
            this.activoCheckBox.Name = "activoCheckBox";
            this.activoCheckBox.Size = new System.Drawing.Size(104, 24);
            this.activoCheckBox.TabIndex = 9;
            this.activoCheckBox.Text = "checkBox1";
            this.activoCheckBox.UseVisualStyleBackColor = true;
            // 
            // Asignatura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(idAsignaturaLabel);
            this.Controls.Add(this.idAsignaturaTextBox);
            this.Controls.Add(nombreLabel);
            this.Controls.Add(this.nombreTextBox);
            this.Controls.Add(codigoLabel);
            this.Controls.Add(this.codigoTextBox);
            this.Controls.Add(creditosLabel);
            this.Controls.Add(this.creditosTextBox);
            this.Controls.Add(activoLabel);
            this.Controls.Add(this.activoCheckBox);
            this.Name = "Asignatura";
            this.Text = "Asignatura";
            this.Load += new System.EventHandler(this.Asignatura_Load);
            ((System.ComponentModel.ISupportInitialize)(this.proyecto_EscolarDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.asignaturaBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Proyecto_EscolarDataSet proyecto_EscolarDataSet;
        private System.Windows.Forms.BindingSource asignaturaBindingSource;
        private Proyecto_EscolarDataSetTableAdapters.AsignaturaTableAdapter asignaturaTableAdapter;
        private Proyecto_EscolarDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox idAsignaturaTextBox;
        private System.Windows.Forms.TextBox nombreTextBox;
        private System.Windows.Forms.TextBox codigoTextBox;
        private System.Windows.Forms.TextBox creditosTextBox;
        private System.Windows.Forms.CheckBox activoCheckBox;
    }
}