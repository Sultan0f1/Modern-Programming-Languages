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

        // Kartı yaradan səhifə. Kartda nəsə dəyişəndə səhifəyə deyirik: "siyahını yenilə".
        public MasinlarSehifesi Sehife;

        public MasinKarti()
        {
            InitializeComponent();
        }

        // Maşının məlumatlarını kartın üzərinə yazır
        public void MelumatlariGoster(Masin gosterilecekMasin)
        {
            masin = gosterilecekMasin;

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
            string sekilYolu = Verilenler.SekilYolu(masin.SekilFayli);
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
        //   2) İcarə yaradılsa, maşınlar siyahısı yenilənir (maşın "İcarədə" olur)
        // ============================================================
        private void btnIcareyeVer_Click(object sender, EventArgs e)
        {
            IcareForm form = new IcareForm(masin);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Sehife.Yenile();
            }
        }

        // ============================================================
        // Qələm (düzəliş) DÜYMƏSİ BASILANDA:
        //   1) Maşın pəncərəsi bu maşının məlumatı ilə açılır
        //   2) Yadda saxlanılsa, siyahı yenilənir
        // ============================================================
        private void btnDuzelis_Click(object sender, EventArgs e)
        {
            MasinForm form = new MasinForm(masin);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Sehife.Yenile();
            }
        }

        // ============================================================
        // Zibil qutusu (sil) DÜYMƏSİ BASILANDA:
        //   1) Maşının aktiv icarəsi varsa, silməyə icazə vermirik
        //   2) "Əminsiniz?" sualı veririk
        //   3) "Bəli" olsa, maşını siyahıdan silirik, fayla yazırıq, siyahını yeniləyirik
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
                Sehife.Yenile();
            }
        }
    }
}
