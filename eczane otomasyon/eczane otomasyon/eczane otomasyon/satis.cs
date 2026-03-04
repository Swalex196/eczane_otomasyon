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
    public partial class satis : Form
    {
        // Veritabanı bağlantı bilgileri
        string connectionString = "mongodb://localhost:27017";
        string dbName = "EczaneDb";

        public satis()
        {
            InitializeComponent();

            // Olayları (Event) koda elle bağlıyoruz
            this.Load += new EventHandler(satis_Load);
            this.Activated += new EventHandler(satis_Activated);
        }

        private void satis_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void satis_Activated(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        void ListeyiYenile()
        {
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("Hasta", "Hasta Adı");
                dataGridView1.Columns.Add("Ilac", "İlaç Adı");
                dataGridView1.Columns.Add("Fiyat", "Fiyat");
                dataGridView1.Columns.Add("Tarih", "Tarih");
            }

            dataGridView1.Rows.Clear();
            decimal toplamTutar = 0;

            if (SanalVeritabani.Sepet.Count == 0)
            {
                this.Text = "SATIŞ EKRANI - SEPET BOŞ";
                return;
            }

            foreach (var urun in SanalVeritabani.Sepet)
            {
                dataGridView1.Rows.Add(urun.HastaAdi, urun.IlacAdi, urun.Fiyat + " TL", urun.Tarih);
                toplamTutar += urun.Fiyat;
            }

            this.Text = "SATIŞ EKRANI - ÖDENECEK: " + toplamTutar.ToString("C2");
        }

        // --- SATIŞI BİTİRME, KAYDETME VE STOK DÜŞME ---
        void SatisBitir(string odemeTuru)
        {
            if (SanalVeritabani.Sepet.Count == 0)
            {
                MessageBox.Show("Sepet boş! Listede ürün görünmüyor.");
                return;
            }

            decimal netTutar = 0;
            foreach (var urun in SanalVeritabani.Sepet) { netTutar += urun.Fiyat; }

            DialogResult cevap = MessageBox.Show(
                "Toplam Tutar: " + netTutar.ToString("C2") + "\nÖdeme Yöntemi: " + odemeTuru + "\n\nSatışı onaylıyor musunuz?",
                "Ödeme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    var client = new MongoClient(connectionString);
                    var database = client.GetDatabase(dbName);

                    // 1. SATIŞI KAYDET (Satislar Tablosuna)
                    var satisCollection = database.GetCollection<SatisModel>("Satislar");

                    SatisModel yeniSatis = new SatisModel
                    {
                        HastaAdi = SanalVeritabani.Sepet[0].HastaAdi,
                        ToplamTutar = netTutar,
                        OdemeTuru = odemeTuru,
                        Tarih = DateTime.Now.ToString(),
                        SatilanUrunler = new List<SepetNesnesi>(SanalVeritabani.Sepet)
                    };
                    satisCollection.InsertOne(yeniSatis);

                    // 2. STOKTAN DÜŞME İŞLEMİ (Ilaclar Tablosundan)
                    var ilacCollection = database.GetCollection<IlacModel>("Ilaclar");

                    foreach (var urun in SanalVeritabani.Sepet)
                    {
                        // İlacı adına göre bul (Sepette Barkod olmadığı için İsimden gidiyoruz)
                        var filter = Builders<IlacModel>.Filter.Eq(x => x.IlacAdi, urun.IlacAdi);

                        // Stoğu azalt: "Inc" (Increment) komutuna EKSİ değer verirsen azaltır.
                        // urun.Adet genelde 1'dir ama 2-3 tane de olsa o kadar düşer.
                        var update = Builders<IlacModel>.Update.Inc(x => x.StokAdet, -urun.Adet);

                        ilacCollection.UpdateOne(filter, update);
                    }

                    MessageBox.Show("Ödeme alındı, satış kaydedildi ve stoklar güncellendi.");

                    // 3. Temizlik
                    SanalVeritabani.Sepet.Clear();
                    ListeyiYenile();
                    this.Text = "SATIŞ EKRANI";
                    if (txtSonuc != null) txtSonuc.Text = "0,00 ₺";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veritabanı İşlem Hatası: " + ex.Message);
                }
            }
        }

        private void button_Nakit_Click(object sender, EventArgs e) { SatisBitir("Nakit"); }
        private void button1_Click(object sender, EventArgs e) { SatisBitir("Nakit"); }
        private void button_Kredi_Click(object sender, EventArgs e) { SatisBitir("Kredi Kartı"); }
        private void button2_Click(object sender, EventArgs e) { SatisBitir("Kredi Kartı"); }

        private void button3_Click(object sender, EventArgs e)
        {
            decimal toplam = 0;
            if (SanalVeritabani.Sepet.Count == 0)
            {
                txtSonuc.Text = "0,00 ₺";
                return;
            }
            foreach (var urun in SanalVeritabani.Sepet) { toplam += urun.Fiyat; }
            txtSonuc.Text = toplam.ToString("C2");
        }
        private void ToplamTutar_Click(object sender, EventArgs e) { }
    }
}