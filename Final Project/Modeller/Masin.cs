namespace AvtomobilIcaresi
{
    // Bu sinif bir maşının məlumatlarını saxlayan "qutudur".
    // Hər maşın üçün bu qutudan bir ədəd yaradırıq.
    public class Masin
    {
        public int Id;
        public string Marka;
        public string Model;
        public int Il;
        public string Reng;
        public string NomreNisani;
        public int GunlukQiymet;
        public string Yanacaq;        // Benzin, Dizel, Hibrid, Elektrik, Qaz
        public string Transmissiya;   // Avtomat, Mexaniki
        public int YerSayi;
        public string Veziyyet;       // Mövcud, İcarədə, Təmirdə
        public string SekilFayli;     // Sekiller qovluğundakı şəklin adı
    }
}
