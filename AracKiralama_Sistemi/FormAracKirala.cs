using Microsoft.Data.SqlClient;
using System.Data;

namespace AracKiralama_Sistemi
{
    public partial class FormAracKirala : Form
    {
        SqlBaglanti baglanti = new SqlBaglanti();

        public FormAracKirala()
        {
            InitializeComponent();
        }

        private void FormAracKirala_Load(object sender, EventArgs e)
        {
            try
            {
                using (var con = baglanti.BaglantiAc())
                {
                    // Müşteri verilerini getir
                    var daMusteri = new SqlDataAdapter("SELECT CustomerID, FirstName + ' ' + LastName AS FullName FROM Customer", con);
                    DataTable dtMusteri = new DataTable();
                    daMusteri.Fill(dtMusteri);    //Sorgudan gelen veriyi tabloya doldurur
                    cmbMusteri.DataSource = dtMusteri;
                    cmbMusteri.DisplayMember = "FullName";
                    cmbMusteri.ValueMember = "CustomerID";

                    // Araç verilerini getir (sadece müsait olanlar)
                    SqlDataAdapter daArac = new SqlDataAdapter("SELECT VehicleID, Brand + ' ' + Model AS VehicleName FROM Vehicle WHERE Status = 'Müsait'", con);
                    DataTable dtArac = new DataTable();
                    daArac.Fill(dtArac);
                    cmbArac.DataSource = dtArac;
                    cmbArac.DisplayMember = "VehicleName";
                    cmbArac.ValueMember = "VehicleID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnKirala_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedIndex == -1 || cmbArac.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen müşteri ve araç seçiniz.");
                return;
            }

            DateTime baslangic = dtKiralama.Value;
            DateTime bitis = dtTeslim.Value;
            int gunSayisi = (bitis - baslangic).Days;

            if (gunSayisi <= 0)
            {
                MessageBox.Show("Geçerli bir tarih aralığı giriniz.");
                return;
            }

            if (!decimal.TryParse(txtUcret.Text, out decimal ucret))
            {
                MessageBox.Show("Geçerli bir ücret giriniz.");
                return;
            }

            int customerId = (int)cmbMusteri.SelectedValue;
            int vehicleId = (int)cmbArac.SelectedValue;

            try
            {
                using (var con = baglanti.BaglantiAc())
                {
                    // Kiralama ekleme
                    SqlCommand cmdEkle = new SqlCommand(
                        "INSERT INTO Rental (CustomerID, VehicleID, StartDate, EndDate, TotalPrice, Status) " +
                        "VALUES (@cID, @vID, @start, @end, @price, @status)", con);

                    cmdEkle.Parameters.AddWithValue("@cID", customerId);
                    cmdEkle.Parameters.AddWithValue("@vID", vehicleId);
                    cmdEkle.Parameters.AddWithValue("@start", baslangic);
                    cmdEkle.Parameters.AddWithValue("@end", bitis);
                    cmdEkle.Parameters.AddWithValue("@price", ucret);
                    cmdEkle.Parameters.AddWithValue("@status", "Kirada");
                    cmdEkle.ExecuteNonQuery();

                    // Araç durumunu güncelle
                    SqlCommand cmdGuncelle = new SqlCommand("UPDATE Vehicle SET Status = 'Kirada' WHERE VehicleID = @vid", con);
                    cmdGuncelle.Parameters.AddWithValue("@vid", vehicleId);
                    cmdGuncelle.ExecuteNonQuery();
                }

                MessageBox.Show("Araç başarıyla kiralandı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Araç kiralanırken hata oluştu: " + ex.Message);
            }
        }

        private void btnAnasayfa_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // İstersen buraya ileride bir şeyler ekleyebilirsin
        }

        private void dtKiralama_ValueChanged(object sender, EventArgs e)
        {
            // Tarih değişikliklerinde ek işlem yapabilirsin
        }

        private void dtTeslim_ValueChanged(object sender, EventArgs e)
        {
            // Tarih değişikliklerinde ek işlem yapabilirsin
        }
    }
}
