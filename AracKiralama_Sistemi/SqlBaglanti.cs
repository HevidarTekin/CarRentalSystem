using Microsoft.Data.SqlClient;

namespace AracKiralama_Sistemi
{
    public class SqlBaglanti
    {
        string connectionString = "Server=DESKTOP-F5TAIT6\\SQLEXPRESS;Database=ArackiralamaDB;Trusted_Connection=True;TrustServerCertificate=True;";




        public SqlConnection BaglantiAc()
        {
            SqlConnection baglanti = new SqlConnection(connectionString);
            baglanti.Open();
            return baglanti;
        }
    }
}