namespace AracKiralama_Sistemi
{
    partial class FormAracKirala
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
            cmbMusteri = new ComboBox();
            cmbArac = new ComboBox();
            dtKiralama = new DateTimePicker();
            dtTeslim = new DateTimePicker();
            txtUcret = new TextBox();
            btnKirala = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnAnasayfa = new Button();
            SuspendLayout();
            // 
            // cmbMusteri
            // 
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(39, 55);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(250, 28);
            cmbMusteri.TabIndex = 0;
            // 
            // cmbArac
            // 
            cmbArac.FormattingEnabled = true;
            cmbArac.Location = new Point(39, 127);
            cmbArac.Name = "cmbArac";
            cmbArac.Size = new Size(250, 28);
            cmbArac.TabIndex = 1;
            // 
            // dtKiralama
            // 
            dtKiralama.Location = new Point(39, 198);
            dtKiralama.Name = "dtKiralama";
            dtKiralama.Size = new Size(250, 27);
            dtKiralama.TabIndex = 2;
            dtKiralama.ValueChanged += dtKiralama_ValueChanged;
            // 
            // dtTeslim
            // 
            dtTeslim.Location = new Point(39, 281);
            dtTeslim.Name = "dtTeslim";
            dtTeslim.Size = new Size(250, 27);
            dtTeslim.TabIndex = 3;
            dtTeslim.ValueChanged += dtTeslim_ValueChanged;
            // 
            // txtUcret
            // 
            txtUcret.Location = new Point(39, 348);
            txtUcret.Name = "txtUcret";
            txtUcret.Size = new Size(250, 27);
            txtUcret.TabIndex = 4;
            txtUcret.TextChanged += textBox1_TextChanged;
            // 
            // btnKirala
            // 
            btnKirala.BackColor = Color.LightPink;
            btnKirala.Location = new Point(540, 325);
            btnKirala.Name = "btnKirala";
            btnKirala.Size = new Size(193, 69);
            btnKirala.TabIndex = 5;
            btnKirala.Text = "Araç Kirala";
            btnKirala.UseVisualStyleBackColor = false;
            btnKirala.Click += btnKirala_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 32);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 6;
            label1.Text = "Müşteri:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 104);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 7;
            label2.Text = "Araç:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(39, 175);
            label3.Name = "label3";
            label3.Size = new Size(110, 20);
            label3.TabIndex = 8;
            label3.Text = "Kiralama Tarihi:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(39, 258);
            label4.Name = "label4";
            label4.Size = new Size(93, 20);
            label4.TabIndex = 9;
            label4.Text = "Teslim Tarihi:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(39, 325);
            label5.Name = "label5";
            label5.Size = new Size(47, 20);
            label5.TabIndex = 10;
            label5.Text = "Ücret:";
            // 
            // btnAnasayfa
            // 
            btnAnasayfa.BackColor = Color.LightPink;
            btnAnasayfa.Location = new Point(551, 32);
            btnAnasayfa.Name = "btnAnasayfa";
            btnAnasayfa.Size = new Size(193, 69);
            btnAnasayfa.TabIndex = 11;
            btnAnasayfa.Text = "Ana Sayfaya Dön";
            btnAnasayfa.UseVisualStyleBackColor = false;
            btnAnasayfa.Click += btnAnasayfa_Click;
            // 
            // FormAracKirala
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SlateGray;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAnasayfa);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnKirala);
            Controls.Add(txtUcret);
            Controls.Add(dtTeslim);
            Controls.Add(dtKiralama);
            Controls.Add(cmbArac);
            Controls.Add(cmbMusteri);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormAracKirala";
            Text = "FormAracKirala";
            Load += FormAracKirala_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbMusteri;
        private ComboBox cmbArac;
        private DateTimePicker dtKiralama;
        private DateTimePicker dtTeslim;
        private TextBox txtUcret;
        private Button btnKirala;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnAnasayfa;
    }
}