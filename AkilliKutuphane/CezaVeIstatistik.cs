using System.Globalization;

namespace AkilliKutuphane
{
    /// <summary>
    /// 3. Kişi — İsra Günay (2618009104, @gunayisra1-lab) tarafından geliştirilen
    /// Ceza Hesaplama (Recursive) ve İstatistik Modülü.
    ///
    /// Kullanılan BLI 1117 Programlama Temelleri yapıları:
    /// - Özyinelemeli (Recursive) metotlar: RecursiveCezaHesapla, RecursiveToplamCezaHesapla,
    ///   RecursiveCezaAdimlariniYazdir
    /// - Tarih ve gecikme günü kontrolü (DateTime, TryParseExact)
    /// - switch-case, while, for, if-else if-else karar ve döngü yapıları
    /// - Paralel diziler üzerinde raporlama ve kategori dağılımı (Ekstra koleksiyon/LINQ kullanmadan)
    /// - Hatalı giriş kontrolü (int.TryParse, aralık denetimi, sıfıra bölme koruması, 0 ile iptal)
    /// - Mevcut veriyi koruyan otomatik modül testi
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
        /// switch-case yapısı ile ceza hesaplama, raporlar, istatistik ekranı ve testlere yönlendirir.
        /// </summary>
        public static void CezaVeIstatistikMenusu()
        {
            bool altMenuDevam = true;

            while (altMenuDevam)
            {
                Console.WriteLine();
                BaslikYazdir("CEZA HESAPLAMA VE İSTATİSTİK MODÜLÜ");

                int[] gecikenIndeksler = GecikenKitapIndeksleriniGetir(out int gecikenSayisi);
                int oduncteSayisi = OdunctekiKitapSayisiniGetir();
                decimal bekleyenCeza = ToplamBekleyenCezayiHesapla(gecikenIndeksler, gecikenSayisi);

                Console.WriteLine($"  Özet: Ödünçte: {oduncteSayisi}  |  Geciken: {gecikenSayisi}  |  " +
                                  $"Bekleyen Ceza: {bekleyenCeza:0.00} TL  |  " +
                                  $"Tahsil Edilen: {KutuphaneVerileri.ToplamTahsilEdilenCeza:0.00} TL");
                Console.WriteLine();
                Console.WriteLine("  1. Gecikme ve Ceza Hesaplayıcı (Recursive)");
                Console.WriteLine("  2. Geciken Kitaplar Raporu");
                Console.WriteLine("  3. Ödünç Alınan Kitaplar Raporu");
                Console.WriteLine("  4. İade Edilen Kitaplar Raporu");
                Console.WriteLine("  5. Genel İstatistik Ekranı");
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
                        CezaHesaplamaMenusu();
                        break;
                    case 2:
                        GecikenKitaplarRaporu();
                        break;
                    case 3:
                        OduncAlinanKitaplarRaporu();
                        break;
                    case 4:
                        IadeEdilenKitaplarRaporu();
                        break;
                    case 5:
                        GenelIstatistikEkraniniGoster();
                        break;
                    case 6:
                        CezaVeIstatistikTestiniCalistir();
                        break;
                    case 0:
                        altMenuDevam = false;
                        BilgiYazdir("Ceza ve istatistik menüsünden çıkılıyor...");
                        break;
                    default:
                        HataYazdir("Geçersiz seçim! Lütfen 0 ile 6 arasında bir değer giriniz.");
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
        /// Özyinelemeli adım: günlükCeza + RecursiveCezaHesapla(gecikmeGunu - 1, günlükCeza)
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
                Console.WriteLine($"    [Base Case] gecikmeGunu = 0  ->  0,00 TL döndürülür.");
                return;
            }

            decimal araToplam = adim * gunlukCeza;
            Console.WriteLine($"    [Adım {adim,2}] {gunlukCeza:0.00} TL + RecursiveCezaHesapla({gecikmeGunu - 1})  " +
                              $"(biriken: {araToplam:0.00} TL)");
            RecursiveCezaAdimlariniYazdir(gecikmeGunu - 1, gunlukCeza, adim + 1);
        }

        /// <summary>
        /// Son iade tarihi ile referans (iade veya bugünkü) tarih arasındaki gecikme gününü hesaplar.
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
            int oduncteSayisi = OdunctekiKitapSayisiniGetir();
            if (oduncteSayisi == 0)
            {
                BilgiYazdir("Şu anda ödünçte olan kitap bulunmamaktadır.");
                return;
            }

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
            else if (gecikmeGunu > AdimGosterimLimiti)
            {
                Console.WriteLine($"  (Not: {AdimGosterimLimiti} günden büyük değerlerde adım dökümü ekranı doldurmamak için gizlendi.)");
            }
        }

        // ============================================================
        // 3. RAPORLAR (GECİKEN / ÖDÜNÇ ALINAN / İADE EDİLEN)
        // ============================================================

        /// <summary>
        /// Son iade tarihi geçmiş kitapları, gecikme günlerini ve recursive hesaplanan ceza tutarlarını raporlar.
        /// </summary>
        public static void GecikenKitaplarRaporu()
        {
            Console.WriteLine();
            BaslikYazdir("GECİKEN KİTAPLAR RAPORU");

            int[] gecikenIndeksler = GecikenKitapIndeksleriniGetir(out int gecikenSayisi);

            if (gecikenSayisi == 0)
            {
                BasariYazdir("Harika! Şu anda gecikmiş kitap bulunmamaktadır.");
                Console.WriteLine($"  Aktif ödünçteki kitap sayısı : {OdunctekiKitapSayisiniGetir()}");
                return;
            }

            int[] gecikmeGunleri = new int[gecikenSayisi];
            int toplamGecikmeGunu = 0;
            int enCokGecikenIndeks = gecikenIndeksler[0];
            int enYuksekGecikme = 0;

            const string cizgi = "  ────────────────────────────────────────────────────────────────────────────────────────────────────";
            Console.WriteLine(cizgi);
            Console.WriteLine(
                $"  {"ID",-5} {"Kitap Adı",-26} {"Ödünç Alan",-20} {"Son İade",-12} {"Gecikme",-12} {"Ceza (TL)",12}");
            Console.WriteLine(cizgi);

            for (int s = 0; s < gecikenSayisi; s++)
            {
                int i = gecikenIndeksler[s];
                int gecikme = GecikmeGununuHesapla(KutuphaneVerileri.SonIadeTarihleri[i], DateTime.Today);
                decimal ceza = RecursiveCezaHesapla(gecikme);

                gecikmeGunleri[s] = gecikme;
                toplamGecikmeGunu += gecikme;

                if (gecikme > enYuksekGecikme)
                {
                    enYuksekGecikme = gecikme;
                    enCokGecikenIndeks = i;
                }

                string ad = KitapYonetimi.MetinKisalt(KutuphaneVerileri.KitapAdlari[i], 25).PadRight(26);
                string alan = KitapYonetimi.MetinKisalt(KutuphaneVerileri.OduncAlanlar[i], 19).PadRight(20);
                string sonIade = KutuphaneVerileri.SonIadeTarihleri[i].ToString("dd.MM.yyyy").PadRight(12);
                string gecikmeMetni = $"{gecikme} gün".PadRight(12);

                Console.Write($"  {KutuphaneVerileri.KitapIdleri[i],-5} {ad} {alan} {sonIade} ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{gecikmeMetni} {ceza,9:0.00} TL");
                Console.ResetColor();
            }

            Console.WriteLine(cizgi);

            decimal toplamBekleyenCeza = RecursiveToplamCezaHesapla(gecikmeGunleri, 0);
            double ortalamaGecikme = (double)toplamGecikmeGunu / gecikenSayisi;

            Console.WriteLine();
            Console.WriteLine($"  Geciken Kitap Sayısı      : {gecikenSayisi}");
            Console.WriteLine($"  Toplam Gecikme Günü       : {toplamGecikmeGunu} gün  (Ortalama: {ortalamaGecikme:0.0} gün)");
            Console.WriteLine($"  En Çok Geciken Kitap      : [{KutuphaneVerileri.KitapIdleri[enCokGecikenIndeks]}] " +
                              $"{KutuphaneVerileri.KitapAdlari[enCokGecikenIndeks]} ({enYuksekGecikme} gün)");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  Bekleyen Toplam Ceza      : {toplamBekleyenCeza:0.00} TL  (RecursiveToplamCezaHesapla ile)");
            Console.ResetColor();
        }

        /// <summary>
        /// Toplam ve aktif ödünç alınan kitap sayılarını ve zamanlama durumunu raporlar.
        /// </summary>
        public static void OduncAlinanKitaplarRaporu()
        {
            Console.WriteLine();
            BaslikYazdir("ÖDÜNÇ ALINAN KİTAPLAR RAPORU");

            int toplamKitap = KutuphaneVerileri.KitapSayisi;
            int toplamOduncVerilen = KutuphaneVerileri.ToplamOduncVerilenSayisi;
            int aktifOdunc = OdunctekiKitapSayisiniGetir();
            int zamaninda = 0;
            int bugunSonGun = 0;
            int geciken = 0;

            int[] aktifIndeksler = new int[toplamKitap];
            int aktifSayac = 0;

            for (int i = 0; i < toplamKitap; i++)
            {
                if (!KutuphaneVerileri.OduncteMi[i])
                {
                    continue;
                }

                aktifIndeksler[aktifSayac] = i;
                aktifSayac++;

                int fark = (DateTime.Today - KutuphaneVerileri.SonIadeTarihleri[i].Date).Days;
                if (fark > 0)
                {
                    geciken++;
                }
                else if (fark == 0)
                {
                    bugunSonGun++;
                }
                else
                {
                    zamaninda++;
                }
            }

            double oduncOrani = YuzdeHesapla(aktifOdunc, toplamKitap);

            Console.WriteLine($"  Kütüphanedeki Toplam Kitap    : {toplamKitap}");
            Console.WriteLine($"  Bugüne Kadar Ödünç Verilen    : {toplamOduncVerilen}");
            Console.WriteLine($"  Şu Anda Ödünçte Olan          : {aktifOdunc}  (%{oduncOrani:0.0})");
            Console.WriteLine($"    • Süresi devam eden         : {zamaninda}");
            Console.WriteLine($"    • Bugün son günü olan       : {bugunSonGun}");
            Console.WriteLine($"    • Süresi gecikmiş olan      : {geciken}");

            if (aktifSayac > 0)
            {
                Console.WriteLine();
                Console.WriteLine("  Aktif Ödünçteki Kitaplar:");
                KitapYonetimi.KitapTablosunuYazdir(aktifIndeksler, aktifSayac);
            }
            else
            {
                Console.WriteLine();
                BilgiYazdir("Şu anda aktif ödünç kaydı bulunmamaktadır.");
            }
        }

        /// <summary>
        /// İade edilen kitap sayısı, iade oranı ve tahsil edilen ceza tutarlarını raporlar.
        /// </summary>
        public static void IadeEdilenKitaplarRaporu()
        {
            Console.WriteLine();
            BaslikYazdir("İADE EDİLEN KİTAPLAR RAPORU");

            int toplamOdunc = KutuphaneVerileri.ToplamOduncVerilenSayisi;
            int toplamIade = KutuphaneVerileri.ToplamIadeEdilenSayisi;
            int halenDisarida = OdunctekiKitapSayisiniGetir();
            int musait = KutuphaneVerileri.MusaitKitapSayisi();
            double iadeOrani = YuzdeHesapla(toplamIade, toplamOdunc);

            Console.WriteLine($"  Toplam Ödünç Verilen Kitap    : {toplamOdunc}");
            Console.WriteLine($"  Toplam İade Edilen Kitap      : {toplamIade}");
            Console.WriteLine($"  İade Edilmeyi Bekleyen        : {halenDisarida}");
            Console.WriteLine($"  İade Tamamlama Oranı          : %{iadeOrani:0.0}");
            Console.WriteLine($"  Rafta (Müsait) Kitap Sayısı   : {musait}");
            Console.WriteLine($"  Tahsil Edilen Toplam Ceza     : {KutuphaneVerileri.ToplamTahsilEdilenCeza:0.00} TL");

            if (toplamIade > 0)
            {
                decimal iadeBasinaCeza = KutuphaneVerileri.ToplamTahsilEdilenCeza / toplamIade;
                Console.WriteLine($"  İade Başına Ortalama Ceza     : {iadeBasinaCeza:0.00} TL");
            }
            else
            {
                Console.WriteLine();
                BilgiYazdir("Henüz tamamlanmış bir iade işlemi bulunmamaktadır.");
                Console.WriteLine("      (Ana menü -> 4. Ödünç Alma ve İade -> 2. Kitap İade Et ile test edebilirsiniz.)");
            }

            Console.WriteLine();
            Console.Write("  İade Tamamlama : ");
            CubukGrafikYazdir(iadeOrani, 30, ConsoleColor.Green);
        }

        // ============================================================
        // 4. GENEL İSTATİSTİK EKRANI
        // ============================================================

        /// <summary>
        /// Kütüphanenin envanter, ödünç/iade, gecikme/ceza özetini, durum çubuk grafiğini
        /// ve kategori dağılımını tek ekranda gösterir.
        /// </summary>
        public static void GenelIstatistikEkraniniGoster()
        {
            Console.WriteLine();
            BaslikYazdir("KÜTÜPHANE GENEL İSTATİSTİK EKRANI");

            int toplamKitap = KutuphaneVerileri.KitapSayisi;
            int musait = KutuphaneVerileri.MusaitKitapSayisi();
            int oduncte = toplamKitap - musait;
            int[] gecikenIndeksler = GecikenKitapIndeksleriniGetir(out int geciken);
            int zamanindaOdunc = oduncte - geciken;
            decimal bekleyenCeza = ToplamBekleyenCezayiHesapla(gecikenIndeksler, geciken);
            decimal genelCezaToplami = KutuphaneVerileri.ToplamTahsilEdilenCeza + bekleyenCeza;

            double kapasiteOrani = YuzdeHesapla(toplamKitap, KutuphaneVerileri.MaksimumKitap);
            double musaitOrani = YuzdeHesapla(musait, toplamKitap);
            double oduncOrani = YuzdeHesapla(oduncte, toplamKitap);
            double gecikenOrani = YuzdeHesapla(geciken, toplamKitap);
            double iadeOrani = YuzdeHesapla(KutuphaneVerileri.ToplamIadeEdilenSayisi, KutuphaneVerileri.ToplamOduncVerilenSayisi);

            Console.WriteLine("  ┌──────────────────────────────────────────────────────────┐");
            Console.WriteLine("  │                  ENVANTER VE DOLAŞIM                     │");
            Console.WriteLine("  ├──────────────────────────────────────────────────────────┤");
            Console.WriteLine($"  │ {"Kapasite Kullanımı",-28}: {toplamKitap,3}/{KutuphaneVerileri.MaksimumKitap,-3} (%{kapasiteOrani,5:0.0})           │");
            Console.WriteLine($"  │ {"Müsait (Raftaki) Kitap",-28}: {musait,-26} │");
            Console.WriteLine($"  │ {"Ödünçteki Kitap (Toplam)",-28}: {oduncte,-26} │");
            Console.WriteLine($"  │ {"  - Süresi Geçmemiş",-28}: {zamanindaOdunc,-26} │");
            Console.WriteLine($"  │ {"  - Gecikmiş",-28}: {geciken,-26} │");
            Console.WriteLine("  ├──────────────────────────────────────────────────────────┤");
            Console.WriteLine("  │                  ÖDÜNÇ / İADE VE CEZA                    │");
            Console.WriteLine("  ├──────────────────────────────────────────────────────────┤");
            Console.WriteLine($"  │ {"Toplam Ödünç Verilen",-28}: {KutuphaneVerileri.ToplamOduncVerilenSayisi,-26} │");
            Console.WriteLine($"  │ {"Toplam İade Edilen",-28}: {KutuphaneVerileri.ToplamIadeEdilenSayisi,-26} │");
            Console.WriteLine($"  │ {"İade Tamamlama Oranı",-28}: %{iadeOrani,-25:0.0} │");
            Console.WriteLine($"  │ {"Günlük Gecikme Cezası",-28}: {$"{KutuphaneVerileri.GunlukGecikmeCezasi:0.00} TL",-26} │");
            Console.WriteLine($"  │ {"Tahsil Edilen Ceza",-28}: {$"{KutuphaneVerileri.ToplamTahsilEdilenCeza:0.00} TL",-26} │");
            Console.WriteLine($"  │ {"Bekleyen Tahmini Ceza",-28}: {$"{bekleyenCeza:0.00} TL",-26} │");
            Console.WriteLine($"  │ {"Toplam Ceza Hacmi",-28}: {$"{genelCezaToplami:0.00} TL",-26} │");
            Console.WriteLine("  └──────────────────────────────────────────────────────────┘");

            Console.WriteLine();
            Console.WriteLine("  Kitap Durum Dağılımı:");
            Console.Write($"    Müsait   ({musait,2}) : ");
            CubukGrafikYazdir(musaitOrani, 28, ConsoleColor.Green);
            Console.Write($"    Ödünçte  ({oduncte,2}) : ");
            CubukGrafikYazdir(oduncOrani, 28, ConsoleColor.Yellow);
            Console.Write($"    Geciken  ({geciken,2}) : ");
            CubukGrafikYazdir(gecikenOrani, 28, ConsoleColor.Red);

            Console.WriteLine();
            KategoriDagiliminiYazdir();
        }

        /// <summary>
        /// Paralel diziler üzerinde kategori bazlı kitap sayılarını sayar ve ekrana yazdırır.
        /// </summary>
        private static void KategoriDagiliminiYazdir()
        {
            Console.WriteLine("  Kategori Dağılımı:");

            if (KutuphaneVerileri.KitapSayisi == 0)
            {
                BilgiYazdir("Gösterilecek kayıtlı kitap bulunmamaktadır.");
                return;
            }

            string[] benzersizKategoriler = new string[KutuphaneVerileri.KitapSayisi];
            int[] kategoriAdetleri = new int[KutuphaneVerileri.KitapSayisi];
            int kategoriSayisi = 0;

            for (int i = 0; i < KutuphaneVerileri.KitapSayisi; i++)
            {
                string kategori = string.IsNullOrWhiteSpace(KutuphaneVerileri.Kategoriler[i])
                    ? "Diğer"
                    : KutuphaneVerileri.Kategoriler[i];

                int bulunanIndeks = -1;
                for (int j = 0; j < kategoriSayisi; j++)
                {
                    if (string.Equals(benzersizKategoriler[j], kategori, StringComparison.OrdinalIgnoreCase))
                    {
                        bulunanIndeks = j;
                        break;
                    }
                }

                if (bulunanIndeks == -1)
                {
                    benzersizKategoriler[kategoriSayisi] = kategori;
                    kategoriAdetleri[kategoriSayisi] = 1;
                    kategoriSayisi++;
                }
                else
                {
                    kategoriAdetleri[bulunanIndeks]++;
                }
            }

            for (int j = 0; j < kategoriSayisi; j++)
            {
                double oran = YuzdeHesapla(kategoriAdetleri[j], KutuphaneVerileri.KitapSayisi);
                string ad = KitapYonetimi.MetinKisalt(benzersizKategoriler[j], 20).PadRight(21);
                Console.Write($"    {ad} ({kategoriAdetleri[j],2} kitap) : ");
                CubukGrafikYazdir(oran, 20, ConsoleColor.Cyan);
            }
        }

        // ============================================================
        // 5. DİZİ SORGULAMA VE YARDIMCI METOTLAR
        // ============================================================

        /// <summary>
        /// Ödünçte olup son iade tarihi bugünden önce olan kitapların dizi indekslerini toplar.
        /// </summary>
        public static int[] GecikenKitapIndeksleriniGetir(out int gecikenSayisi)
        {
            int[] indeksler = new int[KutuphaneVerileri.KitapSayisi];
            gecikenSayisi = 0;

            for (int i = 0; i < KutuphaneVerileri.KitapSayisi; i++)
            {
                if (KutuphaneVerileri.OduncteMi[i]
                    && GecikmeGununuHesapla(KutuphaneVerileri.SonIadeTarihleri[i], DateTime.Today) > 0)
                {
                    indeksler[gecikenSayisi] = i;
                    gecikenSayisi++;
                }
            }

            return indeksler;
        }

        /// <summary>
        /// Verilen geciken kitap indeks dizisi için toplam bekleyen cezayı recursive olarak hesaplar.
        /// </summary>
        public static decimal ToplamBekleyenCezayiHesapla(int[] gecikenIndeksler, int gecikenSayisi)
        {
            if (gecikenSayisi <= 0)
            {
                return 0m;
            }

            int[] gunler = new int[gecikenSayisi];
            for (int s = 0; s < gecikenSayisi; s++)
            {
                int i = gecikenIndeksler[s];
                gunler[s] = GecikmeGununuHesapla(KutuphaneVerileri.SonIadeTarihleri[i], DateTime.Today);
            }

            return RecursiveToplamCezaHesapla(gunler, 0);
        }

        /// <summary>
        /// Şu anda ödünçte bulunan kitap sayısını döndürür.
        /// </summary>
        public static int OdunctekiKitapSayisiniGetir()
        {
            return KutuphaneVerileri.KitapSayisi - KutuphaneVerileri.MusaitKitapSayisi();
        }

        /// <summary>
        /// Sıfıra bölme hatasını engelleyerek yüzde değerini hesaplar.
        /// </summary>
        public static double YuzdeHesapla(int parca, int butun)
        {
            if (butun <= 0 || parca <= 0)
            {
                return 0.0;
            }

            return (double)parca / butun * 100.0;
        }

        // ============================================================
        // 6. MODÜL OTOMATİK TESTİ (MEVCUT VERİYİ BOZMADAN)
        // ============================================================

        /// <summary>
        /// Recursive ceza hesabı, gecikme günü kontrolü, geciken kitap tespiti,
        /// dizi üzerinde recursive toplam ve istatistik tutarlılığını mevcut veriyi bozmadan test eder.
        /// </summary>
        public static void CezaVeIstatistikTestiniCalistir()
        {
            Console.WriteLine();
            BaslikYazdir("CEZA VE İSTATİSTİK MODÜLÜ — OTOMATİK TEST");

            int gecenTest = 0;
            int toplamTest = 8;

            DateTime bugun = DateTime.Today;

            gecenTest += TestSonucuYazdir(
                "1. Recursive base case (RecursiveCezaHesapla(0) == 0,00 TL)",
                RecursiveCezaHesapla(0) == 0m);

            gecenTest += TestSonucuYazdir(
                "2. Negatif gün koruması (RecursiveCezaHesapla(-5) == 0,00 TL)",
                RecursiveCezaHesapla(-5) == 0m);

            decimal besGunCeza = RecursiveCezaHesapla(5);
            decimal beklenenBesGun = 5 * KutuphaneVerileri.GunlukGecikmeCezasi;
            gecenTest += TestSonucuYazdir(
                $"3. Recursive 5 gün ceza hesabı ({besGunCeza:0.00} == {beklenenBesGun:0.00} TL)",
                besGunCeza == beklenenBesGun);

            gecenTest += TestSonucuYazdir(
                "4. Özel günlük oranla recursive hesap (14 gün × 7,50 = 105,00 TL)",
                RecursiveCezaHesapla(14, 7.5m) == 105.0m && RecursiveCezaHesapla(10, -2m) == 0m);

            gecenTest += TestSonucuYazdir(
                "5. Gecikme günü kontrolü (gecikmiş=5, bugün=0, erken=0, MinValue=0)",
                GecikmeGununuHesapla(bugun.AddDays(-5), bugun) == 5
                && GecikmeGununuHesapla(bugun, bugun) == 0
                && GecikmeGununuHesapla(bugun.AddDays(3), bugun) == 0
                && GecikmeGununuHesapla(DateTime.MinValue, bugun) == 0);

            int[] ornekGunler = { 3, 0, 5, -2 };
            decimal diziToplam = RecursiveToplamCezaHesapla(ornekGunler, 0);
            decimal beklenenDiziToplam = 8 * KutuphaneVerileri.GunlukGecikmeCezasi;
            gecenTest += TestSonucuYazdir(
                $"6. Dizi üzerinde recursive toplam ({diziToplam:0.00} == {beklenenDiziToplam:0.00} TL)",
                diziToplam == beklenenDiziToplam && RecursiveToplamCezaHesapla(Array.Empty<int>(), 0) == 0m);

            // Canlı veriyi yedekleyerek geciken kitap tespitini test et
            int testIndeks = KutuphaneVerileri.KitapSayisi > 0 ? 0 : -1;
            bool gecikenTestOk = true;
            if (testIndeks >= 0)
            {
                bool eskiOduncte = KutuphaneVerileri.OduncteMi[testIndeks];
                string eskiAlan = KutuphaneVerileri.OduncAlanlar[testIndeks];
                DateTime eskiAlis = KutuphaneVerileri.OduncTarihleri[testIndeks];
                DateTime eskiSonIade = KutuphaneVerileri.SonIadeTarihleri[testIndeks];

                try
                {
                    KutuphaneVerileri.OduncteMi[testIndeks] = true;
                    KutuphaneVerileri.OduncAlanlar[testIndeks] = "Test Kullanıcı";
                    KutuphaneVerileri.OduncTarihleri[testIndeks] = bugun.AddDays(-21);
                    KutuphaneVerileri.SonIadeTarihleri[testIndeks] = bugun.AddDays(-7);

                    int[] gecikenler = GecikenKitapIndeksleriniGetir(out int gecikenAdet);
                    bool bulundu = false;
                    for (int s = 0; s < gecikenAdet; s++)
                    {
                        if (gecikenler[s] == testIndeks)
                        {
                            bulundu = true;
                            break;
                        }
                    }

                    gecikenTestOk = bulundu && gecikenAdet >= 1;
                }
                finally
                {
                    KutuphaneVerileri.OduncteMi[testIndeks] = eskiOduncte;
                    KutuphaneVerileri.OduncAlanlar[testIndeks] = eskiAlan;
                    KutuphaneVerileri.OduncTarihleri[testIndeks] = eskiAlis;
                    KutuphaneVerileri.SonIadeTarihleri[testIndeks] = eskiSonIade;
                }
            }

            gecenTest += TestSonucuYazdir(
                "7. Geciken kitap tespiti ve canlı veri koruma",
                gecikenTestOk);

            int toplam = KutuphaneVerileri.KitapSayisi;
            int musait = KutuphaneVerileri.MusaitKitapSayisi();
            int oduncte = OdunctekiKitapSayisiniGetir();
            GecikenKitapIndeksleriniGetir(out int mevcutGeciken);

            gecenTest += TestSonucuYazdir(
                "8. İstatistik tutarlılığı ve sıfıra bölme koruması",
                toplam == musait + oduncte
                && mevcutGeciken <= oduncte
                && YuzdeHesapla(5, 0) == 0.0
                && Math.Abs(YuzdeHesapla(1, 4) - 25.0) < 0.001);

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

        private static void CubukGrafikYazdir(double yuzde, int genislik, ConsoleColor renk)
        {
            double sinirliYuzde = Math.Max(0.0, Math.Min(100.0, yuzde));
            int dolu = (int)Math.Round(sinirliYuzde / 100.0 * genislik);
            int bos = Math.Max(0, genislik - dolu);

            Console.Write("[");
            Console.ForegroundColor = renk;
            Console.Write(new string('█', dolu));
            Console.ResetColor();
            Console.Write(new string('░', bos));
            Console.WriteLine($"] %{sinirliYuzde:0.0}");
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
