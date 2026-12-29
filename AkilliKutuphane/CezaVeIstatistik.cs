using System.Globalization;

namespace AkilliKutuphane
{
    /// <summary>
    /// 3. Kişi — İsra Günay (2618009104, @gunayisra1-lab) tarafından geliştirilen
    /// Ceza Hesaplama (Recursive) ve İstatistik Modülü.
    ///
    /// Commit 1 kapsamı:
    /// - Gecikme günü kontrolü (GecikmeGununuHesapla)
    /// - Özyinelemeli (Recursive) ceza hesaplama metotları
    /// - Gün sayısı, tarih aralığı ve kitap ID bazlı ceza hesaplayıcı
    /// </summary>
    public static class CezaVeIstatistik
    {
        private static readonly CultureInfo TurkceKultur = new CultureInfo("tr-TR");
        private const int MaksimumHesapGunu = 3650;
        private const int AdimGosterimLimiti = 15;

        // ============================================================
        // 1. CEZA VE İSTATİSTİK ALT MENÜSÜ (SWITCH-CASE)
        // ============================================================

        /// <summary>
        /// Ana menünün 5. seçeneğinden çağrılan giriş noktası.
        /// </summary>
        public static void CezaVeIstatistikMenusu()
        {
            bool altMenuDevam = true;

            while (altMenuDevam)
            {
                Console.WriteLine();
                BaslikYazdir("CEZA HESAPLAMA VE İSTATİSTİK MODÜLÜ");

                Console.WriteLine($"  Günlük gecikme cezası: {KutuphaneVerileri.GunlukGecikmeCezasi:0.00} TL  |  " +
                                  $"Tahsil Edilen: {KutuphaneVerileri.ToplamTahsilEdilenCeza:0.00} TL");
                Console.WriteLine();
                Console.WriteLine("  1. Gecikme ve Ceza Hesaplayıcı (Recursive)");
                Console.WriteLine("  2. Geciken Kitaplar Raporu (yakında)");
                Console.WriteLine("  3. Ödünç / İade Raporları ve İstatistikler (yakında)");
                Console.WriteLine("  0. Ana Menüye Dön");
                Console.WriteLine();
                Console.Write("  Seçiminiz (0-3): ");

                string? girdi = Console.ReadLine();

                if (!int.TryParse(girdi?.Trim(), out int secim))
                {
                    HataYazdir("Lütfen 0 ile 3 arasında geçerli bir sayı giriniz.");
                    continue;
                }

                switch (secim)
                {
                    case 1:
                        CezaHesaplamaMenusu();
                        break;
                    case 2:
                    case 3:
                        BilgiYazdir("Raporlama ve istatistik ekranı bir sonraki commit ile eklenecektir.");
                        break;
                    case 0:
                        altMenuDevam = false;
                        BilgiYazdir("Ceza ve istatistik menüsünden çıkılıyor...");
                        break;
                    default:
                        HataYazdir("Geçersiz seçim! Lütfen 0 ile 3 arasında bir değer giriniz.");
                        break;
                }
            }
        }

        // ============================================================
        // 2. RECURSIVE (ÖZYİNELEMELİ) CEZA HESAPLAMA VE GECİKME KONTROLÜ
        // ============================================================

        /// <summary>
        /// Günlük varsayılan gecikme cezasını (KutuphaneVerileri.GunlukGecikmeCezasi) kullanarak
        /// gecikme gününe göre özyinelemeli (recursive) ceza tutarını hesaplar.
        /// </summary>
        public static decimal RecursiveCezaHesapla(int gecikmeGunu)
        {
            return RecursiveCezaHesapla(gecikmeGunu, KutuphaneVerileri.GunlukGecikmeCezasi);
        }

        /// <summary>
        /// Verilen günlük ceza tutarı ve gecikme gününe göre özyinelemeli (recursive) ceza hesaplar.
        /// Temel durum (base case): gecikmeGunu &lt;= 0 ise 0 TL döndürür.
        /// </summary>
        public static decimal RecursiveCezaHesapla(int gecikmeGunu, decimal gunlukCeza)
        {
            if (gecikmeGunu <= 0 || gunlukCeza <= 0m)
            {
                return 0m;
            }

            return gunlukCeza + RecursiveCezaHesapla(gecikmeGunu - 1, gunlukCeza);
        }

        /// <summary>
        /// Bir dizideki gecikme günleri için toplam ceza tutarını özyinelemeli (recursive) olarak hesaplar.
        /// </summary>
        public static decimal RecursiveToplamCezaHesapla(int[] gecikmeGunleri, int indeks)
        {
            if (gecikmeGunleri == null || indeks < 0 || indeks >= gecikmeGunleri.Length)
            {
                return 0m;
            }

            decimal mevcutCeza = RecursiveCezaHesapla(gecikmeGunleri[indeks]);
            return mevcutCeza + RecursiveToplamCezaHesapla(gecikmeGunleri, indeks + 1);
        }

        /// <summary>
        /// Recursive ceza hesabı adımlarını eğitim ve hata ayıklama amaçlı ekrana yazdırır.
        /// </summary>
        public static void RecursiveCezaAdimlariniYazdir(int gecikmeGunu, decimal gunlukCeza, int adim)
        {
            if (gecikmeGunu <= 0)
            {
                Console.WriteLine("    [Base Case] gecikmeGunu = 0  ->  0,00 TL döndürülür.");
                return;
            }

            decimal araToplam = adim * gunlukCeza;
            Console.WriteLine($"    [Adım {adim,2}] {gunlukCeza:0.00} TL + RecursiveCezaHesapla({gecikmeGunu - 1})  " +
                              $"(biriken: {araToplam:0.00} TL)");
            RecursiveCezaAdimlariniYazdir(gecikmeGunu - 1, gunlukCeza, adim + 1);
        }

        /// <summary>
        /// Son iade tarihi ile referans tarih arasındaki gecikme gününü hesaplar.
        /// Zamanında veya erken teslimlerde ya da geçersiz tarihte 0 döndürür.
        /// </summary>
        public static int GecikmeGununuHesapla(DateTime sonIadeTarihi, DateTime referansTarihi)
        {
            if (sonIadeTarihi == DateTime.MinValue)
            {
                return 0;
            }

            int gunFarki = (referansTarihi.Date - sonIadeTarihi.Date).Days;
            return gunFarki > 0 ? gunFarki : 0;
        }

        /// <summary>
        /// Gün sayısı, tarih aralığı veya kayıtlı ödünç kitap ID'sine göre gecikme ve ceza hesaplatan alt menü.
        /// </summary>
        private static void CezaHesaplamaMenusu()
        {
            Console.WriteLine();
            BaslikYazdir("GECİKME VE CEZA HESAPLAYICI (RECURSIVE)");
            Console.WriteLine($"  Günlük gecikme cezası : {KutuphaneVerileri.GunlukGecikmeCezasi:0.00} TL");
            Console.WriteLine($"  Varsayılan ödünç süre : {KutuphaneVerileri.VarsayilanOduncSuresiGun} gün");
            Console.WriteLine();
            Console.WriteLine("  1. Gecikme gün sayısına göre hesapla");
            Console.WriteLine("  2. Son iade ve teslim tarihine göre hesapla (gg.aa.yyyy)");
            Console.WriteLine("  3. Ödünçteki bir kitabın güncel cezasını sorgula (ID ile)");
            Console.WriteLine("  0. Geri Dön");
            Console.WriteLine();
            Console.Write("  Hesaplama yöntemi seçiniz (0-3): ");

            string? girdi = Console.ReadLine();
            if (!int.TryParse(girdi?.Trim(), out int secim))
            {
                HataYazdir("Lütfen 0 ile 3 arasında geçerli bir sayı giriniz.");
                return;
            }

            switch (secim)
            {
                case 0:
                    return;
                case 1:
                    GunSayisiIleCezaHesapla();
                    break;
                case 2:
                    TarihAraligiIleCezaHesapla();
                    break;
                case 3:
                    KitapIdIleCezaSorgula();
                    break;
                default:
                    HataYazdir("Geçersiz seçim! Lütfen 0 ile 3 arasında bir değer giriniz.");
                    break;
            }
        }

        private static void GunSayisiIleCezaHesapla()
        {
            Console.WriteLine();
            Console.Write($"  Gecikme gün sayısını giriniz (0-{MaksimumHesapGunu}, iptal için -1): ");
            string? girdi = Console.ReadLine();

            if (!int.TryParse(girdi?.Trim(), out int gecikmeGunu))
            {
                HataYazdir("Lütfen geçerli bir tam sayı giriniz.");
                return;
            }

            if (gecikmeGunu == -1)
            {
                BilgiYazdir("Ceza hesaplama iptal edildi.");
                return;
            }

            if (gecikmeGunu < 0 || gecikmeGunu > MaksimumHesapGunu)
            {
                HataYazdir($"Gecikme günü 0 ile {MaksimumHesapGunu} arasında olmalıdır.");
                return;
            }

            CezaSonucunuYazdir("Gün Sayısı Hesabı", gecikmeGunu, KutuphaneVerileri.GunlukGecikmeCezasi);
        }

        private static void TarihAraligiIleCezaHesapla()
        {
            Console.WriteLine();
            if (!TarihOku("Son iade tarihini giriniz (gg.aa.yyyy, iptal için 0): ", out DateTime sonIadeTarihi))
            {
                BilgiYazdir("Tarih bazlı ceza hesaplama iptal edildi.");
                return;
            }

            if (!TarihOku("İade / kontrol tarihini giriniz (gg.aa.yyyy, iptal için 0): ", out DateTime teslimTarihi))
            {
                BilgiYazdir("Tarih bazlı ceza hesaplama iptal edildi.");
                return;
            }

            int gecikmeGunu = GecikmeGununuHesapla(sonIadeTarihi, teslimTarihi);

            if (gecikmeGunu > MaksimumHesapGunu)
            {
                HataYazdir($"Hesaplanan gecikme süresi {MaksimumHesapGunu} günü aştı. Lütfen tarihleri kontrol ediniz.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"  Son İade Tarihi  : {sonIadeTarihi:dd.MM.yyyy}");
            Console.WriteLine($"  Teslim Tarihi    : {teslimTarihi:dd.MM.yyyy}");

            if (teslimTarihi.Date < sonIadeTarihi.Date)
            {
                int erkenGun = (sonIadeTarihi.Date - teslimTarihi.Date).Days;
                BasariYazdir($"Kitap süresinden {erkenGun} gün erken teslim edilmiş.");
            }
            else if (teslimTarihi.Date == sonIadeTarihi.Date)
            {
                BilgiYazdir("Kitap tam son gününde teslim edilmiş.");
            }

            CezaSonucunuYazdir("Tarih Aralığı Hesabı", gecikmeGunu, KutuphaneVerileri.GunlukGecikmeCezasi);
        }

        private static void KitapIdIleCezaSorgula()
        {
            Console.WriteLine();
            Console.Write("  Sorgulanacak Kitap ID (iptal için 0): ");
            string? girdi = Console.ReadLine();

            if (!int.TryParse(girdi?.Trim(), out int kitapId))
            {
                HataYazdir("Lütfen geçerli bir sayısal Kitap ID giriniz.");
                return;
            }

            if (kitapId == 0)
            {
                BilgiYazdir("Ceza sorgulama iptal edildi.");
                return;
            }

            int indeks = KutuphaneVerileri.KitapIndeksiBul(kitapId);
            if (indeks == -1)
            {
                HataYazdir($"{kitapId} ID'li kitap sistemde bulunamadı.");
                return;
            }

            if (!KutuphaneVerileri.OduncteMi[indeks])
            {
                BilgiYazdir($"\"{KutuphaneVerileri.KitapAdlari[indeks]}\" şu anda rafta (müsait). Aktif gecikme cezası yoktur.");
                return;
            }

            DateTime sonIade = KutuphaneVerileri.SonIadeTarihleri[indeks];
            int gecikmeGunu = GecikmeGununuHesapla(sonIade, DateTime.Today);

            Console.WriteLine();
            Console.WriteLine($"  Kitap        : [{KutuphaneVerileri.KitapIdleri[indeks]}] {KutuphaneVerileri.KitapAdlari[indeks]}");
            Console.WriteLine($"  Ödünç Alan   : {KutuphaneVerileri.OduncAlanlar[indeks]}");
            Console.WriteLine($"  Alış Tarihi  : {KutuphaneVerileri.OduncTarihleri[indeks]:dd.MM.yyyy}");
            Console.WriteLine($"  Son İade     : {sonIade:dd.MM.yyyy}");

            if (gecikmeGunu == 0)
            {
                int kalanGun = (sonIade.Date - DateTime.Today).Days;
                string durum = kalanGun == 0 ? "Bugün son gün!" : $"Teslime {kalanGun} gün var.";
                BasariYazdir($"Gecikme yok. {durum}");
            }

            CezaSonucunuYazdir("Kitap Ceza Sorgusu", gecikmeGunu, KutuphaneVerileri.GunlukGecikmeCezasi);
        }

        private static void CezaSonucunuYazdir(string baslik, int gecikmeGunu, decimal gunlukCeza)
        {
            decimal toplamCeza = RecursiveCezaHesapla(gecikmeGunu, gunlukCeza);

            Console.WriteLine();
            Console.WriteLine($"  --- {baslik} Sonucu ---");
            Console.WriteLine($"  Gecikme Günü   : {gecikmeGunu} gün");
            Console.WriteLine($"  Günlük Ceza    : {gunlukCeza:0.00} TL");

            if (toplamCeza > 0m)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  Toplam Ceza    : {toplamCeza:0.00} TL  (Recursive hesaplandı)");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  Toplam Ceza    : 0,00 TL  (Ceza uygulanmaz)");
                Console.ResetColor();
            }

            if (gecikmeGunu > 0 && gecikmeGunu <= AdimGosterimLimiti)
            {
                Console.WriteLine();
                Console.WriteLine("  Recursive Çağrı Adımları:");
                RecursiveCezaAdimlariniYazdir(gecikmeGunu, gunlukCeza, 1);
            }
        }

        // ============================================================
        // 3. GİRİŞ DOĞRULAMA VE EKRAN YARDIMCILARI
        // ============================================================

        private static bool TarihOku(string etiket, out DateTime tarih)
        {
            string[] formatlar = { "dd.MM.yyyy", "d.M.yyyy", "dd/MM/yyyy", "d/M/yyyy" };

            while (true)
            {
                Console.Write($"  {etiket}");
                string girdi = (Console.ReadLine() ?? string.Empty).Trim();

                if (girdi == "0")
                {
                    tarih = DateTime.MinValue;
                    return false;
                }

                if (DateTime.TryParseExact(girdi, formatlar, TurkceKultur, DateTimeStyles.None, out tarih))
                {
                    return true;
                }

                HataYazdir("Geçersiz tarih formatı! Örnek: 29.12.2026");
            }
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
