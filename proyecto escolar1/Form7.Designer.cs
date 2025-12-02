namespace proyecto_escolar1
{
    partial class Periodo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Periodo));
            System.Windows.Forms.Label idImparticionLabel;
            System.Windows.Forms.Label idPeriodoLabel;
            System.Windows.Forms.Label idAsignaturaLabel;
            System.Windows.Forms.Label idDocenteLabel;
            this.proyecto_EscolarDataSet = new proyecto_escolar1.Proyecto_EscolarDataSet();
            this.imparticionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.imparticionTableAdapter = new proyecto_escolar1.Proyecto_EscolarDataSetTableAdapters.ImparticionTableAdapter();
            this.tableAdapterManager = new proyecto_escolar1.Proyecto_EscolarDataSetTableAdapters.TableAdapterManager();
            this.imparticionBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.imparticionBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.idImparticionTextBox = new System.Windows.Forms.TextBox();
            this.idPeriodoTextBox = new System.Windows.Forms.TextBox();
            this.idAsignaturaTextBox = new System.Windows.Forms.TextBox();
            this.idDocenteTextBox = new System.Windows.Forms.TextBox();
            idImparticionLabel = new System.Windows.Forms.Label();
            idPeriodoLabel = new System.Windows.Forms.Label();
            idAsignaturaLabel = new System.Windows.Forms.Label();
            idDocenteLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.proyecto_EscolarDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imparticionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imparticionBindingNavigator)).BeginInit();
            this.imparticionBindingNavigator.SuspendLayout();
            this.SuspendLayout();
            // 
            // proyecto_EscolarDataSet
            // 
            this.proyecto_EscolarDataSet.DataSetName = "Proyecto_EscolarDataSet";
            this.proyecto_EscolarDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // imparticionBindingSource
            // 
            this.imparticionBindingSource.DataMember = "Imparticion";
            this.imparticionBindingSource.DataSource = this.proyecto_EscolarDataSet;
            // 
            // imparticionTableAdapter
            // 
            this.imparticionTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.AsignaturaTableAdapter = null;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.DocenteTableAdapter = null;
            this.tableAdapterManager.EstudianteTableAdapter = null;
            this.tableAdapterManager.ImparticionTableAdapter = this.imparticionTableAdapter;
            this.tableAdapterManager.InscripcionTableAdapter = null;
            this.tableAdapterManager.NotaTableAdapter = null;
            this.tableAdapterManager.PeriodoTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = proyecto_escolar1.Proyecto_EscolarDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // imparticionBindingNavigator
            // 
            this.imparticionBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.imparticionBindingNavigator.BindingSource = this.imparticionBindingSource;
            this.imparticionBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.imparticionBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.imparticionBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.imparticionBindingNavigatorSaveItem});
            this.imparticionBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.imparticionBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.imparticionBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.imparticionBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.imparticionBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.imparticionBindingNavigator.Name = "imparticionBindingNavigator";
            this.imparticionBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.imparticionBindingNavigator.Size = new System.Drawing.Size(442, 25);
            this.imparticionBindingNavigator.TabIndex = 0;
            this.imparticionBindingNavigator.Text = "bindingNavigator1";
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
            // imparticionBindingNavigatorSaveItem
            // 
            this.imparticionBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.imparticionBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("imparticionBindingNavigatorSaveItem.Image")));
            this.imparticionBindingNavigatorSaveItem.Name = "imparticionBindingNavigatorSaveItem";
            this.imparticionBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 23);
            this.imparticionBindingNavigatorSaveItem.Text = "Guardar datos";
            this.imparticionBindingNavigatorSaveItem.Click += new System.EventHandler(this.imparticionBindingNavigatorSaveItem_Click);
            // 
            // idImparticionLabel
            // 
            idImparticionLabel.AutoSize = true;
            idImparticionLabel.Location = new System.Drawing.Point(79, 56);
            idImparticionLabel.Name = "idImparticionLabel";
            idImparticionLabel.Size = new System.Drawing.Size(73, 13);
            idImparticionLabel.TabIndex = 1;
            idImparticionLabel.Text = "Id Imparticion:";
            // 
            // idImparticionTextBox
            // 
            this.idImparticionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.imparticionBindingSource, "IdImparticion", true));
            this.idImparticionTextBox.Location = new System.Drawing.Point(158, 53);
            this.idImparticionTextBox.Name = "idImparticionTextBox";
            this.idImparticionTextBox.Size = new System.Drawing.Size(100, 20);
            this.idImparticionTextBox.TabIndex = 2;
            // 
            // idPeriodoLabel
            // 
            idPeriodoLabel.AutoSize = true;
            idPeriodoLabel.Location = new System.Drawing.Point(79, 82);
            idPeriodoLabel.Name = "idPeriodoLabel";
            idPeriodoLabel.Size = new System.Drawing.Size(58, 13);
            idPeriodoLabel.TabIndex = 3;
            idPeriodoLabel.Text = "Id Periodo:";
            // 
            // idPeriodoTextBox
            // 
            this.idPeriodoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.imparticionBindingSource, "IdPeriodo", true));
            this.idPeriodoTextBox.Location = new System.Drawing.Point(158, 79);
            this.idPeriodoTextBox.Name = "idPeriodoTextBox";
            this.idPeriodoTextBox.Size = new System.Drawing.Size(100, 20);
            this.idPeriodoTextBox.TabIndex = 4;
            // 
            // idAsignaturaLabel
            // 
            idAsignaturaLabel.AutoSize = true;
            idAsignaturaLabel.Location = new System.Drawing.Point(79, 108);
            idAsignaturaLabel.Name = "idAsignaturaLabel";
            idAsignaturaLabel.Size = new System.Drawing.Size(72, 13);
            idAsignaturaLabel.TabIndex = 5;
            idAsignaturaLabel.Text = "Id Asignatura:";
            // 
            // idAsignaturaTextBox
            // 
            this.idAsignaturaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.imparticionBindingSource, "IdAsignatura", true));
            this.idAsignaturaTextBox.Location = new System.Drawing.Point(158, 105);
            this.idAsignaturaTextBox.Name = "idAsignaturaTextBox";
            this.idAsignaturaTextBox.Size = new System.Drawing.Size(100, 20);
            this.idAsignaturaTextBox.TabIndex = 6;
            // 
            // idDocenteLabel
            // 
            idDocenteLabel.AutoSize = true;
            idDocenteLabel.Location = new System.Drawing.Point(79, 134);
            idDocenteLabel.Name = "idDocenteLabel";
            idDocenteLabel.Size = new System.Drawing.Size(63, 13);
            idDocenteLabel.TabIndex = 7;
            idDocenteLabel.Text = "Id Docente:";
            // 
            // idDocenteTextBox
            // 
            this.idDocenteTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.imparticionBindingSource, "IdDocente", true));
            this.idDocenteTextBox.Location = new System.Drawing.Point(158, 131);
            this.idDocenteTextBox.Name = "idDocenteTextBox";
            this.idDocenteTextBox.Size = new System.Drawing.Size(100, 20);
            this.idDocenteTextBox.TabIndex = 8;
            // 
            // Periodo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(442, 450);
            this.Controls.Add(idImparticionLabel);
            this.Controls.Add(this.idImparticionTextBox);
            this.Controls.Add(idPeriodoLabel);
            this.Controls.Add(this.idPeriodoTextBox);
            this.Controls.Add(idAsignaturaLabel);
            this.Controls.Add(this.idAsignaturaTextBox);
            this.Controls.Add(idDocenteLabel);
            this.Controls.Add(this.idDocenteTextBox);
            this.Controls.Add(this.imparticionBindingNavigator);
            this.Name = "Periodo";
            this.Text = "periodo";
            this.Load += new System.EventHandler(this.Periodo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.proyecto_EscolarDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imparticionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imparticionBindingNavigator)).EndInit();
            this.imparticionBindingNavigator.ResumeLayout(false);
            this.imparticionBindingNavigator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Proyecto_EscolarDataSet proyecto_EscolarDataSet;
        private System.Windows.Forms.BindingSource imparticionBindingSource;
        private Proyecto_EscolarDataSetTableAdapters.ImparticionTableAdapter imparticionTableAdapter;
        private Proyecto_EscolarDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator imparticionBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton imparticionBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox idImparticionTextBox;
        private System.Windows.Forms.TextBox idPeriodoTextBox;
        private System.Windows.Forms.TextBox idAsignaturaTextBox;
        private System.Windows.Forms.TextBox idDocenteTextBox;
    }
}