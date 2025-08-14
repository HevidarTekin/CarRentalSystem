using Microsoft.Data.SqlClient;
using System.Data;

namespace AracKiralama_Sistemi
{
    public partial class FormAracListele : Form
    {
        SqlBaglanti bgl = new SqlBaglanti();

        public FormAracListele()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AraclariListele()
        {
            string connectionString = "Server=DESKTOP-F5TAIT6\\SQLEXPRESS;Database=ArackiralamaDB;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT VehicleID, Brand, Model, Plate, DailyRent, Status FROM Vehicle", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Araçları listelerken bir hata oluştu: " + ex.Message);
                }
            }
        }

        private void FormAracListele_Load(object sender, EventArgs e)
        {
            // Satır seçimini düzgün yapmak için ayarlar
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            AraclariListele();
        }

        private void btngGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir araç seçiniz.");
                return;
            }

            try
            {
                // Seçili satırdaki düzenlemeleri işle
                dataGridView1.EndEdit();

                // Seçili satırdan değerleri oku
                int vehicleID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["VehicleID"].Value);
                string brand = dataGridView1.SelectedRows[0].Cells["Brand"].Value?.ToString();
                string model = dataGridView1.SelectedRows[0].Cells["Model"].Value?.ToString();
                string plate = dataGridView1.SelectedRows[0].Cells["Plate"].Value?.ToString();
                string status = dataGridView1.SelectedRows[0].Cells["Status"].Value?.ToString();

                SqlBaglanti baglanti = new SqlBaglanti();

                using (SqlConnection conn = baglanti.BaglantiAc())
                {
                    SqlCommand cmd = new SqlCommand("UPDATE Vehicle SET Brand=@brand, Model=@model, Plate=@plate, Status=@status WHERE VehicleID=@id", conn);
                    cmd.Parameters.AddWithValue("@brand", brand);
                    cmd.Parameters.AddWithValue("@model", model);
                    cmd.Parameters.AddWithValue("@plate", plate);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", vehicleID);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Araç başarıyla güncellendi.");
                    else
                        MessageBox.Show("Hiçbir kayıt güncellenmedi. Belki değerler aynıydı veya kayıt bulunamadı.");
                }

                AraclariListele();
                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir araç seçin.");
                return;
            }

            int vehicleID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["VehicleID"].Value);
            DialogResult result = MessageBox.Show("Bu aracı silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(@"Server=DESKTOP-F5TAIT6\SQLEXPRESS;Database=ArackiralamaDB;Trusted_Connection=True;"))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM Vehicle WHERE VehicleID=@id", conn);
                        cmd.Parameters.AddWithValue("@id", vehicleID);

                        int affected = cmd.ExecuteNonQuery();

                        if (affected > 0)
                        {
                            MessageBox.Show("Araç başarıyla silindi!");
                        }
                        else
                        {
                            MessageBox.Show("Araç silinemedi. Belki zaten silinmiştir.");
                        }

                        AraclariListele();
                        dataGridView1.ClearSelection();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Şu an kullanılmıyor ama lazım olursa buraya yazılır
        }

        private void FormAracListele_Click(object sender, EventArgs e)
        {
            // Muhtemelen gereksiz bir form açma kodu
            // Gerek yoksa silinmeli
            // FormAracListele form = new FormAracListele();
            // form.Show();
        }
    }
}
