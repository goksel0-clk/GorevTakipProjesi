using GorevTakip.Core.Hatalar;

namespace GorevTakip.Core.Modeller
{
    public class Arastirma : IsKalemi
    {
        private string _konu = string.Empty;

        public string Konu
        {
            get { return _konu; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Araştırma konusu boş olamaz.");
                }

                _konu = value.Trim();
            }
        }

        public override string TurAdi
        {
            get { return "Araştırma"; }
        }

        public Arastirma(string baslik, string aciklama, string konu, DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            try
            {
                Konu = konu;
            }
            catch
            {
                SonIdGeriAl();
                throw;
            }
        }

        internal Arastirma(int id, string baslik, string aciklama, DateTime olusturmaTarihi, IsDurumu durum, string konu)
            : base(id, baslik, aciklama, olusturmaTarihi, durum)
        {
            Konu = konu;
        }

        public override int TeslimSuresiGun()
        {
            return 14;
        }

        public override bool Eslesir(string metin)
        {
            if (base.Eslesir(metin))
            {
                return true;
            }

            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            return Konu.Contains(metin.Trim(), StringComparison.CurrentCultureIgnoreCase);
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Konu: {Konu}";
        }
    }
}
