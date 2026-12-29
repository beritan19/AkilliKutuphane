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
                Console.WriteLine("  0. Ana Menüye Dön");
                Console.WriteLine();
                Console.Write("  Seçiminiz (0-5): ");

                string? girdi = Console.ReadLine();

                if (!int.TryParse(girdi?.Trim(), out int secim))
                {
                    HataYazdir("Lütfen 0 ile 5 arasında geçerli bir sayı giriniz.");
                    continue;
                }

                switch (secim)
                {
                    case 1:
                        KitapOduncAl();
                        break;
                    case 2:
                        BilgiYazdir("Kitap iade işlemi bir sonraki adımda eklenecektir.");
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
                    case 0:
                        altMenuDevam = false;
                        BilgiYazdir("Ödünç alma ve iade menüsünden çıkılıyor...");
                        break;
                    default:
                        HataYazdir("Geçersiz seçim! Lütfen 0 ile 5 arasında bir değer giriniz.");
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
        // 3. MÜSAİTLİK KONTROLÜ VE LİSTELEMELER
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
        // 4. DİZİ DURUM GÜNCELLEME VE KONTROL METOTLARI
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
        // 5. GİRİŞ DOĞRULAMA VE EKRAN YARDIMCILARI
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
