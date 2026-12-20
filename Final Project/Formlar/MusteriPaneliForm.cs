using System;
using System.Globalization;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Müştəri paneli: müştəri hesabla daxil olanda bu pəncərə açılır.
    // Solda menyu (Maşınlar, İcarələrim, Profilim), sağda səhifələr.
    // Dizayn MusteriPaneliForm.Designer.cs faylındadır.
    public partial class MusteriPaneliForm : Form
    {
        // "Hesabdan çıx" seçilibsə true olur (Program.cs bunu yoxlayır)
        public bool HesabdanCixildi = false;

        public MusteriPaneliForm()
        {
            InitializeComponent();
        }

        // ============================================================
        // PƏNCƏRƏ AÇILANDA:
        //   1) Bugünkü tarixi yuxarı sağda yazırıq
        //   2) Müştərinin adını yazırıq
        //   3) "Maşınlar" səhifəsini açırıq
        // ============================================================
        private void MusteriPaneliForm_Load(object sender, EventArgs e)
        {
            CultureInfo azerbaycanca = new CultureInfo("az-Latn-AZ");
            lblTarix.Text = DateTime.Today.ToString("dd MMMM yyyy, dddd", azerbaycanca);
            lblAdmin.Text = "👤  " + Verilenler.HazirkiIstifadeci;

            btnMasinlar_Click(null, null);
        }

        // ============================================================
        // "Maşınlar" DÜYMƏSİ:
        //   1) Bütün səhifələri gizlədirik
        //   2) Maşınlar səhifəsini göstəririk (görünən kimi özü yenilənir)
        //   3) Sarı zolağı bu düymənin yanına çəkirik
        //   4) Yuxarıdakı başlığı dəyişirik
        // ============================================================
        private void btnMasinlar_Click(object sender, EventArgs e)
        {
            masinlarSehifesi.Visible = false;
            icarelerSehifesi.Visible = false;
            profilSehifesi.Visible = false;

            masinlarSehifesi.Visible = true;

            pnlGosterici.Top = btnMasinlar.Top;
            lblSehifeBasligi.Text = "Maşınlar";
            lblSehifeAlt.Text = "Mövcud maşınlara baxın və icarəyə alın";
        }

        // "İcarələrim" DÜYMƏSİ: eyni addımlar, yalnız müştərinin öz icarələri göstərilir
        private void btnIcareler_Click(object sender, EventArgs e)
        {
            masinlarSehifesi.Visible = false;
            icarelerSehifesi.Visible = false;
            profilSehifesi.Visible = false;

            icarelerSehifesi.Visible = true;

            pnlGosterici.Top = btnIcareler.Top;
            lblSehifeBasligi.Text = "İcarələrim";
            lblSehifeAlt.Text = "Sizin aktiv və bitmiş icarələriniz";
        }

        // "Profilim" DÜYMƏSİ: müştərinin məlumatları və şifrəni dəyişmə
        private void btnProfil_Click(object sender, EventArgs e)
        {
            masinlarSehifesi.Visible = false;
            icarelerSehifesi.Visible = false;
            profilSehifesi.Visible = false;

            profilSehifesi.Visible = true;

            pnlGosterici.Top = btnProfil.Top;
            lblSehifeBasligi.Text = "Profilim";
            lblSehifeAlt.Text = "Şəxsi məlumatlarınız və şifrə";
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
