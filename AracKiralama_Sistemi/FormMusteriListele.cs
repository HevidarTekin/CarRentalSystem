using Microsoft.Data.SqlClient;
using System.Data;

namespace AracKiralama_Sistemi
{
    public partial class FormMusteriListele : Form
    {
        SqlBaglanti bgl = new SqlBaglanti();
        public FormMusteriListele()
        {
            InitializeComponent();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            MusteriListele();
        }
        private void MusteriListele()
        {
            dataGridView1.DataSource = null;
            using (var conn = bgl.BaglantiAc())
            {
                using (var da = new SqlDataAdapter("SELECT CustomerID, FirstName, LastName, TC, Phone, Email FROM Customer", conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }
        private void btnAnasayfa_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormMusteriListele_Load(object sender, EventArgs e)
        {
            MusteriListele(); // Form açıldığında veriler listelensin
        }
    }
}
