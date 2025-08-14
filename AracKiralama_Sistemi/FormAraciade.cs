namespace AracKiralama_Sistemi
{
    public partial class FormAraciade : Form
    {
        SqlBaglanti bgl = new SqlBaglanti();

        public FormAraciade()
        {
            InitializeComponent();
        }
        private void FormAraciade_Load(object sender, EventArgs e)
        {
            KiradaOlanAraclariGetir();
        }

        private void KiradaOlanAraclariGetir()
        {
            //cmbKiralananAraclar.Items.Clear();
            using (Microsoft.Data.SqlClient.SqlConnection conn = bgl.BaglantiAc())
            {
                Microsoft.Data.SqlClient.SqlCommand komut = new Microsoft.Data.SqlClient.SqlCommand("SELECT Plate FROM Vehicle WHERE Status ='kirada'", conn);
                Microsoft.Data.SqlClient.SqlDataReader dr = komut.ExecuteReader();
                while (dr.Read())
                {
                    cmbMusteri.Items.Add(dr["Plate"].ToString());
                }
            }
        }

        private void btniade_Click(object sender, EventArgs e)
        {
            if (cmbMusteri
                .SelectedIndex != -1)
            {
                string secilenPlaka = cmbKiralananAraclar.SelectedItem.ToString();

                using (Microsoft.Data.SqlClient.SqlConnection conn = bgl.BaglantiAc())
                {
                    Microsoft.Data.SqlClient.SqlCommand komut = new Microsoft.Data.SqlClient.SqlCommand("UPDATE Vehicle SET Durumu = 'Müsait' WHERE Plate = @p1", conn);
                    komut.Parameters.AddWithValue("@p1", secilenPlaka);
                    komut.ExecuteNonQuery();
                }

                MessageBox.Show("Araç başarıyla iade edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KiradaOlanAraclariGetir();
            }
            else
            {
                MessageBox.Show("Lütfen iade edilecek aracı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmbMusteri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue != null)
            {
                int musteriID = Convert.ToInt32(cmbMusteri.SelectedValue);

                using (Microsoft.Data.SqlClient.SqlConnection con = new Microsoft.Data.SqlClient.SqlConnection(@"Server=DESKTOP-F5TAIT6\SQLEXPRESS;Database=ArackiralamaDB;Trusted_Connection=True;"))
                {
                    con.Open();
                    Microsoft.Data.SqlClient.SqlCommand cmd = new Microsoft.Data.SqlClient.SqlCommand("SELECT AracPlaka FROM Rental WHERE MusteriID = @MusteriID AND IadeTarihi IS NULL", con);
                    cmd.Parameters.AddWithValue("@MusteriID", musteriID);

                    object plaka = cmd.ExecuteScalar();
                    txtAracPlaka.Text = (plaka != null) ? plaka.ToString() : "Araç bulunamadı.";
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}