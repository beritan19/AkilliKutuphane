namespace AkilliKutuphane
{
    /// <summary>
    /// 2. Kişi — Ekip Üyesi 2 tarafından geliştirilecek Ödünç Alma ve İade Modülü.
    ///
    /// ENTEGRASYON REHBERİ (Ekip Üyesi 2 için):
    /// Bu sınıf ana menüye (Program.cs -> 4. seçenek) bağlanmıştır.
    /// Aşağıdaki ortak dizi ve alanları KutuphaneVerileri sınıfından kullanabilirsiniz:
    ///   - KutuphaneVerileri.KitapIndeksiBul(int kitapId)   -> Kitap indeksini bulur (-1: yok)
    ///   - KutuphaneVerileri.OduncteMi[indeks]              -> true: ödünçte, false: müsait
    ///   - KutuphaneVerileri.OduncAlanlar[indeks]           -> Ödünç alan üyenin adı
    ///   - KutuphaneVerileri.OduncTarihleri[indeks]         -> Ödünç alınma tarihi
    ///   - KutuphaneVerileri.SonIadeTarihleri[indeks]       -> Son teslim tarihi (VarsayilanOduncSuresiGun)
    ///   - KutuphaneVerileri.ToplamOduncVerilenSayisi++     -> Ödünç verildiğinde artır
    ///   - KutuphaneVerileri.ToplamIadeEdilenSayisi++       -> İade edildiğinde artır
    ///   - KitapYonetimi.KitapTablosunuYazdir(indeksler, n) -> Listeleme için hazır tablo metodu
    ///
    /// Geliştirilecek özellikler:
    ///   1. switch-case yapısı ile ödünç alma / iade alt menüsü
    ///   2. Kitabın müsait olup olmadığını kontrol etme
    ///   3. Kitap ödünç alma ve dizi durumlarını güncelleme
    ///   4. Kitap iade alma ve dizi durumlarını sıfırlama (gerekirse gecikme cezasını tetikleme)
    ///   5. Hatalı giriş kontrolleri (TryParse, boş isim, geçersiz ID, zaten ödünçte / zaten rafta)
    /// </summary>
    public static class OduncYonetimi
    {
        /// <summary>
        /// Ana menüden çağrılan giriş noktası.
        /// TODO (Ekip Üyesi 2): Bu metot içine switch-case tabanlı ödünç alma ve iade menüsünü yazınız.
        /// </summary>
        public static void OduncIadeMenusu()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ═══ ÖDÜNÇ ALMA VE İADE MODÜLÜ ═══");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("  Bu modül Ekip Üyesi 2 tarafından geliştirilip bu dosyaya entegre edilecektir.");
            Console.WriteLine("  Hedef dosya : AkilliKutuphane/OduncYonetimi.cs");
            Console.WriteLine();
            Console.WriteLine("  Planlanan özellikler:");
            Console.WriteLine("    • Kitap ödünç alma ve müsaitlik kontrolü");
            Console.WriteLine("    • Ödünç alınan kitapların durumunu dizilerde tutma");
            Console.WriteLine("    • Kitap iade alma ve durum güncelleme");
            Console.WriteLine("    • switch-case ile işlem menüsü ve hatalı giriş kontrolleri");
            Console.WriteLine();
            Console.WriteLine($"  (Şu an test için sistemde {KutuphaneVerileri.KitapSayisi - KutuphaneVerileri.MusaitKitapSayisi()} kitap ödünçte, " +
                              $"{KutuphaneVerileri.MusaitKitapSayisi()} kitap müsait durumdadır.)");
        }
    }
}
