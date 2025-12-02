namespace proyecto_escolar1
{
    partial class Notas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Notas));
            System.Windows.Forms.Label idNotaLabel;
            System.Windows.Forms.Label idInscripcionLabel;
            System.Windows.Forms.Label calificacionLabel;
            System.Windows.Forms.Label observacionLabel;
            System.Windows.Forms.Label fechaRegistroLabel;
            this.proyecto_EscolarDataSet = new proyecto_escolar1.Proyecto_EscolarDataSet();
            this.notaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.notaTableAdapter = new proyecto_escolar1.Proyecto_EscolarDataSetTableAdapters.NotaTableAdapter();
            this.tableAdapterManager = new proyecto_escolar1.Proyecto_EscolarDataSetTableAdapters.TableAdapterManager();
            this.notaBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.notaBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.idNotaTextBox = new System.Windows.Forms.TextBox();
            this.idInscripcionTextBox = new System.Windows.Forms.TextBox();
            this.calificacionTextBox = new System.Windows.Forms.TextBox();
            this.observacionTextBox = new System.Windows.Forms.TextBox();
            this.fechaRegistroDateTimePicker = new System.Windows.Forms.DateTimePicker();
            idNotaLabel = new System.Windows.Forms.Label();
            idInscripcionLabel = new System.Windows.Forms.Label();
            calificacionLabel = new System.Windows.Forms.Label();
            observacionLabel = new System.Windows.Forms.Label();
            fechaRegistroLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.proyecto_EscolarDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.notaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.notaBindingNavigator)).BeginInit();
            this.notaBindingNavigator.SuspendLayout();
            this.SuspendLayout();
            // 
            // proyecto_EscolarDataSet
            // 
            this.proyecto_EscolarDataSet.DataSetName = "Proyecto_EscolarDataSet";
            this.proyecto_EscolarDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // notaBindingSource
            // 
            this.notaBindingSource.DataMember = "Nota";
            this.notaBindingSource.DataSource = this.proyecto_EscolarDataSet;
            // 
            // notaTableAdapter
            // 
            this.notaTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AsignaturaTableAdapter = null;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.DocenteTableAdapter = null;
            this.tableAdapterManager.EstudianteTableAdapter = null;
            this.tableAdapterManager.ImparticionTableAdapter = null;
            this.tableAdapterManager.InscripcionTableAdapter = null;
            this.tableAdapterManager.NotaTableAdapter = this.notaTableAdapter;
            this.tableAdapterManager.PeriodoTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = proyecto_escolar1.Proyecto_EscolarDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // notaBindingNavigator
            // 
            this.notaBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.notaBindingNavigator.BindingSource = this.notaBindingSource;
            this.notaBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.notaBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.notaBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.notaBindingNavigatorSaveItem});
            this.notaBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.notaBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.notaBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.notaBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.notaBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.notaBindingNavigator.Name = "notaBindingNavigator";
            this.notaBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.notaBindingNavigator.Size = new System.Drawing.Size(800, 25);
            this.notaBindingNavigator.TabIndex = 0;
            this.notaBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Mover primero";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Mover anterior";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Posición";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Posición actual";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(37, 15);
            this.bindingNavigatorCountItem.Text = "de {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Número total de elementos";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 6);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 20);
            this.bindingNavigatorMoveNextItem.Text = "Mover siguiente";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 20);
            this.bindingNavigatorMoveLastItem.Text = "Mover último";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 6);
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Agregar nuevo";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 20);
            this.bindingNavigatorDeleteItem.Text = "Eliminar";
            // 
            // notaBindingNavigatorSaveItem
            // 
            this.notaBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.notaBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("notaBindingNavigatorSaveItem.Image")));
            this.notaBindingNavigatorSaveItem.Name = "notaBindingNavigatorSaveItem";
            this.notaBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 23);
            this.notaBindingNavigatorSaveItem.Text = "Guardar datos";
            this.notaBindingNavigatorSaveItem.Click += new System.EventHandler(this.notaBindingNavigatorSaveItem_Click);
            // 
            // idNotaLabel
            // 
            idNotaLabel.AutoSize = true;
            idNotaLabel.Location = new System.Drawing.Point(72, 68);
            idNotaLabel.Name = "idNotaLabel";
            idNotaLabel.Size = new System.Drawing.Size(45, 13);
            idNotaLabel.TabIndex = 1;
            idNotaLabel.Text = "Id Nota:";
            // 
            // idNotaTextBox
            // 
            this.idNotaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.notaBindingSource, "IdNota", true));
            this.idNotaTextBox.Location = new System.Drawing.Point(160, 65);
            this.idNotaTextBox.Name = "idNotaTextBox";
            this.idNotaTextBox.Size = new System.Drawing.Size(200, 20);
            this.idNotaTextBox.TabIndex = 2;
            // 
            // idInscripcionLabel
            // 
            idInscripcionLabel.AutoSize = true;
            idInscripcionLabel.Location = new System.Drawing.Point(72, 94);
            idInscripcionLabel.Name = "idInscripcionLabel";
            idInscripcionLabel.Size = new System.Drawing.Size(73, 13);
            idInscripcionLabel.TabIndex = 3;
            idInscripcionLabel.Text = "Id Inscripcion:";
            // 
            // idInscripcionTextBox
            // 
            this.idInscripcionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.notaBindingSource, "IdInscripcion", true));
            this.idInscripcionTextBox.Location = new System.Drawing.Point(160, 91);
            this.idInscripcionTextBox.Name = "idInscripcionTextBox";
            this.idInscripcionTextBox.Size = new System.Drawing.Size(200, 20);
            this.idInscripcionTextBox.TabIndex = 4;
            // 
            // calificacionLabel
            // 
            calificacionLabel.AutoSize = true;
            calificacionLabel.Location = new System.Drawing.Point(72, 120);
            calificacionLabel.Name = "calificacionLabel";
            calificacionLabel.Size = new System.Drawing.Size(64, 13);
            calificacionLabel.TabIndex = 5;
            calificacionLabel.Text = "Calificacion:";
            // 
            // calificacionTextBox
            // 
            this.calificacionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.notaBindingSource, "Calificacion", true));
            this.calificacionTextBox.Location = new System.Drawing.Point(160, 117);
            this.calificacionTextBox.Name = "calificacionTextBox";
            this.calificacionTextBox.Size = new System.Drawing.Size(200, 20);
            this.calificacionTextBox.TabIndex = 6;
            // 
            // observacionLabel
            // 
            observacionLabel.AutoSize = true;
            observacionLabel.Location = new System.Drawing.Point(72, 146);
            observacionLabel.Name = "observacionLabel";
            observacionLabel.Size = new System.Drawing.Size(70, 13);
            observacionLabel.TabIndex = 7;
            observacionLabel.Text = "Observacion:";
            // 
            // observacionTextBox
            // 
            this.observacionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.notaBindingSource, "Observacion", true));
            this.observacionTextBox.Location = new System.Drawing.Point(160, 143);
            this.observacionTextBox.Name = "observacionTextBox";
            this.observacionTextBox.Size = new System.Drawing.Size(200, 20);
            this.observacionTextBox.TabIndex = 8;
            // 
            // fechaRegistroLabel
            // 
            fechaRegistroLabel.AutoSize = true;
            fechaRegistroLabel.Location = new System.Drawing.Point(72, 173);
            fechaRegistroLabel.Name = "fechaRegistroLabel";
            fechaRegistroLabel.Size = new System.Drawing.Size(82, 13);
            fechaRegistroLabel.TabIndex = 9;
            fechaRegistroLabel.Text = "Fecha Registro:";
            // 
            // fechaRegistroDateTimePicker
            // 
            this.fechaRegistroDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.notaBindingSource, "FechaRegistro", true));
            this.fechaRegistroDateTimePicker.Location = new System.Drawing.Point(160, 169);
            this.fechaRegistroDateTimePicker.Name = "fechaRegistroDateTimePicker";
            this.fechaRegistroDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.fechaRegistroDateTimePicker.TabIndex = 10;
            // 
            // Notas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(idNotaLabel);
            this.Controls.Add(this.idNotaTextBox);
            this.Controls.Add(idInscripcionLabel);
            this.Controls.Add(this.idInscripcionTextBox);
            this.Controls.Add(calificacionLabel);
            this.Controls.Add(this.calificacionTextBox);
            this.Controls.Add(observacionLabel);
            this.Controls.Add(this.observacionTextBox);
            this.Controls.Add(fechaRegistroLabel);
            this.Controls.Add(this.fechaRegistroDateTimePicker);
            this.Controls.Add(this.notaBindingNavigator);
            this.Name = "Notas";
            this.Text = "Notas";
            this.Load += new System.EventHandler(this.Notas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.proyecto_EscolarDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.notaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.notaBindingNavigator)).EndInit();
            this.notaBindingNavigator.ResumeLayout(false);
            this.notaBindingNavigator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Proyecto_EscolarDataSet proyecto_EscolarDataSet;
        private System.Windows.Forms.BindingSource notaBindingSource;
        private Proyecto_EscolarDataSetTableAdapters.NotaTableAdapter notaTableAdapter;
        private Proyecto_EscolarDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator notaBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton notaBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox idNotaTextBox;
        private System.Windows.Forms.TextBox idInscripcionTextBox;
        private System.Windows.Forms.TextBox calificacionTextBox;
        private System.Windows.Forms.TextBox observacionTextBox;
        private System.Windows.Forms.DateTimePicker fechaRegistroDateTimePicker;
    }
}