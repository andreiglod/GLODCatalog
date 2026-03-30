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
    public partial class loginadmin : Form
    {
        public loginadmin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text;
            string password = textBox2.Text;
            adminTableAdapter.Fill(catalogglodDataSet.admin);
            adminTableAdapter.FillBy_login(catalogglodDataSet.admin, user, password);
            DataTable dt = catalogglodDataSet.admin;
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Autentificare reușită!");
                admin admin = new admin();
                admin.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Utilizator sau parolă incorectă.");
            }
        }

        private void loginadmin_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.admin' table. You can move, or remove it, as needed.
            this.adminTableAdapter.Fill(this.catalogglodDataSet.admin);
        }

        private void inapoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }

        private void înapoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }
    }
}
