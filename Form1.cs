using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDistance_Click(object sender, EventArgs e)
        {
            new FrmDistance().ShowDialog();
        }

        private void btnMasse_Click(object sender, EventArgs e)
        {
            new FrmMasse().ShowDialog();
        }

        private void btnTemperature_Click(object sender, EventArgs e)
        {
            new FrmTemperature().ShowDialog();
        }

        private void btnDevise_Click(object sender, EventArgs e)
        {
            new FrmDevise().ShowDialog();
        }
    }
}
