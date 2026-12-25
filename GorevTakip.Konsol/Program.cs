using System.Text;
using GorevTakip.Core.Arayuzler;
using GorevTakip.Core.Hatalar;
using GorevTakip.Core.Modeller;
using GorevTakip.Core.Servisler;

namespace GorevTakip.Konsol
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;
            }
            catch
            {
                // Bazı terminaller kodlama değişimine izin vermeyebilir.
            }

            VeriDeposu depo = new VeriDeposu();
            Proje proje = depo.YukleVeyaVarsayilanOlustur(out string? yuklemeUyarisi);

            if (!string.IsNullOrWhiteSpace(yuklemeUyarisi))
            {
                Console.WriteLine($"Uyarı: {yuklemeUyarisi}");
            }
            else
            {
                Console.WriteLine($"Veri dosyası: {depo.DosyaYolu}");
            }

            bool devam = true;
            while (devam)
            {
                MenuyuYazdir(proje);
                string? secim = Console.ReadLine();
                if (secim == null)
                {
                    break;
                }

                secim = secim.Trim();
                Console.WriteLine();

                try
                {
                    switch (secim)
                    {
                        case "1":
                            CalisanEkleEkrani(proje);
                            depo.Kaydet(proje);
                            break;
                        case "2":
                            IsKalemiEkleEkrani(proje);
                            depo.Kaydet(proje);
                            break;
                        case "3":
                            TumunuListeleEkrani(proje);
                            break;
                        case "4":
                            AramaEkrani(proje);
                            break;
                        case "5":
                            IsAtaEkrani(proje);
                            depo.Kaydet(proje);
                            break;
                        case "6":
                            IsTamamlaEkrani(proje);
                            depo.Kaydet(proje);
                            break;
                        case "7":
                            GecikenlerRaporuEkrani(proje);
                            break;
                        case "0":
                            depo.Kaydet(proje);
                            devam = false;
                            Console.WriteLine("Veriler kaydedildi. Uygulamadan çıkılıyor...");
                            break;
                        default:
                            Console.WriteLine("Uyarı: Geçersiz menü seçimi. Lütfen 0 ile 7 arasında bir değer giriniz.");
                            break;
                    }
                }
                catch (GecersizIslemException ex)
                {
                    Console.WriteLine($"Hata: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Beklenmeyen bir hata oluştu: {ex.Message}");
                }

                Console.WriteLine();
            }
        }

        private static void MenuyuYazdir(Proje proje)
        {
            Console.WriteLine("================================================");
            Console.WriteLine($"  {proje.Ad} - Görev ve Proje Takip Sistemi");
            Console.WriteLine("================================================");
            Console.WriteLine("1. Çalışan ekle");
            Console.WriteLine("2. İş kalemi ekle (Görev / Hata Kaydı / Araştırma)");
            Console.WriteLine("3. Tümünü listele");
            Console.WriteLine("4. Ara (ada veya başlığa göre)");
            Console.WriteLine("5. İş ata");
            Console.WriteLine("6. İş tamamla");
            Console.WriteLine("7. Rapor (Geciken işler)");
            Console.WriteLine("0. Çıkış");
            Console.Write("Seçiminiz: ");
        }

        private static void CalisanEkleEkrani(Proje proje)
        {
            Console.WriteLine("--- Yeni Çalışan Ekle ---");
            Console.Write("Ad Soyad: ");
            string adSoyad = Console.ReadLine() ?? string.Empty;

            Console.Write("Ünvan: ");
            string unvan = Console.ReadLine() ?? string.Empty;

            Calisan yeniCalisan = new Calisan(adSoyad, unvan);
            proje.CalisanEkle(yeniCalisan);

            Console.WriteLine($"Başarılı: {yeniCalisan}");
        }

        private static void IsKalemiEkleEkrani(Proje proje)
        {
            Console.WriteLine("--- Yeni İş Kalemi Ekle ---");
            Console.WriteLine("1. Görev");
            Console.WriteLine("2. Hata Kaydı");
            Console.WriteLine("3. Araştırma");
            Console.Write("Tür seçiniz: ");
            string turSecimi = (Console.ReadLine() ?? string.Empty).Trim();

            if (turSecimi != "1" && turSecimi != "2" && turSecimi != "3")
            {
                throw new GecersizIslemException("Geçersiz iş kalemi türü seçtiniz. 1, 2 veya 3 giriniz.");
            }

            Console.Write("Başlık: ");
            string baslik = Console.ReadLine() ?? string.Empty;

            Console.Write("Açıklama: ");
            string aciklama = Console.ReadLine() ?? string.Empty;

            IsKalemi yeniIs;

            if (turSecimi == "1")
            {
                int oncelik = SayiOku("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ");
                yeniIs = new Gorev(baslik, aciklama, oncelik);
            }
            else if (turSecimi == "2")
            {
                Console.Write("Kritik hata mı? (E/H): ");
                string kritikCevap = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

                bool kritikMi;
                if (kritikCevap == "e" || kritikCevap == "evet")
                {
                    kritikMi = true;
                }
                else if (kritikCevap == "h" || kritikCevap == "hayir" || kritikCevap == "hayır")
                {
                    kritikMi = false;
                }
                else
                {
                    throw new GecersizIslemException("Lütfen kritik hata alanı için E (Evet) veya H (Hayır) giriniz.");
                }

                yeniIs = new HataKaydi(baslik, aciklama, kritikMi);
            }
            else
            {
                Console.Write("Araştırma konusu: ");
                string konu = Console.ReadLine() ?? string.Empty;
                yeniIs = new Arastirma(baslik, aciklama, konu);
            }

            proje.IsKalemiEkle(yeniIs);
            Console.WriteLine($"Başarılı: {yeniIs}");
        }

        private static void TumunuListeleEkrani(Proje proje)
        {
            Console.WriteLine($"--- Çalışanlar ({proje.Calisanlar.Count}) ---");
            if (proje.Calisanlar.Count == 0)
            {
                Console.WriteLine("Kayıtlı çalışan bulunmamaktadır.");
            }
            else
            {
                foreach (Calisan calisan in proje.Calisanlar)
                {
                    Console.WriteLine(calisan);
                }
            }

            Console.WriteLine();
            Console.WriteLine($"--- İş Kalemleri ({proje.IsKalemleri.Count}) ---");
            if (proje.IsKalemleri.Count == 0)
            {
                Console.WriteLine("Kayıtlı iş kalemi bulunmamaktadır.");
            }
            else
            {
                foreach (IsKalemi isKalemi in proje.IsKalemleri)
                {
                    Console.WriteLine(isKalemi);
                }
            }
        }

        private static void AramaEkrani(Proje proje)
        {
            Console.WriteLine("--- Arama ---");
            Console.Write("Aranacak metin (ad, ünvan, başlık, açıklama veya konu): ");
            string metin = Console.ReadLine() ?? string.Empty;

            List<IAranabilir> sonuclar = proje.Ara(metin);

            if (sonuclar.Count == 0)
            {
                Console.WriteLine("Eşleşen kayıt bulunamadı.");
                return;
            }

            Console.WriteLine($"Bulunan kayıt sayısı: {sonuclar.Count}");
            foreach (IAranabilir kayit in sonuclar)
            {
                Console.WriteLine(kayit);
            }
        }

        private static void IsAtaEkrani(Proje proje)
        {
            Console.WriteLine("--- İş Ata ---");
            AtanabilirIsleriOzetle(proje);
            Console.WriteLine();
            CalisanlariOzetle(proje);
            Console.WriteLine();

            int isId = SayiOku("İş Kalemi Id: ");
            int calisanId = SayiOku("Çalışan Id: ");

            proje.Ata(isId, calisanId);
            IsKalemi isKalemi = proje.IsKalemiBul(isId);
            Console.WriteLine($"Başarılı: #{isKalemi.Id} numaralı iş {isKalemi.AtananCalisan?.AdSoyad} adlı çalışana atandı.");
        }

        private static void IsTamamlaEkrani(Proje proje)
        {
            Console.WriteLine("--- İş Tamamla ---");
            DevamEdenIsleriOzetle(proje);
            Console.WriteLine();

            int isId = SayiOku("Tamamlanacak İş Kalemi Id: ");

            proje.Tamamla(isId);
            Console.WriteLine($"Başarılı: #{isId} numaralı iş tamamlandı olarak işaretlendi.");
        }

        private static void AtanabilirIsleriOzetle(Proje proje)
        {
            Console.WriteLine("Atanabilir İşler:");
            int sayac = 0;

            foreach (IsKalemi isKalemi in proje.IsKalemleri)
            {
                if (isKalemi.Durum != IsDurumu.Tamamlandi)
                {
                    string atanan = isKalemi.AtananCalisan != null ? isKalemi.AtananCalisan.AdSoyad : "Atanmadı";
                    Console.WriteLine($"  #{isKalemi.Id} [{isKalemi.TurAdi}] {isKalemi.Baslik} (Durum: {isKalemi.Durum}, Atanan: {atanan})");
                    sayac++;
                }
            }

            if (sayac == 0)
            {
                Console.WriteLine("  (Atanabilir iş bulunmamaktadır.)");
            }
        }

        private static void CalisanlariOzetle(Proje proje)
        {
            Console.WriteLine("Çalışanlar:");

            if (proje.Calisanlar.Count == 0)
            {
                Console.WriteLine("  (Kayıtlı çalışan bulunmamaktadır.)");
                return;
            }

            foreach (Calisan calisan in proje.Calisanlar)
            {
                Console.WriteLine(
                    $"  #{calisan.Id} {calisan.AdSoyad} ({calisan.Unvan}) " +
                    $"[Aktif: {calisan.TamamlanmamisIsSayisi()}/{Proje.MaksimumAktifIsSayisi}]");
            }
        }

        private static void DevamEdenIsleriOzetle(Proje proje)
        {
            Console.WriteLine("Devam Eden İşler:");
            int sayac = 0;

            foreach (IsKalemi isKalemi in proje.IsKalemleri)
            {
                if (isKalemi.Durum == IsDurumu.DevamEdiyor)
                {
                    string atanan = isKalemi.AtananCalisan != null ? isKalemi.AtananCalisan.AdSoyad : "Atanmadı";
                    Console.WriteLine($"  #{isKalemi.Id} [{isKalemi.TurAdi}] {isKalemi.Baslik} (Atanan: {atanan})");
                    sayac++;
                }
            }

            if (sayac == 0)
            {
                Console.WriteLine("  (Şu an devam eden iş bulunmamaktadır.)");
            }
        }

        private static void GecikenlerRaporuEkrani(Proje proje)
        {
            Console.WriteLine("--- Geciken İşler Raporu ---");
            List<IsKalemi> gecikenler = proje.GecikenleriGetir();

            if (gecikenler.Count == 0)
            {
                Console.WriteLine("Geciken iş kalemi bulunmamaktadır.");
                return;
            }

            Console.WriteLine($"Toplam geciken iş sayısı: {gecikenler.Count}");
            foreach (IsKalemi isKalemi in gecikenler)
            {
                string atanan = isKalemi.AtananCalisan != null ? isKalemi.AtananCalisan.AdSoyad : "Atanmadı";
                Console.WriteLine(
                    $"- [#{isKalemi.Id}] Tür: {isKalemi.TurAdi} | Başlık: {isKalemi.Baslik} | " +
                    $"Son Tarih: {isKalemi.SonTarih:dd.MM.yyyy} | Geciken: {isKalemi.GecikenGunSayisi()} gün | Atanan: {atanan}");
            }
        }

        private static int SayiOku(string etiket)
        {
            Console.Write(etiket);
            string giris = (Console.ReadLine() ?? string.Empty).Trim();

            if (!int.TryParse(giris, out int sayi))
            {
                throw new GecersizIslemException("Lütfen geçerli bir tam sayı giriniz.");
            }

            return sayi;
        }
    }
}
