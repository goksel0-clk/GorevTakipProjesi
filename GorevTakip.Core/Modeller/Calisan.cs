using GorevTakip.Core.Arayuzler;
using GorevTakip.Core.Hatalar;

namespace GorevTakip.Core.Modeller
{
    public class Calisan : IAranabilir
    {
        private static int _sonId = 0;

        private int _id;
        private string _adSoyad = string.Empty;
        private string _unvan = string.Empty;
        private readonly List<IsKalemi> _atananIsler;

        public int Id
        {
            get { return _id; }
        }

        public string AdSoyad
        {
            get { return _adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Çalışan adı soyadı boş olamaz.");
                }

                _adSoyad = value.Trim();
            }
        }

        public string Unvan
        {
            get { return _unvan; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Çalışan ünvanı boş olamaz.");
                }

                _unvan = value.Trim();
            }
        }

        public IReadOnlyList<IsKalemi> AtananIsler
        {
            get { return _atananIsler.AsReadOnly(); }
        }

        public Calisan(string adSoyad, string unvan)
        {
            AdSoyad = adSoyad;
            Unvan = unvan;

            _id = ++_sonId;
            _atananIsler = new List<IsKalemi>();
        }

        internal Calisan(int id, string adSoyad, string unvan)
        {
            if (id <= 0)
            {
                throw new GecersizIslemException("Çalışan Id değeri pozitif olmalıdır.");
            }

            AdSoyad = adSoyad;
            Unvan = unvan;

            _id = id;
            if (id > _sonId)
            {
                _sonId = id;
            }

            _atananIsler = new List<IsKalemi>();
        }

        public int TamamlanmamisIsSayisi()
        {
            int sayac = 0;
            foreach (IsKalemi isKalemi in _atananIsler)
            {
                if (isKalemi.Durum != IsDurumu.Tamamlandi)
                {
                    sayac++;
                }
            }

            return sayac;
        }

        internal void IsEkle(IsKalemi isKalemi)
        {
            if (isKalemi != null && !_atananIsler.Contains(isKalemi))
            {
                _atananIsler.Add(isKalemi);
            }
        }

        internal void IsCikar(IsKalemi isKalemi)
        {
            _atananIsler.Remove(isKalemi);
        }

        internal static void SayaciSifirla()
        {
            _sonId = 0;
        }

        public bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            string aranan = metin.Trim();
            return AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || Unvan.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);
        }

        public override string ToString()
        {
            return $"[Çalışan #{Id}] {AdSoyad} ({Unvan}) | Atanan İş: {AtananIsler.Count} (Aktif: {TamamlanmamisIsSayisi()}/5)";
        }
    }
}
