using System;
using System.IO;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Maşın əlavə etmək və düzəliş etmək üçün pəncərə.
    // Dizayn MasinForm.Designer.cs faylındadır.
    public partial class MasinForm : Form
    {
        // Düzəliş edilən maşın. null olarsa, yeni maşın əlavə edirik.
        Masin redakteMasin;

        // İstifadəçinin kompüterdən seçdiyi şəklin yolu
        string secilmisSekilYolu = "";

        // Yeni maşın üçün:  new MasinForm(null)
        // Düzəliş üçün:     new MasinForm(masin)
        public MasinForm(Masin masin)
        {
            InitializeComponent();
            redakteMasin = masin;

            // Başlanğıc seçimlər (yeni maşın üçün)
            cmbYanacaq.SelectedIndex = 0;
            cmbTransmissiya.SelectedIndex = 0;
            cmbVeziyyet.SelectedIndex = 0;
            lblSekilYoxdur.Visible = true;

            // Düzəlişdirsə, xanaları maşının məlumatı ilə doldururuq
            if (masin != null)
            {
                lblBaslig.Text = "Maşına düzəliş et";
                lblBasligAlt.Text = masin.Marka + " " + masin.Model + "  ·  " + masin.NomreNisani;
                this.Text = "Maşına düzəliş et";

                txtMarka.Text = masin.Marka;
                txtModel.Text = masin.Model;
                nudIl.Value = masin.Il;
                txtReng.Text = masin.Reng;
                txtNomre.Text = masin.NomreNisani;
                nudQiymet.Value = masin.GunlukQiymet;
                cmbYanacaq.Text = masin.Yanacaq;
                cmbTransmissiya.Text = masin.Transmissiya;
                nudYerSayi.Value = masin.YerSayi;
                cmbVeziyyet.Text = masin.Veziyyet;

                // İcarədə olan maşının vəziyyətini burdan dəyişmək olmaz
                if (masin.Veziyyet == "İcarədə")
                {
                    cmbVeziyyet.Enabled = false;
                }

                // Maşının şəklini göstəririk
                string yol = Path.Combine(Verilenler.SekilQovlugu, masin.SekilFayli);
                if (masin.SekilFayli != "" && File.Exists(yol))
                {
                    pbSekil.ImageLocation = yol;
                    lblSekilYoxdur.Visible = false;
                }
            }
        }

        // ============================================================
        // "Şəkil seç" DÜYMƏSİ BASILANDA:
        //   1) Fayl seçmə pəncərəsi açılır
        //   2) Şəkil seçilsə, yolunu yadda saxlayırıq
        //   3) Şəkli pəncərədə göstəririk (hələ kopyalanmır, "Yadda saxla" basanda kopyalanacaq)
        // ============================================================
        private void btnSekilSec_Click(object sender, EventArgs e)
        {
            if (ofdSekil.ShowDialog() == DialogResult.OK)
            {
                secilmisSekilYolu = ofdSekil.FileName;
                pbSekil.ImageLocation = secilmisSekilYolu;
                lblSekilYoxdur.Visible = false;
            }
        }

        // ============================================================
        // "Yadda saxla" DÜYMƏSİ BASILANDA:
        //   1) Marka, model, il, rəng və nömrə nişanını yoxlayırıq (səhvdirsə mesaj + dayanırıq)
        //   2) "İcarədə" vəziyyətini əl ilə seçmək olmaz
        //   3) Eyni nömrə ilə başqa maşın varsa, xəta göstəririk
        //   4) Yeni maşındırsa, yeni "qutu" yaradırıq; düzəlişdirsə, köhnəsini istifadə edirik
        //   5) Xanalardakı yazıları maşının üzərinə yazırıq
        //   6) Yeni şəkil seçilibsə, Sekiller qovluğuna kopyalayırıq
        //   7) Fayla yazırıq (Saxla) və pəncərəni bağlayırıq
        // ============================================================
        private void btnYaddaSaxla_Click(object sender, EventArgs e)
        {
            // 1. Hər xananı ayrı-ayrı yoxlayırıq. Səhv varsa: mesaj göstəririk, həmin xanaya keçirik, dayanırıq.
            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();
            string reng = txtReng.Text.Trim();
            string nomre = txtNomre.Text.Trim().ToUpper();

            // --- Marka: boş olmaz; yalnız hərf, rəqəm, boşluq və "-" ---
            if (marka == "")
            {
                MessageBox.Show("Marka boş ola bilməz. Məsələn: Toyota", "Xəta");
                txtMarka.Focus();
                return;
            }
            foreach (char herf in marka)
            {
                if (char.IsLetterOrDigit(herf) == false && herf != ' ' && herf != '-')
                {
                    MessageBox.Show("Markada yalnız hərf, rəqəm, boşluq və \"-\" ola bilər.", "Xəta");
                    txtMarka.Focus();
                    return;
                }
            }

            // --- Model: boş olmaz; hərf, rəqəm, boşluq, "-" və "." ---
            if (model == "")
            {
                MessageBox.Show("Model boş ola bilməz. Məsələn: Camry", "Xəta");
                txtModel.Focus();
                return;
            }
            foreach (char herf in model)
            {
                if (char.IsLetterOrDigit(herf) == false && herf != ' ' && herf != '-' && herf != '.')
                {
                    MessageBox.Show("Modeldə yalnız hərf, rəqəm, boşluq, \"-\" və \".\" ola bilər.", "Xəta");
                    txtModel.Focus();
                    return;
                }
            }

            // --- İl: gələn ildən böyük ola bilməz ---
            if (nudIl.Value > DateTime.Today.Year + 1)
            {
                MessageBox.Show("Buraxılış ili " + (DateTime.Today.Year + 1) + "-dən böyük ola bilməz.", "Xəta");
                nudIl.Focus();
                return;
            }

            // --- Rəng: boş olmaz; yalnız hərf və boşluq ---
            if (reng == "")
            {
                MessageBox.Show("Rəng boş ola bilməz. Məsələn: Ağ", "Xəta");
                txtReng.Focus();
                return;
            }
            foreach (char herf in reng)
            {
                if (char.IsLetter(herf) == false && herf != ' ')
                {
                    MessageBox.Show("Rəngdə yalnız hərf ola bilər (rəqəm və işarə olmaz).", "Xəta");
                    txtReng.Focus();
                    return;
                }
            }

            // --- Nömrə nişanı: düz 9 simvol, format 10-AB-123 ---
            //   0,1-ci simvol rəqəm | 2-ci "-" | 3,4-cü böyük hərf (A-Z) | 5-ci "-" | 6,7,8-ci rəqəm
            bool nomreDuzgundur = true;
            if (nomre.Length != 9)
            {
                nomreDuzgundur = false;
            }
            else
            {
                for (int n = 0; n < 9; n++)
                {
                    char c = nomre[n];
                    if (n == 2 || n == 5)
                    {
                        if (c != '-') nomreDuzgundur = false;
                    }
                    else if (n == 3 || n == 4)
                    {
                        if (c < 'A' || c > 'Z') nomreDuzgundur = false;
                    }
                    else
                    {
                        if (c < '0' || c > '9') nomreDuzgundur = false;
                    }
                }
            }
            if (nomreDuzgundur == false)
            {
                MessageBox.Show("Nömrə nişanı düzgün deyil. Format: 10-AB-123\n(2 rəqəm, tire, 2 hərf, tire, 3 rəqəm)", "Xəta");
                txtNomre.Focus();
                return;
            }

            // 2. "İcarədə" vəziyyətini yalnız icarə yaradılanda proqram özü verir
            bool icaradedir = (redakteMasin != null && redakteMasin.Veziyyet == "İcarədə");
            if (cmbVeziyyet.Text == "İcarədə" && icaradedir == false)
            {
                MessageBox.Show("\"İcarədə\" vəziyyəti yalnız icarə yaradılanda avtomatik verilir.", "Xəta");
                return;
            }

            // 3. Eyni nömrə yoxlaması
            foreach (Masin m in Verilenler.Masinlar)
            {
                if (m != redakteMasin && m.NomreNisani.ToUpper() == nomre)
                {
                    MessageBox.Show("Bu nömrə nişanı ilə maşın artıq var.", "Xəta");
                    return;
                }
            }

            // 4. Yeni və ya köhnə maşın
            Masin masin;
            if (redakteMasin == null)
            {
                masin = new Masin();
                // Yeni Id: ən böyük Id + 1
                int enBoyukId = 0;
                foreach (Masin m in Verilenler.Masinlar)
                {
                    if (m.Id > enBoyukId) enBoyukId = m.Id;
                }
                masin.Id = enBoyukId + 1;
                masin.SekilFayli = "";
                Verilenler.Masinlar.Add(masin);
            }
            else
            {
                masin = redakteMasin;
            }

            // 5. Yazıları maşına köçürürük
            masin.Marka = marka;
            masin.Model = model;
            masin.Il = (int)nudIl.Value;
            masin.Reng = reng;
            masin.NomreNisani = nomre;
            masin.GunlukQiymet = (int)nudQiymet.Value;
            masin.Yanacaq = cmbYanacaq.Text;
            masin.Transmissiya = cmbTransmissiya.Text;
            masin.YerSayi = (int)nudYerSayi.Value;
            masin.Veziyyet = cmbVeziyyet.Text;

            // 6. Şəkil seçilibsə, Sekiller qovluğuna kopyalayırıq
            if (secilmisSekilYolu != "")
            {
                string uzanti = Path.GetExtension(secilmisSekilYolu);       // məsələn ".jpg"
                string yeniAd = "masin_" + masin.Id + "_" + DateTime.Now.Ticks + uzanti;
                File.Copy(secilmisSekilYolu, Path.Combine(Verilenler.SekilQovlugu, yeniAd), true);
                masin.SekilFayli = yeniAd;
            }

            // 7. Fayla yazırıq və bağlayırıq
            Verilenler.Saxla();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
