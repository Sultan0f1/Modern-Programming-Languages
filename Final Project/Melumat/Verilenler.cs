using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Bu sinifdə bütün məlumatlar saxlanır: maşınlar, müştərilər, icarələr.
    // Məlumatlar sadə mətn fayllarında (.txt) yadda qalır. Hər sətir bir maşın/müştəri/icarədir,
    // məlumatlar bir-birindən "|" işarəsi ilə ayrılır.
    // "static" olduğu üçün hər yerdən belə yazırıq:  Verilenler.Masinlar
    public static class Verilenler
    {
        // Yaddaşdakı siyahılar
        public static List<Masin> Masinlar = new List<Masin>();
        public static List<Musteri> Musteriler = new List<Musteri>();
        public static List<Icare> Icareler = new List<Icare>();

        // Sistemə daxil olan istifadəçinin adı
        public static string HazirkiIstifadeci = "";

        // Müştəri hesabı ilə daxil olubsa, həmin müştəri burda durur. Admin daxil olubsa, null olur.
        public static Musteri HazirkiMusteri = null;

        // Faylların yolları (proqramın yanındakı qovluqlar)
        public static string QovluqYolu = Path.Combine(Application.StartupPath, "Verilenler");
        public static string SekilQovlugu = Path.Combine(Application.StartupPath, "Sekiller");

        // ---------------------------------------------------------------
        // Proqram açılanda çağırılır: faylları oxuyub siyahılara yazır
        // ---------------------------------------------------------------
        public static void Yukle()
        {
            // Qovluqlar yoxdursa yaradırıq
            Directory.CreateDirectory(QovluqYolu);
            Directory.CreateDirectory(SekilQovlugu);

            // İstifadəçilər faylı yoxdursa yaradırıq. Hər sətir:  ad|şifrə
            // Bu faylı Notepad ilə açıb istifadəçi adını və şifrəni dəyişə bilərsiniz.
            if (!File.Exists(Path.Combine(QovluqYolu, "istifadeciler.txt")))
            {
                File.WriteAllLines(Path.Combine(QovluqYolu, "istifadeciler.txt"), new string[] { "admin|admin" });
            }

            // Maşın faylı yoxdursa, proqram ilk dəfə açılır: nümunə məlumatları fayllara yazırıq.
            // Sətir formatı:  id|marka|model|il|rəng|nömrə|gündəlik qiymət|yanacaq|transmissiya|yer sayı|vəziyyət|şəkil
            if (!File.Exists(Path.Combine(QovluqYolu, "masinlar.txt")))
            {
                string[] masinSetirleri = new string[]
                {
                    "1|Toyota|Camry|2023|Ağ|10-AB-123|90|Hibrid|Avtomat|5|Mövcud|toyota_camry.jpg",
                    "2|Mercedes-Benz|E 200|2022|Qara|99-MB-200|180|Benzin|Avtomat|5|İcarədə|mercedes_e200.jpg",
                    "3|BMW|520i|2022|Göy|90-BM-520|170|Benzin|Avtomat|5|Mövcud|bmw_520i.jpg",
                    "4|Hyundai|Elantra|2021|Gümüşü|77-HE-021|60|Benzin|Avtomat|5|Mövcud|hyundai_elantra.jpg",
                    "5|Kia|Sportage|2023|Boz|10-KS-555|100|Dizel|Avtomat|5|İcarədə|kia_sportage.jpg",
                    "6|Toyota|Land Cruiser Prado|2022|Qara|90-LP-777|220|Dizel|Avtomat|7|Mövcud|toyota_prado.jpg",
                    "7|Chevrolet|Malibu|2020|Qırmızı|10-CM-020|55|Benzin|Avtomat|5|Təmirdə|chevrolet_malibu.jpg",
                    "8|Tesla|Model 3|2023|Ağ|99-TS-003|150|Elektrik|Avtomat|5|Mövcud|tesla_model3.jpg"
                };
                File.WriteAllLines(Path.Combine(QovluqYolu, "masinlar.txt"), masinSetirleri);

                // Sətir formatı:  id|ad soyad|telefon|FİN|sürücülük vəsiqəsi|email|istifadəçi adı|şifrə (son ikisi boşdursa, hesab yoxdur)
                string[] musteriSetirleri = new string[]
                {
                    "1|Əli Məmmədov|+994 50 123 45 67|5ABC7K1|AA123456|ali.mammadov@mail.az||",
                    "2|Leyla Həsənova|+994 55 234 56 78|6KLM2P9|AB654321|leyla.h@mail.az||",
                    "3|Rəşad Quliyev|+994 70 345 67 89|7XYZ3Q4|AC112233|rashad.q@mail.az||",
                    "4|Nigar Əliyeva|+994 51 456 78 90|4QWE8R2|AD998877|nigar.aliyeva@mail.az||",
                    "5|Tural İsmayılov|+994 77 567 89 01|3RTY5U6|AE445566|tural.i@mail.az||"
                };
                File.WriteAllLines(Path.Combine(QovluqYolu, "musteriler.txt"), musteriSetirleri);

                // İcarələr: tarixlər bu gündən neçə gün əvvəl/sonra olaraq hesablanır ki, nümunə həmişə "təzə" görünsün.
                // Sətir formatı:  id|maşınId|müştəriId|başlama|bitmə|gün sayı|məbləğ|aktivdirmi
                string[] icareSetirleri = new string[]
                {
                    "1|3|2|" + DateTime.Today.AddDays(-170).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(-163).ToString("yyyy-MM-dd") + "|7|1071|False",
                    "2|6|5|" + DateTime.Today.AddDays(-150).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(-140).ToString("yyyy-MM-dd") + "|10|1980|False",
                    "3|8|1|" + DateTime.Today.AddDays(-128).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(-121).ToString("yyyy-MM-dd") + "|7|945|False",
                    "4|2|3|" + DateTime.Today.AddDays(-105).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(-95).ToString("yyyy-MM-dd") + "|10|1620|False",
                    "5|1|4|" + DateTime.Today.AddDays(-85).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(-71).ToString("yyyy-MM-dd") + "|14|1134|False",
                    "6|6|2|" + DateTime.Today.AddDays(-62).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(-55).ToString("yyyy-MM-dd") + "|7|1386|False",
                    "7|3|5|" + DateTime.Today.AddDays(-48).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(-44).ToString("yyyy-MM-dd") + "|4|680|False",
                    "8|4|4|" + DateTime.Today.AddDays(-40).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd") + "|10|540|False",
                    "9|1|3|" + DateTime.Today.AddDays(-20).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(-13).ToString("yyyy-MM-dd") + "|7|567|False",
                    "10|2|1|" + DateTime.Today.AddDays(-2).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(3).ToString("yyyy-MM-dd") + "|5|900|True",
                    "11|5|2|" + DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd") + "|" + DateTime.Today.AddDays(6).ToString("yyyy-MM-dd") + "|7|630|True"
                };
                File.WriteAllLines(Path.Combine(QovluqYolu, "icareler.txt"), icareSetirleri);
            }

            // --- Maşınları oxuyuruq ---
            Masinlar.Clear();
            foreach (string setir in File.ReadAllLines(Path.Combine(QovluqYolu, "masinlar.txt")))
            {
                if (setir == "") continue;
                string[] h = setir.Split('|');      // sətri hissələrə bölürük

                Masin m = new Masin();
                m.Id = int.Parse(h[0]);
                m.Marka = h[1];
                m.Model = h[2];
                m.Il = int.Parse(h[3]);
                m.Reng = h[4];
                m.NomreNisani = h[5];
                m.GunlukQiymet = int.Parse(h[6]);
                m.Yanacaq = h[7];
                m.Transmissiya = h[8];
                m.YerSayi = int.Parse(h[9]);
                m.Veziyyet = h[10];
                m.SekilFayli = h[11];
                Masinlar.Add(m);
            }

            // --- Müştəriləri oxuyuruq ---
            Musteriler.Clear();
            foreach (string setir in File.ReadAllLines(Path.Combine(QovluqYolu, "musteriler.txt")))
            {
                if (setir == "") continue;
                string[] h = setir.Split('|');

                Musteri m = new Musteri();
                m.Id = int.Parse(h[0]);
                m.AdSoyad = h[1];
                m.Telefon = h[2];
                m.FinKod = h[3];
                m.SurucuVesiqesi = h[4];
                m.Email = h[5];
                if (h.Length >= 8)
                {
                    m.IstifadeciAdi = h[6];
                    m.Sifre = h[7];
                }
                Musteriler.Add(m);
            }

            // --- İcarələri oxuyuruq ---
            Icareler.Clear();
            foreach (string setir in File.ReadAllLines(Path.Combine(QovluqYolu, "icareler.txt")))
            {
                if (setir == "") continue;
                string[] h = setir.Split('|');

                Icare i = new Icare();
                i.Id = int.Parse(h[0]);
                i.MasinId = int.Parse(h[1]);
                i.MusteriId = int.Parse(h[2]);
                i.BaslamaTarixi = DateTime.Parse(h[3]);
                i.BitmeTarixi = DateTime.Parse(h[4]);
                i.GunSayi = int.Parse(h[5]);
                i.UmumiMebleg = int.Parse(h[6]);
                i.Aktivdir = bool.Parse(h[7]);
                Icareler.Add(i);
            }
        }

        // ---------------------------------------------------------------
        // Hər dəyişiklikdən sonra çağırılır: siyahıları fayla yazır
        // Mətndə "|" olsa fayl korlanar, ona görə onu "/" ilə əvəz edirik (.Replace)
        // ---------------------------------------------------------------
        public static void Saxla()
        {
            List<string> setirler = new List<string>();

            // Maşınlar
            foreach (Masin m in Masinlar)
            {
                setirler.Add(m.Id + "|" + m.Marka.Replace("|", "/") + "|" + m.Model.Replace("|", "/") + "|" + m.Il + "|" +
                             m.Reng.Replace("|", "/") + "|" + m.NomreNisani.Replace("|", "/") + "|" + m.GunlukQiymet + "|" +
                             m.Yanacaq + "|" + m.Transmissiya + "|" + m.YerSayi + "|" + m.Veziyyet + "|" + m.SekilFayli);
            }
            File.WriteAllLines(Path.Combine(QovluqYolu, "masinlar.txt"), setirler);

            // Müştərilər
            setirler = new List<string>();
            foreach (Musteri m in Musteriler)
            {
                setirler.Add(m.Id + "|" + m.AdSoyad.Replace("|", "/") + "|" + m.Telefon.Replace("|", "/") + "|" +
                             m.FinKod.Replace("|", "/") + "|" + m.SurucuVesiqesi.Replace("|", "/") + "|" + m.Email.Replace("|", "/") + "|" +
                             m.IstifadeciAdi.Replace("|", "/") + "|" + m.Sifre.Replace("|", "/"));
            }
            File.WriteAllLines(Path.Combine(QovluqYolu, "musteriler.txt"), setirler);

            // İcarələr
            setirler = new List<string>();
            foreach (Icare i in Icareler)
            {
                setirler.Add(i.Id + "|" + i.MasinId + "|" + i.MusteriId + "|" +
                             i.BaslamaTarixi.ToString("yyyy-MM-dd") + "|" + i.BitmeTarixi.ToString("yyyy-MM-dd") + "|" +
                             i.GunSayi + "|" + i.UmumiMebleg + "|" + i.Aktivdir);
            }
            File.WriteAllLines(Path.Combine(QovluqYolu, "icareler.txt"), setirler);
        }
    }
}
