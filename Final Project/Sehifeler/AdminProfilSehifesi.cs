using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Administratorun öz profil səhifəsi: əlaqə məlumatları + şifrəni dəyişmə.
    // Məlumatlar istifadeciler.txt faylında saxlanılır. Hər sətir:
    //   istifadəçi adı | şifrə | ad soyad | telefon | e-poçt | vəzifə | haqqında
    // (köhnə faylda yalnız ilk 2 xana ola bilər - bu da işləyir)
    public partial class AdminProfilSehifesi : UserControl
    {
        public AdminProfilSehifesi()
        {
            InitializeComponent();
        }

        // ============================================================
        // SƏHİFƏ GÖRÜNƏNDƏ:
        //   1) Fayldakı sətirlərdən daxil olmuş administratorun sətrini tapırıq
        //   2) Məlumatları xanalara yazırıq (olmayan xana boş qalır)
        // ============================================================
        private void AdminProfilSehifesi_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible == false)
            {
                return;
            }

            lblIstifadeciDeyer.Text = Verilenler.HazirkiIstifadeci;
            txtAdSoyad.Text = "";
            txtTelefon.Text = "";
            txtEmail.Text = "";
            txtVezife.Text = "";
            txtHaqqinda.Text = "";

            foreach (string setir in File.ReadAllLines(Path.Combine(Verilenler.QovluqYolu, "istifadeciler.txt")))
            {
                string[] h = setir.Split('|');
                if (h[0] == Verilenler.HazirkiIstifadeci)
                {
                    if (h.Length >= 7)
                    {
                        txtAdSoyad.Text = h[2];
                        txtTelefon.Text = h[3];
                        txtEmail.Text = h[4];
                        txtVezife.Text = h[5];
                        txtHaqqinda.Text = h[6];
                    }
                }
            }
        }

        // ============================================================
        // "Məlumatları yadda saxla" DÜYMƏSİ BASILANDA (hər xana yoxlanılır):
        //   1) Ad soyad: yalnız hərf və boşluq, həm ad həm soyad
        //   2) Telefon: 050 123 45 67 və ya +994 50 123 45 67, operator kodu yoxlanır
        //   3) E-poçt: boş ola bilər; yazılıbsa düzgün olmalıdır
        //   4) Vəzifə: boş ola bilər; yalnız hərf və boşluq
        //   5) Faylda öz sətrimizi tapıb yenisi ilə əvəz edirik (şifrə qalır)
        // ============================================================
        private void btnMelumatSaxla_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string email = txtEmail.Text.Trim();
            string vezife = txtVezife.Text.Trim();
            string haqqinda = txtHaqqinda.Text.Trim();

            // ---------- 1. Ad Soyad ----------
            if (adSoyad == "")
            {
                MessageBox.Show("Ad Soyad boş ola bilməz.", "Xəta");
                txtAdSoyad.Focus();
                return;
            }
            foreach (char herf in adSoyad)
            {
                if (char.IsLetter(herf) == false && herf != ' ')
                {
                    MessageBox.Show("Ad Soyad-da yalnız hərf ola bilər (rəqəm və işarə olmaz).", "Xəta");
                    txtAdSoyad.Focus();
                    return;
                }
            }
            if (adSoyad.Contains(" ") == false)
            {
                MessageBox.Show("Həm ad, həm soyad yazın. Məsələn: Vüqar Əliyev", "Xəta");
                txtAdSoyad.Focus();
                return;
            }

            // ---------- 2. Telefon ----------
            if (telefon == "")
            {
                MessageBox.Show("Əlaqə nömrəsi boş ola bilməz.", "Xəta");
                txtTelefon.Focus();
                return;
            }
            string reqemler = "";
            foreach (char c in telefon)
            {
                if (c >= '0' && c <= '9')
                {
                    reqemler = reqemler + c;
                }
                else if (c != ' ' && c != '+' && c != '-' && c != '(' && c != ')')
                {
                    MessageBox.Show("Telefonda hərf və ya yanlış işarə ola bilməz. Məsələn: 050 123 45 67", "Xəta");
                    txtTelefon.Focus();
                    return;
                }
            }
            string son9 = "";
            if (reqemler.Length == 12 && reqemler.StartsWith("994"))
            {
                son9 = reqemler.Substring(3);
            }
            else if (reqemler.Length == 10 && reqemler.StartsWith("0"))
            {
                son9 = reqemler.Substring(1);
            }
            else
            {
                MessageBox.Show("Telefon nömrəsi düzgün deyil.\nDüzgün yazılış: 050 123 45 67  və ya  +994 50 123 45 67", "Xəta");
                txtTelefon.Focus();
                return;
            }
            if ("50 51 55 60 70 77 99 10".Contains(son9.Substring(0, 2)) == false)
            {
                MessageBox.Show("Operator kodu yanlışdır.\nMümkün kodlar: 50, 51, 55, 60, 70, 77, 99, 10", "Xəta");
                txtTelefon.Focus();
                return;
            }
            telefon = "+994 " + son9.Substring(0, 2) + " " + son9.Substring(2, 3) + " " + son9.Substring(5, 2) + " " + son9.Substring(7, 2);

            // ---------- 3. E-poçt (boş ola bilər) ----------
            if (email != "")
            {
                int etIsaresi = email.IndexOf('@');
                bool emailDuzgundur = true;
                if (email.Contains(" ")) emailDuzgundur = false;
                if (etIsaresi < 1) emailDuzgundur = false;
                if (email.IndexOf('@') != email.LastIndexOf('@')) emailDuzgundur = false;
                if (etIsaresi >= 1)
                {
                    string domen = email.Substring(etIsaresi + 1);
                    if (domen.Contains(".") == false) emailDuzgundur = false;
                    if (domen.StartsWith(".") || domen.EndsWith(".")) emailDuzgundur = false;
                }
                if (emailDuzgundur == false)
                {
                    MessageBox.Show("E-poçt düzgün deyil. Məsələn: ad@mail.az", "Xəta");
                    txtEmail.Focus();
                    return;
                }
            }

            // ---------- 4. Vəzifə (boş ola bilər) ----------
            foreach (char herf in vezife)
            {
                if (char.IsLetter(herf) == false && herf != ' ')
                {
                    MessageBox.Show("Vəzifədə yalnız hərf ola bilər.", "Xəta");
                    txtVezife.Focus();
                    return;
                }
            }

            // ---------- 5. Fayla yazırıq ----------
            string yol = Path.Combine(Verilenler.QovluqYolu, "istifadeciler.txt");
            List<string> setirler = new List<string>();
            foreach (string setir in File.ReadAllLines(yol))
            {
                string[] h = setir.Split('|');
                if (h[0] == Verilenler.HazirkiIstifadeci)
                {
                    // Şifrə (h[1]) olduğu kimi qalır, qalanı yenilənir ("|" işarəsi "/" ilə əvəz olunur)
                    setirler.Add(h[0] + "|" + h[1] + "|" + adSoyad + "|" + telefon + "|" + email + "|" +
                                 vezife + "|" + haqqinda.Replace("|", "/"));
                }
                else
                {
                    setirler.Add(setir);
                }
            }
            File.WriteAllLines(yol, setirler);

            txtTelefon.Text = telefon;
            MessageBox.Show("Məlumatlarınız yadda saxlanıldı.", "Uğurlu");
        }

        // ============================================================
        // "Şifrəni dəyiş" DÜYMƏSİ BASILANDA:
        //   1) Köhnə şifrə fayldakı ilə eyni olmalıdır
        //   2) Yeni şifrə: ən azı 6 simvol, boşluqsuz, hərf + rəqəm
        //   3) Təkrarı eyni olmalıdır, köhnə ilə eyni olmamalıdır
        //   4) Faylda öz sətrimizdə şifrəni əvəz edirik
        // ============================================================
        private void btnSifreDeyis_Click(object sender, EventArgs e)
        {
            string yol = Path.Combine(Verilenler.QovluqYolu, "istifadeciler.txt");
            string yeni = txtYeniSifre.Text;

            // Hazırkı şifrəni fayldan tapırıq
            string kohneSifre = "";
            foreach (string setir in File.ReadAllLines(yol))
            {
                string[] h = setir.Split('|');
                if (h[0] == Verilenler.HazirkiIstifadeci)
                {
                    kohneSifre = h[1];
                }
            }

            // 1. Köhnə şifrə
            if (txtKohneSifre.Text != kohneSifre)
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
            if (yeni == kohneSifre)
            {
                MessageBox.Show("Yeni şifrə köhnə şifrə ilə eyni ola bilməz.", "Xəta");
                txtYeniSifre.Focus();
                return;
            }

            // 4. Fayla yazırıq (sətrin qalan hissələri olduğu kimi qalır)
            List<string> setirler = new List<string>();
            foreach (string setir in File.ReadAllLines(yol))
            {
                string[] h = setir.Split('|');
                if (h[0] == Verilenler.HazirkiIstifadeci)
                {
                    h[1] = yeni;
                    setirler.Add(string.Join("|", h));
                }
                else
                {
                    setirler.Add(setir);
                }
            }
            File.WriteAllLines(yol, setirler);

            txtKohneSifre.Clear();
            txtYeniSifre.Clear();
            txtTekrarSifre.Clear();
            MessageBox.Show("Şifrəniz dəyişdirildi.", "Uğurlu");
        }
    }
}
