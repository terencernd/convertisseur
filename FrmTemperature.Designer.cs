namespace WinFormsApp1
{
    partial class FrmTemperature
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblChoix = new System.Windows.Forms.Label();
            this.cmbChoix = new System.Windows.Forms.ComboBox();
            this.lblValeur = new System.Windows.Forms.Label();
            this.txtValeur = new System.Windows.Forms.TextBox();
            this.btnConvertir = new System.Windows.Forms.Button();
            this.lblResultat = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblChoix
            // 
            this.lblChoix.Text = "Type de conversion :";
            this.lblChoix.Location = new System.Drawing.Point(20, 10);
            this.lblChoix.Size = new System.Drawing.Size(200, 20);
            // 
            // cmbChoix
            // 
            this.cmbChoix.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChoix.Items.AddRange(new object[] {
            "Celsius → Fahrenheit",
            "Fahrenheit → Celsius"});
            this.cmbChoix.Location = new System.Drawing.Point(20, 35);
            this.cmbChoix.Size = new System.Drawing.Size(200, 23);
            // 
            // lblValeur
            // 
            this.lblValeur.Text = "Valeur à convertir :";
            this.lblValeur.Location = new System.Drawing.Point(20, 70);
            this.lblValeur.Size = new System.Drawing.Size(200, 20);
            // 
            // txtValeur
            // 
            this.txtValeur.Location = new System.Drawing.Point(20, 95);
            this.txtValeur.Size = new System.Drawing.Size(200, 23);
            // 
            // btnConvertir
            // 
            this.btnConvertir.Text = "Convertir";
            this.btnConvertir.Location = new System.Drawing.Point(20, 130);
            this.btnConvertir.Size = new System.Drawing.Size(200, 30);
            this.btnConvertir.Click += new System.EventHandler(this.btnConvertir_Click);
            // 
            // lblResultat
            // 
            this.lblResultat.Text = "Résultat :";
            this.lblResultat.Location = new System.Drawing.Point(20, 170);
            this.lblResultat.Size = new System.Drawing.Size(220, 40);
            // 
            // FrmTemperature
            // 
            this.ClientSize = new System.Drawing.Size(260, 230);
            this.Controls.Add(this.lblChoix);
            this.Controls.Add(this.cmbChoix);
            this.Controls.Add(this.lblValeur);
            this.Controls.Add(this.txtValeur);
            this.Controls.Add(this.btnConvertir);
            this.Controls.Add(this.lblResultat);
            this.Text = "Température";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblChoix;
        private System.Windows.Forms.ComboBox cmbChoix;
        private System.Windows.Forms.Label lblValeur;
        private System.Windows.Forms.TextBox txtValeur;
        private System.Windows.Forms.Button btnConvertir;
        private System.Windows.Forms.Label lblResultat;
    }
}
