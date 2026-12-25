using GorevTakip.Core.Hatalar;

namespace GorevTakip.Core.Modeller
{
    public class Gorev : IsKalemi
    {
        private int _oncelik;

        public int Oncelik
        {
            get { return _oncelik; }
            set
            {
                if (value < 1 || value > 3)
                {
                    throw new GecersizIslemException("Görev önceliği 1 (Düşük), 2 (Orta) veya 3 (Yüksek) olmalıdır.");
                }

                _oncelik = value;
            }
        }

        public string OncelikMetni
        {
            get
            {
                if (_oncelik == 3)
                {
                    return "Yüksek";
                }
                else if (_oncelik == 2)
                {
                    return "Orta";
                }
                else
                {
                    return "Düşük";
                }
            }
        }

        public override string TurAdi
        {
            get { return "Görev"; }
        }

        public Gorev(string baslik, string aciklama, int oncelik, DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            try
            {
                Oncelik = oncelik;
            }
            catch
            {
                SonIdGeriAl();
                throw;
            }
        }

        internal Gorev(int id, string baslik, string aciklama, DateTime olusturmaTarihi, IsDurumu durum, int oncelik)
            : base(id, baslik, aciklama, olusturmaTarihi, durum)
        {
            Oncelik = oncelik;
        }

        public override int TeslimSuresiGun()
        {
            if (_oncelik == 3)
            {
                return 3;
            }
            else if (_oncelik == 2)
            {
                return 7;
            }
            else
            {
                return 14;
            }
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Öncelik: {OncelikMetni} ({Oncelik})";
        }
    }
}
