using System;
using System.IO;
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
        //   1) Yazılan ad və şifrəni oxuyuruq; boşdursa, xəbərdarlıq yazırıq
        //   2) Əvvəl idarəetmə (admin) istifadəçiləri faylında axtarırıq
        //   3) Tapılmasa, müştərilərin hesablarında axtarırıq
        //   4) Düzgündürsə pəncərəni bağlayırıq; Program.cs kimin daxil olduğuna baxıb
        //      uyğun pəncərəni (admin və ya müştəri paneli) açır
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
                return;
            }

            // 2. Admin istifadəçiləri (fayldakı hər sətir: ad|şifrə)
            bool adminDir = false;
            foreach (string setir in File.ReadAllLines(Path.Combine(Verilenler.QovluqYolu, "istifadeciler.txt")))
            {
                string[] hisse = setir.Split('|');
                if (hisse.Length >= 2 && hisse[0] == ad && hisse[1] == sifre)
                {
                    adminDir = true;
                }
            }

            // 3. Müştəri hesabları (istifadəçi adında böyük/kiçik hərf fərqi yoxdur, şifrədə var)
            Musteri tapilanMusteri = null;
            foreach (Musteri m in Verilenler.Musteriler)
            {
                if (m.IstifadeciAdi != "" && m.IstifadeciAdi.ToLower() == ad.ToLower() && m.Sifre == sifre)
                {
                    tapilanMusteri = m;
                }
            }

            // 4-5. Nəticə
            if (adminDir == true)
            {
                Verilenler.HazirkiIstifadeci = ad;
                Verilenler.HazirkiMusteri = null;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else if (tapilanMusteri != null)
            {
                Verilenler.HazirkiIstifadeci = tapilanMusteri.AdSoyad;
                Verilenler.HazirkiMusteri = tapilanMusteri;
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
        // "Qeydiyyatdan keçin" DÜYMƏSİ BASILANDA:
        //   1) Müştəri qeydiyyat pəncərəsi açılır (hesab xanaları ilə birlikdə)
        //   2) Qeydiyyat uğurlu olsa, yeni istifadəçi adı giriş xanasına yazılır
        //      və müştəri yalnız şifrəni yazıb daxil olur
        // ============================================================
        private void btnQeydiyyat_Click(object sender, EventArgs e)
        {
            MusteriForm form = new MusteriForm(null, true);
            if (form.ShowDialog() == DialogResult.OK)
            {
                // Ən son əlavə olunan müştəri siyahının sonundadır
                Musteri yeni = Verilenler.Musteriler[Verilenler.Musteriler.Count - 1];
                txtIstifadeci.Text = yeni.IstifadeciAdi;
                txtSifre.Clear();
                txtSifre.Focus();
                lblXeta.Visible = false;
                MessageBox.Show("Hesabınız yaradıldı!\r\nİndi şifrənizi yazıb daxil ola bilərsiniz.", "Uğurlu");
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
    }
}
