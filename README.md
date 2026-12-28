# Akıllı Kütüphane ve Kitap Ödünç Takip Sistemi

**Manisa Celal Bayar Üniversitesi — Kırkağaç Meslek Yüksekokulu**
Bilgisayar Teknolojileri Bölümü • Bilgisayar Programcılığı Programı (2026–2027 Güz Yarıyılı)
**Ders:** BLI 1117 Programlama Temelleri — Ekip Projesi ve Sertifika Ödevi
**Seçilen Konu:** Konu 1 — Akıllı Kütüphane ve Kitap Ödünç Takip Sistemi
**GitHub Deposu:** https://github.com/beritan19/AkilliKutuphane
**Son Teslim Tarihi:** 30 Aralık 2026, 23:59

---

## Ekip Üyeleri ve Görev Dağılımı

| Sıra | Rol | Ad Soyad / Öğrenci No | GitHub | Sorumlu Modül | Durum |
|------|-----|------------------------|--------|---------------|-------|
| 1 | Grup Lideri (Depo Sahibi) | Beritan Ayrit (`2618009020`) | [`@beritan19`](https://github.com/beritan19) | Proje Yapısı, Ana Menü, Kitap Yönetimi (`Program.cs`, `KutuphaneVerileri.cs`, `KitapYonetimi.cs`) | Tamamlandı |
| 2 | Geliştirici | Ekip Üyesi 2 *(Doldurulacak)* | `@...` | Ödünç Alma ve İade Modülü (`OduncYonetimi.cs`) | Bekleniyor |
| 3 | Geliştirici | Ekip Üyesi 3 *(Doldurulacak)* | `@...` | Ceza Hesaplama (Recursive) ve İstatistik (`CezaVeIstatistik.cs`) | Bekleniyor |

---

## Proje Yapısı

```text
AkilliKutuphane.sln
README.md
.gitignore
AkilliKutuphane/
├── AkilliKutuphane.csproj
├── Program.cs              # Beritan Ayrit: Ana menü (Console Menu), UTF-8 ayarı, switch-case yönlendirme
├── KutuphaneVerileri.cs    # Beritan Ayrit: Sabitler (const), ortak paralel diziler ve örnek başlangıç verileri
├── KitapYonetimi.cs        # Beritan Ayrit: Kitap ekleme, listeleme, arama ve string işlemleri
├── OduncYonetimi.cs        # Ekip Üyesi 2: Ödünç alma ve iade şablonu (TODO)
└── CezaVeIstatistik.cs     # Ekip Üyesi 3: Recursive ceza ve istatistik şablonu (TODO)
```

---

## Kurulum ve Çalıştırma

### Gereksinimler
- .NET 10.0 SDK (veya güncel Visual Studio)

### Visual Studio ile
1. `AkilliKutuphane.sln` dosyasını Visual Studio ile açın.
2. `F5` (Hata Ayıklama) veya `Ctrl + F5` ile çalıştırın.

### Terminal (.NET CLI) ile
```bash
dotnet build AkilliKutuphane.sln
dotnet run --project AkilliKutuphane/AkilliKutuphane.csproj
```

---

## Ekip Liderinin (Beritan Ayrit) Modülünde Kullanılan Programlama Yapıları (BLI 1117)

- **Sabitler ve Değişken Kapsamı:** `const` (`MaksimumKitap`, `VarsayilanOduncSuresiGun`, `GunlukGecikmeCezasi`), `static` sınıf alanları ve yerel değişkenler.
- **Paralel Diziler:** `KitapIdleri[]`, `KitapAdlari[]`, `YazarAdlari[]`, `Kategoriler[]`, `BasimYillari[]`, `OduncteMi[]`, `OduncAlanlar[]`, `OduncTarihleri[]`, `SonIadeTarihleri[]`.
- **Karar ve Döngü Yapıları:** `while`, `for`, `if-else`, `switch-case` (ana menü, arama menüsü, kategori seçimi).
- **Hatalı Giriş Kontrolü:** `int.TryParse`, boş/kısa metin kontrolü, yıl aralığı doğrulaması (`1450 - güncel yıl`), çift kayıt (mükerrer kitap) engelleme, `0` ile iptal desteği.
- **String İşlemleri:**
  - `Trim`, `Split(StringSplitOptions.RemoveEmptyEntries)`, `string.Join` → fazla boşluk temizleme
  - `ToLower(tr-TR)`, `ToUpper(tr-TR)`, `Substring`, `Length` → Türkçe kurallarına göre baş harf büyütme ve tablo kısaltma
  - `Replace` → Türkçe karakter toleranslı arama (`ç→c, ğ→g, ı→i, ö→o, ş→s, ü→u`)
  - `Contains`, `StartsWith`, `string.Equals` → kısmi, başlangıç ve birebir karşılaştırma
  - `PadRight` → hizalı konsol tablosu

> **Başlangıç Test Verileri:** Program açıldığında 8 örnek kitap yüklenir. Ekip Üyesi 2 ve Ekip Üyesi 3'ün testlerini kolaylaştırmak için **Kürk Mantolu Madonna** (ID: 102, süresi dolmamış) ve **1984** (ID: 105, 5 gün gecikmiş) örnek olarak ödünçte işaretlenmiştir.

---

## Ana Akış Diyagramı (Mevcut Yapı)

```mermaid
flowchart TD
    A(["Başla"]) --> B["OrnekVerileriYukle()"]
    B --> C["Ana Menüyü Göster"]
    C --> D{"Seçim (TryParse)"}
    D -->|1| E["KitapYonetimi.KitapEkle()"]
    D -->|2| F["KitapYonetimi.KitaplariListele()"]
    D -->|3| G["KitapYonetimi.KitapAraMenusu()"]
    D -->|4| H["OduncYonetimi.OduncIadeMenusu()"]
    D -->|5| I["CezaVeIstatistik.CezaVeIstatistikMenusu()"]
    D -->|6| J["Sistem Bilgisi & Modül Durumu"]
    D -->|0| K(["Çıkış"])
    D -->|Geçersiz| L["Hata Mesajı Göster"]
    E --> C
    F --> C
    G --> C
    H --> C
    I --> C
    J --> C
    L --> C
```

---

## Ekip Üyesi 2 ve Ekip Üyesi 3 İçin Entegrasyon Rehberi

Çakışma (merge conflict) yaşamamak için her üye yalnızca kendi dosyasında çalışmalıdır:

### Ekip Üyesi 2 (`AkilliKutuphane/OduncYonetimi.cs`)
- `OduncIadeMenusu()` metodu ana menünün **4. seçeneğine** doğrudan bağlıdır.
- Kullanılacak hazır alanlar:
  - `KutuphaneVerileri.KitapIndeksiBul(kitapId)`
  - `KutuphaneVerileri.OduncteMi[i]`
  - `KutuphaneVerileri.OduncAlanlar[i]`
  - `KutuphaneVerileri.OduncTarihleri[i]`
  - `KutuphaneVerileri.SonIadeTarihleri[i]`
  - `KutuphaneVerileri.ToplamOduncVerilenSayisi` ve `ToplamIadeEdilenSayisi`
  - `KitapYonetimi.KitapTablosunuYazdir(indeksler, kayitSayisi)`

### Ekip Üyesi 3 (`AkilliKutuphane/CezaVeIstatistik.cs`)
- `CezaVeIstatistikMenusu()` metodu ana menünün **5. seçeneğine** doğrudan bağlıdır.
- Kullanılacak hazır alanlar:
  - `KutuphaneVerileri.KitapSayisi`, `OduncteMi[i]`, `SonIadeTarihleri[i]`
  - `KutuphaneVerileri.GunlukGecikmeCezasi` (`5.0m`)
  - `KutuphaneVerileri.ToplamOduncVerilenSayisi`, `ToplamIadeEdilenSayisi`, `ToplamTahsilEdilenCeza`
- Önerilen özyinelemeli metot: `public static decimal RecursiveCezaHesapla(int gecikmeGunu)`

---

## GitHub İşbirliği Akışı (Ödev Kuralı)

Ödev kurallarına göre depo **Public** olmalı ve **her ekip üyesinin kendi GitHub hesabından en az 2 anlamlı commit** bulunmalıdır:

1. **Beritan Ayrit (`@beritan19` — Depo Sahibi):** GitHub'da Public depo oluşturur ve ilk proje iskeletini yükler.
2. **Ekip Üyesi 2 ve 3:** Depoyu kendi hesaplarına **Fork** eder (veya Collaborator olarak eklenip kendi **branch**'ini açar):
   - Örnek dal isimleri: `feature/odunc-iade`, `feature/ceza-istatistik`
3. Her üye kendi modülünü en az **2 ayrı, anlamlı commit** ile geliştirir (ör. önce ana mantık, sonra hata kontrolü/test).
4. **Pull Request (PR)** açılır; Beritan Ayrit kodları inceleyip ana dala (`main`) birleştirir ve son test/hata ayıklamayı yapar.

---

## Teslim Öncesi Kontrol Listesi (PDF Kuralları)

- [ ] Her üyenin 01 Eylül 2026 – 30 Aralık 2026 tarihli, tıklanabilir doğrulama bağlantılı Git/GitHub sertifikası (Görev 1 — 20p)
- [ ] Public GitHub deposu (`.sln`, `.cs` dosyaları ve `README.md`)
- [ ] Commit geçmişinde **her üye için en az 2 anlamlı commit** ve Fork/PR kanıtı
- [ ] Word raporunda (`.DOCX`) resimli Git/GitHub, Commit ve Fork anlatımı
- [ ] Algoritma / akış diyagramı ve doğal dil / sözde kod açıklaması
- [ ] IDE (Visual Studio) hata ayıklama (breakpoint / debug) ekran görüntüsü
- [ ] En fazla **5 dakikalık** video sunumu (tüm üyeler sesli katılır; algoritma ~1 dk, kod & çalışma ~2,5 dk, GitHub ~1,5 dk)
- [ ] Dosya adı: `2618009020-BeritanAyrit-EkipOdevi.DOCX` (MS Teams Ödevler sekmesine yüklenecek)
