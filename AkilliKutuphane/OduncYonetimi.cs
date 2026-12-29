using System.Globalization;

namespace AkilliKutuphane
{
    /// <summary>
    /// 2. Kişi — Duru Çolak (2618009060, @duru999) tarafından geliştirilen Ödünç Alma ve İade Modülü.
    ///
    /// Kullanılan BLI 1117 Programlama Temelleri yapıları:
    /// - Paralel diziler üzerinde durum takibi (OduncteMi, OduncAlanlar, OduncTarihleri, SonIadeTarihleri)
    /// - switch-case yapıları (alt menü, ödünç süresi seçimi, durum raporlama)
    /// - Karar/döngü yapıları (while, for, if-else if-else)
    /// - Hatalı giriş kontrolleri (int.TryParse, boş/kısa metin, harf kontrolü, 0 ile iptal)
    /// - Modüler metot tasarımı ve ortak yardımcıların yeniden kullanımı
    /// </summary>
    public static class OduncYonetimi
    {
        private static readonly CultureInfo TurkceKultur = new CultureInfo("tr-TR");
        private const int MinOduncSuresiGun = 1;
        private const int MaksOduncSuresiGun = 30;

        // ============================================================
        // 1. ÖDÜNÇ ALMA VE İADE ALT MENÜSÜ (SWITCH-CASE)
        // ============================================================

        /// <summary>
        /// Ana menünün 4. seçeneğinden çağrılan giriş noktası.
        /// switch-case yapısı ile ödünç alma, listeleme, müsaitlik kontrolü ve iade işlemlerine yönlendirir.
        /// </summary>
        public static void OduncIadeMenusu()
        {
            bool altMenuDevam = true;

            while (altMenuDevam)
            {
                Console.WriteLine();
                BaslikYazdir("ÖDÜNÇ ALMA VE İADE MODÜLÜ");

                int toplamKitap = KutuphaneVerileri.KitapSayisi;
                int musaitSayisi = KutuphaneVerileri.MusaitKitapSayisi();
                int oduncteSayisi = toplamKitap - musaitSayisi;

                Console.WriteLine($"  Özet: Toplam {toplamKitap} kitap  |  Müsait: {musaitSayisi}  |  Ödünçte: {oduncteSayisi}");
                Console.WriteLine();
                Console.WriteLine("  1. Kitap Ödünç Al");
                Console.WriteLine("  2. Kitap İade Et");
                Console.WriteLine("  3. Müsait (Raftaki) Kitapları Listele");
                Console.WriteLine("  4. Ödünçteki Kitapları ve Durumlarını Listele");
                Console.WriteLine("  5. Kitap Müsaitlik Kontrolü (ID ile)");
                Console.WriteLine("  6. Modül Otomatik Testini Çalıştır");
                Console.WriteLine("  0. Ana Menüye Dön");
                Console.WriteLine();
                Console.Write("  Seçiminiz (0-6): ");

                string? girdi = Console.ReadLine();

                if (!int.TryParse(girdi?.Trim(), out int secim))
                {
                    HataYazdir("Lütfen 0 ile 6 arasında geçerli bir sayı giriniz.");
                    continue;
                }

                switch (secim)
                {
                    case 1:
                        KitapOduncAl();
                        break;
                    case 2:
                        KitapIadeEt();
                        break;
                    case 3:
                        MusaitKitaplariListele();
                        break;
                    case 4:
                        OdunctekiKitaplariListele();
                        break;
                    case 5:
                        KitapMusaitlikKontrolEt();
                        break;
                    case 6:
                        OduncModuluTestiniCalistir();
                        break;
                    case 0:
                        altMenuDevam = false;
                        BilgiYazdir("Ödünç alma ve iade menüsünden çıkılıyor...");
                        break;
                    default:
                        HataYazdir("Geçersiz seçim! Lütfen 0 ile 6 arasında bir değer giriniz.");
                        break;
                }
            }
        }

        // ============================================================
        // 2. KİTAP ÖDÜNÇ ALMA
        // ============================================================

        /// <summary>
        /// Rafta müsait olan bir kitabı kullanıcı bilgisi ve seçilen ödünç süresiyle
        /// paralel dizilerde ödünçte olarak işaretler.
        /// </summary>
        public static void KitapOduncAl()
        {
            Console.WriteLine();
            BaslikYazdir("KİTAP ÖDÜNÇ ALMA");

            if (KutuphaneVerileri.KitapSayisi == 0)
            {
                BilgiYazdir("Kütüphanede kayıtlı kitap bulunmamaktadır.");
                return;
            }

            if (KutuphaneVerileri.MusaitKitapSayisi() == 0)
            {
                BilgiYazdir("Şu anda rafta müsait kitap bulunmamaktadır. Tüm kitaplar ödünçtedir.");
                return;
            }

            // Seçim kolaylığı için yalnızca müsait kitapları tablo halinde göster
            int[] musaitIndeksler = MusaitKitapIndeksleriniGetir(out int musaitSayisi);
            Console.WriteLine("  Müsait (Ödünç Alınabilir) Kitaplar:");
            KitapYonetimi.KitapTablosunuYazdir(musaitIndeksler, musaitSayisi);
            Console.WriteLine();
            Console.WriteLine("  (İptal etmek için herhangi bir adımda 0 yazabilirsiniz.)");
            Console.WriteLine();

            if (!KitapIdOku("Ödünç alınacak Kitap ID", out int kitapId))
            {
                BilgiYazdir("Ödünç alma işlemi iptal edildi.");
                return;
            }

            int indeks = KutuphaneVerileri.KitapIndeksiBul(kitapId);
            if (indeks == -1)
            {
                HataYazdir($"{kitapId} ID'li kitap sistemde bulunamadı.");
                return;
            }

            if (!KitapMusaitMi(indeks))
            {
                HataYazdir($"\"{KutuphaneVerileri.KitapAdlari[indeks]}\" şu anda ödünçtedir!");
                Console.WriteLine($"      Ödünç Alan : {KutuphaneVerileri.OduncAlanlar[indeks]}");
                Console.WriteLine($"      Son İade   : {KutuphaneVerileri.SonIadeTarihleri[indeks]:dd.MM.yyyy}");
                return;
            }

            if (!OduncAlanAdiOku(out string oduncAlan))
            {
                BilgiYazdir("Ödünç alma işlemi iptal edildi.");
                return;
            }

            if (!OduncSuresiSec(out int sureGun))
            {
                BilgiYazdir("Ödünç alma işlemi iptal edildi.");
                return;
            }

            DateTime oduncTarihi = DateTime.Today;
            DateTime sonIadeTarihi = oduncTarihi.AddDays(sureGun);

            Console.WriteLine();
            Console.WriteLine("  --- Ödünç İşlemi Özeti ---");
            Console.WriteLine($"  Kitap       : [{KutuphaneVerileri.KitapIdleri[indeks]}] {KutuphaneVerileri.KitapAdlari[indeks]}");
            Console.WriteLine($"  Yazar       : {KutuphaneVerileri.YazarAdlari[indeks]}");
            Console.WriteLine($"  Ödünç Alan  : {oduncAlan}");
            Console.WriteLine($"  Alış Tarihi : {oduncTarihi:dd.MM.yyyy}");
            Console.WriteLine($"  Ödünç Süresi: {sureGun} gün");
            Console.WriteLine($"  Son İade    : {sonIadeTarihi:dd.MM.yyyy}");
            Console.WriteLine();

            if (!OnayAl("Ödünç verme işlemini onaylıyor musunuz? (E/H): "))
            {
                BilgiYazdir("Ödünç alma işlemi kullanıcı tarafından iptal edildi.");
                return;
            }

            OduncKaydiniGuncelle(indeks, oduncAlan, oduncTarihi, sureGun);

            Console.WriteLine();
            BasariYazdir("Kitap başarıyla ödünç verildi!");
            Console.WriteLine($"      Fiş Özeti : [{KutuphaneVerileri.KitapIdleri[indeks]}] {KutuphaneVerileri.KitapAdlari[indeks]} -> {oduncAlan}");
            Console.WriteLine($"      Son İade  : {KutuphaneVerileri.SonIadeTarihleri[indeks]:dd.MM.yyyy}");
            Console.WriteLine($"      Toplam Ödünç Verilen: {KutuphaneVerileri.ToplamOduncVerilenSayisi}");
        }

        // ============================================================
        // 3. KİTAP İADE ETME
        // ============================================================

        /// <summary>
        /// Ödünçte olan bir kitabı teslim alır, gecikme günü ve ceza durumunu kontrol eder,
        /// onaylanırsa paralel dizilerdeki ödünç alanlarını sıfırlayıp sayacı günceller.
        /// </summary>
        public static void KitapIadeEt()
        {
            Console.WriteLine();
            BaslikYazdir("KİTAP İADE ETME");

            int[] oduncIndeksler = OdunctekiKitapIndeksleriniGetir(out int oduncSayisi);
            if (oduncSayisi == 0)
            {
                BilgiYazdir("Şu anda iade bekleyen (ödünçte) kitap bulunmamaktadır.");
                return;
            }

            Console.WriteLine("  Ödünçteki (İade Edilebilir) Kitaplar:");
            OduncTablosunuYazdir(oduncIndeksler, oduncSayisi);
            Console.WriteLine();
            Console.WriteLine("  (İptal etmek için 0 yazabilirsiniz.)");
            Console.WriteLine();

            if (!KitapIdOku("İade edilecek Kitap ID", out int kitapId))
            {
                BilgiYazdir("İade işlemi iptal edildi.");
                return;
            }

            int indeks = KutuphaneVerileri.KitapIndeksiBul(kitapId);
            if (indeks == -1)
            {
                HataYazdir($"{kitapId} ID'li kitap sistemde bulunamadı.");
                return;
            }

            if (KitapMusaitMi(indeks))
            {
                HataYazdir($"\"{KutuphaneVerileri.KitapAdlari[indeks]}\" zaten rafta (müsait) görünüyor! İade işlemi yapılamaz.");
                return;
            }

            DateTime iadeTarihi = DateTime.Today;
            DateTime alisTarihi = KutuphaneVerileri.OduncTarihleri[indeks];
            DateTime sonIadeTarihi = KutuphaneVerileri.SonIadeTarihleri[indeks];
            string oduncAlan = KutuphaneVerileri.OduncAlanlar[indeks];
            string kitapAdi = KutuphaneVerileri.KitapAdlari[indeks];

            int gecikmeGunu = GecikmeGununuHesapla(sonIadeTarihi, iadeTarihi);
            // Entegrasyon notu (Ekip Üyesi 3 - İsra): CezaVeIstatistik.RecursiveCezaHesapla(gecikmeGunu)
            // hazır olduğunda birleştirme sırasında aşağıdaki çarpım yerine doğrudan çağrılabilir.
            decimal cezaTutari = gecikmeGunu > 0
                ? gecikmeGunu * KutuphaneVerileri.GunlukGecikmeCezasi
                : 0m;

            Console.WriteLine();
            Console.WriteLine("  --- İade İşlemi Özeti ---");
            Console.WriteLine($"  Kitap        : [{KutuphaneVerileri.KitapIdleri[indeks]}] {kitapAdi}");
            Console.WriteLine($"  Ödünç Alan   : {oduncAlan}");
            Console.WriteLine($"  Alış Tarihi  : {alisTarihi:dd.MM.yyyy}");
            Console.WriteLine($"  Son İade     : {sonIadeTarihi:dd.MM.yyyy}");
            Console.WriteLine($"  İade Tarihi  : {iadeTarihi:dd.MM.yyyy}");

            if (gecikmeGunu > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Gecikme      : {gecikmeGunu} gün GECİKMİŞ!");
                Console.WriteLine($"  Ceza Tutarı  : {cezaTutari:0.00} TL ({gecikmeGunu} × {KutuphaneVerileri.GunlukGecikmeCezasi:0.00} TL)");
                Console.ResetColor();
            }
            else if (sonIadeTarihi.Date == iadeTarihi.Date)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  Durum        : Tam zamanında (bugün son gün), ceza yok.");
                Console.ResetColor();
            }
            else
            {
                int erkenGun = (sonIadeTarihi.Date - iadeTarihi.Date).Days;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"  Durum        : Süresinden {erkenGun} gün önce iade, ceza yok.");
                Console.ResetColor();
            }

            Console.WriteLine();
            string onaySorusu = cezaTutari > 0m
                ? $"{cezaTutari:0.00} TL gecikme cezası ile iade işlemini onaylıyor musunuz? (E/H): "
                : "İade işlemini onaylıyor musunuz? (E/H): ";

            if (!OnayAl(onaySorusu))
            {
                BilgiYazdir("İade işlemi kullanıcı tarafından iptal edildi.");
                return;
            }

            IadeKaydiniSifirla(indeks, cezaTutari);

            Console.WriteLine();
            BasariYazdir("Kitap başarıyla iade alındı ve tekrar müsait duruma getirildi!");
            Console.WriteLine($"      Fiş Özeti : [{kitapId}] {kitapAdi} ({oduncAlan} -> Raf)");
            if (cezaTutari > 0m)
            {
                Console.WriteLine($"      Tahsil Edilen Ceza   : {cezaTutari:0.00} TL");
                Console.WriteLine($"      Toplam Ceza Kasası   : {KutuphaneVerileri.ToplamTahsilEdilenCeza:0.00} TL");
            }
            Console.WriteLine($"      Toplam İade Edilen   : {KutuphaneVerileri.ToplamIadeEdilenSayisi}");
        }

        // ============================================================
        // 4. MÜSAİTLİK KONTROLÜ VE LİSTELEMELER
        // ============================================================

        /// <summary>
        /// Rafta (müsait) bulunan tüm kitapları listeler.
        /// </summary>
        public static void MusaitKitaplariListele()
        {
            Console.WriteLine();
            BaslikYazdir("MÜSAİT (RAFTAKİ) KİTAPLAR");

            if (KutuphaneVerileri.KitapSayisi == 0)
            {
                BilgiYazdir("Kütüphanede henüz kayıtlı kitap bulunmuyor.");
                return;
            }

            int[] musaitIndeksler = MusaitKitapIndeksleriniGetir(out int musaitSayisi);

            if (musaitSayisi == 0)
            {
                BilgiYazdir("Şu anda rafta müsait kitap bulunmuyor.");
                return;
            }

            KitapYonetimi.KitapTablosunuYazdir(musaitIndeksler, musaitSayisi);
            Console.WriteLine();
            Console.WriteLine($"  Toplam müsait kitap sayısı: {musaitSayisi}/{KutuphaneVerileri.KitapSayisi}");
        }

        /// <summary>
        /// Ödünçte olan tüm kitapları ödünç alan kişi, alış tarihi, son iade tarihi ve kalan gün bilgisiyle listeler.
        /// </summary>
        public static void OdunctekiKitaplariListele()
        {
            Console.WriteLine();
            BaslikYazdir("ÖDÜNÇTEKİ KİTAPLAR");

            int[] oduncIndeksler = OdunctekiKitapIndeksleriniGetir(out int oduncSayisi);

            if (oduncSayisi == 0)
            {
                BilgiYazdir("Şu anda ödünçte olan kitap bulunmamaktadır.");
                return;
            }

            OduncTablosunuYazdir(oduncIndeksler, oduncSayisi);
            Console.WriteLine();
            Console.WriteLine($"  Toplam ödünçteki kitap sayısı: {oduncSayisi}/{KutuphaneVerileri.KitapSayisi}");
        }

        /// <summary>
        /// Girilen kitap ID'sine göre kitabın müsaitlik durumunu detaylı kart olarak gösterir.
        /// </summary>
        public static void KitapMusaitlikKontrolEt()
        {
            Console.WriteLine();
            BaslikYazdir("KİTAP MÜSAİTLİK KONTROLÜ");

            if (KutuphaneVerileri.KitapSayisi == 0)
            {
                BilgiYazdir("Kütüphanede kontrol edilecek kayıtlı kitap bulunmuyor.");
                return;
            }

            if (!KitapIdOku("Kontrol edilecek Kitap ID (iptal için 0)", out int kitapId))
            {
                BilgiYazdir("Müsaitlik kontrolü iptal edildi.");
                return;
            }

            int indeks = KutuphaneVerileri.KitapIndeksiBul(kitapId);
            if (indeks == -1)
            {
                HataYazdir($"{kitapId} ID'li kitap bulunamadı.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("  ┌──────────────────────────────────────────────────────────┐");
            Console.WriteLine($"  │ {"Kitap ID",-16}: {KutuphaneVerileri.KitapIdleri[indeks],-38} │");
            Console.WriteLine($"  │ {"Kitap Adı",-16}: {KitapYonetimi.MetinKisalt(KutuphaneVerileri.KitapAdlari[indeks], 38),-38} │");
            Console.WriteLine($"  │ {"Yazar",-16}: {KitapYonetimi.MetinKisalt(KutuphaneVerileri.YazarAdlari[indeks], 38),-38} │");

            if (KitapMusaitMi(indeks))
            {
                Console.WriteLine($"  │ {"Durum",-16}: {"MÜSAİT (Ödünç alınabilir)",-38} │");
            }
            else
            {
                int gunFarki = (DateTime.Today - KutuphaneVerileri.SonIadeTarihleri[indeks].Date).Days;
                string durumMetni = gunFarki > 0
                    ? $"ÖDÜNÇTE ({gunFarki} gün gecikmiş!)"
                    : gunFarki == 0
                        ? "ÖDÜNÇTE (Bugün son gün)"
                        : $"ÖDÜNÇTE ({Math.Abs(gunFarki)} gün kaldı)";

                Console.WriteLine($"  │ {"Durum",-16}: {KitapYonetimi.MetinKisalt(durumMetni, 38),-38} │");
                Console.WriteLine($"  │ {"Ödünç Alan",-16}: {KitapYonetimi.MetinKisalt(KutuphaneVerileri.OduncAlanlar[indeks], 38),-38} │");
                Console.WriteLine($"  │ {"Alış Tarihi",-16}: {KutuphaneVerileri.OduncTarihleri[indeks].ToString("dd.MM.yyyy"),-38} │");
                Console.WriteLine($"  │ {"Son İade",-16}: {KutuphaneVerileri.SonIadeTarihleri[indeks].ToString("dd.MM.yyyy"),-38} │");
            }

            Console.WriteLine("  └──────────────────────────────────────────────────────────┘");
        }

        // ============================================================
        // 5. DİZİ DURUM GÜNCELLEME VE KONTROL METOTLARI
        // ============================================================

        /// <summary>
        /// Verilen indeksteki kitabın rafta (müsait) olup olmadığını kontrol eder.
        /// Geçersiz indekslerde false döndürür.
        /// </summary>
        public static bool KitapMusaitMi(int indeks)
        {
            if (indeks < 0 || indeks >= KutuphaneVerileri.KitapSayisi)
            {
                return false;
            }

            return !KutuphaneVerileri.OduncteMi[indeks];
        }

        /// <summary>
        /// Ödünç verme işlemini paylaşılan paralel dizilere kaydeder ve sayacı artırır.
        /// </summary>
        public static bool OduncKaydiniGuncelle(int indeks, string oduncAlan, DateTime oduncTarihi, int gunSuresi)
        {
            if (indeks < 0 || indeks >= KutuphaneVerileri.KitapSayisi)
            {
                return false;
            }

            if (KutuphaneVerileri.OduncteMi[indeks])
            {
                return false;
            }

            string temizAd = KitapYonetimi.BasHarfleriBuyut(KitapYonetimi.FazlaBosluklariTemizle(oduncAlan));
            if (string.IsNullOrWhiteSpace(temizAd) || gunSuresi < MinOduncSuresiGun || gunSuresi > MaksOduncSuresiGun)
            {
                return false;
            }

            KutuphaneVerileri.OduncteMi[indeks] = true;
            KutuphaneVerileri.OduncAlanlar[indeks] = temizAd;
            KutuphaneVerileri.OduncTarihleri[indeks] = oduncTarihi.Date;
            KutuphaneVerileri.SonIadeTarihleri[indeks] = oduncTarihi.Date.AddDays(gunSuresi);
            KutuphaneVerileri.ToplamOduncVerilenSayisi++;

            return true;
        }

        /// <summary>
        /// Son iade tarihi ile teslim tarihi arasındaki gecikme gününü hesaplar.
        /// Zamanında veya erken iadelerde 0 döndürür.
        /// </summary>
        public static int GecikmeGununuHesapla(DateTime sonIadeTarihi, DateTime iadeTarihi)
        {
            if (sonIadeTarihi == DateTime.MinValue)
            {
                return 0;
            }

            int fark = (iadeTarihi.Date - sonIadeTarihi.Date).Days;
            return fark > 0 ? fark : 0;
        }

        /// <summary>
        /// İade edilen kitabın ödünç dizisi kayıtlarını sıfırlar, iade sayacını ve
        /// varsa tahsil edilen ceza toplamını günceller.
        /// </summary>
        public static bool IadeKaydiniSifirla(int indeks, decimal cezaTutari)
        {
            if (indeks < 0 || indeks >= KutuphaneVerileri.KitapSayisi)
            {
                return false;
            }

            if (!KutuphaneVerileri.OduncteMi[indeks])
            {
                return false;
            }

            KutuphaneVerileri.OduncteMi[indeks] = false;
            KutuphaneVerileri.OduncAlanlar[indeks] = string.Empty;
            KutuphaneVerileri.OduncTarihleri[indeks] = DateTime.MinValue;
            KutuphaneVerileri.SonIadeTarihleri[indeks] = DateTime.MinValue;
            KutuphaneVerileri.ToplamIadeEdilenSayisi++;

            if (cezaTutari > 0m)
            {
                KutuphaneVerileri.ToplamTahsilEdilenCeza += cezaTutari;
            }

            return true;
        }

        /// <summary>
        /// Rafta (müsait) olan kitapların dizi indekslerini toplar.
        /// </summary>
        public static int[] MusaitKitapIndeksleriniGetir(out int adet)
        {
            int[] indeksler = new int[KutuphaneVerileri.KitapSayisi];
            adet = 0;

            for (int i = 0; i < KutuphaneVerileri.KitapSayisi; i++)
            {
                if (!KutuphaneVerileri.OduncteMi[i])
                {
                    indeksler[adet] = i;
                    adet++;
                }
            }

            return indeksler;
        }

        /// <summary>
        /// Ödünçte olan kitapların dizi indekslerini toplar.
        /// </summary>
        public static int[] OdunctekiKitapIndeksleriniGetir(out int adet)
        {
            int[] indeksler = new int[KutuphaneVerileri.KitapSayisi];
            adet = 0;

            for (int i = 0; i < KutuphaneVerileri.KitapSayisi; i++)
            {
                if (KutuphaneVerileri.OduncteMi[i])
                {
                    indeksler[adet] = i;
                    adet++;
                }
            }

            return indeksler;
        }

        // ============================================================
        // 6. MODÜL OTOMATİK TESTİ (MEVCUT VERİYİ BOZMADAN)
        // ============================================================

        /// <summary>
        /// Ödünç alma, müsaitlik kontrolü, çift ödünç engelleme, iade sıfırlama,
        /// gecikme günü hesabı ve geçersiz indeks senaryolarını mevcut veriyi koruyarak test eder.
        /// </summary>
        public static void OduncModuluTestiniCalistir()
        {
            Console.WriteLine();
            BaslikYazdir("ÖDÜNÇ ALMA VE İADE MODÜLÜ — OTOMATİK TEST");

            if (KutuphaneVerileri.KitapSayisi == 0)
            {
                BilgiYazdir("Test için en az 1 kayıtlı kitap gereklidir.");
                return;
            }

            int[] musaitIndeksler = MusaitKitapIndeksleriniGetir(out int musaitSayisi);
            int testIndeks = musaitSayisi > 0 ? musaitIndeksler[0] : 0;

            // Mevcut dizi ve sayaç durumunu yedekle (test sonunda birebir geri yüklenecek)
            bool eskiOduncte = KutuphaneVerileri.OduncteMi[testIndeks];
            string eskiAlan = KutuphaneVerileri.OduncAlanlar[testIndeks];
            DateTime eskiAlis = KutuphaneVerileri.OduncTarihleri[testIndeks];
            DateTime eskiSonIade = KutuphaneVerileri.SonIadeTarihleri[testIndeks];
            int eskiToplamOdunc = KutuphaneVerileri.ToplamOduncVerilenSayisi;
            int eskiToplamIade = KutuphaneVerileri.ToplamIadeEdilenSayisi;
            decimal eskiToplamCeza = KutuphaneVerileri.ToplamTahsilEdilenCeza;

            int gecenTest = 0;
            int toplamTest = 8;

            try
            {
                // Test için seçilen kaydı başlangıçta müsait hale getir
                KutuphaneVerileri.OduncteMi[testIndeks] = false;
                KutuphaneVerileri.OduncAlanlar[testIndeks] = string.Empty;
                KutuphaneVerileri.OduncTarihleri[testIndeks] = DateTime.MinValue;
                KutuphaneVerileri.SonIadeTarihleri[testIndeks] = DateTime.MinValue;

                DateTime bugun = DateTime.Today;

                gecenTest += TestSonucuYazdir(
                    "1. Geçersiz indeks kontrolü (KitapMusaitMi(-1) == false)",
                    !KitapMusaitMi(-1) && !KitapMusaitMi(KutuphaneVerileri.KitapSayisi));

                gecenTest += TestSonucuYazdir(
                    "2. Müsait kitap kontrolü (KitapMusaitMi == true)",
                    KitapMusaitMi(testIndeks));

                bool oduncOk = OduncKaydiniGuncelle(testIndeks, "  duru   çolak ", bugun.AddDays(-20), 14);
                gecenTest += TestSonucuYazdir(
                    "3. Ödünç alma ve dizi/isim güncelleme ('Duru Çolak')",
                    oduncOk && KutuphaneVerileri.OduncteMi[testIndeks]
                            && KutuphaneVerileri.OduncAlanlar[testIndeks] == "Duru Çolak"
                            && KutuphaneVerileri.ToplamOduncVerilenSayisi == eskiToplamOdunc + 1);

                gecenTest += TestSonucuYazdir(
                    "4. Zaten ödünçte olan kitabı tekrar vermeme kontrolü",
                    !OduncKaydiniGuncelle(testIndeks, "Başka Kişi", bugun, 14));

                int gecikme = GecikmeGununuHesapla(KutuphaneVerileri.SonIadeTarihleri[testIndeks], bugun);
                gecenTest += TestSonucuYazdir(
                    "5. Gecikme günü hesabı (20-14 = 6 gün)",
                    gecikme == 6);

                int erkenIade = GecikmeGununuHesapla(bugun.AddDays(5), bugun);
                gecenTest += TestSonucuYazdir(
                    "6. Erken iade gecikme hesabı (0 gün)",
                    erkenIade == 0);

                decimal testCeza = gecikme * KutuphaneVerileri.GunlukGecikmeCezasi;
                bool iadeOk = IadeKaydiniSifirla(testIndeks, testCeza);
                gecenTest += TestSonucuYazdir(
                    "7. İade sıfırlama, sayaç ve ceza kasası güncelleme",
                    iadeOk && !KutuphaneVerileri.OduncteMi[testIndeks]
                           && KutuphaneVerileri.OduncAlanlar[testIndeks] == string.Empty
                           && KutuphaneVerileri.OduncTarihleri[testIndeks] == DateTime.MinValue
                           && KutuphaneVerileri.SonIadeTarihleri[testIndeks] == DateTime.MinValue
                           && KutuphaneVerileri.ToplamIadeEdilenSayisi == eskiToplamIade + 1
                           && KutuphaneVerileri.ToplamTahsilEdilenCeza == eskiToplamCeza + testCeza);

                gecenTest += TestSonucuYazdir(
                    "8. Raftaki kitabı tekrar iade etmeme kontrolü",
                    !IadeKaydiniSifirla(testIndeks, 0m));
            }
            finally
            {
                // Canlı veriyi test öncesi haline eksiksiz geri yükle
                KutuphaneVerileri.OduncteMi[testIndeks] = eskiOduncte;
                KutuphaneVerileri.OduncAlanlar[testIndeks] = eskiAlan;
                KutuphaneVerileri.OduncTarihleri[testIndeks] = eskiAlis;
                KutuphaneVerileri.SonIadeTarihleri[testIndeks] = eskiSonIade;
                KutuphaneVerileri.ToplamOduncVerilenSayisi = eskiToplamOdunc;
                KutuphaneVerileri.ToplamIadeEdilenSayisi = eskiToplamIade;
                KutuphaneVerileri.ToplamTahsilEdilenCeza = eskiToplamCeza;
            }

            Console.WriteLine();
            if (gecenTest == toplamTest)
            {
                BasariYazdir($"Tüm testler geçti: {gecenTest}/{toplamTest} (Mevcut veriler korundu.)");
            }
            else
            {
                HataYazdir($"Bazı testler başarısız: {gecenTest}/{toplamTest}");
            }
        }

        private static int TestSonucuYazdir(string testAdi, bool basarili)
        {
            if (basarili)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"  [GEÇTİ] {testAdi}");
                Console.ResetColor();
                return 1;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [KALDI] {testAdi}");
            Console.ResetColor();
            return 0;
        }

        // ============================================================
        // 7. GİRİŞ DOĞRULAMA VE EKRAN YARDIMCILARI
        // ============================================================

        private static bool KitapIdOku(string etiket, out int kitapId)
        {
            while (true)
            {
                Console.Write($"  {etiket}: ");
                string? girdi = Console.ReadLine();

                if (!int.TryParse(girdi?.Trim(), out int girilenId))
                {
                    HataYazdir("Lütfen geçerli bir sayısal Kitap ID giriniz.");
                    continue;
                }

                if (girilenId == 0)
                {
                    kitapId = 0;
                    return false;
                }

                if (girilenId < 0)
                {
                    HataYazdir("Kitap ID pozitif bir tam sayı olmalıdır.");
                    continue;
                }

                kitapId = girilenId;
                return true;
            }
        }

        private static bool OduncAlanAdiOku(out string oduncAlan)
        {
            while (true)
            {
                Console.Write("  Ödünç Alan Ad Soyad (iptal için 0): ");
                string hamGirdi = Console.ReadLine() ?? string.Empty;
                string temiz = KitapYonetimi.FazlaBosluklariTemizle(hamGirdi);

                if (temiz == "0")
                {
                    oduncAlan = string.Empty;
                    return false;
                }

                if (string.IsNullOrWhiteSpace(temiz))
                {
                    HataYazdir("Ödünç alan kişinin adı boş bırakılamaz.");
                    continue;
                }

                if (temiz.Length < 2 || temiz.Length > 50)
                {
                    HataYazdir("Ad Soyad 2 ile 50 karakter arasında olmalıdır.");
                    continue;
                }

                bool harfVarMi = false;
                for (int i = 0; i < temiz.Length; i++)
                {
                    if (char.IsLetter(temiz[i]))
                    {
                        harfVarMi = true;
                        break;
                    }
                }

                if (!harfVarMi)
                {
                    HataYazdir("Lütfen en az bir harf içeren geçerli bir Ad Soyad giriniz.");
                    continue;
                }

                oduncAlan = KitapYonetimi.BasHarfleriBuyut(temiz);
                return true;
            }
        }

        private static bool OduncSuresiSec(out int sureGun)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("  Ödünç süresi seçiniz:");
                Console.WriteLine($"    1. Standart Süre ({KutuphaneVerileri.VarsayilanOduncSuresiGun} gün — Varsayılan)");
                Console.WriteLine("    2. Kısa Süre (7 gün)");
                Console.WriteLine("    3. Uzatılmış Süre (21 gün)");
                Console.WriteLine($"    4. Özel Gün Sayısı ({MinOduncSuresiGun}-{MaksOduncSuresiGun} gün)");
                Console.WriteLine("    0. İptal Et");
                Console.Write("  Süre Seçiminiz: ");

                string? girdi = Console.ReadLine();
                if (!int.TryParse(girdi?.Trim(), out int secim))
                {
                    HataYazdir("Lütfen 0 ile 4 arasında geçerli bir sayı giriniz.");
                    continue;
                }

                switch (secim)
                {
                    case 0:
                        sureGun = 0;
                        return false;
                    case 1:
                        sureGun = KutuphaneVerileri.VarsayilanOduncSuresiGun;
                        return true;
                    case 2:
                        sureGun = 7;
                        return true;
                    case 3:
                        sureGun = 21;
                        return true;
                    case 4:
                        if (OzelGunSayisiOku(out sureGun))
                        {
                            return true;
                        }
                        break;
                    default:
                        HataYazdir("Geçersiz seçim! Lütfen 0 ile 4 arasında bir değer giriniz.");
                        break;
                }
            }
        }

        private static bool OzelGunSayisiOku(out int gun)
        {
            while (true)
            {
                Console.Write($"  Ödünç gün sayısı ({MinOduncSuresiGun}-{MaksOduncSuresiGun}, geri dönmek için 0): ");
                string? girdi = Console.ReadLine();

                if (!int.TryParse(girdi?.Trim(), out int girilenGun))
                {
                    HataYazdir("Lütfen geçerli bir tam sayı giriniz.");
                    continue;
                }

                if (girilenGun == 0)
                {
                    gun = 0;
                    return false;
                }

                if (girilenGun < MinOduncSuresiGun || girilenGun > MaksOduncSuresiGun)
                {
                    HataYazdir($"Ödünç süresi {MinOduncSuresiGun} ile {MaksOduncSuresiGun} gün arasında olmalıdır.");
                    continue;
                }

                gun = girilenGun;
                return true;
            }
        }

        private static bool OnayAl(string soru)
        {
            while (true)
            {
                Console.Write($"  {soru}");
                string cevap = (Console.ReadLine() ?? string.Empty).Trim().ToLower(TurkceKultur);

                switch (cevap)
                {
                    case "e":
                    case "evet":
                        return true;
                    case "h":
                    case "hayir":
                    case "hayır":
                        return false;
                    default:
                        HataYazdir("Lütfen 'E' (Evet) veya 'H' (Hayır) giriniz.");
                        break;
                }
            }
        }

        private static void OduncTablosunuYazdir(int[] indeksler, int kayitSayisi)
        {
            const string cizgi = "  ────────────────────────────────────────────────────────────────────────────────────────────────────";

            Console.WriteLine(cizgi);
            Console.WriteLine(
                $"  {"ID",-5} {"Kitap Adı",-26} {"Ödünç Alan",-20} {"Alış",-12} {"Son İade",-12} {"Durum",-20}");
            Console.WriteLine(cizgi);

            for (int s = 0; s < kayitSayisi; s++)
            {
                int i = indeksler[s];

                string ad = KitapYonetimi.MetinKisalt(KutuphaneVerileri.KitapAdlari[i], 25).PadRight(26);
                string alan = KitapYonetimi.MetinKisalt(KutuphaneVerileri.OduncAlanlar[i], 19).PadRight(20);
                string alis = KutuphaneVerileri.OduncTarihleri[i].ToString("dd.MM.yyyy").PadRight(12);
                string sonIade = KutuphaneVerileri.SonIadeTarihleri[i].ToString("dd.MM.yyyy").PadRight(12);

                int gunFarki = (DateTime.Today - KutuphaneVerileri.SonIadeTarihleri[i].Date).Days;

                Console.Write($"  {KutuphaneVerileri.KitapIdleri[i],-5} {ad} {alan} {alis} {sonIade} ");

                if (gunFarki > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"{gunFarki} gün gecikmiş");
                }
                else if (gunFarki == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Bugün son gün");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"{Math.Abs(gunFarki)} gün kaldı");
                }

                Console.ResetColor();
            }

            Console.WriteLine(cizgi);
        }

        private static void BaslikYazdir(string baslik)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  ═══ {baslik} ═══");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void BasariYazdir(string mesaj)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  [✓] {mesaj}");
            Console.ResetColor();
        }

        private static void HataYazdir(string mesaj)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [!] {mesaj}");
            Console.ResetColor();
        }

        private static void BilgiYazdir(string mesaj)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  [i] {mesaj}");
            Console.ResetColor();
        }
    }
}
