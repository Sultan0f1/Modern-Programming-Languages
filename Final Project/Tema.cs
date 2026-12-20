using System.Drawing;

namespace AvtomobilIcaresi
{
    // ============================================================
    //  TEMA.CS  —  Proqramın BÜTÜN rəngləri və şrifti burdadır.
    //  Burda bir rəngi dəyişsəniz, proqramın hər yerində dəyişir.
    //  Rəng yazılışı:  Color.FromArgb(Qırmızı, Yaşıl, Mavi)   (0-255)
    // ============================================================
    public static class Tema
    {
        // ---------- Şrift ----------
        public const string Yazi = "Segoe UI";

        // ---------- Yumruluq (künclərin yumruluğu, piksellə) ----------
        public const int Yumruluq = 12;

        // ---------- Əsas (vurğu) rəng: sarı-narıncı ----------
        public static readonly Color Esas = Color.FromArgb(245, 158, 11);
        public static readonly Color EsasHover = Color.FromArgb(217, 119, 6);      // üzərinə gələndə
        public static readonly Color EsasBasili = Color.FromArgb(180, 83, 9);      // basılanda
        public static readonly Color EsasAcig = Color.FromArgb(254, 243, 199);     // çox açıq sarı
        public static readonly Color Qehveyi = Color.FromArgb(146, 64, 14);        // açıq sarı üstündə yazı

        // ---------- Tünd rənglər (menyu, başlıq, qara yazı) ----------
        public static readonly Color Tund = Color.FromArgb(17, 24, 39);
        public static readonly Color Qara = Color.Black;                           // menyu və başlıq paneli (tünd yox, tam qara)
        public static readonly Color TundHover = Color.FromArgb(31, 41, 55);

        // ---------- Fon və xətlər ----------
        public static readonly Color Fon = Color.FromArgb(243, 244, 246);          // səhifənin boz fonu
        public static readonly Color Ag = Color.White;                             // kartların fonu
        public static readonly Color Sahe = Color.FromArgb(249, 250, 251);         // yazı xanalarının fonu
        public static readonly Color Xett = Color.FromArgb(229, 231, 235);         // incə xətlər
        public static readonly Color XettQalin = Color.FromArgb(209, 213, 219);

        // ---------- Yazı rəngləri ----------
        public static readonly Color YaziOrta = Color.FromArgb(55, 65, 81);
        public static readonly Color YaziSoft = Color.FromArgb(75, 85, 99);
        public static readonly Color YaziBoz = Color.FromArgb(107, 114, 128);
        public static readonly Color YaziAcig = Color.FromArgb(156, 163, 175);

        // ---------- Yaşıl (mövcud, uğurlu) ----------
        public static readonly Color Yasil = Color.FromArgb(16, 185, 129);
        public static readonly Color YasilOrta = Color.FromArgb(5, 150, 105);
        public static readonly Color YasilTund = Color.FromArgb(4, 120, 87);
        public static readonly Color YasilAcig = Color.FromArgb(209, 250, 229);
        public static readonly Color YasilHover = Color.FromArgb(167, 243, 208);
        public static readonly Color YasilBasili = Color.FromArgb(110, 231, 183);

        // ---------- Qırmızı (icarədə, xəta, silmək) ----------
        public static readonly Color Qirmizi = Color.FromArgb(239, 68, 68);
        public static readonly Color QirmiziYumsaq = Color.FromArgb(248, 113, 113);
        public static readonly Color QirmiziTund = Color.FromArgb(185, 28, 28);
        public static readonly Color QirmiziAcig = Color.FromArgb(254, 226, 226);
        public static readonly Color QirmiziHover = Color.FromArgb(254, 202, 202);
        public static readonly Color QirmiziBasili = Color.FromArgb(252, 165, 165);

        // ---------- Mavi və boz ----------
        public static readonly Color Mavi = Color.FromArgb(59, 130, 246);
        public static readonly Color MaviAcig = Color.FromArgb(219, 234, 254);
        public static readonly Color Boz = Color.FromArgb(100, 116, 139);          // təmirdə
    }
}
