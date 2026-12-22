using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using GorevTakip.Core.Hatalar;
using GorevTakip.Core.Modeller;

namespace GorevTakip.Core.Servisler
{
    public class VeriDeposu
    {
        private readonly string _dosyaYolu;

        private static readonly JsonSerializerOptions _jsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };

        public string DosyaYolu
        {
            get { return _dosyaYolu; }
        }

        public VeriDeposu(string? dosyaYolu = null)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                _dosyaYolu = VarsayilanDosyaYolu();
            }
            else
            {
                _dosyaYolu = dosyaYolu.Trim();
            }
        }

        public static string VarsayilanDosyaYolu()
        {
            DirectoryInfo? dizin = new DirectoryInfo(AppContext.BaseDirectory);

            for (int i = 0; i < 6 && dizin != null; i++)
            {
                string cozumDosyasi = Path.Combine(dizin.FullName, "GorevTakipSistemi.sln");
                if (File.Exists(cozumDosyasi))
                {
                    return Path.Combine(dizin.FullName, "data", "veri.json");
                }

                dizin = dizin.Parent;
            }

            return Path.Combine(AppContext.BaseDirectory, "veri.json");
        }

        public void Kaydet(Proje proje)
        {
            if (proje == null)
            {
                throw new GecersizIslemException("Kaydedilecek proje boş olamaz.");
            }

            string? klasor = Path.GetDirectoryName(_dosyaYolu);
            if (!string.IsNullOrWhiteSpace(klasor) && !Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            ProjeVerisiDto veri = new ProjeVerisiDto
            {
                ProjeAdi = proje.Ad
            };

            foreach (Calisan calisan in proje.Calisanlar)
            {
                veri.Calisanlar.Add(new CalisanDto
                {
                    Id = calisan.Id,
                    AdSoyad = calisan.AdSoyad,
                    Unvan = calisan.Unvan
                });
            }

            foreach (IsKalemi isKalemi in proje.IsKalemleri)
            {
                IsKalemiDto dto = new IsKalemiDto
                {
                    Id = isKalemi.Id,
                    Baslik = isKalemi.Baslik,
                    Aciklama = isKalemi.Aciklama,
                    OlusturmaTarihi = isKalemi.OlusturmaTarihi,
                    Durum = isKalemi.Durum,
                    AtananCalisanId = isKalemi.AtananCalisan != null ? isKalemi.AtananCalisan.Id : null
                };

                if (isKalemi is Gorev gorev)
                {
                    dto.Tur = "Gorev";
                    dto.Oncelik = gorev.Oncelik;
                }
                else if (isKalemi is HataKaydi hata)
                {
                    dto.Tur = "HataKaydi";
                    dto.KritikMi = hata.KritikMi;
                }
                else if (isKalemi is Arastirma arastirma)
                {
                    dto.Tur = "Arastirma";
                    dto.Konu = arastirma.Konu;
                }
                else
                {
                    throw new GecersizIslemException($"Desteklenmeyen iş kalemi türü: {isKalemi.GetType().Name}");
                }

                veri.IsKalemleri.Add(dto);
            }

            string json = JsonSerializer.Serialize(veri, _jsonAyarlari);
            File.WriteAllText(_dosyaYolu, json, Encoding.UTF8);
        }

        public Proje Yukle(string varsayilanProjeAdi = "KampusHub Mobil")
        {
            Calisan.SayaciSifirla();
            IsKalemi.SayaciSifirla();

            if (!File.Exists(_dosyaYolu))
            {
                Proje yeniProje = new Proje(varsayilanProjeAdi);
                yeniProje.OrnekVerileriYukle();
                Kaydet(yeniProje);
                return yeniProje;
            }

            string json = File.ReadAllText(_dosyaYolu, Encoding.UTF8);
            ProjeVerisiDto? veri = JsonSerializer.Deserialize<ProjeVerisiDto>(json, _jsonAyarlari);

            if (veri == null)
            {
                throw new GecersizIslemException("JSON veri dosyası boş veya geçersiz.");
            }

            string projeAdi = string.IsNullOrWhiteSpace(veri.ProjeAdi) ? varsayilanProjeAdi : veri.ProjeAdi;
            Proje proje = new Proje(projeAdi);
            Dictionary<int, Calisan> calisanHaritasi = new Dictionary<int, Calisan>();

            foreach (CalisanDto c in veri.Calisanlar)
            {
                Calisan calisan = new Calisan(c.Id, c.AdSoyad, c.Unvan);
                proje.CalisanEkle(calisan);
                calisanHaritasi[calisan.Id] = calisan;
            }

            foreach (IsKalemiDto k in veri.IsKalemleri)
            {
                IsKalemi isKalemi;

                if (k.Tur == "Gorev")
                {
                    isKalemi = new Gorev(k.Id, k.Baslik, k.Aciklama, k.OlusturmaTarihi, k.Durum, k.Oncelik ?? 2);
                }
                else if (k.Tur == "HataKaydi")
                {
                    isKalemi = new HataKaydi(k.Id, k.Baslik, k.Aciklama, k.OlusturmaTarihi, k.Durum, k.KritikMi ?? false);
                }
                else if (k.Tur == "Arastirma")
                {
                    isKalemi = new Arastirma(k.Id, k.Baslik, k.Aciklama, k.OlusturmaTarihi, k.Durum, k.Konu ?? string.Empty);
                }
                else
                {
                    throw new GecersizIslemException($"JSON dosyasında bilinmeyen iş kalemi türü bulundu: {k.Tur}");
                }

                proje.IsKalemiEkle(isKalemi);

                if (k.AtananCalisanId.HasValue && calisanHaritasi.TryGetValue(k.AtananCalisanId.Value, out Calisan? atanan))
                {
                    proje.YuklenenAtamayiBagla(isKalemi, atanan);
                }
            }

            return proje;
        }

        public Proje YukleVeyaVarsayilanOlustur(out string? uyariMesaji, string varsayilanProjeAdi = "KampusHub Mobil")
        {
            try
            {
                uyariMesaji = null;
                return Yukle(varsayilanProjeAdi);
            }
            catch (Exception ex)
            {
                Calisan.SayaciSifirla();
                IsKalemi.SayaciSifirla();

                Proje varsayilanProje = new Proje(varsayilanProjeAdi);
                varsayilanProje.OrnekVerileriYukle();
                uyariMesaji = $"Veri dosyası okunamadığı için örnek verilerle başlatıldı: {ex.Message}";
                return varsayilanProje;
            }
        }

        private class ProjeVerisiDto
        {
            public string ProjeAdi { get; set; } = string.Empty;
            public List<CalisanDto> Calisanlar { get; set; } = new List<CalisanDto>();
            public List<IsKalemiDto> IsKalemleri { get; set; } = new List<IsKalemiDto>();
        }

        private class CalisanDto
        {
            public int Id { get; set; }
            public string AdSoyad { get; set; } = string.Empty;
            public string Unvan { get; set; } = string.Empty;
        }

        private class IsKalemiDto
        {
            public int Id { get; set; }
            public string Tur { get; set; } = string.Empty;
            public string Baslik { get; set; } = string.Empty;
            public string Aciklama { get; set; } = string.Empty;
            public DateTime OlusturmaTarihi { get; set; }
            public IsDurumu Durum { get; set; }
            public int? AtananCalisanId { get; set; }
            public int? Oncelik { get; set; }
            public bool? KritikMi { get; set; }
            public string? Konu { get; set; }
        }
    }
}
