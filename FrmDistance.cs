using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FrmDistance : Form
    {
        public FrmDistance()
        {
            InitializeComponent();
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            double valeur;
            if (!double.TryParse(txtValeur.Text, out valeur))
            {
                lblResultat.Text = "Valeur invalide";
                return;
            }

            if (cmbChoix.SelectedIndex == 0)
            {
                double res = valeur / 1000.0;
                lblResultat.Text = $"{valeur} m = {res} km";
            }
            else if (cmbChoix.SelectedIndex == 1)
            {
                double res = valeur * 1000.0;
                lblResultat.Text = $"{valeur} km = {res} m";
            }
        }
    }
}
