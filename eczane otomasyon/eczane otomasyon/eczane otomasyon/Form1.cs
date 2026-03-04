using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Bson;
using MongoDB.Driver;

namespace eczane_otomasyon
{
    public partial class Form1 : Form
    {
        // Veritabanı bağlantı bilgileri
        string connectionString = "mongodb://localhost:27017";
        string dbName = "EczaneDb";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Şifre kutusu karakterini gizle
            if (textBox2 != null) textBox2.PasswordChar = '*';
        }

        // --- GİRİŞ YAP BUTONU ---
        private void button1_Click(object sender, EventArgs e)
        {
            string girilenAd = textBox1.Text;
            string girilenSifre = textBox2.Text;

            try
            {
                var client = new MongoClient(connectionString);
                var database = client.GetDatabase(dbName);
                var collection = database.GetCollection<KullaniciModel>("Kullanicilar");

                var kullanici = collection.Find(x => x.KullaniciAdi == girilenAd && x.Sifre == girilenSifre).FirstOrDefault();

                if (kullanici != null)
                {
                    MessageBox.Show("Giriş Başarılı! Hoşgeldiniz " + girilenAd);

                    // Ana menüye geç
                    Anamenu anaForm = new Anamenu();
                    anaForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hata! Kullanıcı adı veya şifre yanlış.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı Hatası: " + ex.Message);
            }
        }

        // --- HATALARI GİDERMEK İÇİN EKLENEN BOŞ FONKSİYONLAR ---
        // (Tasarımcı bunları arıyor ama bulamıyordu, şimdi bulacak)

        public void label1_Click_1(object sender, EventArgs e)
        {
            // Boş kalabilir, hata vermesin yeter.
        }

        public void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Boş kalabilir.
        }
    }
}