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
    public partial class profesor : Form
    {
        private int idcSelectat;
        private int idmSelectat;
        private int idcSelectat1;
        private int idmSelectat1;

        private int idp;
        private string pop;

        public profesor(int idpp)
        {
            InitializeComponent();
            idp = idpp;
        }
        public class ClasaMaterieItem
        {
            public int idc { get; set; }
            public int idm { get; set; }
            public string Afisaj { get; set; }

            public override string ToString()
            {
                return Afisaj;
            }
        }
        private void profesor_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Absente' table. You can move, or remove it, as needed.
            this.absenteTableAdapter.Fill(this.catalogglodDataSet.Absente);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Absente' table. You can move, or remove it, as needed.
            this.absenteTableAdapter.Fill(this.catalogglodDataSet.Absente);
            // TODO: This line of code loads data into the 'catalogglodDataSet1.Elev' table. You can move, or remove it, as needed.
            this.elevTableAdapter.Fill(this.catalogglodDataSet1.Elev);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Note' table. You can move, or remove it, as needed.
            this.noteTableAdapter.Fill(this.catalogglodDataSet.Note);
            // TODO: This line of code loads data into the 'catalogglodDataSet.clase' table. You can move, or remove it, as needed.
            this.claseTableAdapter.Fill(this.catalogglodDataSet.clase);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Materii' table. You can move, or remove it, as needed.
            this.materiiTableAdapter.Fill(this.catalogglodDataSet.Materii);
            // TODO: This line of code loads data into the 'catalogglodDataSet.ProfMat' table. You can move, or remove it, as needed.
            this.profMatTableAdapter.Fill(this.catalogglodDataSet.ProfMat);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profclas' table. You can move, or remove it, as needed.
            this.profclasTableAdapter.Fill(this.catalogglodDataSet.Profclas);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
            catalogglodDataSet.EnforceConstraints = false;

        }

        private void delogareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }

        private void tabControl1_Enter(object sender, EventArgs e)
        {
            profesorTableAdapter.FillBy_selectare(catalogglodDataSet.Profesor, idp);
            DataTable dt = catalogglodDataSet.Profesor;
            label1.Text = "Bun Venit " + dt.Rows[0]["Nume"].ToString();
            label2.Text = "Specializarea: " + dt.Rows[0]["Specializare"].ToString();
            DateTime data = (DateTime)dt.Rows[0]["DataNasterii"];
            label3.Text = "Data Nașterii: " + data.ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("ro-RO"));
            label4.Text = "Vârsta: " + dt.Rows[0]["Varsta"].ToString();
            label5.Text = "Sexul: " + dt.Rows[0]["Sex"].ToString();
            label6.Text = "Adresa: " + dt.Rows[0]["Adresa"].ToString();
            label7.Text = "Nr. de telefon: " + dt.Rows[0]["Telefon"].ToString();
            label8.Text = "Emailul: " + dt.Rows[0]["Email"].ToString();
            label9.Text = "La ce clase predați și ce materii";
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
            string prof = dt.Rows[0]["Nume"].ToString();
            pop = dt.Rows[0]["Nume"].ToString();
            listBox1.Items.Clear();
            profesorTableAdapter.FillBy_profesorcuclasasimateria(catalogglodDataSet.Profesor, prof);
            foreach (DataRow row in dt.Rows)
            {
                listBox1.Items.Add(row["clasa"].ToString() + " - " + row["Materie"].ToString());
            }


        }

        private void tabPage2_Enter(object sender, EventArgs e)
        {
            dataGridView2.DataSource = null;
            dataGridView2.Columns.Clear();
            noteTableAdapter.FillBy_ClaseMateriiProfesor(catalogglodDataSet.Note, idp);
            DataTable dq = catalogglodDataSet.Note;
            comboBox1.Items.Clear();

            foreach (DataRow row in dq.Rows)
            {
                var item = new ClasaMaterieItem
                {
                    idc = Convert.ToInt32(row["idc"]),
                    idm = Convert.ToInt32(row["idm"]),
                    Afisaj = row["clasa"].ToString() + " - " + row["Materie"].ToString()
                };

                comboBox1.Items.Add(item);
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            var selected = comboBox1.SelectedItem as ClasaMaterieItem;
            if (selected != null)
            {
                int idc = selected.idc;
                int idm = selected.idm;

                this.idmSelectat1 = idm;
                this.idcSelectat1 = idc;

                // Umplem datasetul cu notele relevante
                noteTableAdapter.FillBy_AfisareNote(catalogglodDataSet.Note, idp, idm, idc);

                // Setare DataGridView
                dataGridView2.AutoGenerateColumns = false;
                dataGridView2.Columns.Clear();

                dataGridView2.Columns.Add("Elev", "Elev");
                dataGridView2.Columns["Elev"].DataPropertyName = "Nume";

                dataGridView2.Columns.Add("Materie", "Materie");
                dataGridView2.Columns["Materie"].DataPropertyName = "Materie";

                dataGridView2.Columns.Add("Nota", "Notă");
                dataGridView2.Columns["Nota"].DataPropertyName = "Nota";

                dataGridView2.Columns.Add("DataNotei", "Data");
                dataGridView2.Columns["DataNotei"].DataPropertyName = "datanotei";

                dataGridView2.DataSource = catalogglodDataSet.Note;
            }
        }
        private void tabPage3_Enter(object sender, EventArgs e)
        {
            noteTableAdapter.FillBy_ClaseMateriiProfesor(catalogglodDataSet.Note, idp);
            DataTable dq = catalogglodDataSet.Note;
            comboBox2.Items.Clear();

            foreach (DataRow row in dq.Rows)
            {
                var item = new ClasaMaterieItem
                {
                    idc = Convert.ToInt32(row["idc"]),
                    idm = Convert.ToInt32(row["idm"]),
                    Afisaj = row["clasa"].ToString() + " - " + row["Materie"].ToString()
                };

                comboBox2.Items.Add(item);
            }
            comboBox4.Items.Clear();
            for (int i = 1; i <= 10; i++)
            {
                comboBox4.Items.Add(i.ToString());
            }
            comboBox4.SelectedIndex = -1; // nimic selectat inițial
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox3.SelectedValue == null)
            {
                MessageBox.Show("Selectează un elev.");
                return;
            }

            int ide = Convert.ToInt32(comboBox3.SelectedValue);

            if (comboBox4.SelectedItem == null)
            {
                MessageBox.Show("Selectează o notă.");
                return;
            }

            int nota = Convert.ToInt32(comboBox4.SelectedItem);


            DateTime data = dateTimePicker1.Value;

            var selected = comboBox2.SelectedItem as ClasaMaterieItem;
            if (selected == null)
            {
                MessageBox.Show("Selectează o clasă și materie.");
                return;
            }

            int idm = selected.idm;
            int idc = selected.idc;
            int maxidn = 0;
            maxidn = int.Parse(noteTableAdapter.maxid().ToString());
            maxidn++;

            noteTableAdapter.InsertQuery(maxidn, ide, idm, idp, nota, data.ToString());

            MessageBox.Show("Notă adăugată cu succes!");
        }



        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = comboBox2.SelectedItem as ClasaMaterieItem;
            if (selected != null)
            {
                int idc = selected.idc;
                int idm = selected.idm;

                // Salvăm opțional valorile globale dacă le folosești mai departe
                this.idcSelectat = idc;
                this.idmSelectat = idm;

                // Populează comboBox3 cu elevii din clasa aleasă
                elevTableAdapter.FillBy_Clasa(catalogglodDataSet.Elev, idc);

                comboBox3.DataSource = catalogglodDataSet.Elev;
                comboBox3.DisplayMember = "Nume";
                comboBox3.ValueMember = "ide";
                comboBox3.SelectedIndex = -1; // Nimic selectat inițial
            }
        }

        private void tabPage4_Enter(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            absenteTableAdapter.FillBy_profmaterie(catalogglodDataSet.Absente, idp);
            DataTable dq = catalogglodDataSet.Absente;
            comboBox5.Items.Clear();

            foreach (DataRow row in dq.Rows)
            {
                var item = new ClasaMaterieItem
                {
                    idc = Convert.ToInt32(row["idc"]),
                    idm = Convert.ToInt32(row["idm"]),
                    Afisaj = row["clasa"].ToString() + " - " + row["Materie"].ToString()
                };

                comboBox5.Items.Add(item);
            }
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = comboBox5.SelectedItem as ClasaMaterieItem;
            if (selected != null)
            {
                int idc = selected.idc;
                int idm = selected.idm;
                this.idcSelectat = selected.idc;
                this.idmSelectat = selected.idm;


                absenteTableAdapter.FillBy_clasamaterie(catalogglodDataSet.Absente, idc, idm, idp);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.Columns.Clear();

                dataGridView1.Columns.Add("Elev", "Elev");
                dataGridView1.Columns["Elev"].DataPropertyName = "Elev";

                dataGridView1.Columns.Add("data", "Data");
                dataGridView1.Columns["data"].DataPropertyName = "data";

                dataGridView1.Columns.Add("ora", "Ora");
                dataGridView1.Columns["ora"].DataPropertyName = "ora";

                dataGridView1.Columns.Add("motivata", "Motivată");
                dataGridView1.Columns["motivata"].DataPropertyName = "motivata";

                dataGridView1.Columns.Add("observatii", "Observații");
                dataGridView1.Columns["observatii"].DataPropertyName = "observatii";

                dataGridView1.Columns.Add("ida", "ID");
                dataGridView1.Columns["ida"].DataPropertyName = "ida";
                dataGridView1.Columns["ida"].Visible = false;

                dataGridView1.DataSource = catalogglodDataSet.Absente;
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["motivata"].Value != DBNull.Value &&
                    Convert.ToBoolean(row.Cells["motivata"].Value))
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }

        }

        private void tabPage5_Enter(object sender, EventArgs e)
        {
            absenteTableAdapter.FillBy_profmaterie(catalogglodDataSet.Absente, idp);
            DataTable dq = catalogglodDataSet.Absente;
            comboBox6.Items.Clear();

            foreach (DataRow row in dq.Rows)
            {
                var item = new ClasaMaterieItem
                {
                    idc = Convert.ToInt32(row["idc"]),
                    idm = Convert.ToInt32(row["idm"]),
                    Afisaj = row["clasa"].ToString() + " - " + row["Materie"].ToString()
                };

                comboBox6.Items.Add(item);
            }

            comboBox8.Items.Clear();

            string[] ore = { "08:00", "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00"};

            foreach (string ora in ore)
            {
                comboBox8.Items.Add(ora);
            }
            comboBox8.SelectedIndex = -1;
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = comboBox6.SelectedItem as ClasaMaterieItem;
            if (selected != null)
            {
                int idc = selected.idc;
                int idm = selected.idm;

                // Salvăm opțional valorile globale dacă le folosești mai departe
                this.idcSelectat1 = idc;
                this.idmSelectat1 = idm;

                // Populează comboBox3 cu elevii din clasa aleasă
                elevTableAdapter.FillBy_Clasa(catalogglodDataSet.Elev, idc);

                comboBox7.DataSource = catalogglodDataSet.Elev;
                comboBox7.DisplayMember = "Nume";
                comboBox7.ValueMember = "ide";
                comboBox7.SelectedIndex = -1; // Nimic selectat inițial
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox7.SelectedValue == null)
            {
                MessageBox.Show("Selectează un elev.");
                return;
            }

            int ide = Convert.ToInt32(comboBox7.SelectedValue);

            if (comboBox8.SelectedItem == null)
            {
                MessageBox.Show("Selectează o oră.");
                return;
            }
            string ora = comboBox8.SelectedItem.ToString();


            DateTime data1 = dateTimePicker2.Value;

            var selected = comboBox6.SelectedItem as ClasaMaterieItem;
            if (selected == null)
            {
                MessageBox.Show("Selectează o clasă și materie.");
                return;
            }
            string ss = "";

            if (textBox1.Text != null)
            {
                ss = textBox1.Text;
            }
            else
            {
                ss = "";
            }


            int idm = selected.idm;
            int idc = selected.idc;

            int maxida = 0;
            maxida = int.Parse(absenteTableAdapter.maxida().ToString());
            maxida++;

            absenteTableAdapter.InsertQuery(maxida, ide, idm, idp, data1.ToString(), ora, false, ss);

            MessageBox.Show("Absență adăugată cu succes!");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage3;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage4;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage5;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selectează o absență din listă.");
                return;
            }

            object cellValue = dataGridView1.SelectedRows[0].Cells["ida"].Value;

            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("ID-ul absenței este invalid.");
                return;
            }

            int ida = Convert.ToInt32(cellValue);

            // apelul metodei de actualizare
            absenteTableAdapter.UpdateMotivata(ida);

            MessageBox.Show("Absența a fost motivată.");

            // reîncarcă lista
            var selected = comboBox5.SelectedItem as ClasaMaterieItem;
            if (selected != null)
            {
                absenteTableAdapter.FillBy_clasamaterie(
                    catalogglodDataSet.Absente, selected.idc, selected.idm, idp);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                string elev = row.Cells["Elev"].Value != null ? row.Cells["Elev"].Value.ToString() : "N/A";

                string data = row.Cells["data"].Value != DBNull.Value
                    ? Convert.ToDateTime(row.Cells["data"].Value).ToShortDateString()
                    : "Fără dată";

                string ora = row.Cells["ora"].Value != null ? row.Cells["ora"].Value.ToString() : "-";

                string motivata = row.Cells["motivata"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["motivata"].Value)
                    ? "✔️ motivată"
                    : "❌ nemotivată";

                label24.Text = "Elev: " + elev + " | Data: " + data + " | Ora: " + ora + " | " + motivata;
            }
            else
            {
                label24.Text = "Nicio absență selectată.";
            }
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["motivata"].Value != DBNull.Value &&
                    Convert.ToBoolean(row.Cells["motivata"].Value))
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            var selected = comboBox5.SelectedItem as ClasaMaterieItem;
            if (selected == null) return;

            if (checkBox1.Checked)
            {
                absenteTableAdapter.FillBy_clasamaterie_nemotivate(
                    catalogglodDataSet.Absente, selected.idc, selected.idm, idp);
            }
            else
            {
                absenteTableAdapter.FillBy_clasamaterie(
                    catalogglodDataSet.Absente, selected.idc, selected.idm, idp);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            claseTableAdapter.Fill(catalogglodDataSet.clase);
            materiiTableAdapter.Fill(catalogglodDataSet.Materii);

            string clasa = (claseTableAdapter.ScalarQuery_cautare(idcSelectat).ToString());
            string materie = (materiiTableAdapter.ScalarQuery_cautare(idmSelectat).ToString());


            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
            saveFileDialog.Title = "Salvează absențele ca fișier CSV";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                {
                    // Antet CSV
                    sw.WriteLine("Elev,Clasa,Materie,Data,Ora,Motivată,Observații");

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string elev = row.Cells["Elev"].Value != null ? row.Cells["Elev"].Value.ToString() : "";
                            string data = row.Cells["data"].Value != null ? Convert.ToDateTime(row.Cells["data"].Value).ToString("dd.MM.yyyy") : "";
                            string ora = row.Cells["ora"].Value != null ? row.Cells["ora"].Value.ToString() : "";
                            string motivata = "";
                            if (row.Cells["motivata"].Value != null && row.Cells["motivata"].Value != DBNull.Value)
                            {
                                bool isMotivata = Convert.ToBoolean(row.Cells["motivata"].Value);
                                motivata = isMotivata ? "Da" : "Nu";
                            }
                            string observatii = row.Cells["observatii"].Value != null ? row.Cells["observatii"].Value.ToString() : "";
                            sw.WriteLine(elev + "," + clasa + "," + materie + "," + data + "," + ora + "," + motivata + "," + observatii);

                        }
                    }
                }

                MessageBox.Show("Export realizat cu succes!", "CSV salvat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            claseTableAdapter.Fill(catalogglodDataSet.clase);
            materiiTableAdapter.Fill(catalogglodDataSet.Materii);

            string clasa = (claseTableAdapter.ScalarQuery_cautare(idcSelectat1).ToString());
            string materie = (materiiTableAdapter.ScalarQuery_cautare(idmSelectat1).ToString());

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
            saveFileDialog.Title = "Salvează notele ca fișier CSV";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                {
                    // Antetul CSV
                    sw.WriteLine("Elev,Clasa,Materie,Notă,Data");

                    // Iterăm prin rândurile din DataGridView (cu note)
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string elev = row.Cells["Elev"].Value != null ? row.Cells["Elev"].Value.ToString() : "";
                            string nota = row.Cells["Nota"].Value != null ? row.Cells["Nota"].Value.ToString() : "";
                            string data = row.Cells["datanotei"].Value != null && row.Cells["datanotei"].Value != DBNull.Value
                                          ? Convert.ToDateTime(row.Cells["datanotei"].Value).ToString("dd.MM.yyyy")
                                          : "";

                            // Scriem linia în CSV
                            sw.WriteLine(elev + "," + clasa + "," + materie + "," + nota + "," + data);
                        }
                    }
                }

                MessageBox.Show("Exportul notelor a fost realizat cu succes!", "CSV salvat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}