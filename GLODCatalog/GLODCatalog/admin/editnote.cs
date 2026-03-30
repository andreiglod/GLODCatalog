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
    public partial class editnote : Form
    {
        private int ideselectat;

        public editnote(int idee)
        {
            InitializeComponent();
            ideselectat = idee;
        }

        private void editnote_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Note' table. You can move, or remove it, as needed.
            this.noteTableAdapter.Fill(this.catalogglodDataSet.Note);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
            // TODO: This line of code loads data into the 'catalogglodDataSet.clase' table. You can move, or remove it, as needed.
            this.claseTableAdapter.Fill(this.catalogglodDataSet.clase);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Materii' table. You can move, or remove it, as needed.
            this.materiiTableAdapter.Fill(this.catalogglodDataSet.Materii);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Elev' table. You can move, or remove it, as needed.
            this.elevTableAdapter.Fill(this.catalogglodDataSet.Elev);
            catalogglodDataSet.EnforceConstraints = false;


            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            // IDN (ascuns, necesar pentru editare)
            dataGridView1.Columns.Add("idn", "ID");
            dataGridView1.Columns["idn"].DataPropertyName = "idn";
            dataGridView1.Columns["idn"].Visible = false;

            // Materie
            dataGridView1.Columns.Add("materie", "Materie");
            dataGridView1.Columns["materie"].DataPropertyName = "Materie";

            // Nota
            dataGridView1.Columns.Add("nota", "Nota");
            dataGridView1.Columns["nota"].DataPropertyName = "Nota";

            // Data
            dataGridView1.Columns.Add("data", "Data");
            dataGridView1.Columns["data"].DataPropertyName = "datanotei";

            // Profesor
            dataGridView1.Columns.Add("profesor", "Profesor");
            dataGridView1.Columns["profesor"].DataPropertyName = "Profesor";
     

            noteTableAdapter.FillNoteJoinMaterieProfesor(catalogglodDataSet.Note, ideselectat);
            dataGridView1.DataSource = catalogglodDataSet.Note;


        }

        private void înapoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            modnota modnota = new modnota();
            modnota.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                DataGridViewRow row = dataGridView1.CurrentRow;

                string materie = row.Cells["materie"].Value.ToString();
                string nota = row.Cells["nota"].Value.ToString();
                string data = row.Cells["data"].Value.ToString();
                string profesor = row.Cells["profesor"].Value.ToString();

                MessageBox.Show(
                    "Ai selectat:\n" +
                    "Materie: " + materie + "\n" +
                    "Nota: " + nota + "\n" +
                    "Data: " + data + "\n" +
                    "Profesor: " + profesor,
                    "Notă selectată"
                );


                object idnObj = row.Cells["idn"].Value;

                if (idnObj != DBNull.Value && idnObj != null)
                {
                    int idn = Convert.ToInt32(idnObj);
                    frm frm = new frm(idn);
                    frm.ShowDialog();

                    // Reîncarcă notele
                    noteTableAdapter.FillBy_Elev(catalogglodDataSet.Note, ideselectat);
                }
                else
                {
                    MessageBox.Show("Nota selectată nu are un ID valid.");
                }

                // reîncarcă notele după editare
                //noteTableAdapter.FillBy_Elev(catalogglodDataSet.Note, ideselectat);
                noteTableAdapter.FillNoteJoinMaterieProfesor(catalogglodDataSet.Note, ideselectat);
            }
            else
            {
                MessageBox.Show("Selectează mai întâi o notă din listă.");
            }
        }

    }
}
