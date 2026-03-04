using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// MongoDB Kütüphaneleri
using MongoDB.Driver;
using MongoDB.Bson;

namespace eczane_otomasyon
{
    public partial class kayit : Form
    {
        // Veritabanı bağlantı bilgileri
        string connectionString = "mongodb://localhost:27017";
        string dbName = "EczaneDb";

        public kayit()
        {
            InitializeComponent();
        }

        private void kayit_Load(object sender, EventArgs e)
        {
        }

        // 1. ADIM: İLAÇLARI MONGODB'DEN BUL VE LİSTELE
        private void btnReceteOnay_Click(object sender, EventArgs e)
        {
            // Grid'i temizle ve sütunları ayarla
            gridRecete.Rows.Clear();
            if (gridRecete.Columns.Count == 0)
            {
                gridRecete.Columns.Add("Kod", "Kod");
                gridRecete.Columns.Add("Ilac", "İlaç Adı");
                gridRecete.Columns.Add("Fiyat", "Fiyat");
                gridRecete.Columns.Add("Stok", "Stok");
            }

            string girilenKod = txtReceteKodu.Text.Trim().ToUpper();

            if (girilenKod.Length < 2)
            {
                MessageBox.Show("Lütfen geçerli bir kod giriniz.");
                return;
            }

            bool ilacBulundu = false;

            // --- MONGODB BAĞLANTISI ---
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(dbName);
            var collection = database.GetCollection<IlacModel>("Ilaclar");

            // Girilen kodu 2'şerli parçala (R8, K2...) ve Veritabanında ara
            for (int i = 0; i < girilenKod.Length; i += 2)
            {
                if (i + 2 > girilenKod.Length) break;
                string parcaKod = girilenKod.Substring(i, 2);

                // SQL'deki "SELECT * FROM Ilaclar WHERE Barkod = 'R8'" sorgusu
                var bulunanIlac = collection.Find(x => x.Barkod == parcaKod).FirstOrDefault();

                if (bulunanIlac != null)
                {
                    // Bulunan ilacı listeye ekle
                    gridRecete.Rows.Add(bulunanIlac.Barkod, bulunanIlac.IlacAdi, bulunanIlac.SatisFiyati, bulunanIlac.StokAdet);
                    ilacBulundu = true;
                }
            }

            // Renklendirme (Stok 20'den azsa kırmızı yap)
            foreach (DataGridViewRow row in gridRecete.Rows)
            {
                int stok = Convert.ToInt32(row.Cells[3].Value);
                if (stok < 20)
                {
                    row.DefaultCellStyle.BackColor = Color.Salmon;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
            }

            if (!ilacBulundu)
            {
                MessageBox.Show("Bu koda ait ilaç veritabanında bulunamadı.");
            }
        }

        // 2. ADIM: SEÇİLENLERİ GEÇİCİ SEPETE AT (Burası değişmez, çünkü sepet geçicidir)
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string hastaAdi = txtIsimSoyisim.Text;

            if (string.IsNullOrEmpty(hastaAdi))
            {
                MessageBox.Show("Lütfen önce hasta ismini giriniz.");
                return;
            }

            if (gridRecete.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden verilecek ilaçları seçiniz (Satıra tıklayın).");
                return;
            }

            // Seçilen her satırı sepete ekle
            foreach (DataGridViewRow satir in gridRecete.SelectedRows)
            {
                string ilacAdi = satir.Cells[1].Value.ToString();
                decimal fiyat = Convert.ToDecimal(satir.Cells[2].Value);

                SanalVeritabani.Sepet.Add(new SepetNesnesi
                {
                    HastaAdi = hastaAdi,
                    IlacAdi = ilacAdi,
                    Adet = 1,
                    Fiyat = fiyat,
                    Tarih = DateTime.Now.ToShortTimeString()
                });
            }

            MessageBox.Show(gridRecete.SelectedRows.Count + " adet ilaç sepete eklendi! Satış ekranına geçebilirsiniz.");
        }

        // --- HATA VERMEMESİ İÇİN GEREKLİ YÖNLENDİRMELER ---
        private void button1_Click(object sender, EventArgs e) { btnReceteOnay_Click(sender, e); }
        private void button2_Click(object sender, EventArgs e) { btnKaydet_Click(sender, e); }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
    }
}