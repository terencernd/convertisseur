namespace WinFormsApp1
{
    partial class Form1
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
            btnDistance = new Button();
            btnMasse = new Button();
            btnTemperature = new Button();
            btnDevise = new Button();
            lblTitre = new Label();
            SuspendLayout();
            // 
            // btnDistance
            // 
            btnDistance.Location = new Point(40, 64);
            btnDistance.Name = "btnDistance";
            btnDistance.Size = new Size(200, 40);
            btnDistance.TabIndex = 0;
            btnDistance.Text = "Distance";
            btnDistance.UseVisualStyleBackColor = true;
            btnDistance.Click += btnDistance_Click;
            // 
            // btnMasse
            // 
            btnMasse.Location = new Point(40, 110);
            btnMasse.Name = "btnMasse";
            btnMasse.Size = new Size(200, 40);
            btnMasse.TabIndex = 1;
            btnMasse.Text = "Masse";
            btnMasse.UseVisualStyleBackColor = true;
            btnMasse.Click += btnMasse_Click;
            // 
            // btnTemperature
            // 
            btnTemperature.Location = new Point(40, 160);
            btnTemperature.Name = "btnTemperature";
            btnTemperature.Size = new Size(200, 40);
            btnTemperature.TabIndex = 2;
            btnTemperature.Text = "Température";
            btnTemperature.UseVisualStyleBackColor = true;
            btnTemperature.Click += btnTemperature_Click;
            // 
            // btnDevise
            // 
            btnDevise.Location = new Point(40, 210);
            btnDevise.Name = "btnDevise";
            btnDevise.Size = new Size(200, 40);
            btnDevise.TabIndex = 3;
            btnDevise.Text = "Devise";
            btnDevise.UseVisualStyleBackColor = true;
            btnDevise.Click += btnDevise_Click;
            // 
            // lblTitre
            // 
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitre.Location = new Point(30, 10);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(220, 30);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Convertisseur Multiple";
            lblTitre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            ClientSize = new Size(284, 281);
            Controls.Add(lblTitre);
            Controls.Add(btnDevise);
            Controls.Add(btnTemperature);
            Controls.Add(btnMasse);
            Controls.Add(btnDistance);
            Name = "Form1";
            Text = "Menu";
            ResumeLayout(false);

        }

        private System.Windows.Forms.Button btnDistance;
        private System.Windows.Forms.Button btnMasse;
        private System.Windows.Forms.Button btnTemperature;
        private System.Windows.Forms.Button btnDevise;
        private System.Windows.Forms.Label lblTitre;
    }
}
