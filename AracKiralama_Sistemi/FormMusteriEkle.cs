using Microsoft.Data.SqlClient;

namespace AracKiralama_Sistemi
{
    public partial class FormMusteriEkle : Form
    {
        SqlBaglanti bgl = new SqlBaglanti();
        public FormMusteriEkle()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {

            string ad = txtFirstName.Text;
            string soyad = txtLastName.Text;
            string telefon = txtPhone.Text;
            string tc = txtTC.Text;
            string mail = txtEmail.Text;
            SqlCommand komut = new SqlCommand("INSERT INTO Customer(FirstName, LastName, TC, Phone, Email) VALUES(@p1, @p2, @p3, @p4, @p5)", bgl.BaglantiAc());
            komut.Parameters.AddWithValue("@p1", txtFirstName.Text);       // FirstName
            komut.Parameters.AddWithValue("@p2", txtLastName.Text);    // LastName
            komut.Parameters.AddWithValue("@p3", txtTC.Text);       // TC
            komut.Parameters.AddWithValue("@p4", txtPhone.Text);  // Phone
            komut.Parameters.AddWithValue("@p5", txtEmail.Text);    // Email
            MessageBox.Show("Müşteri başarıyla eklendi.");

            komut.ExecuteNonQuery();
            bgl.BaglantiAc().Close();
            MessageBox.Show("Müşteri başarı ile eklendi!");
        }

        private void FormMusteriEkle_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
