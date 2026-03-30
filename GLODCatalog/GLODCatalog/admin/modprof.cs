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
    public partial class modprof : Form
    {
        public modprof()
        {
            InitializeComponent();
        }

        private void modprof_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
            catalogglodDataSet.EnforceConstraints = false;
            dataGridView1.Visible = false;

        }
        int idpp;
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

                idpp = ideed;
                dataGridView1.Columns.Add("idp", "ID");
                dataGridView1.Columns["idp"].DataPropertyName = "idp";
                dataGridView1.Columns["idp"].Visible = false;
                dataGridView1.Visible = true;
            }
            else
                MessageBox.Show("Nu s-a găsit niciun profesor");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (idpp == 0)
                MessageBox.Show("Nu s-a selectat niciun profesor");

            DialogResult result = MessageBox.Show("Ești sigur că vrei să alegi acest profesor?", "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int idElev = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["idp"].Value);

                try
                {
                    editprof editprof = new editprof(idElev);
                    editprof.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("A apărut o eroare la selectare: " + ex.Message);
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
