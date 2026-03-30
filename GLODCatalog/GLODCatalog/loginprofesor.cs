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
    public partial class loginprofesor : Form
    {
        public loginprofesor()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text;
            string password = textBox2.Text;
            profesorTableAdapter.Fill(catalogglodDataSet.Profesor);
            profesorTableAdapter.FillBy_login(catalogglodDataSet.Profesor, user, password);
            DataTable dt = catalogglodDataSet.Profesor;
            /*string s;
            s = dt.Rows[0]["ide"].ToString();*/
            /*int s;
            s = dt.Rows[0]["ide"];*/

            if (dt.Rows.Count > 0)
            {
                string s;
                s = dt.Rows[0]["idp"].ToString();
                int idee = int.Parse(s);
                MessageBox.Show("Autentificare reușită!");
                profesor profesor = new profesor(idee);
                profesor.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Utilizator sau parolă incorectă.");
            }
        }

        private void loginprofesor_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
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
