using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // İcarələr səhifəsi: bütün icarələr, filtr, yeni icarə, maşının qaytarılması, Excel.
    // Dizayn IcarelerSehifesi.Designer.cs faylındadır.
    public partial class IcarelerSehifesi : UserControl
    {
        public IcarelerSehifesi()
        {
            InitializeComponent();
        }

        // ============================================================
        // Cədvəli yeniləyir (səhifə açılanda, axtarış və ya filtr dəyişəndə çağırılır):
        //   1) Cədvəli təmizləyirik
        //   2) İcarələri sondan başa gəzirik (ən yeni yuxarıda olsun)
        //   3) Filtrə (Aktiv/Bitmiş) və axtarışa uyğun olmayanları atırıq
        //   4) Maşın və müştərinin adını tapıb sətir əlavə edirik
        //   5) Statusun yazı rəngini seçirik (yaşıl/qırmızı/boz)
        //   6) Sayı və ümumi məbləği aşağıda yazırıq
        // ============================================================
        public void Yenile()
        {
            if (cmbFiltr.SelectedIndex == -1)
            {
                cmbFiltr.SelectedIndex = 0;
            }

            string axtaris = txtAxtaris.Text.Trim().ToLower();

            dgv.Rows.Clear();
            int say = 0;
            int cem = 0;

            for (int i = Verilenler.Icareler.Count - 1; i >= 0; i--)
            {
                Icare icare = Verilenler.Icareler[i];

                // Filtr: 1 = Aktiv, 2 = Bitmiş
                if (cmbFiltr.SelectedIndex == 1 && icare.Aktivdir == false) continue;
                if (cmbFiltr.SelectedIndex == 2 && icare.Aktivdir == true) continue;

                // Maşın və müştərini tapırıq. Silinibsə "(silinib)" yazırıq.
                Masin masin = Verilenler.MasinTap(icare.MasinId);
                Musteri musteri = Verilenler.MusteriTap(icare.MusteriId);

                string masinAdi = "(silinib)";
                string nomre = "-";
                string musteriAdi = "(silinib)";
                if (masin != null)
                {
                    masinAdi = masin.Marka + " " + masin.Model;
                    nomre = masin.NomreNisani;
                }
                if (musteri != null)
                {
                    musteriAdi = musteri.AdSoyad;
                }

                // Axtarış
                string metn = (masinAdi + " " + nomre + " " + musteriAdi).ToLower();
                if (axtaris != "" && metn.Contains(axtaris) == false) continue;

                // Status yazısı
                string status;
                if (icare.Aktivdir == false)
                {
                    status = "✔ Bitib";
                }
                else if (icare.BitmeTarixi.Date < DateTime.Today)
                {
                    status = "⚠ Gecikir";
                }
                else
                {
                    status = "● Aktiv";
                }

                int sira = dgv.Rows.Add(icare.Id, masinAdi, nomre, musteriAdi,
                                        icare.BaslamaTarixi.ToString("dd.MM.yyyy"),
                                        icare.BitmeTarixi.ToString("dd.MM.yyyy"),
                                        icare.GunSayi, icare.UmumiMebleg + " ₼", status);

                // Statusun rəngi
                if (status == "✔ Bitib") dgv.Rows[sira].Cells["colStatus"].Style.ForeColor = Tema.YaziBoz;
                if (status == "⚠ Gecikir") dgv.Rows[sira].Cells["colStatus"].Style.ForeColor = Tema.QirmiziTund;
                if (status == "● Aktiv") dgv.Rows[sira].Cells["colStatus"].Style.ForeColor = Tema.YasilTund;

                say++;
                cem = cem + icare.UmumiMebleg;
            }

            lblSay.Text = say + " icarə";
            lblCemi.Text = "Göstərilən icarələrin cəmi:  " + cem + " ₼";
        }

        // AXTARIŞ XANASINA YAZANDA: cədvəli yeniləyirik
        private void txtAxtaris_TextChanged(object sender, EventArgs e)
        {
            Yenile();
        }

        // FİLTR SİYAHISINDAN SEÇİM DƏYİŞƏNDƏ: cədvəli yeniləyirik
        private void cmbFiltr_SelectedIndexChanged(object sender, EventArgs e)
        {
            Yenile();
        }

        // ============================================================
        // "+ Yeni icarə" DÜYMƏSİ BASILANDA:
        //   1) İcarə pəncərəsi açılır (maşın seçilməmiş)
        //   2) İcarə yaradılsa, cədvəl yenilənir
        // ============================================================
        private void btnYeniIcare_Click(object sender, EventArgs e)
        {
            IcareForm form = new IcareForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                Yenile();
            }
        }

        // ============================================================
        // "Maşını geri qəbul et" DÜYMƏSİ BASILANDA:
        //   1) Cədvəldə icarə seçilməyibsə, xəbərdarlıq edirik
        //   2) Seçilmiş sətrin Id-sinə görə icarəni tapırıq
        //   3) İcarə artıq bitibsə, xəbərdarlıq edirik
        //   4) "Əminsiniz?" sualı veririk
        //   5) "Bəli" olsa: icarəni bitirik (Aktivdir = false), maşını yenidən "Mövcud" edirik
        //   6) Fayla yazırıq və cədvəli yeniləyirik
        // ============================================================
        private void btnQaytar_Click(object sender, EventArgs e)
        {
            // 1. Seçim yoxlaması
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Zəhmət olmasa cədvəldən icarə seçin.", "Diqqət");
                return;
            }

            // 2. İcarəni tapırıq
            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["colId"].Value);
            Icare icare = Verilenler.IcareTap(id);

            // 3. Artıq bitibmi?
            if (icare.Aktivdir == false)
            {
                MessageBox.Show("Bu icarə artıq bitib.", "Diqqət");
                return;
            }

            // 4. Sual
            DialogResult cavab = MessageBox.Show("Maşın geri qəbul edilsin?", "Təsdiq",
                                                 MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // 5-6. Qaytarma
            if (cavab == DialogResult.Yes)
            {
                icare.Aktivdir = false;

                Masin masin = Verilenler.MasinTap(icare.MasinId);
                if (masin != null)
                {
                    masin.Veziyyet = "Mövcud";
                }

                Verilenler.Saxla();
                Yenile();
                MessageBox.Show("Maşın geri qəbul edildi və yenidən mövcuddur.", "Uğurlu");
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
            pencere.FileName = "icareler_" + DateTime.Today.ToString("yyyy-MM-dd") + ".csv";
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
