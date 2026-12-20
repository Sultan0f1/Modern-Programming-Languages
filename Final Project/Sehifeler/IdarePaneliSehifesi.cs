using System;
using System.Drawing;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // İdarə paneli: statistika kartları, qrafiklər və aktiv icarələr cədvəli.
    // Dizayn IdarePaneliSehifesi.Designer.cs faylındadır.
    public partial class IdarePaneliSehifesi : UserControl
    {
        public IdarePaneliSehifesi()
        {
            InitializeComponent();
        }

        // ============================================================
        // SƏHİFƏ GÖRÜNƏNDƏ (menyudan "İdarə paneli" seçiləndə) bütün rəqəmlər
        // və qrafiklər yenidən hesablanır. Üç hissədən ibarətdir:
        //   1) Yuxarıdakı 4 kart və sağdakı qısa məlumat
        //   2) İki qrafik (aylıq gəlir və park vəziyyəti)
        //   3) Aktiv icarələr cədvəli
        // ============================================================
        private void IdarePaneliSehifesi_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible == false)
            {
                return;
            }

            // ---------- 1. Kartlar ----------
            int movcudMasin = 0;
            int icaredeMasin = 0;
            int temirdeMasin = 0;
            decimal qiymetlerCemi = 0;

            foreach (Masin masin in Verilenler.Masinlar)
            {
                if (masin.Veziyyet == "Mövcud") movcudMasin++;
                if (masin.Veziyyet == "İcarədə") icaredeMasin++;
                if (masin.Veziyyet == "Təmirdə") temirdeMasin++;
                qiymetlerCemi = qiymetlerCemi + masin.GunlukQiymet;
            }

            int aktivIcare = 0;
            int gecikenIcare = 0;
            int umumiGelir = 0;
            foreach (Icare icare in Verilenler.Icareler)
            {
                umumiGelir = umumiGelir + icare.UmumiMebleg;
                if (icare.Aktivdir)
                {
                    aktivIcare++;
                    // Bitmə tarixi keçibsə, icarə gecikib
                    if (icare.BitmeTarixi.Date < DateTime.Today)
                    {
                        gecikenIcare++;
                    }
                }
            }

            lblKart1Deyer.Text = Verilenler.Masinlar.Count.ToString();
            lblKart2Deyer.Text = movcudMasin.ToString();
            lblKart3Deyer.Text = aktivIcare.ToString();
            lblKart4Deyer.Text = umumiGelir + " ₼";

            lblSagMusteriDeyer.Text = Verilenler.Musteriler.Count.ToString();
            lblSagTemirdeDeyer.Text = temirdeMasin.ToString();
            lblSagGecikenDeyer.Text = gecikenIcare.ToString();

            if (Verilenler.Masinlar.Count > 0)
            {
                decimal ortaQiymet = qiymetlerCemi / Verilenler.Masinlar.Count;
                lblSagOrtaQiymetDeyer.Text = (int)ortaQiymet + " ₼";
            }
            else
            {
                lblSagOrtaQiymetDeyer.Text = "0 ₼";
            }

            // ---------- 2. Qrafiklər ----------
            // Aylıq gəlir qrafiki: son 6 ay
            string[] ayAdlari = { "Yan", "Fev", "Mar", "Apr", "May", "İyn", "İyl", "Avq", "Sen", "Okt", "Noy", "Dek" };
            string[] etiketler = new string[6];
            decimal[] gelirler = new decimal[6];

            for (int i = 0; i < 6; i++)
            {
                // i = 0 ən köhnə ay, i = 5 bu ay
                DateTime ay = DateTime.Today.AddMonths(i - 5);
                etiketler[i] = ayAdlari[ay.Month - 1];

                foreach (Icare icare in Verilenler.Icareler)
                {
                    // İcarənin məbləği başladığı ayın gəlirinə yazılır
                    if (icare.BaslamaTarixi.Year == ay.Year && icare.BaslamaTarixi.Month == ay.Month)
                    {
                        gelirler[i] = gelirler[i] + icare.UmumiMebleg;
                    }
                }
            }
            qrafikGelir.MelumatVer(etiketler, gelirler);

            // Halqa qrafiki: park vəziyyəti
            int[] say = { movcudMasin, icaredeMasin, temirdeMasin };
            Color[] rengler = { Tema.Yasil, Tema.Qirmizi, Tema.Boz };
            donutDoluluq.MelumatVer(say, rengler, Verilenler.Masinlar.Count.ToString(), "maşın");

            lblLegendMovcudDeyer.Text = movcudMasin.ToString();
            lblLegendIcaredeDeyer.Text = icaredeMasin.ToString();
            lblLegendTemirdeDeyer.Text = temirdeMasin.ToString();

            // ---------- 3. Aktiv icarələr cədvəli ----------
            dgvAktivIcareler.Rows.Clear();

            foreach (Icare icare in Verilenler.Icareler)
            {
                if (icare.Aktivdir == false) continue;

                // Maşın və müştərini Id-yə görə tapırıq
                Masin tapilanMasin = null;
                Musteri tapilanMusteri = null;
                foreach (Masin m in Verilenler.Masinlar)
                {
                    if (m.Id == icare.MasinId) tapilanMasin = m;
                }
                foreach (Musteri k in Verilenler.Musteriler)
                {
                    if (k.Id == icare.MusteriId) tapilanMusteri = k;
                }
                if (tapilanMasin == null || tapilanMusteri == null) continue;

                int qalanGun = (icare.BitmeTarixi.Date - DateTime.Today).Days;
                string qalanYazi;
                if (qalanGun < 0)
                {
                    qalanYazi = (-qalanGun) + " gün gecikib";
                }
                else
                {
                    qalanYazi = qalanGun + " gün";
                }

                int sira = dgvAktivIcareler.Rows.Add(
                    tapilanMasin.Marka + " " + tapilanMasin.Model,
                    tapilanMasin.NomreNisani,
                    tapilanMusteri.AdSoyad,
                    icare.BaslamaTarixi.ToString("dd.MM.yyyy"),
                    icare.BitmeTarixi.ToString("dd.MM.yyyy"),
                    qalanYazi,
                    icare.UmumiMebleg + " ₼");

                // Gecikən icarənin "Qalan" xanasını qırmızı yazırıq
                if (qalanGun < 0)
                {
                    dgvAktivIcareler.Rows[sira].Cells["colQalan"].Style.ForeColor = Tema.QirmiziTund;
                }
            }
        }
    }
}
