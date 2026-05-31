using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                
                int tutar = int.Parse(txtTutar.Text);
                int gun = int.Parse(txtGun.Text);

                
                HarcamaManager.HarcamaEkle(txtAd.Text, txtKategori.Text, tutar, gun);

                MessageBox.Show("Başarıyla kaydedildi!");

               
                txtAd.Clear();
                txtKategori.Clear();
                txtTutar.Clear();
                txtGun.Clear();
            }
            catch (FormatException)
            {
                
                MessageBox.Show("Hata: Tutar ve Gün numarası sayısal olmalıdır!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnToplam_Click(object sender, EventArgs e)
        {
            try
            {
                int sonuc = HarcamaManager.ToplamHarcamaHesapla();
                MessageBox.Show("Toplam Harcama: " + sonuc + " TL");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnRecursive_Click(object sender, EventArgs e)
        {
            try
            {
                string[] veriler = HarcamaManager.HarcamalariOku();
                int sayi = HarcamaManager.ToplamKayitSayisiRecursive(veriler, 0);
                MessageBox.Show("Toplam Kayıt: " + sayi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {

            try
            {
                dgvHarcamalar.Rows.Clear();
                string[] satirlar = HarcamaManager.HarcamalariOku(); 
                foreach (string satir in satirlar)
                {
                    string[] parcalar = satir.Split(',');
                    dgvHarcamalar.Rows.Add(parcalar); 
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {

            try
            {
                string kat = txtKategori.Text;
                if (string.IsNullOrEmpty(kat))
                {
                    MessageBox.Show("Lütfen önce bir kategori yazın!");
                    return;
                }

                dgvHarcamalar.Rows.Clear(); 
                var liste = HarcamaManager.KategoriyeGoreGetir(kat); 

                foreach (var satir in liste)
                {
                    dgvHarcamalar.Rows.Add(satir.Split(','));
                }

                MessageBox.Show(kat + " kategorisinde " + liste.Count + " kayıt bulundu.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }



        private void btnAra_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                string[] veriler = HarcamaManager.HarcamalariOku();
                string aranan = txtAd.Text;
                int karsilastirma = 0;
                int index = -1;

                if (rbLinear.Checked)
                {
                    index = HarcamaManager.LinearSearch(veriler, aranan, out karsilastirma);
                }

                if (rbLinear.Checked)
                {
                    index = HarcamaManager.LinearSearch(veriler, aranan, out karsilastirma);
                    MessageBox.Show("Linear Search kullanıldı. Karşılaştırma: " + karsilastirma);
                }
                else if (rbBinary.Checked)
                {
                    index = HarcamaManager.BinarySearch(veriler, aranan, out karsilastirma);
                    MessageBox.Show("Binary Search kullanıldı. Karşılaştırma: " + karsilastirma);
                }

                
                if (index != -1)
                {
                    MessageBox.Show($"Bulundu! Karşılaştırma sayısı: {karsilastirma}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnOrtalama_Click(object sender, EventArgs e)
        {
            try
            {
                double ort = HarcamaManager.OrtalamaHarcama();
                MessageBox.Show("Ortalama Harcama: " + ort.ToString("F2") + " TL");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnEnYuksek_Click(object sender, EventArgs e)
        {
            try
            {
                string[] veriler = HarcamaManager.HarcamalariOku();
                if (veriler.Length == 0) return;

                int max = HarcamaManager.EnYuksekRecursive(veriler, 0, 0);
                MessageBox.Show("En Yüksek Harcama: " + max + " TL");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                string[] veriler = HarcamaManager.HarcamalariOku();
                string aranan = txtAd.Text;
                int karsilastirma = 0;
                int index = -1;

                if (rbLinear.Checked)
                {
                    index = HarcamaManager.LinearSearch(veriler, aranan, out karsilastirma);
                    MessageBox.Show("Linear Search kullanıldı. Karşılaştırma: " + karsilastirma);
                }
                else if (rbBinary.Checked)
                {
                    HarcamaManager.BubbleSort(veriler);
                    index = HarcamaManager.BinarySearch(veriler, aranan, out karsilastirma);
                    MessageBox.Show("Binary Search kullanıldı. Karşılaştırma: " + karsilastirma);
                }
                else
                {
                    MessageBox.Show("Lütfen bir arama yöntemi seçin!");
                    return;
                }

                
                if (index != -1)
                {
                    MessageBox.Show("Kayıt bulundu! İndeks: " + index);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }


        private void btnGunRaporu_Click(object sender, EventArgs e)
        {
            try
            {
                string rapor = "Gün Bazlı Harcama Raporu:\n\n";

                for (int i = 1; i <= 7; i++)
                {
                    string yildizlar = HarcamaManager.GunBazliHistogram(i);
                    if (yildizlar.Contains("*") || yildizlar.Contains("("))
                    {
                        rapor += "Gün " + i + " " + yildizlar + "\n";
                    }
                }

                MessageBox.Show(rapor);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }

        private void btnKategoriHistogram_Click(object sender, EventArgs e)
        {
            try
            {
                string rapor = "Kategori Bazlı Harcama Raporu:\n\n";

                string[] kategoriler = { "Yemek", "Ulaşım", "Faturalar", "Eğlence" };

                foreach (var kat in kategoriler)
                {
                    string yildizlar = HarcamaManager.HistogramOlustur(kat);
                    rapor += kat + ": " + yildizlar + "\n";
                }

                MessageBox.Show(rapor, "Histogram Raporu");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
        }
    }
    
    
    
    
    
    
    
    
    
    
    
}
