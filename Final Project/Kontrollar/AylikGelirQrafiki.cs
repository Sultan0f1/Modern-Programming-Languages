using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Sütunlu qrafik: hər sütun bir ayın gəliridir.
    // İstifadə:  qrafik.MelumatVer(new string[] {"Yan","Fev"}, new decimal[] {100, 250});
    public class AylikGelirQrafiki : Control
    {
        private string[] etiketler = new string[0];
        private decimal[] deyerler = new decimal[0];

        public AylikGelirQrafiki()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void MelumatVer(string[] yeniEtiketler, decimal[] yeniDeyerler)
        {
            etiketler = yeniEtiketler;
            deyerler = yeniDeyerler;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            if (deyerler.Length == 0) return;

            // Qrafikin çəkiləcəyi sahə (solda rəqəmlər, altda ay adları üçün yer qoyuruq)
            int solBosluq = 50, altBosluq = 28, ustBosluq = 22;
            Rectangle sahe = new Rectangle(solBosluq, ustBosluq, Width - solBosluq - 10, Height - ustBosluq - altBosluq);

            // Ən böyük dəyəri tapırıq və "yaxşı" yuvarlaqlaşdırırıq (məs. 870 -> 1000)
            decimal enBoyuk = 0;
            foreach (decimal d in deyerler) { if (d > enBoyuk) enBoyuk = d; }
            decimal yuxari = YuvarlaqTapavut(enBoyuk);

            using (Font kicikYazi = new Font(Tema.Yazi, 8.5F))
            using (Font deyerYazisi = new Font(Tema.Yazi, 9F, FontStyle.Bold))
            using (Pen xett = new Pen(Tema.Xett))
            using (SolidBrush boz = new SolidBrush(Tema.YaziAcig))
            {
                // Üfüqi xətlər və sol tərəfdəki rəqəmlər
                for (int i = 0; i <= 4; i++)
                {
                    int y = sahe.Bottom - sahe.Height * i / 4;
                    g.DrawLine(xett, sahe.Left, y, sahe.Right, y);
                    string yazi = (yuxari * i / 4).ToString("N0");
                    SizeF olcu = g.MeasureString(yazi, kicikYazi);
                    g.DrawString(yazi, kicikYazi, boz, sahe.Left - olcu.Width - 4, y - olcu.Height / 2);
                }

                // Sütunlar
                int say = deyerler.Length;
                float yer = (float)sahe.Width / say;
                float sutunEni = Math.Min(54, yer * 0.55F);

                for (int i = 0; i < say; i++)
                {
                    float x = sahe.Left + yer * i + (yer - sutunEni) / 2;
                    float hundurluk = (float)(deyerler[i] / yuxari) * sahe.Height;
                    if (deyerler[i] > 0 && hundurluk < 4) hundurluk = 4;

                    bool sonuncu = (i == say - 1);
                    Color rengi = sonuncu ? Tema.Esas : Color.FromArgb(253, 215, 140);

                    if (hundurluk > 0)
                    {
                        RectangleF sutun = new RectangleF(x, sahe.Bottom - hundurluk, sutunEni, hundurluk);
                        using (GraphicsPath yol = UstuYumruYol(sutun, 6))
                        using (SolidBrush firca = new SolidBrush(rengi))
                        {
                            g.FillPath(firca, yol);
                        }

                        // Sütunun üstündə məbləğ (yalnız 0-dan böyükdürsə)
                        string m = deyerler[i].ToString("N0");
                        SizeF o = g.MeasureString(m, deyerYazisi);
                        using (SolidBrush tund = new SolidBrush(Tema.Tund))
                        {
                            g.DrawString(m, deyerYazisi, tund, x + (sutunEni - o.Width) / 2, sahe.Bottom - hundurluk - o.Height - 1);
                        }
                    }

                    // Ayın adı (altda)
                    SizeF eo = g.MeasureString(etiketler[i], kicikYazi);
                    using (SolidBrush orta = new SolidBrush(Tema.YaziBoz))
                    {
                        g.DrawString(etiketler[i], kicikYazi, orta, x + (sutunEni - eo.Width) / 2, sahe.Bottom + 6);
                    }
                }
            }
        }

        // 870 -> 1000, 230 -> 250, 40 -> 50 kimi "səliqəli" yuxarı hədd tapır
        private decimal YuvarlaqTapavut(decimal deyer)
        {
            if (deyer <= 0) return 100;
            decimal addim = 10;
            while (addim * 10 < deyer) addim *= 10;
            decimal hedd = Math.Ceiling(deyer / addim) * addim;
            // hər 4 hissəyə bölünəndə səliqəli çıxsın
            while (hedd % 4 != 0) hedd += addim / 10 > 1 ? addim / 10 : 1;
            return hedd;
        }

        // Yalnız yuxarı küncləri yumru olan düzbucaqlı
        private GraphicsPath UstuYumruYol(RectangleF r, float radius)
        {
            GraphicsPath yol = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height * 2));
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddLine(r.Right, r.Y + d / 2, r.Right, r.Bottom);
            yol.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            yol.CloseFigure();
            return yol;
        }
    }
}
