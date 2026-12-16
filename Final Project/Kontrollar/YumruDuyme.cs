using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AvtomobilIcaresi
{
    // Künclər yumru olan düymə. Adi Button kimi istifadə olunur.
    // Rəngləri adi düymədəki kimi təyin edilir:
    //   BackColor, ForeColor, FlatAppearance.MouseOverBackColor, FlatAppearance.MouseDownBackColor
    public class YumruDuyme : Button
    {
        private int yumruluq = 10;
        private bool uzerinde = false;
        private bool basilib = false;

        [DefaultValue(10)]
        public int Yumruluq
        {
            get { return yumruluq; }
            set { yumruluq = value; Invalidate(); }
        }

        public YumruDuyme()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(System.EventArgs e) { uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(System.EventArgs e) { uzerinde = false; basilib = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { basilib = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { basilib = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Düymənin rəngini vəziyyətə görə seçirik
            Color fon = BackColor;
            Color yazi = ForeColor;
            if (!Enabled)
            {
                fon = Tema.Xett;
                yazi = Tema.YaziAcig;
            }
            else if (basilib)
            {
                fon = FlatAppearance.MouseDownBackColor;
            }
            else if (uzerinde)
            {
                fon = FlatAppearance.MouseOverBackColor;
            }

            // Künclər üçün əvvəl ətrafın rəngi ilə doldururuq
            Color arxa = (Parent != null) ? Parent.BackColor : Tema.Fon;
            g.Clear(arxa);

            Rectangle sahe = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath yol = YumruPanel.YumruYol(sahe, yumruluq))
            using (SolidBrush firca = new SolidBrush(fon))
            {
                g.FillPath(firca, yol);
                if (FlatAppearance.BorderSize > 0)
                {
                    using (Pen xett = new Pen(FlatAppearance.BorderColor))
                    {
                        g.DrawPath(xett, yol);
                    }
                }
            }

            // Yazı
            Rectangle yaziSahesi = new Rectangle(Padding.Left, Padding.Top,
                                                 Width - Padding.Horizontal, Height - Padding.Vertical);
            TextRenderer.DrawText(g, Text, Font, yaziSahesi, yazi, YaziFormati());
        }

        // TextAlign-a görə yazının yerini seçir
        private TextFormatFlags YaziFormati()
        {
            TextFormatFlags f = TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
            switch (TextAlign)
            {
                case ContentAlignment.MiddleLeft: f |= TextFormatFlags.Left | TextFormatFlags.VerticalCenter; break;
                case ContentAlignment.MiddleRight: f |= TextFormatFlags.Right | TextFormatFlags.VerticalCenter; break;
                default: f |= TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter; break;
            }
            return f;
        }
    }
}
