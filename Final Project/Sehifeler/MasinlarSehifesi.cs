using System;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Maşınlar səhifəsi: hər maşın bir kart (MasinKarti) kimi göstərilir.
    // Dizayn MasinlarSehifesi.Designer.cs faylındadır.
    public partial class MasinlarSehifesi : UserControl
    {
        public MasinlarSehifesi()
        {
            InitializeComponent();

            // Müştəri daxil olubsa, maşın əlavə etmək düyməsi görünmür (yalnız baxır və icarəyə götürür)
            if (Verilenler.HazirkiMusteri != null)
            {
                btnYeniMasin.Visible = false;
            }
        }

        // ============================================================
        // SƏHİFƏ GÖRÜNƏNDƏ, AXTARIŞ XANASINA YAZANDA və FİLTR DƏYİŞƏNDƏ
        // (hamısı bu eyni kodu işlədir, Designer-də bağlanıb):
        //   1) Köhnə kartları silirik
        //   2) Hər maşın üçün: filtrə və axtarışa uyğundursa, yeni kart yaradırıq
        //   3) Neçə maşın tapıldığını yazırıq; heç biri yoxdursa "tapılmadı" yazısı çıxır
        // ============================================================
        private void MasinlarSehifesi_VisibleChanged(object sender, EventArgs e)
        {
            // Səhifə gizlənəndə heç nə etmirik
            if (this.Visible == false)
            {
                return;
            }

            // Kartları yenidən düzəldirik (axtarış və filtr nəzərə alınır)
            if (cmbVeziyyet.SelectedIndex == -1)
            {
                cmbVeziyyet.SelectedIndex = 0;
            }
            string axtaris = txtAxtaris.Text.Trim().ToLower();

            // 1. Köhnə kartları silirik
            while (flpMasinlar.Controls.Count > 0)
            {
                flpMasinlar.Controls[0].Dispose();
            }

            // 2. Hər maşın üçün: uyğundursa, kart yaradıb əlavə edirik
            int say = 0;
            foreach (Masin masin in Verilenler.Masinlar)
            {
                // Vəziyyət filtri (0-cı seçim "Bütün maşınlar"dır)
                if (cmbVeziyyet.SelectedIndex > 0 && masin.Veziyyet != cmbVeziyyet.Text)
                {
                    continue;
                }

                // Axtarış: marka, model və ya nömrədə varsa göstəririk
                string masinMetni = (masin.Marka + " " + masin.Model + " " + masin.NomreNisani).ToLower();
                if (axtaris != "" && masinMetni.Contains(axtaris) == false)
                {
                    continue;
                }

                MasinKarti kart = new MasinKarti(masin);
                kart.Sehife = this;
                flpMasinlar.Controls.Add(kart);
                say++;
            }

            // 3. Say və "tapılmadı" yazısı
            lblSay.Text = say + " maşın";
            lblBos.Visible = (say == 0);
            flpMasinlar.Visible = (say > 0);
        }

        // ============================================================
        // "+ Yeni maşın" DÜYMƏSİ BASILANDA:
        //   1) Boş maşın pəncərəsi açılır
        //   2) Maşın saxlanılsa, siyahını yenidən düzəldirik
        // ============================================================
        private void btnYeniMasin_Click(object sender, EventArgs e)
        {
            MasinForm form = new MasinForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                // Kartları yenidən düzəldirik (axtarış və filtr nəzərə alınır)
                if (cmbVeziyyet.SelectedIndex == -1)
                {
                    cmbVeziyyet.SelectedIndex = 0;
                }
                string axtaris = txtAxtaris.Text.Trim().ToLower();

                // 1. Köhnə kartları silirik
                while (flpMasinlar.Controls.Count > 0)
                {
                    flpMasinlar.Controls[0].Dispose();
                }

                // 2. Hər maşın üçün: uyğundursa, kart yaradıb əlavə edirik
                int say = 0;
                foreach (Masin masin in Verilenler.Masinlar)
                {
                    // Vəziyyət filtri (0-cı seçim "Bütün maşınlar"dır)
                    if (cmbVeziyyet.SelectedIndex > 0 && masin.Veziyyet != cmbVeziyyet.Text)
                    {
                        continue;
                    }

                    // Axtarış: marka, model və ya nömrədə varsa göstəririk
                    string masinMetni = (masin.Marka + " " + masin.Model + " " + masin.NomreNisani).ToLower();
                    if (axtaris != "" && masinMetni.Contains(axtaris) == false)
                    {
                        continue;
                    }

                    MasinKarti kart = new MasinKarti(masin);
                    kart.Sehife = this;
                    flpMasinlar.Controls.Add(kart);
                    say++;
                }

                // 3. Say və "tapılmadı" yazısı
                lblSay.Text = say + " maşın";
                lblBos.Visible = (say == 0);
                flpMasinlar.Visible = (say > 0);
            }
        }
    }
}
