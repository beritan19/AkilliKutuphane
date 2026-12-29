# Akıllı Kütüphane ve Kitap Ödünç Takip Sistemi

**Manisa Celal Bayar Üniversitesi — Kırkağaç Meslek Yüksekokulu**  
Bilgisayar Teknolojileri Bölümü • Bilgisayar Programcılığı (2026–2027 Güz)  
**Ders:** BLI 1117 Programlama Temelleri — Konu 1  
**Depo:** https://github.com/beritan19/AkilliKutuphane

C# (.NET 10.0) ile geliştirilmiş, veritabanı gerektirmeden bellek içi paralel dizilerle (maks. 100 kitap) çalışan konsol tabanlı kütüphane yönetim, ödünç/iade takip, özyinelemeli (recursive) ceza hesaplama ve istatistik uygulaması.

---

## Ekip Üyeleri

| Sıra | Ad Soyad | Öğrenci No | GitHub | Rol | Sorumlu Dosyalar | Durum |
|------|----------|------------|--------|-----|------------------|-------|
| 1 | Beritan Ayrit | `2618009020` | [`@beritan19`](https://github.com/beritan19) | Grup Lideri | `Program.cs`, `KutuphaneVerileri.cs`, `KitapYonetimi.cs` | Tamamlandı |
| 2 | Duru Çolak | `2618009060` | [`@duru999`](https://github.com/duru999) | Geliştirici | `OduncYonetimi.cs` ([PR #1](https://github.com/beritan19/AkilliKutuphane/pull/1)) | Tamamlandı |
| 3 | İsra Günay | `2618009104` | [`@gunayisra1-lab`](https://github.com/gunayisra1-lab) | Geliştirici | `CezaVeIstatistik.cs` ([PR #2](https://github.com/beritan19/AkilliKutuphane/pull/2)) | Tamamlandı |

---

## Proje Yapısı

```text
AkilliKutuphane.sln
README.md
.gitignore
AkilliKutuphane/
├── AkilliKutuphane.csproj  # .NET 10.0 konsol projesi
├── Program.cs              # Ana menü, UTF-8 ayarı, switch-case yönlendirme, sistem bilgisi
├── KutuphaneVerileri.cs    # Sabitler (const), ortak paralel diziler ve başlangıç verileri
├── KitapYonetimi.cs        # Kitap ekleme, listeleme, arama ve string işlemleri
├── OduncYonetimi.cs        # Ödünç alma, müsaitlik kontrolü, iade ve modül testleri
└── CezaVeIstatistik.cs     # Recursive ceza hesaplama, gecikme kontrolü, raporlar ve istatistik
```

---

## Kurulum ve Çalıştırma

**Gereksinim:** .NET 10.0 SDK (veya güncel Visual Studio)

**Visual Studio ile:**
1. `AkilliKutuphane.sln` dosyasını açın.
2. `F5` veya `Ctrl + F5` ile çalıştırın.

**Terminal (.NET CLI) ile:**
```bash
dotnet build AkilliKutuphane.sln
dotnet run --project AkilliKutuphane/AkilliKutuphane.csproj
```

---

## Modüller ve Özellikler

### 1. Ana Yapı ve Kitap Yönetimi (`Program.cs`, `KutuphaneVerileri.cs`, `KitapYonetimi.cs`) — Beritan Ayrit
- **Sabitler ve Paralel Diziler:** `MaksimumKitap` (100), `VarsayilanOduncSuresiGun` (14), `GunlukGecikmeCezasi` (5,00 TL); `KitapIdleri[]`, `KitapAdlari[]`, `YazarAdlari[]`, `Kategoriler[]`, `BasimYillari[]`, `OduncteMi[]`, `OduncAlanlar[]`, `OduncTarihleri[]`, `SonIadeTarihleri[]`.
- **Kitap Ekleme:** Kapasite ve mükerrer kayıt kontrolü, `switch-case` ile kategori seçimi, basım yılı doğrulaması (`1450 - güncel yıl`), `0` ile iptal.
- **Listeleme ve Arama:** Hizalı tablo çıktısı; kitap adı, yazar, kategori, başlangıç ifadesi (`StartsWith`) ve ID ile arama.
- **String İşlemleri:** `Trim`, `Split`, `string.Join` (boşluk temizleme), `ToLower(tr-TR)` / `ToUpper(tr-TR)` / `Substring` / `Length` (baş harf büyütme ve tablo kısaltma), `Replace` (Türkçe karakter duyarsız arama: `ç→c, ğ→g, ı→i, ö→o, ş→s, ü→u`), `Contains`, `StartsWith`, `string.Equals`, `PadRight`.
- **Doğrulama:** `int.TryParse`, boş/kısa metin ve aralık kontrolleri.

### 2. Ödünç Alma ve İade (`OduncYonetimi.cs`) — Duru Çolak
- **Ödünç Alma ve Müsaitlik Kontrolü:** Müsait kitap listesi, ID bazlı detaylı durum kartı (kalan gün / gecikme), ad-soyad harf ve uzunluk kontrolü, `switch-case` ile süre seçimi (14, 7, 21 veya özel 1–30 gün) ve E/H onayı.
- **Dizi Tabanlı Durum Takibi:** `OduncteMi[]`, `OduncAlanlar[]`, `OduncTarihleri[]`, `SonIadeTarihleri[]` dizileri ile `ToplamOduncVerilenSayisi`, `ToplamIadeEdilenSayisi` ve `ToplamTahsilEdilenCeza` sayaçlarının yönetimi.
- **İade Sistemi:** Gecikme günü ve ceza önizleme, onay sonrası dizi alanlarını sıfırlama ve sayaç güncelleme; çift ödünç ve raftaki kitabı iade etme engeli.
- **Otomatik Modül Testi:** Mevcut veriyi yedekleyip geri yükleyen 8/8 doğrulama testi.

### 3. Ceza Hesaplama ve İstatistik (`CezaVeIstatistik.cs`) — İsra Günay
- **Gecikme Kontrolü:** `DateTime.TryParseExact` ile gün sayısı, tarih aralığı veya kitap ID'sine göre gecikme günü ve ceza sorgulama (`GecikmeGununuHesapla`).
- **Recursive (Özyinelemeli) Metotlar:**
  - `RecursiveCezaHesapla(gecikmeGunu)` / `RecursiveCezaHesapla(gecikmeGunu, gunlukCeza)` — temel durum: `gecikmeGunu <= 0` → `0m`
  - `RecursiveToplamCezaHesapla(gecikmeGunleri, indeks)` — geciken kitapların toplam cezasını dizi üzerinden özyinelemeli hesaplar
  - `RecursiveCezaAdimlariniYazdir(...)` — 15 güne kadar çağrı adımlarını ekrana yazdırır
- **Raporlar ve İstatistik Ekranı:** Geciken kitaplar raporu, ödünç alınan kitaplar raporu, iade edilen kitaplar raporu, çubuk grafikli genel durum özeti ve kategori dağılımı (sıfıra bölme korumalı).
- **Otomatik Modül Testi:** Canlı veriyi bozmadan çalışan 8/8 doğrulama testi.

> **Örnek Başlangıç Verileri:** Program açıldığında 8 kitap otomatik yüklenir. Test için **Kürk Mantolu Madonna** (ID: `102`, süresi devam ediyor) ve **1984** (ID: `105`, 5 gün gecikmiş) ödünçte olarak tanımlıdır.

---

## Akış Diyagramı

```mermaid
flowchart TD
    A(["Başla"]) --> B["OrnekVerileriYukle()"]
    B --> C["Ana Menü"]
    C --> D{"Seçim (TryParse)"}
    D -->|1| E["KitapYonetimi.KitapEkle()"]
    D -->|2| F["KitapYonetimi.KitaplariListele()"]
    D -->|3| G["KitapYonetimi.KitapAraMenusu()"]
    D -->|4| H["OduncYonetimi.OduncIadeMenusu()"]
    H -.->|"İade ceza hesabı"| R["CezaVeIstatistik.RecursiveCezaHesapla()"]
    D -->|5| I["CezaVeIstatistik.CezaVeIstatistikMenusu()"]
    D -->|6| J["Sistem Bilgisi ve Modül Durumu"]
    D -->|0| K(["Çıkış"])
    D -->|Geçersiz| L["Hata Mesajı"]
    E --> C
    F --> C
    G --> C
    H --> C
    I --> C
    J --> C
    L --> C
```

---

## Katkı Geçmişi

| Üye | Dal / PR | Commit'ler |
|-----|----------|------------|
| Beritan Ayrit (`@beritan19`) | `main` | `.gitignore`, çözüm yapısı ve `README.md`, paralel dizi yapısı, ana menü ve `KitapYonetimi.cs` |
| Duru Çolak (`@duru999`) | [`duru999/AkilliKutuphane`](https://github.com/duru999/AkilliKutuphane) · `feature/odunc-iade` → [PR #1](https://github.com/beritan19/AkilliKutuphane/pull/1) | `31db4c0` ödünç alma, müsaitlik kontrolü ve dizi takibi · `e0bcbc2` iade sistemi, gecikme kontrolü ve 8/8 test |
| İsra Günay (`@gunayisra1-lab`) | [`gunayisra1-lab/AkilliKutuphane`](https://github.com/gunayisra1-lab/AkilliKutuphane) · `feature/ceza-istatistik` → [PR #2](https://github.com/beritan19/AkilliKutuphane/pull/2) | `cec67a9` gecikme kontrolü ve recursive ceza metotları · `044c1c6` raporlar, istatistik ekranı ve 8/8 test |
