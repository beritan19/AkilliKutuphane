namespace AkilliKutuphane
{
    /// <summary>
    /// 3. Kişi — Ekip Üyesi 3 tarafından geliştirilecek Ceza Hesaplama ve İstatistik Modülü.
    ///
    /// ENTEGRASYON REHBERİ (Ekip Üyesi 3 için):
    /// Bu sınıf ana menüye (Program.cs -> 5. seçenek) bağlanmıştır.
    /// Aşağıdaki ortak dizi ve alanları KutuphaneVerileri sınıfından kullanabilirsiniz:
    ///   - KutuphaneVerileri.KitapSayisi                    -> Toplam kayıtlı kitap sayısı
    ///   - KutuphaneVerileri.OduncteMi[i]                   -> Ödünçte olan kitapları saymak için
    ///   - KutuphaneVerileri.SonIadeTarihleri[i]            -> Geciken gün sayısını hesaplamak için
    ///   - KutuphaneVerileri.GunlukGecikmeCezasi            -> Günlük sabit ceza tutarı (5,00 TL)
    ///   - KutuphaneVerileri.ToplamOduncVerilenSayisi       -> Toplam ödünç verilen kitap sayısı
    ///   - KutuphaneVerileri.ToplamIadeEdilenSayisi         -> İade edilen kitap sayısı
    ///   - KutuphaneVerileri.ToplamTahsilEdilenCeza         -> Tahsil edilen toplam ceza (isteğe bağlı)
    ///   - KitapYonetimi.KitapTablosunuYazdir(indeksler, n) -> Geciken kitapları listelemek için
    ///
    /// Önerilen özyinelemeli (recursive) metot imzası:
    ///   public static decimal RecursiveCezaHesapla(int gecikmeGunu)
    /// </summary>
    public static class CezaVeIstatistik
    {
        /// <summary>
        /// Ana menüden çağrılan giriş noktası.
        /// TODO (Ekip Üyesi 3): Bu metot içine gecikme cezası hesaplama (recursive)
        /// ve kütüphane istatistik raporlama ekranını yazınız.
        /// </summary>
        public static void CezaVeIstatistikMenusu()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ═══ CEZA HESAPLAMA VE İSTATİSTİK MODÜLÜ ═══");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("  Bu modül Ekip Üyesi 3 tarafından geliştirilip bu dosyaya entegre edilecektir.");
            Console.WriteLine("  Hedef dosya : AkilliKutuphane/CezaVeIstatistik.cs");
            Console.WriteLine();
            Console.WriteLine("  Planlanan özellikler:");
            Console.WriteLine("    • Gecikme gününü hesaplama mantığı");
            Console.WriteLine("    • Özyinelemeli (recursive) metot ile ceza tutarı hesaplama");
            Console.WriteLine("    • Toplam ödünç verilen / iade edilen / ödünçte / geciken kitap raporları");
            Console.WriteLine("    • İstatistik özet ekranı ve modül testleri");
            Console.WriteLine();
            Console.WriteLine($"  (Hazır sabit: Günlük gecikme cezası = {KutuphaneVerileri.GunlukGecikmeCezasi:0.00} TL, " +
                              $"Varsayılan ödünç süresi = {KutuphaneVerileri.VarsayilanOduncSuresiGun} gün.)");
        }
    }
}
