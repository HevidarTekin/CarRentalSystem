namespace AracKiralama_Sistemi
{
    partial class FormAraciade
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
            btniade = new Button();
            btnKapat = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cmbMusteri = new ComboBox();
            dtpIadeTarihi = new DateTimePicker();
            txtAracPlaka = new TextBox();
            SuspendLayout();
            // 
            // btniade
            // 
            btniade.BackColor = SystemColors.ActiveCaption;
            btniade.Location = new Point(168, 362);
            btniade.Name = "btniade";
            btniade.Size = new Size(215, 51);
            btniade.TabIndex = 2;
            btniade.Text = "Aracı İade Et";
            btniade.UseVisualStyleBackColor = false;
            btniade.Click += btniade_Click;
            // 
            // btnKapat
            // 
            btnKapat.BackColor = SystemColors.ActiveCaption;
            btnKapat.Location = new Point(554, 349);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(215, 51);
            btnKapat.TabIndex = 3;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = false;
            btnKapat.Click += btnKapat_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(63, 172);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 4;
            label1.Text = "Aracın Plakası:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 106);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 7;
            label2.Text = "Müşteri Seçin:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(86, 231);
            label3.Name = "label3";
            label3.Size = new Size(80, 20);
            label3.TabIndex = 8;
            label3.Text = "İade Tarihi:";
            // 
            // cmbMusteri
            // 
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(198, 98);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(494, 28);
            cmbMusteri.TabIndex = 9;
            cmbMusteri.SelectedIndexChanged += cmbMusteri_SelectedIndexChanged;
            // 
            // dtpIadeTarihi
            // 
            dtpIadeTarihi.Location = new Point(198, 231);
            dtpIadeTarihi.Name = "dtpIadeTarihi";
            dtpIadeTarihi.Size = new Size(494, 27);
            dtpIadeTarihi.TabIndex = 10;
            // 
            // txtAracPlaka
            // 
            txtAracPlaka.Location = new Point(198, 165);
            txtAracPlaka.Name = "txtAracPlaka";
            txtAracPlaka.Size = new Size(494, 27);
            txtAracPlaka.TabIndex = 11;
            // 
            // FormAraciade
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(949, 597);
            Controls.Add(txtAracPlaka);
            Controls.Add(dtpIadeTarihi);
            Controls.Add(cmbMusteri);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnKapat);
            Controls.Add(btniade);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormAraciade";
            Text = "FormAraciade";
            Load += FormAraciade_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btniade;
        private Button btnKapat;
        private Label label1;
        private ComboBox cmbKiralananAraclar;
        private Label label2;
        private Label label3;
        private ComboBox cmbMusteri;
        private DateTimePicker dtpIadeTarihi;
        private TextBox txtAracPlaka;
    }
}