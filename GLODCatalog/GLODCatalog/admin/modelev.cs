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
    public partial class modelev : Form
    {
        public modelev()
        {
            InitializeComponent();
        }
        int ide;
        private void button1_Click(object sender, EventArgs e)
        {
            string s = textBox1.Text.ToString();
            elevTableAdapter.Fill(catalogglodDataSet.Elev);
            elevTableAdapter.FillBy_selectdelete(catalogglodDataSet.Elev, s);
            DataTable dt = catalogglodDataSet.Elev;
            int ideed = 0;
            if (dt.Rows.Count > 0)
            {
                ideed = int.Parse(dt.Rows[0]["ide"].ToString());
            }
            if (ideed != 0)
            {

                ide = ideed;
                dataGridView1.Columns.Add("ide", "ID");
                dataGridView1.Columns["ide"].DataPropertyName = "ide";
                dataGridView1.Columns["ide"].Visible = false;
                dataGridView1.Visible = true;
            }
            else
                MessageBox.Show("Nu s-a găsit niciun elev");
        }
        
        private void modelev_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Elev' table. You can move, or remove it, as needed.
            this.elevTableAdapter.Fill(this.catalogglodDataSet.Elev);
            catalogglodDataSet.EnforceConstraints = false;
            dataGridView1.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ide == 0)
                MessageBox.Show("Nu s-a selectat niciun elev");

            DialogResult result = MessageBox.Show("Ești sigur că vrei să alegi acest elev?", "Confirmare", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                

                try
                {   int idElev = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ide"].Value);
                    editelev editelev = new editelev(idElev);
                    editelev.Show();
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
