using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Yeni icarə yaratmaq üçün pəncərə.
    // Dizayn IcareForm.Designer.cs faylındadır.
    public partial class IcareForm : Form
    {
        // Siyahıda göstərilən (yalnız "Mövcud") maşınlar.
        // ComboBox-da neçənci sətir seçilibsə, bu siyahıda da həmin nömrəli maşındır.
        List<Masin> movcudMasinlar = new List<Masin>();

        // Hesablanmış gün sayı və məbləğ (təsdiqləyəndə istifadə olunur)
        int gunSayi = 1;
        int umumiMebleg = 0;

        // Maşın kartından açılanda maşın seçilmiş olur: new IcareForm(masin)
        // İcarələr səhifəsindən açılanda seçilmir:      new IcareForm(null)
        public IcareForm(Masin secilmisMasin)
        {
            InitializeComponent();

            // Tarixlər: bu gündən 3 günlük
            dtpBaslama.Value = DateTime.Today;
            dtpBitme.Value = DateTime.Today.AddDays(3);

            // Maşın siyahısına yalnız "Mövcud" maşınları qoyuruq
            foreach (Masin m in Verilenler.Masinlar)
            {
                if (m.Veziyyet == "Mövcud")
                {
                    movcudMasinlar.Add(m);
                    cmbMasin.Items.Add(m.Marka + " " + m.Model + "  (" + m.NomreNisani + ")  —  " + m.GunlukQiymet + " ₼/gün");
                }
            }

            // Müştəri siyahısını doldururuq (müştəri qeydiyyatı yalnız "Müştərilər" səhifəsindədir)
            foreach (Musteri k in Verilenler.Musteriler)
            {
                cmbMusteri.Items.Add(k.AdSoyad + "  —  " + k.Telefon);
            }

            // Müştəri daxil olubsa, müştəri özü seçilir və dəyişdirilə bilmir
            if (Verilenler.HazirkiMusteri != null)
            {
                cmbMusteri.SelectedIndex = Verilenler.Musteriler.IndexOf(Verilenler.HazirkiMusteri);
                cmbMusteri.Enabled = false;
                lblMusteri.Text = "Müştəri (siz)";
                lblBaslig.Text = "İcarəyə al";
                lblBasligAlt.Text = "Maşın və tarixləri seçin — məbləğ avtomatik hesablanır";
            }

            // Maşın əvvəlcədən seçilibsə, onu siyahıda seçirik
            // (bu, aşağıdakı cmbMasin_SelectedIndexChanged kodunu da işə salır)
            if (secilmisMasin != null)
            {
                cmbMasin.SelectedIndex = movcudMasinlar.IndexOf(secilmisMasin);
            }
        }

        // ============================================================
        // MAŞIN SEÇİLƏNDƏ və ya HƏR İKİ TARİXDƏN BİRİ DƏYİŞƏNDƏ
        // (üçü də bu eyni kodu işlədir, Designer-də bağlanıb):
        //   1) Gün sayını hesablayırıq (qaytarma tarixi - başlama tarixi, ən azı 1)
        //   2) Maşın seçilibsə: adı, məlumatı və şəkli önizləmədə göstəririk
        //   3) Endirim qaydası: 30 gün və çox 20%, 7 gün və çox 10%, daha az 0%
        //   4) Ödəniləcək məbləği hesablayıb sağdakı xülasəyə yazırıq
        // ============================================================
        private void cmbMasin_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1. Gün sayı
            gunSayi = (dtpBitme.Value.Date - dtpBaslama.Value.Date).Days;
            if (gunSayi < 1)
            {
                gunSayi = 1;
            }
            lblGunSayiDeyer.Text = gunSayi + " gün";

            // Maşın seçilməyibsə, hər yerə 0 yazırıq
            if (cmbMasin.SelectedIndex == -1)
            {
                umumiMebleg = 0;
                lblGunlukQiymetDeyer.Text = "0 ₼";
                lblAraCemDeyer.Text = "0 ₼";
                lblEndirimDeyer.Text = "yoxdur";
                lblUmumiMebleg.Text = "0 ₼";
                return;
            }

            Masin masin = movcudMasinlar[cmbMasin.SelectedIndex];

            // 2. Önizləmə (şəkli yalnız maşın dəyişəndə yenidən yükləyirik)
            lblOnizlemeAd.Text = masin.Marka + " " + masin.Model;
            lblOnizlemeMelumat.Text = masin.Il + " il  ·  " + masin.Reng + "\r\n" +
                                      masin.NomreNisani + "\r\n" +
                                      masin.Yanacaq + "  ·  " + masin.Transmissiya + "\r\n" +
                                      masin.YerSayi + " oturacaq";

            string yol = Path.Combine(Verilenler.SekilQovlugu, masin.SekilFayli);
            if (masin.SekilFayli != "" && File.Exists(yol))
            {
                if (pbOnizleme.ImageLocation != yol)
                {
                    pbOnizleme.ImageLocation = yol;
                }
                lblOnizlemeSekilYoxdur.Visible = false;
            }
            else
            {
                pbOnizleme.ImageLocation = null;
                lblOnizlemeSekilYoxdur.Visible = true;
            }

            // 3. Endirim faizi
            int faiz;
            if (gunSayi >= 30)
            {
                faiz = 20;
            }
            else if (gunSayi >= 7)
            {
                faiz = 10;
            }
            else
            {
                faiz = 0;
            }

            // 4. Məbləğ
            int araCem = masin.GunlukQiymet * gunSayi;       // endirimsiz məbləğ
            int endirim = araCem * faiz / 100;               // endirimin məbləği
            umumiMebleg = araCem - endirim;                  // ödəniləcək məbləğ

            lblGunlukQiymetDeyer.Text = masin.GunlukQiymet + " ₼";
            lblAraCemDeyer.Text = araCem + " ₼";
            if (faiz == 0)
            {
                lblEndirimDeyer.Text = "yoxdur";
            }
            else
            {
                lblEndirimDeyer.Text = "-" + endirim + " ₼  (" + faiz + "%)";
            }
            lblUmumiMebleg.Text = umumiMebleg + " ₼";
        }

        // ============================================================
        // "İcarəni təsdiqlə" DÜYMƏSİ BASILANDA:
        //   1) Maşın və müştəri seçilib-seçilmədiyini yoxlayırıq
        //   2) Tarixləri yoxlayırıq (başlama bu gündən əvvəl olmaz, qaytarma başlamadan sonra olmalıdır)
        //   3) Yeni icarə "qutusu" yaradıb məlumatları yazırıq
        //   4) İcarəni siyahıya əlavə edirik
        //   5) Maşının vəziyyətini "İcarədə" edirik
        //   6) Fayla yazırıq (Saxla) və pəncərəni bağlayırıq
        // ============================================================
        private void btnYaddaSaxla_Click(object sender, EventArgs e)
        {
            // 1. Seçim yoxlaması
            if (cmbMasin.SelectedIndex == -1)
            {
                MessageBox.Show("Zəhmət olmasa maşın seçin.", "Xəta");
                return;
            }
            if (cmbMusteri.SelectedIndex == -1)
            {
                MessageBox.Show("Zəhmət olmasa müştəri seçin.", "Xəta");
                return;
            }

            // 2. Tarix yoxlaması
            if (dtpBaslama.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Başlama tarixi keçmişdə ola bilməz.", "Xəta");
                dtpBaslama.Focus();
                return;
            }
            if (dtpBitme.Value.Date <= dtpBaslama.Value.Date)
            {
                MessageBox.Show("Qaytarılma tarixi başlama tarixindən sonra olmalıdır.", "Xəta");
                dtpBitme.Focus();
                return;
            }

            // 3. Seçilmiş maşın və müştəri
            Masin masin = movcudMasinlar[cmbMasin.SelectedIndex];
            Musteri musteri = Verilenler.Musteriler[cmbMusteri.SelectedIndex];

            // 4. Yeni icarə
            Icare icare = new Icare();
            // Yeni Id: ən böyük Id + 1
            int enBoyukId = 0;
            foreach (Icare i in Verilenler.Icareler)
            {
                if (i.Id > enBoyukId) enBoyukId = i.Id;
            }
            icare.Id = enBoyukId + 1;
            icare.MasinId = masin.Id;
            icare.MusteriId = musteri.Id;
            icare.BaslamaTarixi = dtpBaslama.Value.Date;
            icare.BitmeTarixi = dtpBitme.Value.Date;
            icare.GunSayi = gunSayi;
            icare.UmumiMebleg = umumiMebleg;
            icare.Aktivdir = true;
            Verilenler.Icareler.Add(icare);

            // 5. Maşın artıq icarədədir
            masin.Veziyyet = "İcarədə";

            // 6. Fayla yazırıq
            Verilenler.Saxla();

            MessageBox.Show("İcarə uğurla yaradıldı!\r\n\r\n" + masin.Marka + " " + masin.Model + "  →  " + musteri.AdSoyad +
                            "\r\nÖdəniləcək məbləğ: " + umumiMebleg + " ₼", "Uğurlu");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
