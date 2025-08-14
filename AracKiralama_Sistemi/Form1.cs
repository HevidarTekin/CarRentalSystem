namespace AracKiralama_Sistemi
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormAracEkle frm = new FormAracEkle();
            frm.ShowDialog();//diðer formu pencere olarak açar
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void MusteriListele_Click(object sender, EventArgs e)
        {
            FormMusteriListele frm = new FormMusteriListele();
            frm.ShowDialog();
        }

        private void btnAracListele_Click(object sender, EventArgs e)
        {
            FormAracListele frm = new FormAracListele();
            frm.ShowDialog();
        }

        private void MusteriEkle_Click(object sender, EventArgs e)
        {
            FormMusteriEkle frm = new FormMusteriEkle();
            frm.ShowDialog();
        }

        private void AracKirala_Click(object sender, EventArgs e)
        {
            FormAracKirala form = new FormAracKirala();
            form.ShowDialog();
        }

        private void btnCýkýs_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAraciade_Click(object sender, EventArgs e)
        {
            FormAraciade form = new FormAraciade();
            form.ShowDialog();
        }
    }
}
