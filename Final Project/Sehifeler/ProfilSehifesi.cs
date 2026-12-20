using System;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Müştərinin profil səhifəsi: öz məlumatları + şifrəni dəyişmə.
    // Dizayn ProfilSehifesi.Designer.cs faylındadır.
    public partial class ProfilSehifesi : UserControl
    {
        public ProfilSehifesi()
        {
            InitializeComponent();
        }

        // ============================================================
        // SƏHİFƏ GÖRÜNƏNDƏ:
        //   1) Daxil olmuş müştərinin məlumatlarını yazırıq
        //   2) Neçə icarəsi olduğunu və ümumi xərcini hesablayıb yazırıq
        // ============================================================
        private void ProfilSehifesi_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible == false || Verilenler.HazirkiMusteri == null)
            {
                return;
            }

            Musteri musteri = Verilenler.HazirkiMusteri;

            lblAdSoyadDeyer.Text = musteri.AdSoyad;
            lblIstifadeciDeyer.Text = musteri.IstifadeciAdi;
            lblTelefonDeyer.Text = musteri.Telefon;
            if (musteri.Email == "")
            {
                lblEmailDeyer.Text = "—";
            }
            else
            {
                lblEmailDeyer.Text = musteri.Email;
            }
            lblFinDeyer.Text = musteri.FinKod;
            lblVesiqeDeyer.Text = musteri.SurucuVesiqesi;

            int icareSayi = 0;
            int xerc = 0;
            foreach (Icare icare in Verilenler.Icareler)
            {
                if (icare.MusteriId == musteri.Id)
                {
                    icareSayi++;
                    xerc = xerc + icare.UmumiMebleg;
                }
            }
            lblIcareSayiDeyer.Text = icareSayi.ToString();
            lblXercDeyer.Text = xerc + " ₼";
        }

        // ============================================================
        // "Şifrəni dəyiş" DÜYMƏSİ BASILANDA:
        //   1) Köhnə şifrə düzgün yazılıb-yazılmadığını yoxlayırıq
        //   2) Yeni şifrə: ən azı 6 simvol, boşluq yoxdur, hərf + rəqəm var
        //   3) Təkrarı eyni olmalıdır, köhnə şifrə ilə eyni olmamalıdır
        //   4) Hamısı düzgündürsə, şifrəni dəyişib fayla yazırıq
        // ============================================================
        private void btnSifreDeyis_Click(object sender, EventArgs e)
        {
            Musteri musteri = Verilenler.HazirkiMusteri;
            string yeni = txtYeniSifre.Text;

            // 1. Köhnə şifrə
            if (txtKohneSifre.Text != musteri.Sifre)
            {
                MessageBox.Show("Köhnə şifrə yanlışdır.", "Xəta");
                txtKohneSifre.Focus();
                return;
            }

            // 2. Yeni şifrənin qaydaları
            if (yeni.Length < 6)
            {
                MessageBox.Show("Yeni şifrə ən azı 6 simvol olmalıdır.", "Xəta");
                txtYeniSifre.Focus();
                return;
            }
            bool herfVar = false;
            bool reqemVar = false;
            foreach (char c in yeni)
            {
                if (c == ' ')
                {
                    MessageBox.Show("Şifrədə boşluq ola bilməz.", "Xəta");
                    txtYeniSifre.Focus();
                    return;
                }
                if (char.IsLetter(c)) herfVar = true;
                if (char.IsDigit(c)) reqemVar = true;
            }
            if (herfVar == false || reqemVar == false)
            {
                MessageBox.Show("Şifrədə həm hərf, həm rəqəm olmalıdır.", "Xəta");
                txtYeniSifre.Focus();
                return;
            }

            // 3. Təkrar və köhnə ilə müqayisə
            if (txtTekrarSifre.Text != yeni)
            {
                MessageBox.Show("Yeni şifrə ilə təkrarı eyni deyil.", "Xəta");
                txtTekrarSifre.Focus();
                return;
            }
            if (yeni == musteri.Sifre)
            {
                MessageBox.Show("Yeni şifrə köhnə şifrə ilə eyni ola bilməz.", "Xəta");
                txtYeniSifre.Focus();
                return;
            }

            // 4. Dəyişib saxlayırıq
            musteri.Sifre = yeni;
            Verilenler.Saxla();

            txtKohneSifre.Clear();
            txtYeniSifre.Clear();
            txtTekrarSifre.Clear();
            MessageBox.Show("Şifrəniz dəyişdirildi.", "Uğurlu");
        }
    }
}
