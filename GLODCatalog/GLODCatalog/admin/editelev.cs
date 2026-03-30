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
    public partial class editelev : Form
    {
        private int idElev;
        public editelev(int idee)
        {
            InitializeComponent();
            idElev = idee;
        }
        byte[] pozaByteArray = null;
        private void editelev_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.profil' table. You can move, or remove it, as needed.
            this.profilTableAdapter.Fill(this.catalogglodDataSet.profil);
            // TODO: This line of code loads data into the 'catalogglodDataSet.clase' table. You can move, or remove it, as needed.
            this.claseTableAdapter.Fill(this.catalogglodDataSet.clase);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Elev' table. You can move, or remove it, as needed.
            this.elevTableAdapter.Fill(this.catalogglodDataSet.Elev);
            catalogglodDataSet.EnforceConstraints = false;


            DataTable dt = elevTableAdapter.GetDataById(idElev); // metoda deja generată
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                comboBox2.Items.Clear();
                comboBox2.Items.AddRange(new string[] { "Sociale", "Stințele Naturii", "Ștințele Naturii Intensiv Engleză", "Matematică Informatică" });

                //comboBox1.Items.Clear();
                //comboBox1.Items.AddRange(new string[] { "9A", "9B", "9C", "9D", "10A", "10B", "10C", "10D", "11A", "11B", "11C", "11D", "12A", "12B", "12C", "12D" });
                comboBox1.Items.Clear();
                claseTableAdapter.Fill(catalogglodDataSet.clase);

                foreach (DataRow rowq in catalogglodDataSet.clase.Rows)
                {
                    comboBox1.Items.Add(rowq["clasa"].ToString());
                }

                int idcElev = Convert.ToInt32(row["idc"]);
                DataRow[] randClasa = catalogglodDataSet.clase.Select("idc = " + idcElev);
                if (randClasa.Length > 0)
                {
                    comboBox1.SelectedItem = randClasa[0]["clasa"].ToString();
                }




                textBox1.Text = row["Nume"].ToString();
                textBox2.Text = row["NrfoaieMatricola"].ToString();
                /*textBoxProfil.Text = row["Profilul"].ToString();
                comboBoxClasa.SelectedItem = row["Clasa"].ToString();*/
                dateTimePicker1.Value = Convert.ToDateTime(row["DataNasterii"]);
                radioButton1.Checked = row["Sex"].ToString() == "Masculin";
                radioButton2.Checked = row["Sex"].ToString() == "Feminin";
                textBox9.Text = row["Telefon"].ToString();
                textBox10.Text = row["Email"].ToString();
                textBox8.Text = row["Adresa"].ToString();
                textBox11.Text = row["user"].ToString();
                textBox12.Text = row["password"].ToString();

                // poza (opțional):
                if (row["poza"] != DBNull.Value)
                {
                    pozaByteArray = (byte[])row["poza"];
                    using (MemoryStream ms = new MemoryStream(pozaByteArray))
                        pictureBox1.Image = Image.FromStream(ms);
                }
            }
            
        }

        private void înapoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            modelev modelev = new modelev();
            modelev.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string nume = textBox1.Text;
                string matricola = textBox2.Text;
                string profil = (comboBox2.SelectedItem != null) ? comboBox2.SelectedItem.ToString() : "";
                string clasa = (comboBox1.SelectedItem != null) ? comboBox1.SelectedItem.ToString() : "";
                DateTime dataNasterii = dateTimePicker1.Value;

                string sex = radioButton1.Checked ? "Masculin" : "Feminin";

                int varsta = DateTime.Today.Year - dataNasterii.Year;
                if (dataNasterii > DateTime.Today.AddYears(-varsta)) varsta--;

                string tel = textBox9.Text;
                string email = textBox10.Text;
                string adresa = textBox8.Text;
                string user = textBox11.Text;
                string pass = textBox12.Text;

                string clasaText = comboBox1.SelectedItem.ToString();

                DataRow[] clasaRows = catalogglodDataSet.clase.Select("clasa = '" + clasaText.Replace("'", "''") + "'");
                if (clasaRows.Length == 0)
                {
                    MessageBox.Show("Clasa selectată nu este validă.");
                    return;
                }
                int idc = (int)clasaRows[0]["idc"];

                if (string.IsNullOrWhiteSpace(nume) || string.IsNullOrWhiteSpace(clasa))
                {
                    MessageBox.Show("Completează numele și selectează o clasă.");
                    return;
                }

                elevTableAdapter.UpdateQuery(
                nume, matricola, profil, clasa, dataNasterii.ToString(), varsta,
                sex, tel, email, adresa, user, pass, pozaByteArray,idc, idElev
                );


                MessageBox.Show("Elev actualizat cu succes!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare: " + ex.Message);
            }
                }
            }
}
