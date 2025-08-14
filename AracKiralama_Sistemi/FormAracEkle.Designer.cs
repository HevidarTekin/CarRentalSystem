namespace AracKiralama_Sistemi
{
    partial class FormAracEkle
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnEkle = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtMarka = new TextBox();
            txtModel = new TextBox();
            txtPlaka = new TextBox();
            txtUcret = new TextBox();
            label5 = new Label();
            cmbDurum = new ComboBox();
            AnaSayfayadon = new Button();
            SuspendLayout();
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(271, 290);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(194, 51);
            btnEkle.TabIndex = 0;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 42);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 1;
            label1.Text = "Marka";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 91);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 2;
            label2.Text = "Model";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 135);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 3;
            label3.Text = "Plaka";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(69, 181);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 4;
            label4.Text = "Günlük Ücret";
            // 
            // txtMarka
            // 
            txtMarka.Location = new Point(168, 42);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(387, 27);
            txtMarka.TabIndex = 5;
            txtMarka.TextChanged += txtMarka_TextChanged;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(168, 84);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(387, 27);
            txtModel.TabIndex = 6;
            txtModel.TextChanged += txtModel_TextChanged;
            // 
            // txtPlaka
            // 
            txtPlaka.Location = new Point(168, 135);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(387, 27);
            txtPlaka.TabIndex = 7;
            txtPlaka.TextChanged += txtPlaka_TextChanged;
            // 
            // txtUcret
            // 
            txtUcret.Location = new Point(168, 181);
            txtUcret.Name = "txtUcret";
            txtUcret.Size = new Size(387, 27);
            txtUcret.TabIndex = 8;
            txtUcret.TextChanged += txtUcret_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(70, 233);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 9;
            label5.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(168, 225);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(387, 28);
            cmbDurum.TabIndex = 10;
            cmbDurum.SelectedIndexChanged += cmbDurum_SelectedIndexChanged;
            // 
            // AnaSayfayadon
            // 
            AnaSayfayadon.Location = new Point(614, 368);
            AnaSayfayadon.Name = "AnaSayfayadon";
            AnaSayfayadon.Size = new Size(161, 51);
            AnaSayfayadon.TabIndex = 11;
            AnaSayfayadon.Text = "Ana Sayfaya Dön";
            AnaSayfayadon.UseVisualStyleBackColor = true;
            AnaSayfayadon.Click += AnaSayfayadon_Click;
            // 
            // FormAracEkle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Pink;
            ClientSize = new Size(800, 450);
            Controls.Add(AnaSayfayadon);
            Controls.Add(cmbDurum);
            Controls.Add(label5);
            Controls.Add(txtUcret);
            Controls.Add(txtPlaka);
            Controls.Add(txtModel);
            Controls.Add(txtMarka);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnEkle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormAracEkle";
            Text = "FormAracEkle";
            Load += FormAracEkle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEkle;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtMarka;
        private TextBox txtModel;
        private TextBox txtPlaka;
        private TextBox txtUcret;
        private Label label5;
        private ComboBox cmbDurum;
        private Button AnaSayfayadon;
    }
}