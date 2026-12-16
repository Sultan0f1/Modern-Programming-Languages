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
        }

        // ============================================================
        // Siyahını yeniləyir (səhifə açılanda, axtarış və ya filtr dəyişəndə çağırılır):
        //   1) Köhnə kartları silirik
        //   2) Hər maşın üçün: filtrə və axtarışa uyğundursa, yeni kart yaradırıq
        //   3) Kartı maşın məlumatı ilə doldurub siyahıya əlavə edirik
        //   4) Neçə maşın tapıldığını yazırıq; heç biri yoxdursa "tapılmadı" yazısı çıxır
        // ============================================================
        public void Yenile()
        {
            // Filtr hələ seçilməyibsə, "Bütün maşınlar" seçirik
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

                // 2-3. Yeni kart
                MasinKarti kart = new MasinKarti();
                kart.Sehife = this;
                kart.MelumatlariGoster(masin);
                flpMasinlar.Controls.Add(kart);
                say++;
            }

            // 4. Say
            lblSay.Text = say + " maşın";
            lblBos.Visible = (say == 0);
            flpMasinlar.Visible = (say > 0);
        }

        // AXTARIŞ XANASINA YAZANDA: siyahını yeniləyirik
        private void txtAxtaris_TextChanged(object sender, EventArgs e)
        {
            Yenile();
        }

        // VƏZİYYƏT SİYAHISINDAN SEÇİM DƏYİŞƏNDƏ: siyahını yeniləyirik
        private void cmbVeziyyet_SelectedIndexChanged(object sender, EventArgs e)
        {
            Yenile();
        }

        // ============================================================
        // "+ Yeni maşın" DÜYMƏSİ BASILANDA:
        //   1) Boş maşın pəncərəsi açılır
        //   2) Maşın saxlanılsa, siyahı yenilənir
        // ============================================================
        private void btnYeniMasin_Click(object sender, EventArgs e)
        {
            MasinForm form = new MasinForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Yenile();
            }
        }
    }
}
