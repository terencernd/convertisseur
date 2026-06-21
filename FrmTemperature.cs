using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FrmTemperature : Form
    {
        public FrmTemperature()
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
                double res = (valeur * 9.0 / 5.0) + 32.0;
                lblResultat.Text = $"{valeur} °C = {res} °F";
            }
            else if (cmbChoix.SelectedIndex == 1)
            {
                double res = (valeur - 32.0) * 5.0 / 9.0;
                lblResultat.Text = $"{valeur} °F = {res} °C";
            }
        }
    }
}
