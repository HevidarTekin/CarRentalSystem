namespace AracKiralama_Sistemi
{
    partial class FormMusteriListele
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
            btnYenile = new Button();
            btnAnasayfa = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(-16, 1);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1166, 254);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnYenile
            // 
            btnYenile.BackColor = SystemColors.ActiveCaption;
            btnYenile.Location = new Point(337, 299);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(172, 62);
            btnYenile.TabIndex = 1;
            btnYenile.Text = "Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // btnAnasayfa
            // 
            btnAnasayfa.BackColor = SystemColors.ActiveCaption;
            btnAnasayfa.Location = new Point(674, 299);
            btnAnasayfa.Name = "btnAnasayfa";
            btnAnasayfa.Size = new Size(172, 62);
            btnAnasayfa.TabIndex = 2;
            btnAnasayfa.Text = "Ana Sayfaya Dön";
            btnAnasayfa.UseVisualStyleBackColor = false;
            btnAnasayfa.Click += btnAnasayfa_Click;
            // 
            // FormMusteriListele
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1149, 450);
            Controls.Add(btnAnasayfa);
            Controls.Add(btnYenile);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormMusteriListele";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMusteriListele";
            Load += FormMusteriListele_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnYenile;
        private Button btnAnasayfa;
    }
}