using GorevTakip.Core.Arayuzler;
using GorevTakip.Core.Hatalar;
using GorevTakip.Core.Modeller;

namespace GorevTakip.Core.Servisler
{
    public class Proje
    {
        public const int MaksimumAktifIsSayisi = 5;

        private string _ad = string.Empty;
        private readonly List<Calisan> _calisanlar;
        private readonly List<IsKalemi> _isKalemleri;

        public string Ad
        {
            get { return _ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException("Proje adı boş olamaz.");
                }

                _ad = value.Trim();
            }
        }

        public IReadOnlyList<Calisan> Calisanlar
        {
            get { return _calisanlar.AsReadOnly(); }
        }

        public IReadOnlyList<IsKalemi> IsKalemleri
        {
            get { return _isKalemleri.AsReadOnly(); }
        }

        public Proje(string ad)
        {
            Ad = ad;
            _calisanlar = new List<Calisan>();
            _isKalemleri = new List<IsKalemi>();
        }

        public void CalisanEkle(Calisan calisan)
        {
            if (calisan == null)
            {
                throw new GecersizIslemException("Eklenecek çalışan boş olamaz.");
            }

            _calisanlar.Add(calisan);
        }

        public void IsKalemiEkle(IsKalemi isKalemi)
        {
            if (isKalemi == null)
            {
                throw new GecersizIslemException("Eklenecek iş kalemi boş olamaz.");
            }

            _isKalemleri.Add(isKalemi);
        }

        public Calisan CalisanBul(int calisanId)
        {
            foreach (Calisan calisan in _calisanlar)
            {
                if (calisan.Id == calisanId)
                {
                    return calisan;
                }
            }

            throw new GecersizIslemException($"#{calisanId} numaralı çalışan bulunamadı.");
        }

        public IsKalemi IsKalemiBul(int isId)
        {
            foreach (IsKalemi isKalemi in _isKalemleri)
            {
                if (isKalemi.Id == isId)
                {
                    return isKalemi;
                }
            }

            throw new GecersizIslemException($"#{isId} numaralı iş kalemi bulunamadı.");
        }

        public List<IAranabilir> Ara(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new GecersizIslemException("Arama metni boş olamaz.");
            }

            List<IAranabilir> sonuclar = new List<IAranabilir>();

            foreach (Calisan calisan in _calisanlar)
            {
                if (calisan.Eslesir(metin))
                {
                    sonuclar.Add(calisan);
                }
            }

            foreach (IsKalemi isKalemi in _isKalemleri)
            {
                if (isKalemi.Eslesir(metin))
                {
                    sonuclar.Add(isKalemi);
                }
            }

            return sonuclar;
        }

        public void Ata(int isId, int calisanId)
        {
            IsKalemi isKalemi = IsKalemiBul(isId);
            Calisan hedefCalisan = CalisanBul(calisanId);

            if (isKalemi.Durum == IsDurumu.Tamamlandi)
            {
                throw new GecersizIslemException($"#{isId} numaralı iş tamamlandığı için yeniden atanamaz.");
            }

            if (isKalemi.AtananCalisan == hedefCalisan)
            {
                throw new GecersizIslemException($"#{isId} numaralı iş zaten {hedefCalisan.AdSoyad} adlı çalışana atanmış.");
            }

            if (hedefCalisan.TamamlanmamisIsSayisi() >= MaksimumAktifIsSayisi)
            {
                throw new GecersizIslemException($"{hedefCalisan.AdSoyad} adlı çalışanın aynı anda en fazla {MaksimumAktifIsSayisi} tamamlanmamış işi olabilir.");
            }

            if (isKalemi.AtananCalisan != null)
            {
                isKalemi.AtananCalisan.IsCikar(isKalemi);
            }

            isKalemi.AtananCalisan = hedefCalisan;
            isKalemi.Durum = IsDurumu.DevamEdiyor;
            hedefCalisan.IsEkle(isKalemi);
        }

        public void Tamamla(int isId)
        {
            IsKalemi isKalemi = IsKalemiBul(isId);

            if (isKalemi.Durum == IsDurumu.Tamamlandi)
            {
                throw new GecersizIslemException($"#{isId} numaralı iş zaten tamamlanmış.");
            }

            if (isKalemi.AtananCalisan == null)
            {
                throw new GecersizIslemException($"#{isId} numaralı iş henüz bir çalışana atanmadığı için tamamlanamaz.");
            }

            isKalemi.Durum = IsDurumu.Tamamlandi;
        }

        public List<IsKalemi> GecikenleriGetir()
        {
            List<IsKalemi> gecikenler = new List<IsKalemi>();

            foreach (IsKalemi isKalemi in _isKalemleri)
            {
                if (isKalemi.GeciktiMi())
                {
                    gecikenler.Add(isKalemi);
                }
            }

            gecikenler.Sort(delegate (IsKalemi a, IsKalemi b)
            {
                return a.SonTarih.CompareTo(b.SonTarih);
            });

            return gecikenler;
        }

        internal void YuklenenAtamayiBagla(IsKalemi isKalemi, Calisan calisan)
        {
            isKalemi.AtananCalisan = calisan;
            calisan.IsEkle(isKalemi);
        }

        public void OrnekVerileriYukle()
        {
            Calisan selin = new Calisan("Selin Karahan", "Backend Geliştirici");
            Calisan emre = new Calisan("Emre Taşkın", "Mobil Geliştirici");
            Calisan zeynep = new Calisan("Zeynep Aksoy", "Arayüz Tasarımcısı");
            Calisan mertcan = new Calisan("Mertcan Yıldırım", "Test Mühendisi");

            CalisanEkle(selin);
            CalisanEkle(emre);
            CalisanEkle(zeynep);
            CalisanEkle(mertcan);

            Gorev is1 = new Gorev(
                "Kulüp etkinlik takvimi API uç noktası",
                "Kampüs kulüplerinin etkinliklerini tarih filtresiyle döndüren servis.",
                3,
                DateTime.Now.AddDays(-6));

            HataKaydi is2 = new HataKaydi(
                "Bildirim izni reddedilince uygulama kapanıyor",
                "Android 14 cihazlarda ilk açılışta izin reddedildiğinde çökme yaşanıyor.",
                true,
                DateTime.Now.AddDays(-4));

            Arastirma is3 = new Arastirma(
                "Çevrimdışı yemekhane menüsü önbellekleme",
                "İnternetsiz ortamda haftalık menüyü saklamak için yerel depolama yöntemlerinin karşılaştırması.",
                "Mobil Yerel Depolama",
                DateTime.Now.AddDays(-18));

            Gorev is4 = new Gorev(
                "Karanlık tema renk paleti hazırlığı",
                "Ana ekran ve kulüp detay kartları için kontrast uyumlu koyu tema tasarımı.",
                2,
                DateTime.Now.AddDays(-2));

            HataKaydi is5 = new HataKaydi(
                "Etkinlik arama çubuğunda Türkçe İ harfi eşleşmiyor",
                "Büyük İ ile başlayan kulüp adlarında filtreleme boş dönüyor.",
                false,
                DateTime.Now.AddDays(-5));

            Gorev is6 = new Gorev(
                "Giriş ekranı öğrenci numarası doğrulaması",
                "9 haneli öğrenci numarası format kontrolünün eklenmesi.",
                1,
                DateTime.Now);

            Arastirma is7 = new Arastirma(
                "Anlık duyuru bildirim altyapısı seçimi",
                "Firebase Cloud Messaging ve OneSignal kullanım limitlerinin incelenmesi.",
                "Push Bildirim Servisleri",
                DateTime.Now.AddDays(-3));

            IsKalemiEkle(is1);
            IsKalemiEkle(is2);
            IsKalemiEkle(is3);
            IsKalemiEkle(is4);
            IsKalemiEkle(is5);
            IsKalemiEkle(is6);
            IsKalemiEkle(is7);

            Ata(is1.Id, selin.Id);
            Ata(is2.Id, emre.Id);
            Ata(is4.Id, zeynep.Id);
            Ata(is5.Id, mertcan.Id);
            Tamamla(is5.Id);
            Ata(is7.Id, selin.Id);
        }
    }
}
