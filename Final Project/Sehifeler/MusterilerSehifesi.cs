using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Müştərilər səhifəsi: cədvəl, axtarış, əlavə et, düzəliş et, sil, Excel.
    // Dizayn MusterilerSehifesi.Designer.cs faylındadır.
    public partial class MusterilerSehifesi : UserControl
    {
        public MusterilerSehifesi()
        {
            InitializeComponent();
        }

        // ============================================================
        // SƏHİFƏ GÖRÜNƏNDƏ və AXTARIŞ XANASINA YAZANDA (Designer-də bağlanıb):
        //   1) Cədvəli təmizləyirik
        //   2) Hər müştəri üçün axtarışa uyğundursa, cədvələ sətir əlavə edirik
        //   3) Neçə müştəri tapıldığını yazırıq
        // ============================================================
        private void MusterilerSehifesi_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible == false)
            {
                return;
            }

            string axtaris = txtAxtaris.Text.Trim().ToLower();

            dgv.Rows.Clear();
            int say = 0;

            foreach (Musteri musteri in Verilenler.Musteriler)
            {
                string metn = (musteri.AdSoyad + " " + musteri.Telefon + " " + musteri.FinKod).ToLower();
                if (axtaris != "" && metn.Contains(axtaris) == false)
                {
                    continue;
                }

                // Müştərinin neçə icarəsi olduğunu sayırıq
                int icareSayi = 0;
                foreach (Icare icare in Verilenler.Icareler)
                {
                    if (icare.MusteriId == musteri.Id)
                    {
                        icareSayi++;
                    }
                }

                dgv.Rows.Add(musteri.Id, musteri.AdSoyad, musteri.Telefon, musteri.FinKod,
                             musteri.SurucuVesiqesi, musteri.Email, icareSayi);
                say++;
            }

            lblSay.Text = say + " müştəri";
        }

        // ============================================================
        // "+ Qeydiyyat" DÜYMƏSİ BASILANDA (müştəri qeydiyyatı YALNIZ buradadır):
        //   1) Boş qeydiyyat pəncərəsi açılır
        //   2) Müştəri saxlanılsa, cədvəli yenidən doldururuq
        // ============================================================
        private void btnYeniMusteri_Click(object sender, EventArgs e)
        {
            MusteriForm form = new MusteriForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                string axtaris = txtAxtaris.Text.Trim().ToLower();

                dgv.Rows.Clear();
                int say = 0;

                foreach (Musteri musteri in Verilenler.Musteriler)
                {
                    string metn = (musteri.AdSoyad + " " + musteri.Telefon + " " + musteri.FinKod).ToLower();
                    if (axtaris != "" && metn.Contains(axtaris) == false)
                    {
                        continue;
                    }

                    // Müştərinin neçə icarəsi olduğunu sayırıq
                    int icareSayi = 0;
                    foreach (Icare icare in Verilenler.Icareler)
                    {
                        if (icare.MusteriId == musteri.Id)
                        {
                            icareSayi++;
                        }
                    }

                    dgv.Rows.Add(musteri.Id, musteri.AdSoyad, musteri.Telefon, musteri.FinKod,
                                 musteri.SurucuVesiqesi, musteri.Email, icareSayi);
                    say++;
                }

                lblSay.Text = say + " müştəri";
            }
        }

        // ============================================================
        // "Düzəliş" DÜYMƏSİ BASILANDA (və ya sətrə iki dəfə klikləyəndə):
        //   1) Cədvəldə müştəri seçilməyibsə, xəbərdarlıq edirik
        //   2) Seçilmiş sətrin Id-sinə görə müştərini tapırıq
        //   3) Müştəri pəncərəsi onun məlumatı ilə açılır
        //   4) Saxlanılsa, cədvəli yenidən doldururuq
        // ============================================================
        private void btnDuzelis_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Zəhmət olmasa cədvəldən müştəri seçin.", "Diqqət");
                return;
            }

            // Seçilmiş müştərini Id-yə görə tapırıq
            int secilenId = Convert.ToInt32(dgv.SelectedRows[0].Cells["colId"].Value);
            Musteri secilenMusteri = null;
            foreach (Musteri m in Verilenler.Musteriler)
            {
                if (m.Id == secilenId)
                {
                    secilenMusteri = m;
                }
            }

            MusteriForm form = new MusteriForm(secilenMusteri);
            if (form.ShowDialog() == DialogResult.OK)
            {
                string axtaris = txtAxtaris.Text.Trim().ToLower();

                dgv.Rows.Clear();
                int say = 0;

                foreach (Musteri musteri in Verilenler.Musteriler)
                {
                    string metn = (musteri.AdSoyad + " " + musteri.Telefon + " " + musteri.FinKod).ToLower();
                    if (axtaris != "" && metn.Contains(axtaris) == false)
                    {
                        continue;
                    }

                    // Müştərinin neçə icarəsi olduğunu sayırıq
                    int icareSayi = 0;
                    foreach (Icare icare in Verilenler.Icareler)
                    {
                        if (icare.MusteriId == musteri.Id)
                        {
                            icareSayi++;
                        }
                    }

                    dgv.Rows.Add(musteri.Id, musteri.AdSoyad, musteri.Telefon, musteri.FinKod,
                                 musteri.SurucuVesiqesi, musteri.Email, icareSayi);
                    say++;
                }

                lblSay.Text = say + " müştəri";
            }
        }

        // Cədvəldə sətrə iki dəfə klikləyəndə də düzəliş açılır
        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnDuzelis_Click(sender, e);
            }
        }

        // ============================================================
        // "Sil" DÜYMƏSİ BASILANDA:
        //   1) Cədvəldə müştəri seçilməyibsə, xəbərdarlıq edirik
        //   2) Müştərinin aktiv icarəsi varsa, silməyə icazə vermirik
        //   3) "Əminsiniz?" sualı veririk
        //   4) "Bəli" olsa, müştərini siyahıdan silirik, fayla yazırıq, cədvəli yenidən doldururuq
        // ============================================================
        private void btnSil_Click(object sender, EventArgs e)
        {
            // 1. Seçim yoxlaması
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Zəhmət olmasa cədvəldən müştəri seçin.", "Diqqət");
                return;
            }

            int silinenId = Convert.ToInt32(dgv.SelectedRows[0].Cells["colId"].Value);
            Musteri silinenMusteri = null;
            foreach (Musteri m in Verilenler.Musteriler)
            {
                if (m.Id == silinenId)
                {
                    silinenMusteri = m;
                }
            }

            // 2. Aktiv icarə yoxlaması
            foreach (Icare i in Verilenler.Icareler)
            {
                if (i.MusteriId == silinenMusteri.Id && i.Aktivdir == true)
                {
                    MessageBox.Show("Bu müştərinin aktiv icarəsi var. Əvvəlcə maşını geri qəbul edin.", "Silmək olmur");
                    return;
                }
            }

            // 3-4. Sual və silmə
            DialogResult cavab = MessageBox.Show(silinenMusteri.AdSoyad + " silinsin?", "Təsdiq",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cavab == DialogResult.Yes)
            {
                Verilenler.Musteriler.Remove(silinenMusteri);
                Verilenler.Saxla();

                string axtaris = txtAxtaris.Text.Trim().ToLower();

                dgv.Rows.Clear();
                int say = 0;

                foreach (Musteri musteri in Verilenler.Musteriler)
                {
                    string metn = (musteri.AdSoyad + " " + musteri.Telefon + " " + musteri.FinKod).ToLower();
                    if (axtaris != "" && metn.Contains(axtaris) == false)
                    {
                        continue;
                    }

                    // Müştərinin neçə icarəsi olduğunu sayırıq
                    int icareSayi = 0;
                    foreach (Icare icare in Verilenler.Icareler)
                    {
                        if (icare.MusteriId == musteri.Id)
                        {
                            icareSayi++;
                        }
                    }

                    dgv.Rows.Add(musteri.Id, musteri.AdSoyad, musteri.Telefon, musteri.FinKod,
                                 musteri.SurucuVesiqesi, musteri.Email, icareSayi);
                    say++;
                }

                lblSay.Text = say + " müştəri";
            }
        }

        // ============================================================
        // "Excel" DÜYMƏSİ BASILANDA:
        //   1) Cədvəl boşdursa, xəbərdarlıq edirik
        //   2) Faylı harada saxlayacağımızı soruşuruq
        //   3) Birinci sətrə cədvəlin başlıqlarını yazırıq
        //   4) Sonra hər cədvəl sətrini bir sətir kimi yazırıq (xanalar ; ilə ayrılır)
        //   5) Faylı yadda saxlayırıq və istəsə Excel-də açırıq
        // ============================================================
        private void btnExcel_Click(object sender, EventArgs e)
        {
            // 1. Cədvəl boşdurmu?
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Cədvəl boşdur, yazılacaq məlumat yoxdur.", "Diqqət");
                return;
            }

            // 2. Harada saxlayaq?
            SaveFileDialog pencere = new SaveFileDialog();
            pencere.Filter = "Excel üçün CSV faylı|*.csv";
            pencere.FileName = "musteriler_" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv";
            if (pencere.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            List<string> setirler = new List<string>();
            setirler.Add("sep=;");      // Excel-ə deyir ki, xanalar ; ilə ayrılıb

            // 3. Başlıqlar
            string basliqlar = "";
            foreach (DataGridViewColumn sutun in dgv.Columns)
            {
                basliqlar = basliqlar + sutun.HeaderText + ";";
            }
            setirler.Add(basliqlar);

            // 4. Cədvəl sətirləri
            foreach (DataGridViewRow sira in dgv.Rows)
            {
                string setir = "";
                foreach (DataGridViewCell xana in sira.Cells)
                {
                    setir = setir + Convert.ToString(xana.Value).Replace(";", ",") + ";";
                }
                setirler.Add(setir);
            }

            // 5. Yazırıq (UTF8 = Azərbaycan hərfləri Excel-də düzgün görünsün)
            File.WriteAllLines(pencere.FileName, setirler, new UTF8Encoding(true));

            DialogResult cavab = MessageBox.Show("Hesabat yadda saxlandı.\r\n\r\nİndi Excel-də açmaq istəyirsiniz?",
                                                 "Uğurlu", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (cavab == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
            }
        }
    }
}
