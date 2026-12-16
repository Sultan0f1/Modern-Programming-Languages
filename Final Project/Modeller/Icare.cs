using System;

namespace AvtomobilIcaresi
{
    // Bu sinif bir icarə əməliyyatını saxlayan "qutudur".
    public class Icare
    {
        public int Id;
        public int MasinId;          // Hansı maşın icarəyə verilib
        public int MusteriId;        // Hansı müştəriyə verilib
        public DateTime BaslamaTarixi;
        public DateTime BitmeTarixi;
        public int GunSayi;
        public int UmumiMebleg;
        public bool Aktivdir;        // true = maşın hələ müştəridədir
    }
}
