using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Halqa (donut) qrafiki: hissələrin nisbətini göstərir.
    // İstifadə:  donut.MelumatVer(new int[] {5, 2, 1}, new Color[] {Tema.Yasil, Tema.Qirmizi, Tema.Boz}, "8", "maşın");
    public class DoluluqDonut : Control
    {
        private int[] deyerler = new int[0];
        private Color[] rengler = new Color[0];
        private string merkezBasliq = "";
        private string merkezAlt = "";

        public DoluluqDonut()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        public void MelumatVer(int[] yeniDeyerler, Color[] yeniRengler, string basliq, string alt)
        {
            deyerler = yeniDeyerler;
            rengler = yeniRengler;
            merkezBasliq = basliq;
            merkezAlt = alt;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            int qalinliq = 22;
            int olcu = System.Math.Min(Width, Height) - qalinliq - 4;
            Rectangle halqa = new Rectangle((Width - olcu) / 2, (Height - olcu) / 2, olcu, olcu);

            int cem = 0;
            foreach (int d in deyerler) cem += d;

            // Boz fon halqası
            using (Pen fon = new Pen(Tema.Xett, qalinliq))
            {
                g.DrawEllipse(fon, halqa);
            }

            // Rəngli hissələr
            if (cem > 0)
            {
                float baslangic = -90;
                for (int i = 0; i < deyerler.Length; i++)
                {
                    if (deyerler[i] == 0) continue;
                    float bucaq = 360F * deyerler[i] / cem;
                    using (Pen qelem = new Pen(rengler[i], qalinliq))
                    {
                        qelem.StartCap = LineCap.Flat;
                        qelem.EndCap = LineCap.Flat;
                        // Hissələr arasında 2 dərəcə boşluq
                        float boslug = (deyerler.Length > 1 && bucaq > 6) ? 2F : 0F;
                        g.DrawArc(qelem, halqa, baslangic + boslug / 2, bucaq - boslug);
                    }
                    baslangic += bucaq;
                }
            }

            // Ortadakı yazı
            using (Font boyuk = new Font(Tema.Yazi, 22F, FontStyle.Bold))
            using (Font kicik = new Font(Tema.Yazi, 9F))
            using (SolidBrush tund = new SolidBrush(Tema.Tund))
            using (SolidBrush boz = new SolidBrush(Tema.YaziBoz))
            {
                SizeF b = g.MeasureString(merkezBasliq, boyuk);
                SizeF k = g.MeasureString(merkezAlt, kicik);
                float umumi = b.Height + k.Height - 6;
                float y = (Height - umumi) / 2;
                g.DrawString(merkezBasliq, boyuk, tund, (Width - b.Width) / 2, y);
                g.DrawString(merkezAlt, kicik, boz, (Width - k.Width) / 2, y + b.Height - 6);
            }
        }
    }
}
