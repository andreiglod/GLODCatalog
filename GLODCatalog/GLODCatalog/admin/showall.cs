using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GLODCatalog
{
    public partial class showall : Form
    {
        public showall()
        {
            InitializeComponent();
        }

        private void tabelEleviToolStripMenuItem_Click(object sender, EventArgs e)
        {
            elevTableAdapter.Fill(catalogglodDataSet.Elev);
            DataTable dt=catalogglodDataSet.Elev;
            dataGridView1.DataSource = dt;
        }

        private void showall_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Absente' table. You can move, or remove it, as needed.
            this.absenteTableAdapter.Fill(this.catalogglodDataSet.Absente);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Materii' table. You can move, or remove it, as needed.
            this.materiiTableAdapter.Fill(this.catalogglodDataSet.Materii);
            // TODO: This line of code loads data into the 'catalogglodDataSet.clase' table. You can move, or remove it, as needed.
            this.claseTableAdapter.Fill(this.catalogglodDataSet.clase);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Note' table. You can move, or remove it, as needed.
            this.noteTableAdapter.Fill(this.catalogglodDataSet.Note);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Elev' table. You can move, or remove it, as needed.
            this.elevTableAdapter.Fill(this.catalogglodDataSet.Elev);
            catalogglodDataSet.EnforceConstraints = false;
        }

        private void tabelProfesoriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            profesorTableAdapter.Fill(catalogglodDataSet.Profesor);
            DataTable dt = catalogglodDataSet.Profesor;
            dataGridView1.DataSource = dt;
        }

        private void noteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            noteTableAdapter.Fill(catalogglodDataSet.Note);
            DataTable dt = catalogglodDataSet.Note;
            dataGridView1.DataSource = dt;
        }

        private void claseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            claseTableAdapter.Fill(catalogglodDataSet.clase);
            DataTable dt = catalogglodDataSet.clase;
            dataGridView1.DataSource = dt;
        }

        private void materiiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            materiiTableAdapter.Fill(catalogglodDataSet.Materii);
            DataTable dt = catalogglodDataSet.Materii;
            dataGridView1.DataSource = dt;
        }

        private void înapoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            admin admin = new admin();
            admin.Show();
            this.Hide();
        }

        private void absenteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            absenteTableAdapter.Fill(catalogglodDataSet.Absente);
            DataTable dt = catalogglodDataSet.Absente;
            dataGridView1.DataSource = dt;
        }
    }
}
