namespace AracKiralama_Sistemi
{
    partial class FormMusteriEkle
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
            lblAd = new Label();
            lblSoyad = new Label();
            lblTC = new Label();
            lblPhone = new Label();
            lblEmail = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtTC = new TextBox();
            txtPhone = new TextBox();
            txtEmail = new TextBox();
            btnKaydet = new Button();
            btnAnaSayfa = new Button();
            SuspendLayout();
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(92, 46);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(28, 20);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ad";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(92, 95);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(50, 20);
            lblSoyad.TabIndex = 1;
            lblSoyad.Text = "Soyad";
            // 
            // lblTC
            // 
            lblTC.AutoSize = true;
            lblTC.Location = new Point(92, 140);
            lblTC.Name = "lblTC";
            lblTC.Size = new Size(97, 20);
            lblTC.TabIndex = 2;
            lblTC.Text = "T.C. Kimik No";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(92, 187);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(58, 20);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Telefon";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(92, 234);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(60, 20);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "E-posta";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(195, 43);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(373, 27);
            txtFirstName.TabIndex = 5;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(195, 92);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(373, 27);
            txtLastName.TabIndex = 6;
            // 
            // txtTC
            // 
            txtTC.Location = new Point(195, 140);
            txtTC.Name = "txtTC";
            txtTC.Size = new Size(373, 27);
            txtTC.TabIndex = 7;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(195, 180);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(373, 27);
            txtPhone.TabIndex = 8;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(195, 227);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(373, 27);
            txtEmail.TabIndex = 9;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.Ivory;
            btnKaydet.Location = new Point(250, 296);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(145, 51);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnAnaSayfa
            // 
            btnAnaSayfa.BackColor = SystemColors.ButtonFace;
            btnAnaSayfa.Location = new Point(631, 356);
            btnAnaSayfa.Name = "btnAnaSayfa";
            btnAnaSayfa.Size = new Size(145, 51);
            btnAnaSayfa.TabIndex = 11;
            btnAnaSayfa.Text = "Ana Sayfaya Dön";
            btnAnaSayfa.UseVisualStyleBackColor = false;
            btnAnaSayfa.Click += btnAnaSayfa_Click;
            // 
            // FormMusteriEkle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCoral;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAnaSayfa);
            Controls.Add(btnKaydet);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtTC);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblEmail);
            Controls.Add(lblPhone);
            Controls.Add(lblTC);
            Controls.Add(lblSoyad);
            Controls.Add(lblAd);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormMusteriEkle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMusteriEkle";
            KeyPress += FormMusteriEkle_KeyPress;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAd;
        private Label lblSoyad;
        private Label lblTC;
        private Label lblPhone;
        private Label lblEmail;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtTC;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private Button btnKaydet;
        private Button btnAnaSayfa;
    }
}