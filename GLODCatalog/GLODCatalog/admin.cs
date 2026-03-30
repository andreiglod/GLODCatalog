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
    public partial class admin : Form
    {
        public admin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            addelev addelev = new addelev();
            addelev.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {  
            addprof addprof = new addprof();
            addprof.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            modelev modelev = new modelev();
            modelev.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            modprof modprof = new modprof();
            modprof.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            showall showall = new showall();
            showall.Show();
            this.Hide();
        }

        private void admin_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'catalogglodDataSet.Profesor' table. You can move, or remove it, as needed.
            this.profesorTableAdapter.Fill(this.catalogglodDataSet.Profesor);
            // TODO: This line of code loads data into the 'catalogglodDataSet.Elev' table. You can move, or remove it, as needed.
            this.elevTableAdapter.Fill(this.catalogglodDataSet.Elev);

        }

        private void button6_Click(object sender, EventArgs e)
        {
            deleteelev deleteelev = new deleteelev();
            deleteelev.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            deleteprof deleteprof = new deleteprof();
            deleteprof.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            modnota modnota = new modnota();
            modnota.Show();
            this.Hide();
        }

        private void delogareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }
    }
}
