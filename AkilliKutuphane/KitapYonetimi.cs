using System.Globalization;

namespace AkilliKutuphane
{
    /// <summary>
    /// 1. Kişi — Beritan Ayrit (Grup Lideri, 2618009020, @beritan19) tarafından geliştirilen Kitap Yönetim Modülü.
    /// Kitap ekleme, listeleme, kitap adına/yazarına/kategoriye/ID'ye göre arama ve
    /// kapsamlı string işlemlerini içerir.
    /// </summary>
    public static class KitapYonetimi
    {
        private static readonly CultureInfo TurkceKultur = new CultureInfo("tr-TR");

        // ============================================================
        // 1. KİTAP EKLEME
        // ============================================================

        /// <summary>
        /// Kullanıcıdan kitap bilgilerini alır, string düzenleme ve doğrulama işlemlerini uygular,
        /// aynı kitap daha önce eklenmemişse paylaşılan dizilere kaydeder.
        /// </summary>
        public static void KitapEkle()
        {
            Console.WriteLine();
            BaslikYazdir("YENİ KİTAP EKLEME");

            if (KutuphaneVerileri.KitapSayisi >= KutuphaneVerileri.MaksimumKitap)
            {
                HataYazdir($"Kütüphane kapasitesi dolu! En fazla {KutuphaneVerileri.MaksimumKitap} kitap eklenebilir.");
                return;
            }

            Console.WriteLine("  (İptal edip ana menüye dönmek için herhangi bir adımda 0 yazabilirsiniz.)");
            Console.WriteLine();

            if (!GecerliMetinOku("Kitap Adı", 2, 80, out string hamKitapAdi))
            {
                BilgiYazdir("Kitap ekleme işlemi iptal edildi.");
                return;
            }

            if (!GecerliMetinOku("Yazar Adı", 2, 60, out string hamYazarAdi))
            {
                BilgiYazdir("Kitap ekleme işlemi iptal edildi.");
                return;
            }

            string kitapAdi = BasHarfleriBuyut(FazlaBosluklariTemizle(hamKitapAdi));
            string yazarAdi = BasHarfleriBuyut(FazlaBosluklariTemizle(hamYazarAdi));

            if (AyniKitapVarMi(kitapAdi, yazarAdi))
            {
                Console.WriteLine();
                HataYazdir($"\"{kitapAdi}\" — {yazarAdi} kaydı sistemde zaten mevcut!");
                return;
            }

            if (!KategoriSec(out string kategori))
            {
                BilgiYazdir("Kitap ekleme işlemi iptal edildi.");
                return;
            }

            if (!GecerliYilOku(out int basimYili))
            {
                BilgiYazdir("Kitap ekleme işlemi iptal edildi.");
                return;
            }

            // Dizilere kayıt işlemi
            KutuphaneVerileri.SonKitapId++;
            int yeniIndeks = KutuphaneVerileri.KitapSayisi;

            KutuphaneVerileri.KitapIdleri[yeniIndeks] = KutuphaneVerileri.SonKitapId;
            KutuphaneVerileri.KitapAdlari[yeniIndeks] = kitapAdi;
            KutuphaneVerileri.YazarAdlari[yeniIndeks] = yazarAdi;
            KutuphaneVerileri.Kategoriler[yeniIndeks] = kategori;
            KutuphaneVerileri.BasimYillari[yeniIndeks] = basimYili;

            KutuphaneVerileri.OduncteMi[yeniIndeks] = false;
            KutuphaneVerileri.OduncAlanlar[yeniIndeks] = string.Empty;
            KutuphaneVerileri.OduncTarihleri[yeniIndeks] = DateTime.MinValue;
            KutuphaneVerileri.SonIadeTarihleri[yeniIndeks] = DateTime.MinValue;

            KutuphaneVerileri.KitapSayisi++;

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  [✓] Kitap başarıyla kaydedildi!");
            Console.ResetColor();
            Console.WriteLine($"      Kitap ID  : {KutuphaneVerileri.KitapIdleri[yeniIndeks]}");
            Console.WriteLine($"      Kitap Adı : {kitapAdi}");
            Console.WriteLine($"      Yazar     : {yazarAdi}");
            Console.WriteLine($"      Kategori  : {kategori}");
            Console.WriteLine($"      Basım Yılı: {basimYili}");
            Console.WriteLine($"      Durum     : Müsait");
        }

        // ============================================================
        // 2. KİTAPLARI LİSTELEME
        // ============================================================

        /// <summary>
        /// Sistemde kayıtlı tüm kitapları hizalı bir tablo olarak ekrana yazdırır.
        /// </summary>
        public static void KitaplariListele()
        {
            Console.WriteLine();
            BaslikYazdir("KAYITLI KİTAPLAR LİSTESİ");

            if (KutuphaneVerileri.KitapSayisi == 0)
            {
                BilgiYazdir("Kütüphanede henüz kayıtlı kitap bulunmuyor.");
                return;
            }

            int[] tumIndeksler = new int[KutuphaneVerileri.KitapSayisi];
            for (int i = 0; i < KutuphaneVerileri.KitapSayisi; i++)
            {
                tumIndeksler[i] = i;
            }

            KitapTablosunuYazdir(tumIndeksler, KutuphaneVerileri.KitapSayisi);

            int musaitSayisi = KutuphaneVerileri.MusaitKitapSayisi();
            int oduncteSayisi = KutuphaneVerileri.KitapSayisi - musaitSayisi;

            Console.WriteLine();
            Console.WriteLine($"  Toplam: {KutuphaneVerileri.KitapSayisi}/{KutuphaneVerileri.MaksimumKitap} kitap  |  Müsait: {musaitSayisi}  |  Ödünçte: {oduncteSayisi}");
        }

        // ============================================================
        // 3. KİTAP ARAMA (STRING İŞLEMLERİ + SWITCH-CASE)
        // ============================================================

        /// <summary>
        /// Kullanıcıya farklı kriterlere göre arama yapma imkânı sunan alt menüyü çalıştırır.
        /// </summary>
        public static void KitapAraMenusu()
        {
            bool altMenuDevam = true;

            while (altMenuDevam)
            {
                Console.WriteLine();
                BaslikYazdir("KİTAP ARAMA MENÜSÜ");
                Console.WriteLine("  1. Kitap Adına Göre Ara (kısmi eşleşme)");
                Console.WriteLine("  2. Yazar Adına Göre Ara (kısmi eşleşme)");
                Console.WriteLine("  3. Kategoriye Göre Ara");
                Console.WriteLine("  4. Başlangıç İfadesine Göre Ara (StartsWith)");
                Console.WriteLine("  5. Kitap ID ile Ara");
                Console.WriteLine("  0. Ana Menüye Dön");
                Console.WriteLine();
                Console.Write("  Seçiminiz: ");

                string? girdi = Console.ReadLine();
                if (!int.TryParse(girdi?.Trim(), out int secim))
                {
                    HataYazdir("Lütfen 0 ile 5 arasında geçerli bir sayı giriniz.");
                    continue;
                }

                switch (secim)
                {
                    case 1:
                        MetinKriteriyleAra("Kitap Adına Göre Arama", "Kitap Adı", 1);
                        break;
                    case 2:
                        MetinKriteriyleAra("Yazar Adına Göre Arama", "Yazar Adı", 2);
                        break;
                    case 3:
                        MetinKriteriyleAra("Kategoriye Göre Arama", "Kategori", 3);
                        break;
                    case 4:
                        MetinKriteriyleAra("Başlangıç İfadesine Göre Arama (Kitap/Yazar)", "Başlangıç metni", 4);
                        break;
                    case 5:
                        IdIleAra();
                        break;
                    case 0:
                        altMenuDevam = false;
                        break;
                    default:
                        HataYazdir("Geçersiz seçim! Lütfen 0 ile 5 arasında bir değer giriniz.");
                        break;
                }
            }
        }

        /// <summary>
        /// Kitap adı, yazar, kategori veya başlangıç ifadesine göre dizi üzerinde arama yapar.
        /// aramaTipi: 1=Kitap Adı, 2=Yazar Adı, 3=Kategori, 4=Başlangıç (StartsWith)
        /// </summary>
        private static void MetinKriteriyleAra(string baslik, string etiket, int aramaTipi)
        {
            Console.WriteLine();
            Console.WriteLine($"  --- {baslik} ---");

            if (KutuphaneVerileri.KitapSayisi == 0)
            {
                BilgiYazdir("Arama yapılacak kayıtlı kitap bulunmuyor.");
                return;
            }

            Console.Write($"  {etiket} (Türkçe karakter ve büyük/küçük harf duyarsız): ");
            string arananHam = FazlaBosluklariTemizle(Console.ReadLine() ?? string.Empty);

            if (string.IsNullOrWhiteSpace(arananHam))
            {
                HataYazdir("Arama terimi boş bırakılamaz.");
                return;
            }

            int[] bulunanIndeksler = new int[KutuphaneVerileri.KitapSayisi];
            int bulunanSayisi = 0;

            for (int i = 0; i < KutuphaneVerileri.KitapSayisi; i++)
            {
                bool eslesti = false;

                switch (aramaTipi)
                {
                    case 1:
                        eslesti = EslesmeVarMi(KutuphaneVerileri.KitapAdlari[i], arananHam, false);
                        break;
                    case 2:
                        eslesti = EslesmeVarMi(KutuphaneVerileri.YazarAdlari[i], arananHam, false);
                        break;
                    case 3:
                        eslesti = EslesmeVarMi(KutuphaneVerileri.Kategoriler[i], arananHam, false);
                        break;
                    case 4:
                        eslesti = EslesmeVarMi(KutuphaneVerileri.KitapAdlari[i], arananHam, true)
                               || EslesmeVarMi(KutuphaneVerileri.YazarAdlari[i], arananHam, true);
                        break;
                }

                if (eslesti)
                {
                    bulunanIndeksler[bulunanSayisi] = i;
                    bulunanSayisi++;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"  Aranan ifade        : \"{arananHam}\"");
            Console.WriteLine($"  Normalize karşılığı : \"{TurkceKarakterSadelestir(arananHam)}\"");
            Console.WriteLine();

            if (bulunanSayisi == 0)
            {
                BilgiYazdir("Arama kriterinize uygun kitap bulunamadı.");
                return;
            }

            KitapTablosunuYazdir(bulunanIndeksler, bulunanSayisi);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  Toplam {bulunanSayisi} kayıt bulundu.");
            Console.ResetColor();
        }

        /// <summary>
        /// Kitap ID'si ile doğrudan kayıt arar ve detaylı bilgi kartı gösterir.
        /// </summary>
        private static void IdIleAra()
        {
            Console.WriteLine();
            Console.WriteLine("  --- Kitap ID ile Arama ---");

            Console.Write("  Kitap ID giriniz: ");
            string? girdi = Console.ReadLine();

            if (!int.TryParse(girdi?.Trim(), out int arananId) || arananId <= 0)
            {
                HataYazdir("Lütfen pozitif bir tam sayı ID giriniz.");
                return;
            }

            int indeks = KutuphaneVerileri.KitapIndeksiBul(arananId);
            if (indeks == -1)
            {
                BilgiYazdir($"{arananId} ID'li kitap bulunamadı.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("  ┌──────────────────────────────────────────────────────────┐");
            Console.WriteLine($"  │ {"Kitap ID",-15}: {KutuphaneVerileri.KitapIdleri[indeks],-39} │");
            Console.WriteLine($"  │ {"Kitap Adı",-15}: {MetinKisalt(KutuphaneVerileri.KitapAdlari[indeks], 39),-39} │");
            Console.WriteLine($"  │ {"Yazar",-15}: {MetinKisalt(KutuphaneVerileri.YazarAdlari[indeks], 39),-39} │");
            Console.WriteLine($"  │ {"Kategori",-15}: {MetinKisalt(KutuphaneVerileri.Kategoriler[indeks], 39),-39} │");
            Console.WriteLine($"  │ {"Basım Yılı",-15}: {KutuphaneVerileri.BasimYillari[indeks],-39} │");

            string durumMetni = KutuphaneVerileri.OduncteMi[indeks]
                ? $"Ödünçte ({KutuphaneVerileri.OduncAlanlar[indeks]})"
                : "Müsait (Rafta)";

            Console.WriteLine($"  │ {"Durum",-15}: {MetinKisalt(durumMetni, 39),-39} │");

            if (KutuphaneVerileri.OduncteMi[indeks] && KutuphaneVerileri.SonIadeTarihleri[indeks] != DateTime.MinValue)
            {
                Console.WriteLine($"  │ {"Son İade",-15}: {KutuphaneVerileri.SonIadeTarihleri[indeks].ToString("dd.MM.yyyy"),-39} │");
            }

            Console.WriteLine("  └──────────────────────────────────────────────────────────┘");
        }

        // ============================================================
        // 4. STRING İŞLEMLERİ (YARDIMCI METOTLAR)
        // ============================================================

        /// <summary>
        /// Metnin başındaki/sonundaki ve kelimeler arasındaki fazla boşlukları temizler.
        /// Kullanılan metotlar: Trim, Split, string.Join.
        /// </summary>
        public static string FazlaBosluklariTemizle(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return string.Empty;
            }

            string[] parcalar = metin.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parcalar);
        }

        /// <summary>
        /// Türkçe dil kurallarına göre (tr-TR) her kelimenin ilk harfini büyük, diğer harflerini küçük yapar.
        /// Kullanılan metotlar: ToLower, ToUpper, Substring, Split, Join, Length.
        /// </summary>
        public static string BasHarfleriBuyut(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return string.Empty;
            }

            string[] kelimeler = metin.ToLower(TurkceKultur).Split(' ', StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < kelimeler.Length; i++)
            {
                string kelime = kelimeler[i];
                if (kelime.Length == 1)
                {
                    kelimeler[i] = kelime.ToUpper(TurkceKultur);
                }
                else
                {
                    kelimeler[i] = kelime.Substring(0, 1).ToUpper(TurkceKultur) + kelime.Substring(1);
                }
            }

            return string.Join(" ", kelimeler);
        }

        /// <summary>
        /// Aramayı Türkçe karakter toleranslı hale getirmek için metni küçük harfe çevirip
        /// ç, ğ, ı, ö, ş, ü karakterlerini ASCII karşılıklarına dönüştürür.
        /// Kullanılan metotlar: ToLower, Replace.
        /// </summary>
        public static string TurkceKarakterSadelestir(string metin)
        {
            if (string.IsNullOrEmpty(metin))
            {
                return string.Empty;
            }

            return FazlaBosluklariTemizle(metin)
                .ToLower(TurkceKultur)
                .Replace('ç', 'c')
                .Replace('ğ', 'g')
                .Replace('ı', 'i')
                .Replace('ö', 'o')
                .Replace('ş', 's')
                .Replace('ü', 'u');
        }

        /// <summary>
        /// Kaynak metnin aranan ifadeyle eşleşip eşleşmediğini kontrol eder.
        /// Kullanılan metotlar: Contains, StartsWith.
        /// </summary>
        public static bool EslesmeVarMi(string kaynak, string aranan, bool sadeceBaslangic)
        {
            string sadeKaynak = TurkceKarakterSadelestir(kaynak);
            string sadeAranan = TurkceKarakterSadelestir(aranan);

            if (sadeceBaslangic)
            {
                return sadeKaynak.StartsWith(sadeAranan, StringComparison.Ordinal);
            }

            return sadeKaynak.Contains(sadeAranan, StringComparison.Ordinal);
        }

        /// <summary>
        /// Tablo hizalamasını korumak için uzun metinleri belirtilen uzunlukta keser ve "..." ekler.
        /// Kullanılan metotlar: Length, Substring.
        /// </summary>
        public static string MetinKisalt(string metin, int maksUzunluk)
        {
            if (string.IsNullOrEmpty(metin))
            {
                return string.Empty;
            }

            if (metin.Length <= maksUzunluk)
            {
                return metin;
            }

            if (maksUzunluk <= 3)
            {
                return metin.Substring(0, maksUzunluk);
            }

            return metin.Substring(0, maksUzunluk - 3) + "...";
        }

        /// <summary>
        /// Aynı kitap adı ve yazara sahip bir kaydın dizilerde olup olmadığını kontrol eder.
        /// </summary>
        private static bool AyniKitapVarMi(string kitapAdi, string yazarAdi)
        {
            string sadeKitap = TurkceKarakterSadelestir(kitapAdi);
            string sadeYazar = TurkceKarakterSadelestir(yazarAdi);

            for (int i = 0; i < KutuphaneVerileri.KitapSayisi; i++)
            {
                bool adEslesir = string.Equals(
                    TurkceKarakterSadelestir(KutuphaneVerileri.KitapAdlari[i]),
                    sadeKitap,
                    StringComparison.Ordinal);

                bool yazarEslesir = string.Equals(
                    TurkceKarakterSadelestir(KutuphaneVerileri.YazarAdlari[i]),
                    sadeYazar,
                    StringComparison.Ordinal);

                if (adEslesir && yazarEslesir)
                {
                    return true;
                }
            }

            return false;
        }

        // ============================================================
        // 5. GİRİŞ DOĞRULAMA VE TABLO YARDIMCILARI
        // ============================================================

        private static bool GecerliMetinOku(string etiket, int minUzunluk, int maxUzunluk, out string sonuc)
        {
            while (true)
            {
                Console.Write($"  {etiket}: ");
                string hamGirdi = Console.ReadLine() ?? string.Empty;
                string temiz = FazlaBosluklariTemizle(hamGirdi);

                if (temiz == "0")
                {
                    sonuc = string.Empty;
                    return false;
                }

                if (string.IsNullOrWhiteSpace(temiz))
                {
                    HataYazdir($"{etiket} boş bırakılamaz.");
                    continue;
                }

                if (temiz.Length < minUzunluk || temiz.Length > maxUzunluk)
                {
                    HataYazdir($"{etiket} {minUzunluk} ile {maxUzunluk} karakter arasında olmalıdır.");
                    continue;
                }

                sonuc = temiz;
                return true;
            }
        }

        private static bool KategoriSec(out string kategori)
        {
            while (true)
            {
                Console.WriteLine("  Kategori seçiniz:");
                Console.WriteLine("    1. Türk Edebiyatı   2. Dünya Klasikleri   3. Roman   4. Bilim Kurgu");
                Console.WriteLine("    5. Tarih            6. Kişisel Gelişim    7. Diğer (elle gir)");
                Console.Write("  Kategori Seçiminiz (iptal için 0): ");

                string? girdi = Console.ReadLine();
                if (!int.TryParse(girdi?.Trim(), out int secim))
                {
                    HataYazdir("Lütfen 0 ile 7 arasında geçerli bir sayı giriniz.");
                    continue;
                }

                switch (secim)
                {
                    case 0:
                        kategori = string.Empty;
                        return false;
                    case 1:
                        kategori = "Türk Edebiyatı";
                        return true;
                    case 2:
                        kategori = "Dünya Klasikleri";
                        return true;
                    case 3:
                        kategori = "Roman";
                        return true;
                    case 4:
                        kategori = "Bilim Kurgu";
                        return true;
                    case 5:
                        kategori = "Tarih";
                        return true;
                    case 6:
                        kategori = "Kişisel Gelişim";
                        return true;
                    case 7:
                        if (!GecerliMetinOku("Kategori Adı", 2, 30, out string ozelKategori))
                        {
                            kategori = string.Empty;
                            return false;
                        }
                        kategori = BasHarfleriBuyut(ozelKategori);
                        return true;
                    default:
                        HataYazdir("Geçersiz seçim! Lütfen 0 ile 7 arasında bir değer giriniz.");
                        break;
                }
            }
        }

        private static bool GecerliYilOku(out int yil)
        {
            int guncelYil = DateTime.Now.Year;

            while (true)
            {
                Console.Write($"  Basım Yılı (1450 - {guncelYil}): ");
                string? girdi = Console.ReadLine();

                if (!int.TryParse(girdi?.Trim(), out int girilenYil))
                {
                    HataYazdir("Lütfen geçerli bir yıl (tam sayı) giriniz.");
                    continue;
                }

                if (girilenYil == 0)
                {
                    yil = 0;
                    return false;
                }

                if (girilenYil < 1450 || girilenYil > guncelYil)
                {
                    HataYazdir($"Basım yılı 1450 ile {guncelYil} arasında olmalıdır.");
                    continue;
                }

                yil = girilenYil;
                return true;
            }
        }

        /// <summary>
        /// Verilen indeks dizisindeki kitapları hizalı tablo halinde ekrana basar.
        /// Diğer ekip üyeleri de sonuçları listelemek için bu metodu çağırabilir.
        /// </summary>
        public static void KitapTablosunuYazdir(int[] indeksler, int kayitSayisi)
        {
            const string cizgi = "  ────────────────────────────────────────────────────────────────────────────────────────────────────";

            Console.WriteLine(cizgi);
            Console.WriteLine(
                $"  {"ID",-5} {"Kitap Adı",-29} {"Yazar",-23} {"Kategori",-19} {"Yıl",-6} {"Durum",-12}");
            Console.WriteLine(cizgi);

            for (int s = 0; s < kayitSayisi; s++)
            {
                int i = indeksler[s];

                string ad = MetinKisalt(KutuphaneVerileri.KitapAdlari[i], 28).PadRight(29);
                string yazar = MetinKisalt(KutuphaneVerileri.YazarAdlari[i], 22).PadRight(23);
                string kategori = MetinKisalt(KutuphaneVerileri.Kategoriler[i], 18).PadRight(19);
                string yil = KutuphaneVerileri.BasimYillari[i].ToString().PadRight(6);

                Console.Write($"  {KutuphaneVerileri.KitapIdleri[i],-5} {ad} {yazar} {kategori} {yil} ");

                if (KutuphaneVerileri.OduncteMi[i])
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Ödünçte");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Müsait");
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
