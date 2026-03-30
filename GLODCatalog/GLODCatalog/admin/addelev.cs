using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
namespace GLODCatalog
{
    public partial class addelev : Form
    {
        public addelev()
        {
            InitializeComponent();
        }
        byte[] pozaByteArray = null;
        private void addelev_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.profil' table. You can move, or remove it, as needed.
            this.profilTableAdapter.Fill(this.catalogglodDataSet.profil);
            // TODO: This line of code loads data into the 'catalogglodDataSet1.clase' table. You can move, or remove it, as needed.
            this.claseTableAdapter.Fill(this.catalogglodDataSet1.clase);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Elev' table. You can move, or remove it, as needed.
            this.elevTableAdapter.Fill(this.catalogglodDataSet.Elev);

            catalogglodDataSet.EnforceConstraints = false;

            claseTableAdapter.Fill(catalogglodDataSet.clase);
            profilTableAdapter.Fill(catalogglodDataSet.profil);

            DataTable dp = catalogglodDataSet.profil;
            comboBox2.DataSource = dp;
            comboBox2.DisplayMember = "profil";
            comboBox2.ValueMember = "profil";

            claseTableAdapter.FillBy_sek(catalogglodDataSet.clase, "Sociale");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            elevTableAdapter.Fill(catalogglodDataSet.Elev);
            int idee = 0;
            idee=int.Parse(elevTableAdapter.scalar_id().ToString());
            idee++;
            string nume = textBox1.Text;
            string matricol = textBox2.Text;
            string profil = comboBox2.SelectedValue.ToString();
            string clasaa = comboBox1.SelectedText.ToString();
            string sex = "";
            if (radioButton1.Checked)
            {
                sex = radioButton1.Text.ToString();
            }
            else if (radioButton2.Checked)
            {
                sex = radioButton2.Text.ToString();
            }
            string adresa = textBox8.Text;
            string tel = textBox9.Text;
            string email = textBox10.Text;
            string user = textBox11.Text;
            string pass = textBox12.Text;
            DateTime dataNasterii = dateTimePicker1.Value;
            DateTime azi = DateTime.Today;
            int varsta = azi.Year - dataNasterii.Year;
            if (dataNasterii > azi.AddYears(-varsta)) varsta--;
            
            elevTableAdapter.InsertQuery(idee, nume, matricol, profil, comboBox1.Text, dateTimePicker1.Value.ToString(), varsta, sex, tel, email, adresa, user, pass, pozaByteArray);
            MessageBox.Show("Elev adăugat cu success!");
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string nnume=comboBox2.SelectedValue.ToString();
            if (comboBox2.SelectedValue != null)
            {
                nnume = comboBox2.SelectedValue.ToString();
            }
            else
            {
                nnume = "Sociale";
            }
            claseTableAdapter.FillBy_sek(catalogglodDataSet.clase, nnume);

            comboBox1.DataSource = catalogglodDataSet.clase;
            comboBox1.DisplayMember = "clasa";
            comboBox1.ValueMember = "idc";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imagini (*.jpg;*.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new System.Drawing.Bitmap(ofd.FileName);
                pozaByteArray = File.ReadAllBytes(ofd.FileName); // imaginea în bytes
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
