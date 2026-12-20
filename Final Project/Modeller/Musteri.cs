namespace AvtomobilIcaresi
{
    // Bu sinif bir müştərinin məlumatlarını saxlayan "qutudur".
    public class Musteri
    {
        public int Id;
        public string AdSoyad;
        public string Telefon;
        public string FinKod;
        public string SurucuVesiqesi;
        public string Email;
        public string IstifadeciAdi = "";   // müştəri panelinə giriş üçün (boş = hesabı yoxdur)
        public string Sifre = "";
    }
}
