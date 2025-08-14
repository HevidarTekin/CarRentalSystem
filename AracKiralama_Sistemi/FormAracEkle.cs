using Microsoft.Data.SqlClient;

namespace AracKiralama_Sistemi
{
    public partial class FormAracEkle : Form
    {
        public FormAracEkle()
        {
            InitializeComponent();
        }

        private void txtMarka_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtModel_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPlaka_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUcret_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbDurum_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarka.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtPlaka.Text) ||
                string.IsNullOrWhiteSpace(txtUcret.Text) ||
                cmbDurum.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun");
                return;
            }
            try
            {
                SqlBaglanti bgl = new SqlBaglanti();
                using (var conn = bgl.BaglantiAc())
                {
                    string query = "INSERT INTO Vehicle(Brand,Model,Plate,DailyRent,Status)" + "VALUES(@Brand,@Model,@Plate,@DailyRent,@Status)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Brand", txtMarka.Text);
                    cmd.Parameters.AddWithValue("@Model", txtModel.Text);
                    cmd.Parameters.AddWithValue("@Plate", txtPlaka.Text.ToUpper());
                    cmd.Parameters.AddWithValue("@DailyRent", Convert.ToDecimal(txtUcret.Text));
                    cmd.Parameters.AddWithValue("@Status", cmbDurum.SelectedItem.ToString());

                    int sonuc = cmd.ExecuteNonQuery();

                    if (sonuc > 0)
                    {
                        MessageBox.Show("Araç başarıyla eklendi.");
                        txtMarka.Clear();
                        txtModel.Clear();
                        txtPlaka.Clear();
                        txtUcret.Clear();
                        cmbDurum.SelectedIndex = -1;
                    }
                    else
                    {
                        MessageBox.Show("Araç eklenemedi.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void FormAracEkle_Load(object sender, EventArgs e)
        {
            cmbDurum.Items.Add("Müsait");
            cmbDurum.Items.Add("Kirada");
            cmbDurum.Items.Add("Serviste");
            cmbDurum.SelectedIndex = 0;//illk seçenek varsayılan olsun
        }

        private void AnaSayfayadon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}



