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
    public partial class frm : Form
    {
        int idn;
        public frm(int idnSelectat)
        {
            InitializeComponent();
            idn = idnSelectat;
        }

        private void frm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Materii' table. You can move, or remove it, as needed.
            this.materiiTableAdapter.Fill(this.catalogglodDataSet.Materii);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Note' table. You can move, or remove it, as needed.
            this.noteTableAdapter.Fill(this.catalogglodDataSet.Note);
            // Populează ComboBox Nota (1-10)
            comboBoxNota.Items.Clear();
            for (int i = 1; i <= 10; i++)
                comboBoxNota.Items.Add(i.ToString());

            // Populează Materii
            materiiTableAdapter.Fill(catalogglodDataSet.Materii);
            comboBoxMaterie.Items.Clear();
            foreach (DataRow row in catalogglodDataSet.Materii.Rows)
                comboBoxMaterie.Items.Add(row["Materie"].ToString());

            // Populează Profesori
            profesorTableAdapter.Fill(catalogglodDataSet.Profesor);
            comboBoxProfesor.Items.Clear();
            foreach (DataRow row in catalogglodDataSet.Profesor.Rows)
                comboBoxProfesor.Items.Add(row["Nume"].ToString());

            // Încarcă nota curentă
            noteTableAdapter.Fill(catalogglodDataSet.Note);
            DataRow[] notaRows = catalogglodDataSet.Note.Select("idn = " + idn);
            if (notaRows.Length > 0)
            {
                DataRow row = notaRows[0];
                comboBoxNota.SelectedItem = row["Nota"].ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row["datanotei"]);

                int idm = Convert.ToInt32(row["idm"]);
                DataRow[] materii = catalogglodDataSet.Materii.Select("idm = " + idm);
                if (materii.Length > 0)
                    comboBoxMaterie.SelectedItem = materii[0]["Materie"].ToString();

                int idp = Convert.ToInt32(row["idp"]);
                DataRow[] profesori = catalogglodDataSet.Profesor.Select("idp = " + idp);
                if (profesori.Length > 0)
                    comboBoxProfesor.SelectedItem = profesori[0]["Nume"].ToString();
            }
        }

        private void buttonSalveaza_Click(object sender, EventArgs e)
        {
            try
            {
                int notaNoua = Convert.ToInt32(comboBoxNota.SelectedItem);
                DateTime dataNoua = dateTimePicker1.Value;

                string materie = comboBoxMaterie.SelectedItem.ToString();
                DataRow[] randMaterie = catalogglodDataSet.Materii.Select("Materie = '" + materie.Replace("'", "''") + "'");
                if (randMaterie.Length == 0)
                {
                    MessageBox.Show("Materia nu a fost găsită.");
                    return;
                }
                int idmNou = Convert.ToInt32(randMaterie[0]["idm"]);

                string profesor = comboBoxProfesor.SelectedItem.ToString();
                DataRow[] randProf = catalogglodDataSet.Profesor.Select("Nume = '" + profesor.Replace("'", "''") + "'");
                if (randProf.Length == 0)
                {
                    MessageBox.Show("Profesorul nu a fost găsit.");
                    return;
                }
                int idpNou = Convert.ToInt32(randProf[0]["idp"]);

                // Salvare
                noteTableAdapter.UpdateQuery(notaNoua, dataNoua.ToString(), idmNou, idpNou, idn);

                MessageBox.Show("Nota a fost actualizată cu succes!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la salvare: " + ex.Message);
            }
        }
    }
}
