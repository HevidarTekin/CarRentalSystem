namespace AracKiralama_Sistemi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAracEkle = new Button();
            lblBaslık = new Label();
            btnAracListele = new Button();
            MusteriListele = new Button();
            MusteriEkle = new Button();
            btnCıkıs = new Button();
            AracKirala = new Button();
            btnAraciade = new Button();
            SuspendLayout();
            // 
            // btnAracEkle
            // 
            btnAracEkle.BackColor = SystemColors.ActiveCaption;
            btnAracEkle.Location = new Point(61, 113);
            btnAracEkle.Name = "btnAracEkle";
            btnAracEkle.Size = new Size(228, 56);
            btnAracEkle.TabIndex = 0;
            btnAracEkle.Text = "Araç Ekle";
            btnAracEkle.UseVisualStyleBackColor = false;
            btnAracEkle.Click += button1_Click;
            // 
            // lblBaslık
            // 
            lblBaslık.AutoSize = true;
            lblBaslık.BackColor = SystemColors.ActiveCaption;
            lblBaslık.Font = new Font("Segoe UI", 16F);
            lblBaslık.Location = new Point(204, 45);
            lblBaslık.Name = "lblBaslık";
            lblBaslık.Size = new Size(319, 37);
            lblBaslık.TabIndex = 1;
            lblBaslık.Text = "ARAÇ KİRALAMA SİSTEMİ";
            lblBaslık.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAracListele
            // 
            btnAracListele.BackColor = SystemColors.ActiveCaption;
            btnAracListele.Location = new Point(407, 113);
            btnAracListele.Name = "btnAracListele";
            btnAracListele.Size = new Size(228, 56);
            btnAracListele.TabIndex = 2;
            btnAracListele.Text = "Araçları Listele";
            btnAracListele.UseVisualStyleBackColor = false;
            btnAracListele.Click += btnAracListele_Click;
            // 
            // MusteriListele
            // 
            MusteriListele.BackColor = SystemColors.ActiveCaption;
            MusteriListele.Location = new Point(407, 187);
            MusteriListele.Name = "MusteriListele";
            MusteriListele.Size = new Size(228, 53);
            MusteriListele.TabIndex = 5;
            MusteriListele.Text = "Müşteri Listele";
            MusteriListele.UseVisualStyleBackColor = false;
            MusteriListele.Click += MusteriListele_Click;
            // 
            // MusteriEkle
            // 
            MusteriEkle.BackColor = SystemColors.ActiveCaption;
            MusteriEkle.Location = new Point(61, 187);
            MusteriEkle.Name = "MusteriEkle";
            MusteriEkle.Size = new Size(228, 56);
            MusteriEkle.TabIndex = 6;
            MusteriEkle.Text = "Müşteri Ekle";
            MusteriEkle.UseVisualStyleBackColor = false;
            MusteriEkle.Click += MusteriEkle_Click;
            // 
            // btnCıkıs
            // 
            btnCıkıs.BackColor = SystemColors.ActiveCaption;
            btnCıkıs.Location = new Point(263, 359);
            btnCıkıs.Name = "btnCıkıs";
            btnCıkıs.Size = new Size(228, 56);
            btnCıkıs.TabIndex = 7;
            btnCıkıs.Text = "Çıkış";
            btnCıkıs.UseVisualStyleBackColor = false;
            btnCıkıs.Click += btnCıkıs_Click;
            // 
            // AracKirala
            // 
            AracKirala.BackColor = SystemColors.ActiveCaption;
            AracKirala.Location = new Point(61, 259);
            AracKirala.Name = "AracKirala";
            AracKirala.Size = new Size(228, 54);
            AracKirala.TabIndex = 3;
            AracKirala.Text = "Araç Kirala";
            AracKirala.UseVisualStyleBackColor = false;
            AracKirala.Click += AracKirala_Click;
            // 
            // btnAraciade
            // 
            btnAraciade.BackColor = SystemColors.ActiveCaption;
            btnAraciade.Location = new Point(407, 259);
            btnAraciade.Name = "btnAraciade";
            btnAraciade.Size = new Size(228, 54);
            btnAraciade.TabIndex = 8;
            btnAraciade.Text = "Araç İade";
            btnAraciade.UseVisualStyleBackColor = false;
            btnAraciade.Click += btnAraciade_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(775, 500);
            Controls.Add(btnAraciade);
            Controls.Add(btnCıkıs);
            Controls.Add(MusteriEkle);
            Controls.Add(MusteriListele);
            Controls.Add(AracKirala);
            Controls.Add(btnAracListele);
            Controls.Add(lblBaslık);
            Controls.Add(btnAracEkle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAracEkle;
        private Label lblBaslık;
        private Button btnAracListele;
        private Button button2;
        private Button button3;
        private Button MusteriListele;
        private Button MusteriEkle;
        private Button btnCıkıs;
        private Button AracKirala;
        private Button btnAraciade;
    }
}
