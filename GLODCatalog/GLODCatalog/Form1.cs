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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loginelev loginelev = new loginelev();
            loginelev.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loginprofesor loginprofesor = new loginprofesor();
            loginprofesor.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            loginadmin loginadmin = new loginadmin();
            loginadmin.Show();
            this.Hide();
        }

        private void închidereAplicațieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult rezultat = MessageBox.Show(
        "Ești sigur că vrei să închizi aplicația?",
        "Confirmare ieșire",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (rezultat == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
