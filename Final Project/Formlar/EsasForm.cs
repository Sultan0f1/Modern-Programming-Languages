using System;
using System.IO;
using System.Globalization;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Əsas pəncərə: solda menyu, sağda səhifələr.
    // 4 səhifə dizaynda (EsasForm.Designer.cs) üst-üstə qoyulub.
    // Menyu düyməsinə basanda yalnız seçilən səhifə görünür, qalanları gizlənir.
    public partial class EsasForm : Form
    {
        // "Hesabdan çıx" seçilibsə true olur (Program.cs bunu yoxlayır)
        public bool HesabdanCixildi = false;

        public EsasForm()
        {
            InitializeComponent();
        }

        // ============================================================
        // PƏNCƏRƏ AÇILANDA:
        //   1) Bugünkü tarixi yuxarı sağda yazırıq
        //   2) Daxil olan istifadəçinin adını yazırıq
        //   3) İdarə panelini açırıq
        // ============================================================
        private void EsasForm_Load(object sender, EventArgs e)
        {
            CultureInfo azerbaycanca = new CultureInfo("az-Latn-AZ");
            lblTarix.Text = DateTime.Today.ToString("dd MMMM yyyy, dddd", azerbaycanca);
            lblAdmin.Text = "👤  " + Verilenler.HazirkiIstifadeci;

            // Profilində ad soyad yazılıbsa, istifadəçi adı əvəzinə onu göstəririk
            foreach (string setir in File.ReadAllLines(Path.Combine(Verilenler.QovluqYolu, "istifadeciler.txt")))
            {
                string[] h = setir.Split('|');
                if (h[0] == Verilenler.HazirkiIstifadeci && h.Length >= 7 && h[2] != "")
                {
                    lblAdmin.Text = "👤  " + h[2];
                }
            }

            btnIdarePaneli_Click(null, null);
        }

        // ============================================================
        // "İdarə paneli" DÜYMƏSİ:
        //   1) Bütün səhifələri gizlədirik
        //   2) İdarə panelini göstəririk (görünən kimi özü rəqəmləri yeniləyir)
        //   3) Sarı zolağı bu düymənin yanına çəkirik
        //   4) Yuxarıdakı başlığı dəyişirik
        // ============================================================
        private void btnIdarePaneli_Click(object sender, EventArgs e)
        {
            idarePaneliSehifesi.Visible = false;
            masinlarSehifesi.Visible = false;
            musterilerSehifesi.Visible = false;
            icarelerSehifesi.Visible = false;
            adminProfilSehifesi.Visible = false;

            idarePaneliSehifesi.Visible = true;

            pnlGosterici.Top = btnIdarePaneli.Top;
            lblSehifeBasligi.Text = "İdarə paneli";
            lblSehifeAlt.Text = "Ümumi vəziyyət və statistika";
        }

        // "Maşınlar" DÜYMƏSİ: eyni addımlar, yalnız Maşınlar səhifəsi açılır
        private void btnMasinlar_Click(object sender, EventArgs e)
        {
            idarePaneliSehifesi.Visible = false;
            masinlarSehifesi.Visible = false;
            musterilerSehifesi.Visible = false;
            icarelerSehifesi.Visible = false;
            adminProfilSehifesi.Visible = false;

            masinlarSehifesi.Visible = true;

            pnlGosterici.Top = btnMasinlar.Top;
            lblSehifeBasligi.Text = "Maşınlar";
            lblSehifeAlt.Text = "Avtomobil parkı — əlavə et, düzəliş et, icarəyə ver";
        }

        // "Müştərilər" DÜYMƏSİ: eyni addımlar, yalnız Müştərilər səhifəsi açılır
        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            idarePaneliSehifesi.Visible = false;
            masinlarSehifesi.Visible = false;
            musterilerSehifesi.Visible = false;
            icarelerSehifesi.Visible = false;
            adminProfilSehifesi.Visible = false;

            musterilerSehifesi.Visible = true;

            pnlGosterici.Top = btnMusteriler.Top;
            lblSehifeBasligi.Text = "Müştərilər";
            lblSehifeAlt.Text = "Müştəri qeydiyyatı — yalnız burada yeni müştəri əlavə olunur";
        }

        // "İcarələr" DÜYMƏSİ: eyni addımlar, yalnız İcarələr səhifəsi açılır
        private void btnIcareler_Click(object sender, EventArgs e)
        {
            idarePaneliSehifesi.Visible = false;
            masinlarSehifesi.Visible = false;
            musterilerSehifesi.Visible = false;
            icarelerSehifesi.Visible = false;
            adminProfilSehifesi.Visible = false;

            icarelerSehifesi.Visible = true;

            pnlGosterici.Top = btnIcareler.Top;
            lblSehifeBasligi.Text = "İcarələr";
            lblSehifeAlt.Text = "Aktiv və bitmiş icarələr, maşının qaytarılması";
        }

        // "Profilim" DÜYMƏSİ: administratorun öz məlumatları və şifrəsi
        private void btnAdminProfil_Click(object sender, EventArgs e)
        {
            idarePaneliSehifesi.Visible = false;
            masinlarSehifesi.Visible = false;
            musterilerSehifesi.Visible = false;
            icarelerSehifesi.Visible = false;
            adminProfilSehifesi.Visible = false;

            adminProfilSehifesi.Visible = true;

            pnlGosterici.Top = btnAdminProfil.Top;
            lblSehifeBasligi.Text = "Profilim";
            lblSehifeAlt.Text = "Əlaqə məlumatlarınız və şifrə";
        }

        // ============================================================
        // "Hesabdan çıx" DÜYMƏSİ:
        //   1) "Əminsiniz?" sualı verilir
        //   2) "Bəli" olsa, pəncərə bağlanır və yenidən giriş pəncərəsi açılır
        // ============================================================
        private void btnCixis_Click(object sender, EventArgs e)
        {
            DialogResult cavab = MessageBox.Show("Hesabdan çıxmaq istəyirsiniz?", "Çıxış",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cavab == DialogResult.Yes)
            {
                HesabdanCixildi = true;
                this.Close();
            }
        }
    }
}
