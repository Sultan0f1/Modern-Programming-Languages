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
                string yol = Verilenler.SekilYolu(masin.SekilFayli);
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
        //   1) Marka, model, nömrə boşdursa, xəta göstəririk
        //   2) "İcarədə" vəziyyətini əl ilə seçmək olmaz
        //   3) Eyni nömrə ilə başqa maşın varsa, xəta göstəririk
        //   4) Yeni maşındırsa, yeni "qutu" yaradırıq; düzəlişdirsə, köhnəsini istifadə edirik
        //   5) Xanalardakı yazıları maşının üzərinə yazırıq
        //   6) Yeni şəkil seçilibsə, Sekiller qovluğuna kopyalayırıq
        //   7) Fayla yazırıq (Saxla) və pəncərəni bağlayırıq
        // ============================================================
        private void btnYaddaSaxla_Click(object sender, EventArgs e)
        {
            // 1. Boş xana yoxlaması
            if (txtMarka.Text.Trim() == "" || txtModel.Text.Trim() == "" || txtNomre.Text.Trim() == "")
            {
                MessageBox.Show("Marka, model və nömrə nişanı mütləq doldurulmalıdır.", "Xəta");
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
                if (m != redakteMasin && m.NomreNisani.ToUpper() == txtNomre.Text.Trim().ToUpper())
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
                masin.Id = Verilenler.YeniMasinId();
                masin.SekilFayli = "";
                Verilenler.Masinlar.Add(masin);
            }
            else
            {
                masin = redakteMasin;
            }

            // 5. Yazıları maşına köçürürük
            masin.Marka = txtMarka.Text.Trim();
            masin.Model = txtModel.Text.Trim();
            masin.Il = (int)nudIl.Value;
            masin.Reng = txtReng.Text.Trim();
            masin.NomreNisani = txtNomre.Text.Trim();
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
                File.Copy(secilmisSekilYolu, Verilenler.SekilYolu(yeniAd), true);
                masin.SekilFayli = yeniAd;
            }

            // 7. Fayla yazırıq və bağlayırıq
            Verilenler.Saxla();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
