using System;
using System.IO;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Bir maşını şəkli ilə birlikdə göstərən kart.
    // Dizayn MasinKarti.Designer.cs faylındadır.
    public partial class MasinKarti : YumruPanel
    {
        // Bu kartın göstərdiyi maşın
        Masin masin;

        // Kartı yaradan səhifə (silinəndən sonra səhifədəki sayı yeniləmək üçün)
        public MasinlarSehifesi Sehife;

        // Dizayner üçün boş konstruktor (Visual Studio bunu istifadə edir)
        public MasinKarti()
        {
            InitializeComponent();
        }

        // Proqramın istifadə etdiyi konstruktor: kartı maşının məlumatı ilə doldurur
        public MasinKarti(Masin gosterilecekMasin)
        {
            InitializeComponent();
            masin = gosterilecekMasin;

            // Müştəri daxil olubsa, düzəliş və silmə düymələri görünmür; "İcarəyə al" düyməsi genişlənir (admin üçün adı "İcarəyə ver")
            if (Verilenler.HazirkiMusteri != null)
            {
                btnDuzelis.Visible = false;
                btnSil.Visible = false;
                btnIcareyeVer.Width = 268;
                btnIcareyeVer.Text = "🔑  İcarəyə al";
            }

            lblMarkaModel.Text = masin.Marka + " " + masin.Model;
            lblIlRengNomre.Text = masin.Il + "  ·  " + masin.Reng + "  ·  " + masin.NomreNisani;
            lblYanacaq.Text = "⛽ " + masin.Yanacaq;
            lblTransmissiya.Text = "⚙ " + masin.Transmissiya;
            lblYerSayi.Text = "👤 " + masin.YerSayi + " yer";
            lblQiymet.Text = masin.GunlukQiymet + " ₼";

            // Vəziyyət nişanı: uyğun olanı göstəririk, digərlərini gizlədirik
            lblVeziyyetMovcud.Visible = (masin.Veziyyet == "Mövcud");
            lblVeziyyetIcarede.Visible = (masin.Veziyyet == "İcarədə");
            lblVeziyyetTemirde.Visible = (masin.Veziyyet == "Təmirdə");

            // Yalnız mövcud maşını icarəyə vermək olar
            btnIcareyeVer.Enabled = (masin.Veziyyet == "Mövcud");

            // Şəkli yükləyirik
            string sekilYolu = Path.Combine(Verilenler.SekilQovlugu, masin.SekilFayli);
            if (masin.SekilFayli != "" && File.Exists(sekilYolu))
            {
                pbSekil.ImageLocation = sekilYolu;
                lblSekilYoxdur.Visible = false;
            }
            else
            {
                pbSekil.ImageLocation = null;
                lblSekilYoxdur.Visible = true;
            }
        }

        // ============================================================
        // "İcarəyə ver" DÜYMƏSİ BASILANDA:
        //   1) İcarə pəncərəsi açılır, bu maşın əvvəlcədən seçilmiş olur
        //   2) İcarə yaradılsa, kartda vəziyyət "İcarədə" olur
        // ============================================================
        private void btnIcareyeVer_Click(object sender, EventArgs e)
        {
            IcareForm form = new IcareForm(masin);
            if (form.ShowDialog() == DialogResult.OK)
            {
                lblVeziyyetMovcud.Visible = (masin.Veziyyet == "Mövcud");
                lblVeziyyetIcarede.Visible = (masin.Veziyyet == "İcarədə");
                lblVeziyyetTemirde.Visible = (masin.Veziyyet == "Təmirdə");
                btnIcareyeVer.Enabled = (masin.Veziyyet == "Mövcud");
            }
        }

        // ============================================================
        // Qələm (düzəliş) DÜYMƏSİ BASILANDA:
        //   1) Maşın pəncərəsi bu maşının məlumatı ilə açılır
        //   2) Yadda saxlanılsa, kartdakı yazıları yeniləyirik
        // ============================================================
        private void btnDuzelis_Click(object sender, EventArgs e)
        {
            MasinForm form = new MasinForm(masin);
            if (form.ShowDialog() == DialogResult.OK)
            {
                lblMarkaModel.Text = masin.Marka + " " + masin.Model;
                lblIlRengNomre.Text = masin.Il + "  ·  " + masin.Reng + "  ·  " + masin.NomreNisani;
                lblYanacaq.Text = "⛽ " + masin.Yanacaq;
                lblTransmissiya.Text = "⚙ " + masin.Transmissiya;
                lblYerSayi.Text = "👤 " + masin.YerSayi + " yer";
                lblQiymet.Text = masin.GunlukQiymet + " ₼";

                lblVeziyyetMovcud.Visible = (masin.Veziyyet == "Mövcud");
                lblVeziyyetIcarede.Visible = (masin.Veziyyet == "İcarədə");
                lblVeziyyetTemirde.Visible = (masin.Veziyyet == "Təmirdə");
                btnIcareyeVer.Enabled = (masin.Veziyyet == "Mövcud");

                string sekilYolu = Path.Combine(Verilenler.SekilQovlugu, masin.SekilFayli);
                if (masin.SekilFayli != "" && File.Exists(sekilYolu))
                {
                    pbSekil.ImageLocation = sekilYolu;
                    lblSekilYoxdur.Visible = false;
                }
                else
                {
                    pbSekil.ImageLocation = null;
                    lblSekilYoxdur.Visible = true;
                }
            }
        }

        // ============================================================
        // Zibil qutusu (sil) DÜYMƏSİ BASILANDA:
        //   1) Maşının aktiv icarəsi varsa, silməyə icazə vermirik
        //   2) "Əminsiniz?" sualı veririk
        //   3) "Bəli" olsa, maşını siyahıdan silirik, fayla yazırıq, kartı yığışdırırıq
        //   4) Səhifədəki maşın sayını yeniləyirik
        // ============================================================
        private void btnSil_Click(object sender, EventArgs e)
        {
            // 1. Aktiv icarə yoxlaması
            foreach (Icare icare in Verilenler.Icareler)
            {
                if (icare.MasinId == masin.Id && icare.Aktivdir == true)
                {
                    MessageBox.Show("Bu maşın hazırda icarədədir. Əvvəlcə maşını geri qəbul edin.", "Silmək olmur");
                    return;
                }
            }

            // 2. Sual
            DialogResult cavab = MessageBox.Show(masin.Marka + " " + masin.Model + " maşınını silmək istəyirsiniz?",
                                                 "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // 3. Silmə
            if (cavab == DialogResult.Yes)
            {
                Verilenler.Masinlar.Remove(masin);
                Verilenler.Saxla();

                MasinlarSehifesi sehife = Sehife;
                this.Dispose();             // kart özünü səhifədən yığışdırır

                // 4. Səhifədəki say
                int say = sehife.flpMasinlar.Controls.Count;
                sehife.lblSay.Text = say + " maşın";
                sehife.lblBos.Visible = (say == 0);
                sehife.flpMasinlar.Visible = (say > 0);
            }
        }
    }
}
