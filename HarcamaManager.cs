using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace WindowsFormsApp6
{


    

    public static class HarcamaManager
    {
        public static string DosyaYolu = "harcamalar.csv";
        // 1. Yeni Harcama Ekleme Metodu (Dosyaya Yazma)

        public static void HarcamaEkle(string ad, string kat, int tutar, int gun)
        {
            string satir = $"{ad},{kat},{tutar},{gun}";
            File.AppendAllText(DosyaYolu, satir + Environment.NewLine);
        }

        // 2. Harcamaları Listeleme (Dosyadan Okuma)
        public static string[] HarcamalariOku()
        {
            if (File.Exists(DosyaYolu))
                return File.ReadAllLines(DosyaYolu);
            return new string[0];
        }

        // 3. Toplam Harcama Hesaplama (Döngü Kullanımı)
        public static int ToplamHarcamaHesapla()
        {
            string[] satirlar = HarcamalariOku();
            int toplam = 0;
            foreach (var satir in satirlar)
            {
                string[] parcalar = satir.Split(',');
                toplam += int.Parse(parcalar[2]);
            }
            return toplam;
        }

        // 4. Recursive Toplam Kayıt Sayısı Hesaplama
        public static int ToplamKayitSayisiRecursive(string[] satirlar, int index)
        {
            if (index >= satirlar.Length) return 0;
            return 1 + ToplamKayitSayisiRecursive(satirlar, index + 1);
        }

        // 5. Kategoriye Göre Verileri Getirme

        public static List<string> KategoriyeGoreGetir(string kategori)
        {
            List<string> sonuclar = new List<string>();
            string[] satirlar = HarcamalariOku();

            foreach (var satir in satirlar)
            {
                string[] parcalar = satir.Split(',');
                
                if (parcalar[1].Trim().Equals(kategori, StringComparison.OrdinalIgnoreCase))
                {
                    sonuclar.Add(satir);
                }
            }
            return sonuclar;
        }
        // 6. Histogram Oluşturma (Kategori Bazlı)
        public static string HistogramOlustur(string kategori)
        {
            var liste = KategoriyeGoreGetir(kategori);
            int toplam = 0;
            foreach (var satir in liste)
                toplam += int.Parse(satir.Split(',')[2]);

            int yildizSayisi = toplam / 10; 
            return new string('*', yildizSayisi) + $" ({toplam} TL)";
        }

        // 7. Linear Search (Doğrusal Arama Algoritması)
        public static int LinearSearch(string[] satirlar, string aranan, out int karsilastirma)
        {
            karsilastirma = 0;
            for (int i = 0; i < satirlar.Length; i++)
            {
                karsilastirma++;
                if (satirlar[i].Split(',')[0].Equals(aranan, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        // 8. Bubble Sort (Sıralama Algoritması)
        public static void BubbleSort(string[] satirlar)
        {
            int n = satirlar.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    
                    int tutar1 = int.Parse(satirlar[j].Split(',')[2]);
                    int tutar2 = int.Parse(satirlar[j + 1].Split(',')[2]);

                    if (tutar1 > tutar2)
                    {
                        string temp = satirlar[j];
                        satirlar[j] = satirlar[j + 1];
                        satirlar[j + 1] = temp;
                    }
                }
            }
        }
        // 9. Binary Search (İkili Arama Algoritması)
        public static int BinarySearch(string[] satirlar, string aranan, out int karsilastirma)
        {
            karsilastirma = 0;
            int sol = 0, sag = satirlar.Length - 1;
            while (sol <= sag)
            {
                karsilastirma++;
                int orta = (sol + sag) / 2;
                int sonuc = string.Compare(satirlar[orta].Split(',')[0], aranan, true);
                if (sonuc == 0) return orta;
                if (sonuc < 0) sol = orta + 1;
                else sag = orta - 1;
            }
            return -1;
        }
        // 10. Ortalama Harcama Hesaplama
        public static double OrtalamaHarcama()
        {
            string[] satirlar = HarcamalariOku();
            if (satirlar.Length == 0) return 0;

            int toplam = ToplamHarcamaHesapla();
            return (double)toplam / satirlar.Length;
        }

        // 11. Recursive En Yüksek Harcamayı Bulma
        public static int EnYuksekRecursive(string[] satirlar, int index, int max)
        {
            if (index >= satirlar.Length) return max;

           
            int tutar = int.Parse(satirlar[index].Split(',')[2]);

            if (tutar > max) max = tutar;

            return EnYuksekRecursive(satirlar, index + 1, max);
        }
        // 12. Gün Bazlı Histogram Oluşturma
        public static string GunBazliHistogram(int gunNo)
            {
                string[] veriler = HarcamalariOku();
                int toplam = 0;
                foreach (var satir in veriler)
                {
                    string[] parcalar = satir.Split(',');
                    
                    if (parcalar.Length > 3 && parcalar[3].Trim() == gunNo.ToString())
                    {
                        toplam += int.Parse(parcalar[2]);
                    }
                }
                return new string('*', toplam / 10) + " (" + toplam + " TL)";
            }
        
    }
}

