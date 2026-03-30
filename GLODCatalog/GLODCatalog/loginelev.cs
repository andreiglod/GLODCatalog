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
    public partial class loginelev : Form
    {
        public loginelev()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text;
            string password = textBox2.Text;
            elevTableAdapter.Fill(catalogglodDataSet.Elev);
            elevTableAdapter.FillBy_login(catalogglodDataSet.Elev,user,password);
            DataTable dt = catalogglodDataSet.Elev;
            if (dt.Rows.Count > 0)
            {
                string s;
                s = dt.Rows[0]["ide"].ToString();
                int idee = int.Parse(s);
                MessageBox.Show("Autentificare reușită!");
                elev elev = new elev(idee);
                elev.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Utilizator sau parolă incorectă.");
            }

        }

        private void loginelev_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Elev' table. You can move, or remove it, as needed.
            this.elevTableAdapter.Fill(this.catalogglodDataSet.Elev);
            catalogglodDataSet.EnforceConstraints = false;

        }

        private void înapoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }
    }
}
