using GorevTakip.Core.Arayuzler;
using GorevTakip.Core.Hatalar;

namespace GorevTakip.Core.Modeller
{
    public abstract class IsKalemi : IAranabilir
    {
        private static int _sonId = 0;

        private int _id;
        private string _baslik = string.Empty;
        private string _aciklama = string.Empty;
        private DateTime _olusturmaTarihi;
        private IsDurumu _durum;
        private Calisan? _atananCalisan;

        public int Id
        {
            get { return _id; }
        }

        public string Baslik
        {
            get { return _baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("İş kalemi başlığı boş olamaz.");
                }

                _baslik = value.Trim();
            }
        }

        public string Aciklama
        {
            get { return _aciklama; }
            set
            {
                _aciklama = value == null ? string.Empty : value.Trim();
            }
        }

        public DateTime OlusturmaTarihi
        {
            get { return _olusturmaTarihi; }
        }

        public IsDurumu Durum
        {
            get { return _durum; }
            internal set { _durum = value; }
        }

        public Calisan? AtananCalisan
        {
            get { return _atananCalisan; }
            internal set { _atananCalisan = value; }
        }

        public abstract string TurAdi { get; }

        public DateTime SonTarih
        {
            get { return _olusturmaTarihi.AddDays(TeslimSuresiGun()); }
        }

        protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
        {
            Baslik = baslik;
            Aciklama = aciklama;

            _id = ++_sonId;
            _olusturmaTarihi = olusturmaTarihi ?? DateTime.Now;
            _durum = IsDurumu.Yapilacak;
            _atananCalisan = null;
        }

        protected IsKalemi(int id, string baslik, string aciklama, DateTime olusturmaTarihi, IsDurumu durum)
        {
            if (id <= 0)
            {
                throw new GecersizIslemException("İş kalemi Id değeri pozitif olmalıdır.");
            }

            Baslik = baslik;
            Aciklama = aciklama;

            _id = id;
            if (id > _sonId)
            {
                _sonId = id;
            }

            _olusturmaTarihi = olusturmaTarihi;
            _durum = durum;
            _atananCalisan = null;
        }

        public abstract int TeslimSuresiGun();

        public bool GeciktiMi()
        {
            return Durum != IsDurumu.Tamamlandi && DateTime.Now.Date > SonTarih.Date;
        }

        public int GecikenGunSayisi()
        {
            return GeciktiMi() ? (DateTime.Now.Date - SonTarih.Date).Days : 0;
        }

        internal static void SayaciSifirla()
        {
            _sonId = 0;
        }

        protected static void SonIdGeriAl()
        {
            if (_sonId > 0)
            {
                _sonId--;
            }
        }

        public virtual bool Eslesir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return false;
            }

            string aranan = metin.Trim();
            return Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)
                || Aciklama.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);
        }

        public override string ToString()
        {
            string atanan = AtananCalisan != null ? AtananCalisan.AdSoyad : "Atanmadı";
            string gecikme = GeciktiMi() ? $" [GECİKTİ: {GecikenGunSayisi()} gün]" : "";
            return $"[#{Id}] [{TurAdi}] {Baslik} | Durum: {Durum} | Son Tarih: {SonTarih:dd.MM.yyyy} | Atanan: {atanan}{gecikme}";
        }
    }
}
