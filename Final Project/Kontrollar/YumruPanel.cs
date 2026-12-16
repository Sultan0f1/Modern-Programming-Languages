using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Künclər yumru olan panel (kart görünüşü üçün).
    // Adi Panel kimi istifadə olunur, sadəcə künclər yumrudur və incə kölgəsi var.
    public class YumruPanel : Panel
    {
        private int yumruluq = Tema.Yumruluq;

        [DefaultValue(Tema.Yumruluq)]
        public int Yumruluq
        {
            get { return yumruluq; }
            set { yumruluq = value; Invalidate(); }
        }

        public YumruPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Əvvəl hər yeri ətrafın rəngi ilə doldururuq (künclər üçün)
            Color arxa = (Parent != null) ? Parent.BackColor : Tema.Fon;
            g.Clear(arxa);

            // 2. Kölgə (aşağıya 2 piksel sürüşmüş şəffaf tünd kart)
            Rectangle kolge = new Rectangle(0, 2, Width - 1, Height - 3);
            using (GraphicsPath yol = YumruYol(kolge, yumruluq))
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(22, 17, 24, 39)))
            {
                g.FillPath(firca, yol);
            }

            // 3. Kartın özü
            Rectangle kart = new Rectangle(0, 0, Width - 1, Height - 3);
            using (GraphicsPath yol = YumruYol(kart, yumruluq))
            using (SolidBrush firca = new SolidBrush(BackColor))
            using (Pen xett = new Pen(Tema.Xett))
            {
                g.FillPath(firca, yol);
                g.DrawPath(xett, yol);
            }
        }

        // Yumru küncləri olan düzbucaqlının konturunu qaytarır
        public static GraphicsPath YumruYol(Rectangle r, int radius)
        {
            GraphicsPath yol = new GraphicsPath();
            if (radius <= 0)
            {
                yol.AddRectangle(r);
                return yol;
            }
            int d = radius * 2;
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }
    }
}
