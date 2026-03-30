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
    public partial class elev : Form
    {
        private int ide;
        public elev(int idee)
        {
            InitializeComponent();
            ide = idee;
        }
        private bool ok = false;
        private void elev_Load(object sender, EventArgs e)
        {
            this.absenteTableAdapter.Fill(this.catalogglodDataSet1.Absente);
            this.materiiTableAdapter.Fill(this.catalogglodDataSet1.Materii);  
            this.elevTableAdapter.Fill(this.catalogglodDataSet.Elev);
            catalogglodDataSet.EnforceConstraints = false;
        }

        public class MaterieItem
        {
            public int idm { get; set; }
            public string Denumire { get; set; }

            public override string ToString()
            {
                return Denumire;
            }
        }


        private void tabPage1_Enter(object sender, EventArgs e)
        {
            elevTableAdapter.FillBy_selectare(catalogglodDataSet.Elev, ide);
            DataTable dt = catalogglodDataSet.Elev;
            DateTime data = (DateTime)dt.Rows[0]["DataNasterii"];
            label5.Text = "Data Nașterii: " + data.ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("ro-RO"));
            label1.Text = "Bun Venit "+dt.Rows[0]["Nume"].ToString();
            label2.Text = "Nr. foaie Matricolă: "+dt.Rows[0]["NrfoaieMatricola"].ToString();
            label3.Text = "Profilul: "+dt.Rows[0]["Profilul"].ToString();
            label4.Text = "Clasa: "+dt.Rows[0]["Clasa"].ToString();
            label6.Text = "Vârsta: "+dt.Rows[0]["Varsta"].ToString();
            label7.Text = "Sexul: "+dt.Rows[0]["Sex"].ToString();
            label8.Text = "Nr. de telefon: "+dt.Rows[0]["Telefon"].ToString();
            label9.Text = "Emailul: "+dt.Rows[0]["Email"].ToString();
            label10.Text = "Adresa: " + dt.Rows[0]["Adresa"].ToString();
            if (dt.Rows[0]["poza"] != DBNull.Value)
            {
                byte[] pozaByteArray = (byte[])dt.Rows[0]["poza"];
                using (MemoryStream ms = new MemoryStream(pozaByteArray))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }
            }
            else
            {
                pictureBox1.Image = null; // sau Image.FromFile("placeholder.jpg");
            }
        }

        private void delogareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }

        private void tabPage2_Enter(object sender, EventArgs e)
        {
            materiiTableAdapter.Fill(catalogglodDataSet.Materii);
            DataTable dp = catalogglodDataSet.Materii;
            comboBox1.DataSource = dp;
            comboBox1.DisplayMember = "Materie";
            comboBox1.ValueMember = "Materie";

            
            comboBox1.SelectedIndex = -1;
            dataGridView2.DataSource = null;
            dataGridView2.Columns.Clear();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string clasa = comboBox1.Text; // Sau comboBox1.SelectedItem.ToString()

            // Umplem datasetul cu notele elevului selectat și clasa
            elevTableAdapter.FillNoteAfisareCorect(catalogglodDataSet.Elev, ide, clasa);

            // Setăm DataGridView pentru afișare
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.Columns.Clear();
            dataGridView2.Columns.Add("Nota", "Notă");
            dataGridView2.Columns["Nota"].DataPropertyName = "Nota";

            dataGridView2.Columns.Add("DataNotei", "Data");
            dataGridView2.Columns["DataNotei"].DataPropertyName = "datanotei";
            dataGridView2.Columns["DataNotei"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dataGridView2.Columns["DataNotei"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("ro-RO");

            dataGridView2.DataSource = catalogglodDataSet.Elev;
        }

        private void tabPage3_Enter(object sender, EventArgs e)
        {
            int nota = int.Parse(noteTableAdapter.FillBy_mediagen(ide).ToString());
            label12.Text = "Media generală: " + nota.ToString();

            noteTableAdapter.FillBy_swag(catalogglodDataSet.Note, ide); // swag = medii pe materii
            DataTable dt = catalogglodDataSet.Note;

            dataGridView3.AutoGenerateColumns = false;
            dataGridView3.Columns.Clear();

            dataGridView3.Columns.Add("Materie", "Materie");
            dataGridView3.Columns["Materie"].DataPropertyName = "Materie";

            dataGridView3.Columns.Add("Media", "Media");
            dataGridView3.Columns["Media"].DataPropertyName = "Media";

            dataGridView3.DataSource = dt;
        }
        private void button6_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage3;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage4;
        }
        private void tabPage4_Enter(object sender, EventArgs e)
        {
            IncarcaMateriiAbsente();

            // Afișează toate absențele elevului
            absenteTableAdapter.FillBy_Elev(catalogglodDataSet.Absente, ide);

            ConfigureazaColoaneAbsente();
            dataGridView1.DataSource = catalogglodDataSet.Absente;

            ColoreazaRanduriAbsente();
        }
        
        private void IncarcaMateriiAbsente()
        {
            comboBox5.Items.Clear();
            absenteTableAdapter.FillMateriiAbsenteElev(catalogglodDataSet.Absente, ide); // Query separat

            HashSet<string> materii = new HashSet<string>();
            foreach (DataRow row in catalogglodDataSet.Absente.Rows)
            {
                string materie = row["Materie"].ToString();
                if (!materii.Contains(materie))
                {
                    materii.Add(materie);
                    comboBox5.Items.Add(materie);
                }
            }

            comboBox5.SelectedIndex = -1;
        }

        private void ConfigureazaColoaneAbsente()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Data", "Data");
            dataGridView1.Columns["Data"].DataPropertyName = "data";

            dataGridView1.Columns.Add("Ora", "Ora");
            dataGridView1.Columns["Ora"].DataPropertyName = "ora";

            dataGridView1.Columns.Add("Materie", "Materie");
            dataGridView1.Columns["Materie"].DataPropertyName = "Materie";

            dataGridView1.Columns.Add("Motivată", "Motivată");
            dataGridView1.Columns["Motivată"].DataPropertyName = "motivata";

            dataGridView1.Columns.Add("Observații", "Observații");
            dataGridView1.Columns["Observații"].DataPropertyName = "observatii";
        }
        private void ColoreazaRanduriAbsente()
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Motivată"].Value != DBNull.Value &&
                    Convert.ToBoolean(row.Cells["Motivată"].Value))
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }
        }
        private void AfiseazaAbsenteElev()
        {
            if (comboBox5.SelectedIndex != -1)
            {
                string materie = comboBox5.SelectedItem.ToString();
                bool doarNemotivate = checkBox2.Checked;

                if (doarNemotivate)
                {
                    absenteTableAdapter.FillBy_ElevMaterieNemotivate(catalogglodDataSet.Absente, ide, materie);
                }
                else
                {
                    absenteTableAdapter.FillBy_ElevMaterie(catalogglodDataSet.Absente, ide, materie);
                }

                dataGridView1.DataSource = catalogglodDataSet.Absente;

                ConfigureazaColoaneAbsente();
                ColoreazaRanduriAbsente();
            }
            else
            {
                bool doarNemotivate = checkBox2.Checked;
                if (doarNemotivate)
                {
                    absenteTableAdapter.FillBy_1(catalogglodDataSet.Absente, ide);
                }
                else
                {
                    absenteTableAdapter.FillBy_2(catalogglodDataSet.Absente, ide);
                }

                dataGridView1.DataSource = catalogglodDataSet.Absente;

                ConfigureazaColoaneAbsente();
                ColoreazaRanduriAbsente();
            }
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            AfiseazaAbsenteElev();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            AfiseazaAbsenteElev();
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ColoreazaRanduriAbsente();
        }

    }
}
