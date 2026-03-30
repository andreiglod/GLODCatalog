namespace GLODCatalog
{
    partial class showall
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.înapoiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabelEleviToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabelProfesoriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.noteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.claseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.materiiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.absenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.catalogglodDataSet = new GLODCatalog.catalogglodDataSet();
            this.elevBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.elevTableAdapter = new GLODCatalog.catalogglodDataSetTableAdapters.ElevTableAdapter();
            this.profesorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.profesorTableAdapter = new GLODCatalog.catalogglodDataSetTableAdapters.ProfesorTableAdapter();
            this.noteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.noteTableAdapter = new GLODCatalog.catalogglodDataSetTableAdapters.NoteTableAdapter();
            this.claseBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.claseTableAdapter = new GLODCatalog.catalogglodDataSetTableAdapters.claseTableAdapter();
            this.materiiBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.materiiTableAdapter = new GLODCatalog.catalogglodDataSetTableAdapters.MateriiTableAdapter();
            this.absenteBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.absenteTableAdapter = new GLODCatalog.catalogglodDataSetTableAdapters.AbsenteTableAdapter();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.catalogglodDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.elevBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.profesorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.noteBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.claseBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.materiiBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.absenteBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.înapoiToolStripMenuItem,
            this.tabelEleviToolStripMenuItem,
            this.tabelProfesoriToolStripMenuItem,
            this.noteToolStripMenuItem,
            this.claseToolStripMenuItem,
            this.materiiToolStripMenuItem,
            this.absenteToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(893, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // înapoiToolStripMenuItem
            // 
            this.înapoiToolStripMenuItem.Name = "înapoiToolStripMenuItem";
            this.înapoiToolStripMenuItem.Size = new System.Drawing.Size(74, 29);
            this.înapoiToolStripMenuItem.Text = "Înapoi";
            this.înapoiToolStripMenuItem.Click += new System.EventHandler(this.înapoiToolStripMenuItem_Click);
            // 
            // tabelEleviToolStripMenuItem
            // 
            this.tabelEleviToolStripMenuItem.Name = "tabelEleviToolStripMenuItem";
            this.tabelEleviToolStripMenuItem.Size = new System.Drawing.Size(104, 29);
            this.tabelEleviToolStripMenuItem.Text = "Tabel Elevi";
            this.tabelEleviToolStripMenuItem.Click += new System.EventHandler(this.tabelEleviToolStripMenuItem_Click);
            // 
            // tabelProfesoriToolStripMenuItem
            // 
            this.tabelProfesoriToolStripMenuItem.Name = "tabelProfesoriToolStripMenuItem";
            this.tabelProfesoriToolStripMenuItem.Size = new System.Drawing.Size(140, 29);
            this.tabelProfesoriToolStripMenuItem.Text = "Tabel Profesori";
            this.tabelProfesoriToolStripMenuItem.Click += new System.EventHandler(this.tabelProfesoriToolStripMenuItem_Click);
            // 
            // noteToolStripMenuItem
            // 
            this.noteToolStripMenuItem.Name = "noteToolStripMenuItem";
            this.noteToolStripMenuItem.Size = new System.Drawing.Size(63, 29);
            this.noteToolStripMenuItem.Text = "Note";
            this.noteToolStripMenuItem.Click += new System.EventHandler(this.noteToolStripMenuItem_Click);
            // 
            // claseToolStripMenuItem
            // 
            this.claseToolStripMenuItem.Name = "claseToolStripMenuItem";
            this.claseToolStripMenuItem.Size = new System.Drawing.Size(65, 29);
            this.claseToolStripMenuItem.Text = "Clase";
            this.claseToolStripMenuItem.Click += new System.EventHandler(this.claseToolStripMenuItem_Click);
            // 
            // materiiToolStripMenuItem
            // 
            this.materiiToolStripMenuItem.Name = "materiiToolStripMenuItem";
            this.materiiToolStripMenuItem.Size = new System.Drawing.Size(78, 29);
            this.materiiToolStripMenuItem.Text = "Materii";
            this.materiiToolStripMenuItem.Click += new System.EventHandler(this.materiiToolStripMenuItem_Click);
            // 
            // absenteToolStripMenuItem
            // 
            this.absenteToolStripMenuItem.Name = "absenteToolStripMenuItem";
            this.absenteToolStripMenuItem.Size = new System.Drawing.Size(89, 29);
            this.absenteToolStripMenuItem.Text = "Absente";
            this.absenteToolStripMenuItem.Click += new System.EventHandler(this.absenteToolStripMenuItem_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(13, 37);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(868, 461);
            this.dataGridView1.TabIndex = 1;
            // 
            // catalogglodDataSet
            // 
            this.catalogglodDataSet.DataSetName = "catalogglodDataSet";
            this.catalogglodDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // elevBindingSource
            // 
            this.elevBindingSource.DataMember = "Elev";
            this.elevBindingSource.DataSource = this.catalogglodDataSet;
            // 
            // elevTableAdapter
            // 
            this.elevTableAdapter.ClearBeforeFill = true;
            // 
            // profesorBindingSource
            // 
            this.profesorBindingSource.DataMember = "Profesor";
            this.profesorBindingSource.DataSource = this.catalogglodDataSet;
            // 
            // profesorTableAdapter
            // 
            this.profesorTableAdapter.ClearBeforeFill = true;
            // 
            // noteBindingSource
            // 
            this.noteBindingSource.DataMember = "Note";
            this.noteBindingSource.DataSource = this.catalogglodDataSet;
            // 
            // noteTableAdapter
            // 
            this.noteTableAdapter.ClearBeforeFill = true;
            // 
            // claseBindingSource
            // 
            this.claseBindingSource.DataMember = "clase";
            this.claseBindingSource.DataSource = this.catalogglodDataSet;
            // 
            // claseTableAdapter
            // 
            this.claseTableAdapter.ClearBeforeFill = true;
            // 
            // materiiBindingSource
            // 
            this.materiiBindingSource.DataMember = "Materii";
            this.materiiBindingSource.DataSource = this.catalogglodDataSet;
            // 
            // materiiTableAdapter
            // 
            this.materiiTableAdapter.ClearBeforeFill = true;
            // 
            // absenteBindingSource
            // 
            this.absenteBindingSource.DataMember = "Absente";
            this.absenteBindingSource.DataSource = this.catalogglodDataSet;
            // 
            // absenteTableAdapter
            // 
            this.absenteTableAdapter.ClearBeforeFill = true;
            // 
            // showall
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(893, 510);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "showall";
            this.Text = "Afișare tabele";
            this.Load += new System.EventHandler(this.showall_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.catalogglodDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.elevBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.profesorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.noteBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.claseBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.materiiBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.absenteBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tabelEleviToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tabelProfesoriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem noteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem claseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem materiiToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private catalogglodDataSet catalogglodDataSet;
        private System.Windows.Forms.BindingSource elevBindingSource;
        private catalogglodDataSetTableAdapters.ElevTableAdapter elevTableAdapter;
        private System.Windows.Forms.BindingSource profesorBindingSource;
        private catalogglodDataSetTableAdapters.ProfesorTableAdapter profesorTableAdapter;
        private System.Windows.Forms.BindingSource noteBindingSource;
        private catalogglodDataSetTableAdapters.NoteTableAdapter noteTableAdapter;
        private System.Windows.Forms.BindingSource claseBindingSource;
        private catalogglodDataSetTableAdapters.claseTableAdapter claseTableAdapter;
        private System.Windows.Forms.BindingSource materiiBindingSource;
        private catalogglodDataSetTableAdapters.MateriiTableAdapter materiiTableAdapter;
        private System.Windows.Forms.ToolStripMenuItem înapoiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem absenteToolStripMenuItem;
        private System.Windows.Forms.BindingSource absenteBindingSource;
        private catalogglodDataSetTableAdapters.AbsenteTableAdapter absenteTableAdapter;
    }
}