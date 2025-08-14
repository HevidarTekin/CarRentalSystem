namespace AracKiralama_Sistemi
{
    partial class FormAracListele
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
            dataGridView1 = new DataGridView();
            btnAnaSayfayaDon = new Button();
            btngGuncelle = new Button();
            btnSil = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(-17, -7);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1336, 368);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnAnaSayfayaDon
            // 
            btnAnaSayfayaDon.BackColor = SystemColors.ActiveCaption;
            btnAnaSayfayaDon.Location = new Point(1145, 381);
            btnAnaSayfayaDon.Name = "btnAnaSayfayaDon";
            btnAnaSayfayaDon.Size = new Size(174, 47);
            btnAnaSayfayaDon.TabIndex = 1;
            btnAnaSayfayaDon.Text = "Ana Sayfaya Dön";
            btnAnaSayfayaDon.UseVisualStyleBackColor = false;
            btnAnaSayfayaDon.Click += btnKapat_Click;
            // 
            // btngGuncelle
            // 
            btngGuncelle.BackColor = SystemColors.ActiveCaption;
            btngGuncelle.Location = new Point(53, 381);
            btngGuncelle.Name = "btngGuncelle";
            btngGuncelle.Size = new Size(174, 47);
            btngGuncelle.TabIndex = 2;
            btngGuncelle.Text = "Güncelle";
            btngGuncelle.UseVisualStyleBackColor = false;
            btngGuncelle.Click += btngGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = SystemColors.ActiveCaption;
            btnSil.Location = new Point(606, 390);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(174, 47);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // FormAracListele
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1324, 577);
            Controls.Add(btnSil);
            Controls.Add(btngGuncelle);
            Controls.Add(btnAnaSayfayaDon);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormAracListele";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormAracListele";
            Load += FormAracListele_Load;
            Click += FormAracListele_Click;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnAnaSayfayaDon;
        private Button btngGuncelle;
        private Button btnSil;
    }
}