using System;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Müştəri əlavə etmək və düzəliş etmək üçün pəncərə.
    // Dizayn MusteriForm.Designer.cs faylındadır.
    public partial class MusteriForm : Form
    {
        // Düzəliş edilən müştəri. null olarsa, yeni müştəri əlavə edirik.
        Musteri redakteMusteri;

        // Yeni əlavə olunan müştəri (İcarə pəncərəsi bunu istifadə edir)
        public Musteri YaradilanMusteri = null;

        // Yeni müştəri üçün:  new MusteriForm(null)
        // Düzəliş üçün:       new MusteriForm(musteri)
        public MusteriForm(Musteri musteri)
        {
            InitializeComponent();
            redakteMusteri = musteri;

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
        // "Yadda saxla" DÜYMƏSİ BASILANDA:
        //   1) Ulduzlu xanalar boşdursa, xəta göstəririk
        //   2) FİN kod 7 simvol olmalıdır
        //   3) Eyni FİN kodla başqa müştəri varsa, xəta göstəririk
        //   4) Yeni müştəridirsə, yeni "qutu" yaradırıq; düzəlişdirsə, köhnəsini istifadə edirik
        //   5) Xanalardakı yazıları müştərinin üzərinə yazırıq
        //   6) Fayla yazırıq (Saxla) və pəncərəni bağlayırıq
        // ============================================================
        private void btnYaddaSaxla_Click(object sender, EventArgs e)
        {
            // 1. Boş xana yoxlaması
            if (txtAdSoyad.Text.Trim() == "" || txtTelefon.Text.Trim() == "" ||
                txtFin.Text.Trim() == "" || txtVesiqe.Text.Trim() == "")
            {
                MessageBox.Show("Ulduzlu (*) xanaların hamısı doldurulmalıdır.", "Xəta");
                return;
            }

            // 2. FİN kod uzunluğu
            if (txtFin.Text.Trim().Length != 7)
            {
                MessageBox.Show("FİN kod 7 simvoldan ibarət olmalıdır.", "Xəta");
                return;
            }

            // 3. Eyni FİN kod başqa müştəridə varmı?
            foreach (Musteri m in Verilenler.Musteriler)
            {
                if (m != redakteMusteri && m.FinKod == txtFin.Text.Trim())
                {
                    MessageBox.Show("Bu FİN kodla müştəri artıq var: " + m.AdSoyad, "Xəta");
                    return;
                }
            }

            // 4. Yeni və ya köhnə müştəri
            Musteri musteri;
            if (redakteMusteri == null)
            {
                musteri = new Musteri();
                musteri.Id = Verilenler.YeniMusteriId();
                Verilenler.Musteriler.Add(musteri);
            }
            else
            {
                musteri = redakteMusteri;
            }

            // 5. Yazıları müştəriyə köçürürük
            musteri.AdSoyad = txtAdSoyad.Text.Trim();
            musteri.Telefon = txtTelefon.Text.Trim();
            musteri.Email = txtEmail.Text.Trim();
            musteri.FinKod = txtFin.Text.Trim();
            musteri.SurucuVesiqesi = txtVesiqe.Text.Trim();

            // 6. Fayla yazırıq və bağlayırıq
            Verilenler.Saxla();
            YaradilanMusteri = musteri;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
