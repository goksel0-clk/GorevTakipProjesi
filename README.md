# Görev ve Proje Takip Uygulaması (`KampusHub Mobil`)

C# Nesne Yönelimli Programlama dönem ödevi kapsamında geliştirilmiş **Görev ve Proje Takip Uygulaması**dır. Proje, **KampusHub Mobil** yazılım ekibinin görev, hata kaydı ve araştırma iş kalemlerini yöneten; hem **konsol** hem **WinForms masaüstü** arayüzüne sahip, **JSON** kalıcılık destekli bir **.NET 8** çözümüdür.

## Proje ve Öğrenci Bilgileri

- **Seçilen Konu:** Ödev 1 — Görev ve Proje Takip Uygulaması
- **Senaryo:** `KampusHub Mobil` yazılım ekibi iş takip sistemi
- **Çalışma Türü:** Bireysel
- **Ad Soyad:** Göksel Çolak
- **Öğrenci Numarası:** `251109006`
- **GitHub Kullanıcı Adı:** `goksel0-clk` (https://github.com/goksel0-clk)
- **Depo Bağlantısı:** https://github.com/goksel0-clk/GorevTakipProjesi
- **Platform:** .NET 8 (C#) — Konsol + WinForms

### Görev Dağılımı ve Geliştirme Fazları

Proje bireysel olarak geliştirilmiş olup tüm katmanlar ayrı feature branch ve Pull Request adımlarıyla `main` dalına birleştirilmiştir:

| Faz | Branch | Geliştirilen Kısım | Sorumlu |
| :---: | :--- | :--- | :--- |
| 1 | `feat/proje-iskeleti` | `.NET 8` çözüm yapısı (`Core`, `Konsol`, `Masaustu`), `.gitignore`, temel `README.md` | Göksel Çolak (`goksel0-clk`) |
| 2 | `feat/temel-modeller` | `IAranabilir`, `GecersizIslemException`, `IsDurumu`, `Calisan`, soyut `IsKalemi` | Göksel Çolak (`goksel0-clk`) |
| 3 | `feat/is-kalemi-hiyerarsisi` | `Gorev`, `HataKaydi`, `Arastirma` alt sınıfları ve çok biçimli metotlar | Göksel Çolak (`goksel0-clk`) |
| 4 | `feat/proje-yoneticisi` | `Proje` yönetici sınıfı, iş kuralları, arama, rapor ve örnek veriler | Göksel Çolak (`goksel0-clk`) |
| 5 | `feat/konsol-arayuzu` | `GorevTakip.Konsol` 0–7 arası ortak menü ve çökmez `try-catch` akışı | Göksel Çolak (`goksel0-clk`) |
| 6 | `feat/json-kalicilik` | `VeriDeposu` ile polimorfik JSON kaydetme/yükleme ve ID sayacı senkronizasyonu | Göksel Çolak (`goksel0-clk`) |
| 7 | `feat/masaustu-arayuz` | `GorevTakip.Masaustu` 4 sekmeli WinForms arayüzü (ortak `Core` ve `veri.json`) | Göksel Çolak (`goksel0-clk`) |
| 8 | `docs/readme-ve-sunum` | Kapsamlı `README.md`, final derleme ve depo temizlik doğrulaması | Göksel Çolak (`goksel0-clk`) |
| 9 | `fix/hatali-kayitta-id-artisi` | Hatalı `Gorev`/`Arastirma` oluşturmada ID sayacının geri alınması (`SonIdGeriAl`) | Göksel Çolak (`goksel0-clk`) |
| 10 | `feat/konsol-id-ozeti` | Konsol atama ve tamamlama ekranlarına kısa ID özet listelerinin eklenmesi | Göksel Çolak (`goksel0-clk`) |
| 11 | `feat/masaustu-tur-durum-filtresi` | WinForms `İş Kalemleri` sekmesine canlı Tür/Durum/Gecikenler filtresi eklenmesi | Göksel Çolak (`goksel0-clk`) |
| 12 | `docs/readme-final-guncelleme` | Son iyileştirmelerin `README.md` dosyasına işlenmesi ve final kontrol | Göksel Çolak (`goksel0-clk`) |

---

## Çözüm ve Klasör Mimarisi

Hem konsol hem masaüstü uygulamasının aynı sınıfları kullanması ve **iş kurallarının arayüz koduna yazılmaması** için çözüm 3 projeye ayrılmıştır:

```text
GorevTakipProjesi/
├── GorevTakipSistemi.sln
├── .gitignore
├── README.md
│
├── GorevTakip.Core/                  # Ortak OOP ve iş kuralları kütüphanesi (net8.0)
│   ├── Arayuzler/
│   │   └── IAranabilir.cs
│   ├── Hatalar/
│   │   └── GecersizIslemException.cs
│   ├── Modeller/
│   │   ├── IsDurumu.cs
│   │   ├── Calisan.cs
│   │   ├── IsKalemi.cs
│   │   ├── Gorev.cs
│   │   ├── HataKaydi.cs
│   │   └── Arastirma.cs
│   └── Servisler/
│       ├── Proje.cs
│       └── VeriDeposu.cs
│
├── GorevTakip.Konsol/                # Zorunlu konsol uygulaması (net8.0)
│   └── Program.cs                    # Yalnızca 0–7 menü ve kullanıcı girişi
│
└── GorevTakip.Masaustu/              # Ek puan WinForms grafik arayüzü (net8.0-windows)
    ├── Program.cs
    └── AnaForm.cs                    # Sıfır iş kurallı 4 sekmeli arayüz
```

---

## Sınıfların Kısa Açıklaması

| Sınıf / Dosya | Tür | Görevi ve Uyguladığı OOP Kavramı |
| :--- | :--- | :--- |
| `IAranabilir` | `interface` | Tek metot imzası içerir: `bool Eslesir(string metin)`. Hem `Calisan` hem `IsKalemi` tarafından uygulanır. |
| `GecersizIslemException` | Özel `Exception` | Doğrulama ve iş kuralı ihlallerinde fırlatılır; arayüz katmanı `try-catch` ile yakalayıp kullanıcıya mesaj gösterir. |
| `IsDurumu` | `enum` | İş kalemlerinin durumlarını tutar: `Yapilacak`, `DevamEdiyor`, `Tamamlandi`. |
| `Calisan` | `class : IAranabilir` | Çalışan bilgilerini (`Id`, `AdSoyad`, `Unvan`) ve yalnızca okunur (`IReadOnlyList`) atanmış iş listesini tutar. `static` sayaçla otomatik `Id` üretir. |
| `IsKalemi` | `abstract class : IAranabilir` | Tüm iş türlerinin ortak soyut temel sınıfıdır. `static` otomatik `Id`, `abstract TeslimSuresiGun()`, `SonTarih`, `GeciktiMi()`, `GecikenGunSayisi()`, `Eslesir()` ve `ToString()` içerir. |
| `Gorev` | `class : IsKalemi` | Ek alan: `Oncelik` (`1`: Düşük / 14 gün, `2`: Orta / 7 gün, `3`: Yüksek / 3 gün). `TeslimSuresiGun()` ve `ToString()` override eder. |
| `HataKaydi` | `class : IsKalemi` | Ek alan: `KritikMi` (`true`: 1 gün, `false`: 3 gün). `TeslimSuresiGun()` ve `ToString()` override eder. |
| `Arastirma` | `class : IsKalemi` | Ek alan: `Konu` (boş olamaz, sabit 14 gün). `TeslimSuresiGun()`, `Eslesir()` (konu dahil) ve `ToString()` override eder. |
| `Proje` | Yönetici `class` | `Calisan` ve `IsKalemi` listelerini yönetir; ekleme, arama, atama, tamamlama, gecikenler raporu, tüm iş kuralları ve `KampusHub Mobil` örnek verilerini içerir. |
| `VeriDeposu` | Servis `class` | Harici paket gerektirmeden `System.Text.Json` ile polimorfik kaydetme/yükleme yapar; ortak `data/veri.json` dosyasını kullanır ve `static` ID sayaçlarını senkronize eder. |
| `GorevTakip.Konsol.Program` | Arayüz | Yalnızca 0–7 arası konsol menüsünü, kullanıcı giriş/çıkışını ve hata yakalamayı içerir; tek `List<IsKalemi>` üzerinden çok biçimli listeleme yapar. |
| `GorevTakip.Masaustu.AnaForm` | WinForms `Form` | İş kurallarını tekrar yazmadan `GorevTakip.Core` ve ortak `data/veri.json` kullanan 4 sekmeli masaüstü arayüzüdür. |

---

## Uygulanan İş Kuralları

Tüm doğrulama ve iş kuralları ihlallerinde `GecersizIslemException` fırlatılır:

- Çalışan adı/ünvanı, proje adı, iş kalemi başlığı ve araştırma konusu boş olamaz.
- Görev önceliği yalnızca `1`, `2` veya `3` olabilir.
- Her `Calisan` ve `IsKalemi` nesnesine sınıf içi `static` sayaç ile benzersiz `Id` atanır. Geçersiz öncelikli `Gorev` veya boş konulu `Arastirma` oluşturma denemelerinde `SonIdGeriAl()` ile sayaç geri alınır, ID boşluğu oluşmaz.
- `Calisan.AtananIsler` dışarıya yalnızca okunur (`IReadOnlyList`) olarak açılır.
- İş atandığında durum `DevamEdiyor`, tamamlandığında `Tamamlandi` olur.
- Tamamlanmış bir iş yeniden atanamaz; atanmamış bir iş tamamlanamaz; zaten tamamlanmış bir iş tekrar tamamlanamaz.
- Bir çalışanın aynı anda en fazla **5 tamamlanmamış işi** olabilir.
- Olmayan bir `Id` girildiğinde kullanıcıya açıklayıcı hata mesajı gösterilir; program hiçbir hatalı girişte çökmez.

---

## Ek Özellikler

- **WinForms Grafik Arayüzü (+10):** `GorevTakip.Masaustu` projesi aynı `GorevTakip.Core` sınıflarını kullanır. 5 canlı özet kartı ve 4 sekmeden (`İş Kalemleri`, `Çalışanlar`, `Gecikenler Raporu`, `Arama`) oluşur; `İş Kalemleri` sekmesinde canlı **Tür / Durum / Gecikenler filtresi** (`Temizle` butonu ve `Gösterilen: X / Y` sayacı) bulunur, geciken satırlar kırmızı, tamamlanan satırlar yeşil vurgulanır.
- **Konsol Kullanılabilirlik İyileştirmesi:** `5. İş ata` ve `6. İş tamamla` ekranlarında kullanıcının ID'leri ezberlememesi için mevcut iş ve çalışanların kısa ID özet listeleri gösterilir.
- **JSON Kalıcılık (+5):** `VeriDeposu` verileri `data/veri.json` dosyasına okunaklı Türkçe karakterlerle ve string enum değerleriyle kaydeder; ilk açılışta dosya yoksa örnek verileri oluşturur. Konsol ve WinForms aynı dosyayı paylaştığı için konsolda eklenen kayıt WinForms'ta **`JSON'dan Yenile`** butonuyla anında görülebilir.
- **GitHub Branch + Pull Request + Issues (+5):** Her faz ve iyileştirme ayrı bir feature/fix branch üzerinde geliştirilip Issue bağlantılı Pull Request ile `main` dalına birleştirilmiştir.

---

## Kurulum ve Çalıştırma Adımları

### Gereksinimler

- **.NET 8 SDK** (veya üstü)
- WinForms uygulaması için **Windows** işletim sistemi

### Adımlar

1. Depoyu bilgisayarınıza klonlayın ve proje klasörüne girin:
   ```powershell
   git clone https://github.com/goksel0-clk/GorevTakipProjesi.git
   cd GorevTakipProjesi
   ```

2. Çözümü derleyin:
   ```powershell
   dotnet build GorevTakipSistemi.sln
   ```

3. **Konsol uygulamasını** çalıştırın:
   ```powershell
   dotnet run --project GorevTakip.Konsol
   ```

4. **WinForms masaüstü uygulamasını** çalıştırın:
   ```powershell
   dotnet run --project GorevTakip.Masaustu
   ```

### Konsol Menüsü

```text
1. Çalışan ekle
2. İş kalemi ekle (Görev / Hata Kaydı / Araştırma)
3. Tümünü listele
4. Ara (ada veya başlığa göre)
5. İş ata
6. İş tamamla
7. Rapor (Geciken işler)
0. Çıkış
```

*(Program ilk açılışta test için 4 örnek çalışan ve 3'ü gecikmiş toplam 7 `KampusHub Mobil` iş kalemini otomatik oluşturur.)*
