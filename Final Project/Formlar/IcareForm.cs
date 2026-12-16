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

            MusterileriDoldur();

            // Maşın əvvəlcədən seçilibsə, onu siyahıda seçirik
            if (secilmisMasin != null)
            {
                cmbMasin.SelectedIndex = movcudMasinlar.IndexOf(secilmisMasin);
            }

            Hesabla();
        }

        // Müştəri siyahısını doldurur
        void MusterileriDoldur()
        {
            cmbMusteri.Items.Clear();
            foreach (Musteri m in Verilenler.Musteriler)
            {
                cmbMusteri.Items.Add(m.AdSoyad + "  —  " + m.Telefon);
            }
        }

        // Gün sayını, endirimi və məbləği hesablayıb sağdakı xülasəyə yazır.
        // Maşın və ya tarix dəyişəndə çağırılır.
        void Hesabla()
        {
            // Gün sayı = qaytarma tarixi - başlama tarixi (ən azı 1 gün)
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

            // Seçilmiş maşını siyahıdan götürürük
            Masin masin = movcudMasinlar[cmbMasin.SelectedIndex];

            int araCem = masin.GunlukQiymet * gunSayi;       // endirimsiz məbləğ
            int faiz = Verilenler.EndirimFaizi(gunSayi);     // 0, 10 və ya 20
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
        // MAŞIN SEÇİLƏNDƏ:
        //   1) Maşının adı və məlumatı önizləmə panelində yazılır
        //   2) Maşının şəkli göstərilir
        //   3) Məbləğ yenidən hesablanır
        // ============================================================
        private void cmbMasin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMasin.SelectedIndex != -1)
            {
                Masin masin = movcudMasinlar[cmbMasin.SelectedIndex];

                lblOnizlemeAd.Text = masin.Marka + " " + masin.Model;
                lblOnizlemeMelumat.Text = masin.Il + " il  ·  " + masin.Reng + "\r\n" +
                                          masin.NomreNisani + "\r\n" +
                                          masin.Yanacaq + "  ·  " + masin.Transmissiya + "\r\n" +
                                          masin.YerSayi + " oturacaq";

                string yol = Verilenler.SekilYolu(masin.SekilFayli);
                if (masin.SekilFayli != "" && File.Exists(yol))
                {
                    pbOnizleme.ImageLocation = yol;
                    lblOnizlemeSekilYoxdur.Visible = false;
                }
                else
                {
                    pbOnizleme.ImageLocation = null;
                    lblOnizlemeSekilYoxdur.Visible = true;
                }
            }
            Hesabla();
        }

        // TARİXLƏRDƏN BİRİ DƏYİŞƏNDƏ: məbləğ yenidən hesablanır
        private void dtpBaslama_ValueChanged(object sender, EventArgs e)
        {
            Hesabla();
        }

        private void dtpBitme_ValueChanged(object sender, EventArgs e)
        {
            Hesabla();
        }

        // ============================================================
        // "+ Yeni" (müştəri) DÜYMƏSİ BASILANDA:
        //   1) Müştəri əlavə etmə pəncərəsi açılır
        //   2) Müştəri saxlanılsa, siyahı yenilənir
        //   3) Yeni müştəri avtomatik seçilir
        // ============================================================
        private void btnYeniMusteri_Click(object sender, EventArgs e)
        {
            MusteriForm form = new MusteriForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                MusterileriDoldur();
                cmbMusteri.SelectedIndex = Verilenler.Musteriler.IndexOf(form.YaradilanMusteri);
            }
        }

        // ============================================================
        // "İcarəni təsdiqlə" DÜYMƏSİ BASILANDA:
        //   1) Maşın və müştəri seçilib-seçilmədiyini yoxlayırıq
        //   2) Qaytarma tarixi başlama tarixindən sonra olmalıdır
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
            if (dtpBitme.Value.Date <= dtpBaslama.Value.Date)
            {
                MessageBox.Show("Qaytarılma tarixi başlama tarixindən sonra olmalıdır.", "Xəta");
                return;
            }

            // 3. Seçilmiş maşın və müştəri
            Masin masin = movcudMasinlar[cmbMasin.SelectedIndex];
            Musteri musteri = Verilenler.Musteriler[cmbMusteri.SelectedIndex];

            // 4. Yeni icarə
            Icare icare = new Icare();
            icare.Id = Verilenler.YeniIcareId();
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
