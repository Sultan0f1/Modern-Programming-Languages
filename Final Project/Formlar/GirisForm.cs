using System;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Giriş pəncərəsi. Dizayn GirisForm.Designer.cs faylındadır.
    // İstifadəçi adı və şifrə "Verilenler/istifadeciler.txt" faylında saxlanır.
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
        }

        // ============================================================
        // "Daxil ol" DÜYMƏSİ BASILANDA (Enter basanda da işləyir):
        //   1) Yazılan ad və şifrəni oxuyuruq
        //   2) Xanalardan biri boşdursa, xəbərdarlıq yazırıq
        //   3) Fayldakı istifadəçilərlə müqayisə edirik
        //   4) Düzgündürsə pəncərəni bağlayırıq, əsas pəncərə açılır
        //   5) Səhvdirsə, qırmızı xəta yazısı çıxır
        // ============================================================
        private void btnDaxilOl_Click(object sender, EventArgs e)
        {
            string ad = txtIstifadeci.Text.Trim();
            string sifre = txtSifre.Text;

            if (ad == "" || sifre == "")
            {
                lblXeta.Text = "⚠  İstifadəçi adı və şifrəni daxil edin";
                lblXeta.Visible = true;
            }
            else if (Verilenler.GirisYoxla(ad, sifre) == true)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblXeta.Text = "⚠  İstifadəçi adı və ya şifrə yanlışdır";
                lblXeta.Visible = true;
                txtSifre.Clear();
                txtSifre.Focus();
            }
        }

        // ============================================================
        // "Şifrəni göstər" KUTUSU DƏYİŞƏNDƏ:
        //   Seçilibsə şifrə görünür, seçilməyibsə ulduz kimi gizlənir
        // ============================================================
        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSifreGoster.Checked == true)
            {
                txtSifre.UseSystemPasswordChar = false;
            }
            else
            {
                txtSifre.UseSystemPasswordChar = true;
            }
        }

        private void lblVersiya_Click(object sender, EventArgs e)
        {

        }
    }
}
