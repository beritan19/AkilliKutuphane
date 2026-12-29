namespace AkilliKutuphane
{
    /// <summary>
    /// Tüm modüllerin ortak kullandığı sabitler, paralel diziler ve yardımcı veri metotları.
    /// Veritabanı yerine program belleğinde klasik diziler kullanılır (BLI 1117 gereksinimi).
    ///
    /// Modül Sorumlulukları:
    /// - Kitap bilgileri dizileri   : 1. Kişi (Beritan Ayrit - Grup Lideri, 2618009020)
    /// - Ödünç / iade dizileri      : 2. Kişi (Duru Çolak, 2618009060)
    /// - Ceza / istatistik alanları : 3. Kişi (İsra Günay, 2618009104)
    /// </summary>
    public static class KutuphaneVerileri
    {
        // ============================================================
        // SABİTLER (const)
        // ============================================================
        public const int MaksimumKitap = 100;
        public const int VarsayilanOduncSuresiGun = 14;
        public const decimal GunlukGecikmeCezasi = 5.0m;

        // ============================================================
        // KİTAP BİLGİLERİ — PARALEL DİZİLER (Beritan Ayrit)
        // ============================================================
        public static int[] KitapIdleri = new int[MaksimumKitap];
        public static string[] KitapAdlari = new string[MaksimumKitap];
        public static string[] YazarAdlari = new string[MaksimumKitap];
        public static string[] Kategoriler = new string[MaksimumKitap];
        public static int[] BasimYillari = new int[MaksimumKitap];

        public static int KitapSayisi = 0;
        public static int SonKitapId = 100;

        // ============================================================
        // ÖDÜNÇ ALMA VE İADE DURUMLARI — PARALEL DİZİLER (Duru Çolak)
        // ============================================================
        public static bool[] OduncteMi = new bool[MaksimumKitap];
        public static string[] OduncAlanlar = new string[MaksimumKitap];
        public static DateTime[] OduncTarihleri = new DateTime[MaksimumKitap];
        public static DateTime[] SonIadeTarihleri = new DateTime[MaksimumKitap];

        // ============================================================
        // CEZA VE İSTATİSTİK SAYAÇLARI (Duru Çolak günceller, İsra Günay raporlar)
        // ============================================================
        public static int ToplamOduncVerilenSayisi = 0;
        public static int ToplamIadeEdilenSayisi = 0;
        public static decimal ToplamTahsilEdilenCeza = 0m;

        /// <summary>
        /// Program ilk açıldığında listeleme, arama, ödünç/iade ve ceza testlerinin
        /// hemen yapılabilmesi için örnek kütüphane kayıtlarını dizilere yükler.
        /// </summary>
        public static void OrnekVerileriYukle()
        {
            if (KitapSayisi > 0)
            {
                return;
            }

            OrnekKitapEkle("Suç ve Ceza", "Fyodor Dostoyevski", "Dünya Klasikleri", 1866);
            OrnekKitapEkle("Kürk Mantolu Madonna", "Sabahattin Ali", "Türk Edebiyatı", 1943);
            OrnekKitapEkle("İnce Memed", "Yaşar Kemal", "Türk Edebiyatı", 1955);
            OrnekKitapEkle("Saatleri Ayarlama Enstitüsü", "Ahmet Hamdi Tanpınar", "Roman", 1961);
            OrnekKitapEkle("1984", "George Orwell", "Bilim Kurgu", 1949);
            OrnekKitapEkle("Küçük Prens", "Antoine de Saint-Exupéry", "Dünya Klasikleri", 1943);
            OrnekKitapEkle("Nutuk", "Mustafa Kemal Atatürk", "Tarih", 1927);
            OrnekKitapEkle("Sefiller", "Victor Hugo", "Dünya Klasikleri", 1862);

            // Duru Çolak (iade testi) ve İsra Günay (gecikme/ceza testi) için örnek ödünç kayıtları:
            // 1. Örnek: Süresi henüz dolmamış ödünç kitap (indeks 1 - Kürk Mantolu Madonna)
            OrnekOduncIsaretle(1, "Ayşe Yılmaz", DateTime.Today.AddDays(-6), VarsayilanOduncSuresiGun);

            // 2. Örnek: 5 gün gecikmiş ödünç kitap (indeks 4 - 1984)
            OrnekOduncIsaretle(4, "Mehmet Kaya", DateTime.Today.AddDays(-19), VarsayilanOduncSuresiGun);
        }

        /// <summary>
        /// Başlangıç verisi eklemek için kullanılan dahili yardımcı metot.
        /// </summary>
        private static void OrnekKitapEkle(string kitapAdi, string yazarAdi, string kategori, int basimYili)
        {
            if (KitapSayisi >= MaksimumKitap)
            {
                return;
            }

            SonKitapId++;
            int indeks = KitapSayisi;

            KitapIdleri[indeks] = SonKitapId;
            KitapAdlari[indeks] = kitapAdi;
            YazarAdlari[indeks] = yazarAdi;
            Kategoriler[indeks] = kategori;
            BasimYillari[indeks] = basimYili;

            OduncteMi[indeks] = false;
            OduncAlanlar[indeks] = string.Empty;
            OduncTarihleri[indeks] = DateTime.MinValue;
            SonIadeTarihleri[indeks] = DateTime.MinValue;

            KitapSayisi++;
        }

        /// <summary>
        /// Başlangıç verisi için bir kitabı ödünçte olarak işaretler.
        /// </summary>
        private static void OrnekOduncIsaretle(int indeks, string oduncAlan, DateTime oduncTarihi, int gunSuresi)
        {
            if (indeks < 0 || indeks >= KitapSayisi)
            {
                return;
            }

            OduncteMi[indeks] = true;
            OduncAlanlar[indeks] = oduncAlan;
            OduncTarihleri[indeks] = oduncTarihi;
            SonIadeTarihleri[indeks] = oduncTarihi.AddDays(gunSuresi);
            ToplamOduncVerilenSayisi++;
        }

        /// <summary>
        /// Verilen kitap ID'sine sahip kaydın dizilerdeki indeksini döndürür.
        /// Bulunamazsa -1 döner. Tüm ekip üyeleri bu ortak metodu kullanabilir.
        /// </summary>
        public static int KitapIndeksiBul(int kitapId)
        {
            for (int i = 0; i < KitapSayisi; i++)
            {
                if (KitapIdleri[i] == kitapId)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Şu anda rafta (müsait) bulunan kitap sayısını döndürür.
        /// </summary>
        public static int MusaitKitapSayisi()
        {
            int sayac = 0;
            for (int i = 0; i < KitapSayisi; i++)
            {
                if (!OduncteMi[i])
                {
                    sayac++;
                }
            }

            return sayac;
        }
    }
}
