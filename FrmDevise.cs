using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FrmDevise : Form
    {
        public FrmDevise()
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

            double taux = 1.1;

            if (cmbChoix.SelectedIndex == 0)
            {
                double res = valeur * taux;
                lblResultat.Text = $"{valeur} EUR = {res} USD";
            }
            else if (cmbChoix.SelectedIndex == 1)
            {
                double res = valeur / taux;
                lblResultat.Text = $"{valeur} USD = {res} EUR";
            }
        }
    }
}
