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
    public partial class editprof : Form
    {
        private int idpselectat;
        public editprof(int idpp)
        {
            InitializeComponent();
            idpselectat = idpp;
        }
        byte[] pozaByteArray = null;

        private void editprof_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.ProfMat' table. You can move, or remove it, as needed.
            this.profMatTableAdapter.Fill(this.catalogglodDataSet.ProfMat);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profclas' table. You can move, or remove it, as needed.
            this.profclasTableAdapter.Fill(this.catalogglodDataSet.Profclas);
            // TODO: This line of code loads data into the 'catalogglodDataSet.clase' table. You can move, or remove it, as needed.
            this.claseTableAdapter.Fill(this.catalogglodDataSet.clase);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Materii' table. You can move, or remove it, as needed.
            this.materiiTableAdapter.Fill(this.catalogglodDataSet.Materii);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
            


            DataTable dt = profesorTableAdapter.GetDataBy6(idpselectat); 
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                textBox1.Text = row["nume"].ToString();
                textBox2.Text = row["specializare"].ToString();
                textBox8.Text = row["adresa"].ToString();
                textBox9.Text = row["telefon"].ToString();
                textBox10.Text = row["email"].ToString();
                textBox11.Text = row["user"].ToString();
                textBox12.Text = row["password"].ToString();

                dateTimePicker1.Value = Convert.ToDateTime(row["dataNasterii"]);

                string sex = row["sex"].ToString();
                radioButton1.Checked = (sex == "Masculin");
                radioButton2.Checked = (sex == "Feminin");
                if (row["poza"] != DBNull.Value)
                {
                    pozaByteArray = (byte[])row["poza"];

                    using (MemoryStream ms = new MemoryStream(pozaByteArray))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pozaByteArray = null;
                    pictureBox1.Image = null;
                }
                checkedListBox1.Items.Clear();
                materiiTableAdapter.Fill(catalogglodDataSet.Materii);

                foreach (DataRow rowq in catalogglodDataSet.Materii.Rows)
                {
                    checkedListBox1.Items.Add(rowq["Materie"].ToString());
                }
                var materiiPredate = profMatTableAdapter.GetMateriiByProfesor(idpselectat);

                foreach (DataRow rand in materiiPredate.Rows)
                {
                    string materiePredata = rand["Materie"].ToString().Trim().ToLower();

                    for (int i = 0; i < checkedListBox1.Items.Count; i++)
                    {
                        string item = checkedListBox1.Items[i].ToString().Trim().ToLower();
                        if (item == materiePredata)
                        {
                            checkedListBox1.SetItemChecked(i, true);
                            break;
                        }
                    }
                }
                checkedListBox2.Items.Clear();
                claseTableAdapter.Fill(catalogglodDataSet.clase);

                foreach (DataRow roww in catalogglodDataSet.clase.Rows)
                {
                    checkedListBox2.Items.Add(roww["clasa"].ToString());
                }
                var clasePredate = profclasTableAdapter.GetClaseByProfesor(idpselectat);

                foreach (DataRow rand in clasePredate.Rows)
                {
                    string clasaPredata = rand["clasa"].ToString().Trim().ToLower();

                    for (int i = 0; i < checkedListBox2.Items.Count; i++)
                    {
                        string item = checkedListBox2.Items[i].ToString().Trim().ToLower();
                        if (item == clasaPredata)
                        {
                            checkedListBox2.SetItemChecked(i, true);
                            break;
                        }
                    }
                }



            }
        }

        private void înapoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            modprof modprof = new modprof();
            modprof.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
            string nume = textBox1.Text;
            string special = textBox2.Text;
            string adresa = textBox8.Text;
            string tel = textBox9.Text;
            string email = textBox10.Text;
            string user = textBox11.Text;
            string pass = textBox12.Text;
            DateTime dataNasterii = dateTimePicker1.Value;

            string sex = radioButton1.Checked ? "Masculin" : "Feminin";

            int varsta = DateTime.Today.Year - dataNasterii.Year;
            if (dataNasterii > DateTime.Today.AddYears(-varsta)) varsta--;

            profesorTableAdapter.UpdateQuery(nume, special, tel, email, adresa, dataNasterii.ToString(), sex, varsta, user, pass, pozaByteArray, idpselectat);

            profMatTableAdapter.DeleteQuery(idpselectat);
            profclasTableAdapter.DeleteQuery(idpselectat);

            foreach (var item in checkedListBox1.CheckedItems)
            {
                string materie = item.ToString();
                DataRow[] rand = catalogglodDataSet.Materii.Select("Materie = '" + materie.Replace("'", "''") + "'");
                if (rand.Length > 0)
                {
                    int idm = (int)rand[0]["idm"];
                    profMatTableAdapter.Insert(idpselectat, idm);
                }
            }
            foreach (var item in checkedListBox2.CheckedItems)
            {
                string clasa = item.ToString();
                DataRow[] rand = catalogglodDataSet.clase.Select("clasa = '" + clasa.Replace("'", "''") + "'");
                if (rand.Length > 0)
                {
                    int idc = (int)rand[0]["idc"];
                    profclasTableAdapter.Insert(idc, idpselectat);
                }
            }

            MessageBox.Show("Profesor actualizat cu succes!", "Confirmare", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("A apărut o eroare la actualizare:\n" + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imagini (*.jpg;*.png)|*.jpg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new Bitmap(ofd.FileName);
                pozaByteArray = File.ReadAllBytes(ofd.FileName);
            }
        }
    }
}
