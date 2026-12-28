using System.Text;

namespace AkilliKutuphane
{
    /// <summary>
    /// Akıllı Kütüphane ve Kitap Ödünç Takip Sistemi
    /// BLI 1117 Programlama Temelleri Dersi Ekip Projesi (Konu 1)
    /// Manisa Celal Bayar Üniversitesi — Kırkağaç Meslek Yüksekokulu
    ///
    /// Program.cs sorumlusu: 1. Kişi — Beritan Ayrit (Grup Lideri, 2618009020, @beritan19)
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "Akıllı Kütüphane ve Kitap Ödünç Takip Sistemi";

            // Dizilere başlangıç örnek verilerini yükle
            KutuphaneVerileri.OrnekVerileriYukle();

            bool devamEt = true;

            while (devamEt)
            {
                EkraniTemizle();
                AnaMenuBasliginiYazdir();

                Console.WriteLine("  1. Kitap Ekle");
                Console.WriteLine("  2. Kayıtlı Kitapları Listele");
                Console.WriteLine("  3. Kitap Ara (Ad / Yazar / Kategori / Başlangıç / ID)");
                Console.WriteLine("  4. Ödünç Alma ve İade İşlemleri           [Ekip Üyesi 2]");
                Console.WriteLine("  5. Ceza Hesaplama ve İstatistik Raporları [Ekip Üyesi 3]");
                Console.WriteLine("  6. Sistem Bilgisi ve Ekip Modül Durumu");
                Console.WriteLine("  0. Çıkış");
                Console.WriteLine();
                Console.Write("  Lütfen bir işlem seçiniz (0-6): ");

                string? girdi = Console.ReadLine();

                if (!int.TryParse(girdi?.Trim(), out int secim))
                {
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("  [!] Hatalı giriş! Lütfen 0 ile 6 arasında bir sayı giriniz.");
                    Console.ResetColor();
                    DevamIcinBekle();
                    continue;
                }

                switch (secim)
                {
                    case 1:
                        KitapYonetimi.KitapEkle();
                        DevamIcinBekle();
                        break;
                    case 2:
                        KitapYonetimi.KitaplariListele();
                        DevamIcinBekle();
                        break;
                    case 3:
                        KitapYonetimi.KitapAraMenusu();
                        break;
                    case 4:
                        OduncYonetimi.OduncIadeMenusu();
                        DevamIcinBekle();
                        break;
                    case 5:
                        CezaVeIstatistik.CezaVeIstatistikMenusu();
                        DevamIcinBekle();
                        break;
                    case 6:
                        SistemBilgisiniYazdir();
                        DevamIcinBekle();
                        break;
                    case 0:
                        devamEt = false;
                        CikisMesajiniYazdir();
                        break;
                    default:
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  [!] Geçersiz seçim! Lütfen 0 ile 6 arasında bir değer giriniz.");
                        Console.ResetColor();
                        DevamIcinBekle();
                        break;
                }
            }
        }

        private static void AnaMenuBasliginiYazdir()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("  ║       AKILLI KÜTÜPHANE VE ÖDÜNÇ TAKİP SİSTEMİ            ║");
            Console.WriteLine("  ║      BLI 1117 Programlama Temelleri — Ekip Projesi       ║");
            Console.WriteLine("  ╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine($"  Kayıtlı Kitap: {KutuphaneVerileri.KitapSayisi}/{KutuphaneVerileri.MaksimumKitap}   |   " +
                              $"Müsait: {KutuphaneVerileri.MusaitKitapSayisi()}   |   " +
                              $"Tarih: {DateTime.Today:dd.MM.yyyy}");
            Console.WriteLine();
        }

        private static void SistemBilgisiniYazdir()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  ═══ SİSTEM BİLGİSİ VE EKİP MODÜL DURUMU ═══");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("  Kurum        : MCBÜ Kırkağaç MYO — Bilgisayar Programcılığı");
            Console.WriteLine("  Ders         : BLI 1117 Programlama Temelleri (2026-2027 Güz)");
            Console.WriteLine("  Proje Konusu : Konu 1 — Akıllı Kütüphane ve Kitap Ödünç Takip Sistemi");
            Console.WriteLine("  Veri Yapısı  : Bellek içi paralel diziler (maks. 100 kitap)");
            Console.WriteLine();
            Console.WriteLine("  Modül Dağılımı:");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("    [✓] 1. Kişi — Beritan Ayrit (2618009020) : Proje Yapısı, Ana Menü, Kitap Yönetimi");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("    [ ] 2. Kişi — Ekip Üyesi 2               : Ödünç Alma ve İade Modülü (bekleniyor)");
            Console.WriteLine("    [ ] 3. Kişi — Ekip Üyesi 3               : Ceza (Recursive) ve İstatistik (bekleniyor)");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("  Entegrasyon Notu: Ekip üyeleri kendi modüllerini ilgili .cs dosyalarına");
            Console.WriteLine("  yazıp Pull Request (PR) gönderdiğinde ana menü doğrudan çalışacaktır.");
        }

        private static void CikisMesajiniYazdir()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  Akıllı Kütüphane sisteminden çıkış yapıldı. İyi çalışmalar!");
            Console.ResetColor();
            Console.WriteLine();
        }

        private static void EkraniTemizle()
        {
            if (!Console.IsInputRedirected && !Console.IsOutputRedirected)
            {
                try
                {
                    Console.Clear();
                }
                catch (IOException)
                {
                    // Desteklenmeyen terminallerde sessizce geç
                }
            }
            else
            {
                Console.WriteLine();
            }
        }

        private static void DevamIcinBekle()
        {
            if (!Console.IsInputRedirected)
            {
                Console.WriteLine();
                Console.Write("  Ana menüye dönmek için bir tuşa basınız...");
                Console.ReadKey(true);
            }
        }
    }
}
