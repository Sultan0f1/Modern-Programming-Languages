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

            // Maşın faylı yoxdursa, proqram ilk dəfə açılır: nümunə məlumat yaradırıq
            if (!File.Exists(Path.Combine(QovluqYolu, "masinlar.txt")))
            {
                NumuneMelumatYarat();
                Saxla();
                return;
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
        // ---------------------------------------------------------------
        public static void Saxla()
        {
            List<string> setirler = new List<string>();

            // Maşınlar
            foreach (Masin m in Masinlar)
            {
                setirler.Add(m.Id + "|" + Temizle(m.Marka) + "|" + Temizle(m.Model) + "|" + m.Il + "|" +
                             Temizle(m.Reng) + "|" + Temizle(m.NomreNisani) + "|" + m.GunlukQiymet + "|" +
                             m.Yanacaq + "|" + m.Transmissiya + "|" + m.YerSayi + "|" + m.Veziyyet + "|" + m.SekilFayli);
            }
            File.WriteAllLines(Path.Combine(QovluqYolu, "masinlar.txt"), setirler);

            // Müştərilər
            setirler = new List<string>();
            foreach (Musteri m in Musteriler)
            {
                setirler.Add(m.Id + "|" + Temizle(m.AdSoyad) + "|" + Temizle(m.Telefon) + "|" +
                             Temizle(m.FinKod) + "|" + Temizle(m.SurucuVesiqesi) + "|" + Temizle(m.Email));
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

        // ---------------------------------------------------------------
        // Giriş yoxlaması: ad və şifrə düzgündürsə true qaytarır
        // ---------------------------------------------------------------
        public static bool GirisYoxla(string ad, string sifre)
        {
            foreach (string setir in File.ReadAllLines(Path.Combine(QovluqYolu, "istifadeciler.txt")))
            {
                string[] h = setir.Split('|');
                if (h.Length == 2 && h[0] == ad && h[1] == sifre)
                {
                    HazirkiIstifadeci = ad;
                    return true;
                }
            }
            return false;
        }

        // ---------------------------------------------------------------
        // Kömək metodları
        // ---------------------------------------------------------------

        // Id-yə görə maşını tapır (tapmasa null qaytarır)
        public static Masin MasinTap(int id)
        {
            foreach (Masin m in Masinlar)
            {
                if (m.Id == id) return m;
            }
            return null;
        }

        public static Musteri MusteriTap(int id)
        {
            foreach (Musteri m in Musteriler)
            {
                if (m.Id == id) return m;
            }
            return null;
        }

        public static Icare IcareTap(int id)
        {
            foreach (Icare i in Icareler)
            {
                if (i.Id == id) return i;
            }
            return null;
        }

        // Yeni qeyd üçün Id: ən böyük Id + 1
        public static int YeniMasinId()
        {
            int enBoyuk = 0;
            foreach (Masin m in Masinlar)
            {
                if (m.Id > enBoyuk) enBoyuk = m.Id;
            }
            return enBoyuk + 1;
        }

        public static int YeniMusteriId()
        {
            int enBoyuk = 0;
            foreach (Musteri m in Musteriler)
            {
                if (m.Id > enBoyuk) enBoyuk = m.Id;
            }
            return enBoyuk + 1;
        }

        public static int YeniIcareId()
        {
            int enBoyuk = 0;
            foreach (Icare i in Icareler)
            {
                if (i.Id > enBoyuk) enBoyuk = i.Id;
            }
            return enBoyuk + 1;
        }

        // Endirim qaydası: 30 gün və çox 20%, 7 gün və çox 10%, daha az 0%
        public static int EndirimFaizi(int gunSayi)
        {
            if (gunSayi >= 30) return 20;
            if (gunSayi >= 7) return 10;
            return 0;
        }

        // Mətndə "|" olsa fayl korlanar, ona görə onu "/" ilə əvəz edirik
        public static string Temizle(string metn)
        {
            if (metn == null) return "";
            return metn.Replace("|", "/").Trim();
        }

        // Şəkil faylının tam yolu
        public static string SekilYolu(string faylAdi)
        {
            return Path.Combine(SekilQovlugu, faylAdi);
        }

        // ---------------------------------------------------------------
        // Nümunə məlumatlar (proqram ilk dəfə açılanda)
        // ---------------------------------------------------------------
        private static void NumuneMelumatYarat()
        {
            MasinElaveEt(1, "Toyota", "Camry", 2023, "Ağ", "10-AB-123", 90, "Hibrid", "Avtomat", 5, "Mövcud", "toyota_camry.jpg");
            MasinElaveEt(2, "Mercedes-Benz", "E 200", 2022, "Qara", "99-MB-200", 180, "Benzin", "Avtomat", 5, "İcarədə", "mercedes_e200.jpg");
            MasinElaveEt(3, "BMW", "520i", 2022, "Göy", "90-BM-520", 170, "Benzin", "Avtomat", 5, "Mövcud", "bmw_520i.jpg");
            MasinElaveEt(4, "Hyundai", "Elantra", 2021, "Gümüşü", "77-HE-021", 60, "Benzin", "Avtomat", 5, "Mövcud", "hyundai_elantra.jpg");
            MasinElaveEt(5, "Kia", "Sportage", 2023, "Boz", "10-KS-555", 100, "Dizel", "Avtomat", 5, "İcarədə", "kia_sportage.jpg");
            MasinElaveEt(6, "Toyota", "Land Cruiser Prado", 2022, "Qara", "90-LP-777", 220, "Dizel", "Avtomat", 7, "Mövcud", "toyota_prado.jpg");
            MasinElaveEt(7, "Chevrolet", "Malibu", 2020, "Qırmızı", "10-CM-020", 55, "Benzin", "Avtomat", 5, "Təmirdə", "chevrolet_malibu.jpg");
            MasinElaveEt(8, "Tesla", "Model 3", 2023, "Ağ", "99-TS-003", 150, "Elektrik", "Avtomat", 5, "Mövcud", "tesla_model3.jpg");

            MusteriElaveEt(1, "Demo Müştəri 1", "0000000001", "DEMO001", "DEMO0001", "client1@example.com");
            MusteriElaveEt(2, "Demo Müştəri 2", "0000000002", "DEMO002", "DEMO0002", "client2@example.com");
            MusteriElaveEt(3, "Demo Müştəri 3", "0000000003", "DEMO003", "DEMO0003", "client3@example.com");
            MusteriElaveEt(4, "Demo Müştəri 4", "0000000004", "DEMO004", "DEMO0004", "client4@example.com");
            MusteriElaveEt(5, "Demo Müştəri 5", "0000000005", "DEMO005", "DEMO0005", "client5@example.com");

            // İcarələr: IcareElaveEt(id, maşınId, müştəriId, neçə gün əvvəl başlayıb, neçə gün əvvəl bitib, aktivdirmi)
            // Əvvəl köhnə icarələr (qrafikdə görünsün), sonda aktivlər.
            IcareElaveEt(1, 3, 2, -170, -163, false);
            IcareElaveEt(2, 6, 5, -150, -140, false);
            IcareElaveEt(3, 8, 1, -128, -121, false);
            IcareElaveEt(4, 2, 3, -105, -95, false);
            IcareElaveEt(5, 1, 4, -85, -71, false);
            IcareElaveEt(6, 6, 2, -62, -55, false);
            IcareElaveEt(7, 3, 5, -48, -44, false);
            IcareElaveEt(8, 4, 4, -40, -30, false);
            IcareElaveEt(9, 1, 3, -20, -13, false);
            IcareElaveEt(10, 2, 1, -2, 3, true);
            IcareElaveEt(11, 5, 2, -1, 6, true);
        }

        // Siyahıya bir maşın əlavə edir
        private static void MasinElaveEt(int id, string marka, string model, int il, string reng, string nomre,
                                         int qiymet, string yanacaq, string transmissiya, int yerSayi,
                                         string veziyyet, string sekil)
        {
            Masin m = new Masin();
            m.Id = id;
            m.Marka = marka;
            m.Model = model;
            m.Il = il;
            m.Reng = reng;
            m.NomreNisani = nomre;
            m.GunlukQiymet = qiymet;
            m.Yanacaq = yanacaq;
            m.Transmissiya = transmissiya;
            m.YerSayi = yerSayi;
            m.Veziyyet = veziyyet;
            m.SekilFayli = sekil;
            Masinlar.Add(m);
        }

        // Siyahıya bir müştəri əlavə edir
        private static void MusteriElaveEt(int id, string adSoyad, string telefon, string fin, string vesiqe, string email)
        {
            Musteri m = new Musteri();
            m.Id = id;
            m.AdSoyad = adSoyad;
            m.Telefon = telefon;
            m.FinKod = fin;
            m.SurucuVesiqesi = vesiqe;
            m.Email = email;
            Musteriler.Add(m);
        }

        // Siyahıya bir icarə əlavə edir (başlama/bitmə: bu gündən neçə gün əvvəl/sonra)
        private static void IcareElaveEt(int id, int masinId, int musteriId, int baslamaGun, int bitmeGun, bool aktiv)
        {
            Masin masin = MasinTap(masinId);

            Icare i = new Icare();
            i.Id = id;
            i.MasinId = masinId;
            i.MusteriId = musteriId;
            i.BaslamaTarixi = DateTime.Today.AddDays(baslamaGun);
            i.BitmeTarixi = DateTime.Today.AddDays(bitmeGun);
            i.GunSayi = bitmeGun - baslamaGun;
            i.UmumiMebleg = masin.GunlukQiymet * i.GunSayi * (100 - EndirimFaizi(i.GunSayi)) / 100;
            i.Aktivdir = aktiv;
            Icareler.Add(i);
        }
    }
}
