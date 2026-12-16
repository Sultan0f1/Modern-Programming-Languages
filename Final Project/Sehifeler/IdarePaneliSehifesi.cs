using System;
using System.Drawing;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // İdarə paneli: statistika kartları, qrafiklər və aktiv icarələr cədvəli.
    // Dizayn IdarePaneliSehifesi.Designer.cs faylındadır.
    public partial class IdarePaneliSehifesi : UserControl
    {
        // Ay adlarının qısaldılmış yazılışı (1-ci ay = Yan)
        private string[] ayAdlari = { "Yan", "Fev", "Mar", "Apr", "May", "İyn", "İyl", "Avq", "Sen", "Okt", "Noy", "Dek" };

        public IdarePaneliSehifesi()
        {
            InitializeComponent();
        }

        // Səhifədəki bütün rəqəmləri və qrafikləri yenidən hesablayır
        public void Yenile()
        {
            KartlariDoldur();
            QrafikleriDoldur();
            CedveliDoldur();
        }

        // ---------------------------------------------------------------
        // 1. Yuxarıdakı 4 kart və sağdakı qısa məlumat
        // ---------------------------------------------------------------
        private void KartlariDoldur()
        {
            int movcudMasin = 0;
            int temirdeMasin = 0;
            decimal qiymetlerCemi = 0;

            foreach (Masin masin in Verilenler.Masinlar)
            {
                if (masin.Veziyyet == "Mövcud") movcudMasin++;
                if (masin.Veziyyet == "Təmirdə") temirdeMasin++;
                qiymetlerCemi = qiymetlerCemi + masin.GunlukQiymet;
            }

            int aktivIcare = 0;
            int gecikenIcare = 0;
            foreach (Icare icare in Verilenler.Icareler)
            {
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

            // Ümumi gəlir = bütün icarələrin məbləğlərinin cəmi
            int umumiGelir = 0;
            foreach (Icare icare in Verilenler.Icareler)
            {
                umumiGelir = umumiGelir + icare.UmumiMebleg;
            }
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
        }

        // ---------------------------------------------------------------
        // 2. İki qrafik
        // ---------------------------------------------------------------
        private void QrafikleriDoldur()
        {
            // --- Aylıq gəlir qrafiki: son 6 ay ---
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

            // --- Halqa qrafiki: park vəziyyəti ---
            int movcud = 0;
            int icarede = 0;
            int temirde = 0;
            foreach (Masin masin in Verilenler.Masinlar)
            {
                if (masin.Veziyyet == "Mövcud") movcud++;
                if (masin.Veziyyet == "İcarədə") icarede++;
                if (masin.Veziyyet == "Təmirdə") temirde++;
            }

            int[] say = { movcud, icarede, temirde };
            Color[] rengler = { Tema.Yasil, Tema.Qirmizi, Tema.Boz };
            donutDoluluq.MelumatVer(say, rengler, Verilenler.Masinlar.Count.ToString(), "maşın");

            lblLegendMovcudDeyer.Text = movcud.ToString();
            lblLegendIcaredeDeyer.Text = icarede.ToString();
            lblLegendTemirdeDeyer.Text = temirde.ToString();
        }

        // ---------------------------------------------------------------
        // 3. Aktiv icarələr cədvəli
        // ---------------------------------------------------------------
        private void CedveliDoldur()
        {
            dgvAktivIcareler.Rows.Clear();

            foreach (Icare icare in Verilenler.Icareler)
            {
                if (!icare.Aktivdir) continue;

                Masin masin = Verilenler.MasinTap(icare.MasinId);
                Musteri musteri = Verilenler.MusteriTap(icare.MusteriId);
                if (masin == null || musteri == null) continue;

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
                    masin.Marka + " " + masin.Model,
                    masin.NomreNisani,
                    musteri.AdSoyad,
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
