using System;
using System.IO;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Müştəri QEYDİYYATI və düzəliş pəncərəsi (yalnız Müştərilər səhifəsindən açılır).
    // Dizayn MusteriForm.Designer.cs faylındadır.
    public partial class MusteriForm : Form
    {
        // Düzəliş edilən müştəri. null olarsa, yeni müştəri əlavə edirik.
        Musteri redakteMusteri;

        // true olarsa: müştəri özü hesab açır (istifadəçi adı və şifrə də yazılır).
        // false olarsa: admin müştəri qeydiyyatı edir / düzəliş edir (hesab xanaları gizlidir).
        bool hesabAcilir = false;

        // Admin üçün:   new MusteriForm(null)  və ya  new MusteriForm(musteri)
        public MusteriForm(Musteri musteri) : this(musteri, false)
        {
        }

        // Giriş pəncərəsindən müştəri hesabı açmaq üçün:  new MusteriForm(null, true)
        public MusteriForm(Musteri musteri, bool hesabAcmaq)
        {
            InitializeComponent();
            redakteMusteri = musteri;
            hesabAcilir = hesabAcmaq;

            if (hesabAcilir == true)
            {
                // Hesab xanalarını göstəririk
                pnlHesab.Visible = true;
                lblBaslig.Text = "Hesab aç";
                lblBasligAlt.Text = "Qeydiyyatdan keçin və müştəri panelinə daxil olun";
                this.Text = "Hesab aç";
                btnYaddaSaxla.Text = "✔ Qeydiyyatdan keç";
            }
            else
            {
                // Hesab xanaları lazım deyil: pəncərəni qısaldırıq
                this.ClientSize = new System.Drawing.Size(560, 520);
            }

            // Düzəlişdirsə, xanaları müştərinin məlumatı ilə doldururuq
            if (musteri != null)
            {
                lblBaslig.Text = "Müştəriyə düzəliş et";
                lblBasligAlt.Text = musteri.AdSoyad;
                this.Text = "Müştəriyə düzəliş et";

                txtAdSoyad.Text = musteri.AdSoyad;
                txtTelefon.Text = musteri.Telefon;
                txtEmail.Text = musteri.Email;
                txtFin.Text = musteri.FinKod;
                txtVesiqe.Text = musteri.SurucuVesiqesi;
            }
        }

        // ============================================================
        // "Yadda saxla" DÜYMƏSİ BASILANDA (hər xana ayrı-ayrı yoxlanılır;
        // səhv varsa mesaj göstərilir, həmin xanaya keçilir və dayanılır):
        //   1) Ad Soyad  - yalnız hərf və boşluq, ad və soyad ayrı yazılıb
        //   2) Telefon   - Azərbaycan nömrəsi (məs. 050 123 45 67), operator kodu yoxlanır
        //   3) E-poçt    - boş ola bilər; yazılıbsa düzgün formatda olmalıdır
        //   4) FİN kod   - düz 7 simvol: böyük hərf və rəqəm
        //   5) Vəsiqə    - 2 hərf + 6 rəqəm (məs. AA123456)
        //   5.1) Hesab açılırsa: istifadəçi adı (4-20 simvol), şifrə (6+ simvol, hərf+rəqəm), şifrə təkrarı
        //   6) Eyni FİN / telefon / vəsiqə başqa müştəridə varsa, xəta
        //   7) Yeni müştəri yaradırıq (və ya köhnəni düzəldirik), fayla yazırıq, bağlayırıq
        // ============================================================
        private void btnYaddaSaxla_Click(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string email = txtEmail.Text.Trim();
            string fin = txtFin.Text.Trim().ToUpper();
            string vesiqe = txtVesiqe.Text.Trim().ToUpper();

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
                MessageBox.Show("Həm ad, həm soyad yazın. Məsələn: Əli Məmmədov", "Xəta");
                txtAdSoyad.Focus();
                return;
            }
            if (adSoyad.Length < 5)
            {
                MessageBox.Show("Ad Soyad çox qısadır.", "Xəta");
                txtAdSoyad.Focus();
                return;
            }

            // ---------- 2. Telefon ----------
            if (telefon == "")
            {
                MessageBox.Show("Telefon nömrəsi boş ola bilməz.", "Xəta");
                txtTelefon.Focus();
                return;
            }
            // Yalnız rəqəmləri ayırırıq; rəqəm, boşluq, + - ( ) xaricində simvol olarsa xəta veririk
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
            // 994501234567 (12 rəqəm) və ya 0501234567 (10 rəqəm) qəbul olunur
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
            // Operator kodu (ilk 2 rəqəm) Azərbaycan operatorlarından biri olmalıdır
            string operatorKodu = son9.Substring(0, 2);
            if ("50 51 55 60 70 77 99 10".Contains(operatorKodu) == false)
            {
                MessageBox.Show("Operator kodu yanlışdır (" + operatorKodu + ").\nMümkün kodlar: 50, 51, 55, 60, 70, 77, 99, 10", "Xəta");
                txtTelefon.Focus();
                return;
            }
            // Telefonu vahid şəkildə yazırıq: +994 50 123 45 67
            telefon = "+994 " + son9.Substring(0, 2) + " " + son9.Substring(2, 3) + " " + son9.Substring(5, 2) + " " + son9.Substring(7, 2);

            // ---------- 3. E-poçt (boş ola bilər) ----------
            if (email != "")
            {
                int etIsaresi = email.IndexOf('@');
                bool emailDuzgundur = true;

                if (email.Contains(" ")) emailDuzgundur = false;                       // boşluq olmaz
                if (etIsaresi < 1) emailDuzgundur = false;                             // @ yoxdur və ya birinci simvoldur
                if (email.IndexOf('@') != email.LastIndexOf('@')) emailDuzgundur = false;   // ikinci @ olmaz
                if (etIsaresi >= 1)
                {
                    string domen = email.Substring(etIsaresi + 1);                     // @-dən sonrakı hissə
                    if (domen.Contains(".") == false) emailDuzgundur = false;          // nöqtə olmalıdır
                    if (domen.StartsWith(".") || domen.EndsWith(".")) emailDuzgundur = false;
                }

                if (emailDuzgundur == false)
                {
                    MessageBox.Show("E-poçt düzgün deyil. Məsələn: ad@mail.az", "Xəta");
                    txtEmail.Focus();
                    return;
                }
            }

            // ---------- 4. FİN kod ----------
            if (fin.Length != 7)
            {
                MessageBox.Show("FİN kod düz 7 simvoldan ibarət olmalıdır (məsələn 5ABC7K1).", "Xəta");
                txtFin.Focus();
                return;
            }
            foreach (char c in fin)
            {
                bool herfdir = (c >= 'A' && c <= 'Z');
                bool reqemdir = (c >= '0' && c <= '9');
                if (herfdir == false && reqemdir == false)
                {
                    MessageBox.Show("FİN kodda yalnız ingilis hərfləri (A-Z) və rəqəmlər ola bilər.", "Xəta");
                    txtFin.Focus();
                    return;
                }
            }

            // ---------- 5. Sürücülük vəsiqəsi: 2 hərf + 6 rəqəm ----------
            bool vesiqeDuzgundur = true;
            if (vesiqe.Length != 8)
            {
                vesiqeDuzgundur = false;
            }
            else
            {
                for (int n = 0; n < 8; n++)
                {
                    char c = vesiqe[n];
                    if (n < 2)
                    {
                        if (c < 'A' || c > 'Z') vesiqeDuzgundur = false;
                    }
                    else
                    {
                        if (c < '0' || c > '9') vesiqeDuzgundur = false;
                    }
                }
            }
            if (vesiqeDuzgundur == false)
            {
                MessageBox.Show("Sürücülük vəsiqəsi düzgün deyil. Format: 2 hərf + 6 rəqəm (məsələn AA123456).", "Xəta");
                txtVesiqe.Focus();
                return;
            }

            // ---------- 5.1. Hesab məlumatları (yalnız hesab açılanda) ----------
            string istifadeci = txtIstifadeci.Text.Trim();
            string sifre = txtSifre.Text;
            if (hesabAcilir == true)
            {
                // İstifadəçi adı: 4-20 simvol; yalnız ingilis hərfi, rəqəm, "_" və "."
                if (istifadeci.Length < 4 || istifadeci.Length > 20)
                {
                    MessageBox.Show("İstifadəçi adı 4-dən 20 simvola qədər olmalıdır.", "Xəta");
                    txtIstifadeci.Focus();
                    return;
                }
                foreach (char c in istifadeci)
                {
                    bool herfdir = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
                    bool reqemdir = (c >= '0' && c <= '9');
                    if (herfdir == false && reqemdir == false && c != '_' && c != '.')
                    {
                        MessageBox.Show("İstifadəçi adında yalnız ingilis hərfləri, rəqəm, \"_\" və \".\" ola bilər (boşluq olmaz).", "Xəta");
                        txtIstifadeci.Focus();
                        return;
                    }
                }

                // Şifrə: ən azı 6 simvol, boşluq yoxdur, ən azı 1 hərf və 1 rəqəm
                if (sifre.Length < 6)
                {
                    MessageBox.Show("Şifrə ən azı 6 simvol olmalıdır.", "Xəta");
                    txtSifre.Focus();
                    return;
                }
                bool hecOlmasaBirHerf = false;
                bool hecOlmasaBirReqem = false;
                foreach (char c in sifre)
                {
                    if (c == ' ')
                    {
                        MessageBox.Show("Şifrədə boşluq ola bilməz.", "Xəta");
                        txtSifre.Focus();
                        return;
                    }
                    if (char.IsLetter(c)) hecOlmasaBirHerf = true;
                    if (char.IsDigit(c)) hecOlmasaBirReqem = true;
                }
                if (hecOlmasaBirHerf == false || hecOlmasaBirReqem == false)
                {
                    MessageBox.Show("Şifrədə həm hərf, həm rəqəm olmalıdır.", "Xəta");
                    txtSifre.Focus();
                    return;
                }
                if (txtSifre2.Text != sifre)
                {
                    MessageBox.Show("Şifrə ilə təkrarı eyni deyil.", "Xəta");
                    txtSifre2.Focus();
                    return;
                }

                // İstifadəçi adı artıq götürülübmü? (həm müştərilər, həm admin faylı yoxlanılır)
                foreach (Musteri m in Verilenler.Musteriler)
                {
                    if (m.IstifadeciAdi != "" && m.IstifadeciAdi.ToLower() == istifadeci.ToLower())
                    {
                        MessageBox.Show("Bu istifadəçi adı artıq götürülüb. Başqa ad seçin.", "Xəta");
                        txtIstifadeci.Focus();
                        return;
                    }
                }
                foreach (string setir in File.ReadAllLines(Path.Combine(Verilenler.QovluqYolu, "istifadeciler.txt")))
                {
                    if (setir.Split('|')[0].ToLower() == istifadeci.ToLower())
                    {
                        MessageBox.Show("Bu istifadəçi adı artıq götürülüb. Başqa ad seçin.", "Xəta");
                        txtIstifadeci.Focus();
                        return;
                    }
                }
            }

            // ---------- 6. Təkrar yoxlaması ----------
            foreach (Musteri m in Verilenler.Musteriler)
            {
                if (m == redakteMusteri)
                {
                    continue;       // düzəliş edəndə müştəri özü ilə müqayisə olunmur
                }
                if (m.FinKod == fin)
                {
                    MessageBox.Show("Bu FİN kodla müştəri artıq var: " + m.AdSoyad, "Xəta");
                    txtFin.Focus();
                    return;
                }
                if (m.Telefon == telefon)
                {
                    MessageBox.Show("Bu telefon nömrəsi ilə müştəri artıq var: " + m.AdSoyad, "Xəta");
                    txtTelefon.Focus();
                    return;
                }
                if (m.SurucuVesiqesi == vesiqe)
                {
                    MessageBox.Show("Bu vəsiqə nömrəsi ilə müştəri artıq var: " + m.AdSoyad, "Xəta");
                    txtVesiqe.Focus();
                    return;
                }
            }

            // ---------- 7. Yeni və ya köhnə müştəri ----------
            Musteri musteri;
            if (redakteMusteri == null)
            {
                musteri = new Musteri();
                // Yeni Id: ən böyük Id + 1
                int enBoyukId = 0;
                foreach (Musteri m in Verilenler.Musteriler)
                {
                    if (m.Id > enBoyukId) enBoyukId = m.Id;
                }
                musteri.Id = enBoyukId + 1;
                Verilenler.Musteriler.Add(musteri);
            }
            else
            {
                musteri = redakteMusteri;
            }

            musteri.AdSoyad = adSoyad;
            musteri.Telefon = telefon;
            musteri.Email = email;
            musteri.FinKod = fin;
            musteri.SurucuVesiqesi = vesiqe;
            if (hesabAcilir == true)
            {
                musteri.IstifadeciAdi = istifadeci;
                musteri.Sifre = sifre;
            }

            Verilenler.Saxla();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
