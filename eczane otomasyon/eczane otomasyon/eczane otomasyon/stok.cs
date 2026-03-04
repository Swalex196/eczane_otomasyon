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
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace eczane_otomasyon
{
    public partial class stok : Form
    {
        // Veritabanı bağlantı bilgileri
        string connectionString = "mongodb://localhost:27017";
        string dbName = "EczaneDb";

        public stok()
        {
            InitializeComponent();
            this.Load += new EventHandler(stok_Load);
        }

        private void stok_Load(object sender, EventArgs e)
        {
            GridiYenile();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string girilenKullanici = txtkullanici.Text;
            string girilenSifre = txtparola.Text;

            // Kutular boş mu kontrolü
            if (string.IsNullOrEmpty(txtbarkod.Text) || string.IsNullOrEmpty(txtilac.Text))
            {
                MessageBox.Show("Lütfen ilaç bilgilerini eksiksiz giriniz.");
                return;
            }

            try
            {
                var client = new MongoClient(connectionString);
                var database = client.GetDatabase(dbName);

                // 1. ÖNCE KULLANICI GİRİŞİNİ KONTROL ET
                var kullaniciTablosu = database.GetCollection<KullaniciModel>("Kullanicilar");
                var bulunanKullanici = kullaniciTablosu.Find(x => x.KullaniciAdi == girilenKullanici && x.Sifre == girilenSifre).FirstOrDefault();

                if (bulunanKullanici != null)
                {
                    // --- GİRİŞ BAŞARILI ---

                    var ilacTablosu = database.GetCollection<IlacModel>("Ilaclar");

                    // Girilen verileri al
                    string girilenBarkod = txtbarkod.Text.Trim().ToUpper();
                    string girilenAd = txtilac.Text;
                    decimal girilenFiyat = Convert.ToDecimal(txtfiyat.Text);
                    int girilenStok = Convert.ToInt32(txtstok.Text);

                    // 2. BU BARKODDA BİR ÜRÜN ZATEN VAR MI?
                    var mevcutIlac = ilacTablosu.Find(x => x.Barkod == girilenBarkod).FirstOrDefault();

                    if (mevcutIlac != null)
                    {
                        // --- ÜRÜN ZATEN VAR: GÜNCELLEME YAP ---

                        // A) Stoğu Topla
                        int yeniToplamStok = mevcutIlac.StokAdet + girilenStok;

                        // B) Fiyatın Büyük Olanını Seç
                        decimal yeniFiyat = Math.Max(mevcutIlac.SatisFiyati, girilenFiyat);

                        // C) Güncelleme Komutunu Hazırla
                        var guncelleme = Builders<IlacModel>.Update
                            .Set(x => x.StokAdet, yeniToplamStok)
                            .Set(x => x.SatisFiyati, yeniFiyat)
                            .Set(x => x.IlacAdi, girilenAd); // İsmi de düzeltmişsek güncellesin

                        // D) Veritabanında Uygula
                        ilacTablosu.UpdateOne(x => x.Id == mevcutIlac.Id, guncelleme);

                        MessageBox.Show($"Ürün zaten kayıtlıydı.\nStok {girilenStok} adet arttırıldı.\nFiyat güncellendi.");
                    }
                    else
                    {
                        // --- ÜRÜN YOK: YENİ KAYIT EKLE ---

                        IlacModel yeniIlac = new IlacModel
                        {
                            Barkod = girilenBarkod,
                            IlacAdi = girilenAd,
                            SatisFiyati = girilenFiyat,
                            StokAdet = girilenStok
                        };

                        ilacTablosu.InsertOne(yeniIlac);
                        MessageBox.Show("Yeni ilaç başarıyla kaydedildi!");
                    }

                    // Temizlik ve Yenileme
                    txtbarkod.Clear();
                    txtilac.Clear();
                    txtfiyat.Clear();
                    txtstok.Clear();

                    GridiYenile();
                }
                else
                {
                    MessageBox.Show("HATA! Kullanıcı adı veya parola yanlış.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen Fiyat ve Stok kutularına sadece sayı giriniz!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        void GridiYenile()
        {
            if (gridilaclar.Columns.Count == 0)
            {
                gridilaclar.Columns.Add("Barkod", "Barkod No");
                gridilaclar.Columns.Add("Ad", "İlaç Adı");
                gridilaclar.Columns.Add("Fiyat", "Fiyat");
                gridilaclar.Columns.Add("Adet", "Stok");
            }

            gridilaclar.Rows.Clear();

            try
            {
                var client = new MongoClient(connectionString);
                var database = client.GetDatabase(dbName);
                var collection = database.GetCollection<IlacModel>("Ilaclar");

                var tumIlaclar = collection.Find(new BsonDocument()).ToList();

                foreach (var ilac in tumIlaclar)
                {
                    gridilaclar.Rows.Add(ilac.Barkod, ilac.IlacAdi, ilac.SatisFiyati + " ₺", ilac.StokAdet);
                }
            }
            catch { }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

    }

    // --- MODELLER ---

    public class IlacModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Barkod { get; set; }
        public string IlacAdi { get; set; }
        public decimal SatisFiyati { get; set; }
        public int StokAdet { get; set; }
    }

    public class KullaniciModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string KullaniciAdi { get; set; }
        public string Sifre { get; set; }
    }

    public class SatisModel
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string HastaAdi { get; set; }
        public decimal ToplamTutar { get; set; }
        public string OdemeTuru { get; set; }
        public string Tarih { get; set; }
        public List<SepetNesnesi> SatilanUrunler { get; set; }
    }

    public static class SanalVeritabani
    {
        public static List<SepetNesnesi> Sepet = new List<SepetNesnesi>();
    }

    public class SepetNesnesi
    {
        public string HastaAdi { get; set; }
        public string IlacAdi { get; set; }
        public int Adet { get; set; }
        public decimal Fiyat { get; set; }
        public string Tarih { get; set; }
    }

}