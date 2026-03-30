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
    public partial class addprof : Form
    {
        public addprof()
        {
            InitializeComponent();
        }
        byte[] pozaByteArray = null;
        private void înapoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            admin admin = new admin();
            admin.Show();
            this.Hide();
        }
        int idp;
        private void button1_Click(object sender, EventArgs e)
        {
            profesorTableAdapter.Fill(catalogglodDataSet.Profesor);


            DateTime dataNasterii = dateTimePicker1.Value;
            DateTime azi = DateTime.Today;
            int varsta = azi.Year - dataNasterii.Year;
            if (dataNasterii > azi.AddYears(-varsta)) varsta--;

            int idpp = 0;      
            idpp = int.Parse(profesorTableAdapter.scalar_id().ToString());
            idpp++;

            string nume = textBox1.Text;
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
            string special=textBox2.Text;
            idp = idpp;
            profesorTableAdapter.InsertQuery(idpp, nume, special, tel, email, adresa, dateTimePicker1.Value.ToString(), sex, varsta, user, pass, pozaByteArray);

            // Adăugare în ProfMat
            for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                string materieSelectata = checkedListBox1.CheckedItems[i].ToString();

                // Căutăm idm corespunzător din DataTable
                DataRow[] randuriMaterie = catalogglodDataSet.Materii.Select("Materie = '" + materieSelectata + "'");
                if (randuriMaterie.Length > 0)
                {
                    int idm = int.Parse(randuriMaterie[0]["idm"].ToString());
                    profMatTableAdapter.InsertQuery(idpp, idm);
                }
            }

            // Adăugare în ProfClas
            for (int i = 0; i < checkedListBox2.CheckedItems.Count; i++)
            {
                string clasaSelectata = checkedListBox2.CheckedItems[i].ToString();

                // Căutăm idc corespunzător din DataTable
                DataRow[] randuriClasa = catalogglodDataSet.clase.Select("clasa = '" + clasaSelectata + "'");
                if (randuriClasa.Length > 0)
                {
                    int idc = int.Parse(randuriClasa[0]["idc"].ToString());
                    profclasTableAdapter.InsertQuery(idc,idpp);
                }
            }



            MessageBox.Show("Profesor adăugat cu success!");


            // Resetare câmpuri text
            textBox1.Clear();
            textBox2.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();

            // Resetare data nașterii
            dateTimePicker1.Value = DateTime.Today;

            // Resetare sex
            radioButton1.Checked = false;
            radioButton2.Checked = false;

            // Resetare poză
            pictureBox1.Image = null;
            pozaByteArray = null;

            // Debifare materii
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
                checkedListBox1.SetItemChecked(i, false);

            // Debifare clase
            for (int i = 0; i < checkedListBox2.Items.Count; i++)
                checkedListBox2.SetItemChecked(i, false);

        }

        private void addprof_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profclas' table. You can move, or remove it, as needed.
            this.profclasTableAdapter.Fill(this.catalogglodDataSet.Profclas);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Materii' table. You can move, or remove it, as needed.
            this.materiiTableAdapter.Fill(this.catalogglodDataSet.Materii);
            // TODO: This line of code loads data into the 'catalogglodDataSet.clase' table. You can move, or remove it, as needed.
            this.claseTableAdapter.Fill(this.catalogglodDataSet.clase);
            // TODO: This line of code loads data into the 'catalogglodDataSet.ProfMat' table. You can move, or remove it, as needed.
            this.profMatTableAdapter.Fill(this.catalogglodDataSet.ProfMat);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
            catalogglodDataSet.EnforceConstraints = false;

            checkedListBox1.Items.Clear();
            materiiTableAdapter.Fill(catalogglodDataSet.Materii);
            DataTable dm = catalogglodDataSet.Materii;
            for (int i = 0; i < dm.Rows.Count; i++)
            {
                checkedListBox1.Items.Add(dm.Rows[i]["Materie"].ToString());
            }

            checkedListBox2.Items.Clear();

            claseTableAdapter.Fill(catalogglodDataSet.clase);
            DataTable dc = catalogglodDataSet.clase;
            for (int i = 0; i < dc.Rows.Count; i++)
            {
                checkedListBox2.Items.Add(dc.Rows[i]["clasa"].ToString());
            }

            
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

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
