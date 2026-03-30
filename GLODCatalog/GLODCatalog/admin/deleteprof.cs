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
    public partial class deleteprof : Form
    {
        public deleteprof()
        {
            InitializeComponent();
        }

        private void deleteprof_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.ProfMat' table. You can move, or remove it, as needed.
            this.profMatTableAdapter.Fill(this.catalogglodDataSet.ProfMat);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profclas' table. You can move, or remove it, as needed.
            this.profclasTableAdapter.Fill(this.catalogglodDataSet.Profclas);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
            catalogglodDataSet.EnforceConstraints = false;
            dataGridView1.Visible = false;
        }
        int idp;
        private void button1_Click(object sender, EventArgs e)
        {
            string s = textBox1.Text.ToString();
            profesorTableAdapter.Fill(catalogglodDataSet.Profesor);
            profesorTableAdapter.FillBy_selectdelete(catalogglodDataSet.Profesor, s);
            DataTable dt = catalogglodDataSet.Profesor;
            int ideed = 0;
            if (dt.Rows.Count > 0)
            {
                ideed = int.Parse(dt.Rows[0]["idp"].ToString());
            }
            if (ideed != 0)
            {
                idp = ideed;
                dataGridView1.Columns.Add("idp", "ID");
                dataGridView1.Columns["idp"].DataPropertyName = "idp";
                dataGridView1.Columns["idp"].Visible = false;

                dataGridView1.Visible = true;
            }
            else
                MessageBox.Show("Nu s-a găsit niciun Profesor");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (idp == 0)
                MessageBox.Show("Nu s-a selectat niciun profesor");

            DialogResult result = MessageBox.Show("Ești sigur că vrei să ștergi profesorul din baza de date?", "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int idElev = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["idp"].Value);

                try
                {
                    profesorTableAdapter.Deletequery(idElev);
                    profclasTableAdapter.DeleteQuery(idElev);
                    profMatTableAdapter.DeleteQuery(idElev);
                    MessageBox.Show("Profesor șters cu succes.");
                    profesorTableAdapter.Fill(catalogglodDataSet.Profesor);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("A apărut o eroare la ștergere: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("A fost anulată operațiunea");
            }
        }

        private void înapoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            admin admin = new admin();
            admin.Show();
            this.Hide();
        }
    }
}
