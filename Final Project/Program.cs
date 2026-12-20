using System;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    internal static class Program
    {
        // Proqram buradan başlayır
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Faylda saxlanan məlumatları yükləyirik
            Verilenler.Yukle();

            // 2. Giriş pəncərəsi -> admin üçün EsasForm, müştəri üçün MusteriPaneliForm.
            //    Hesabdan çıxılsa, yenə girişə qayıdırıq.
            while (true)
            {
                GirisForm girisFormu = new GirisForm();
                if (girisFormu.ShowDialog() != DialogResult.OK)
                {
                    break;      // Giriş pəncərəsi bağlandı - proqram bitir
                }

                if (Verilenler.HazirkiMusteri == null)
                {
                    // Admin daxil olub
                    EsasForm esasForm = new EsasForm();
                    Application.Run(esasForm);

                    if (esasForm.HesabdanCixildi == false)
                    {
                        break;  // Pəncərə X ilə bağlandı - proqram bitir
                    }
                }
                else
                {
                    // Müştəri daxil olub
                    MusteriPaneliForm musteriPaneli = new MusteriPaneliForm();
                    Application.Run(musteriPaneli);

                    if (musteriPaneli.HesabdanCixildi == false)
                    {
                        break;
                    }
                }
            }
        }
    }
}
