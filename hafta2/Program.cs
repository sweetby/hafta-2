using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEv.Hafta2
{
    // İster 7: Lamba ve klimanın ortak "ayarlanabilir" olduğunu ifade eden interface.
    // Güvenlik sistemi bu interface'i KULLANMAZ.
    public interface IAyarlanabilir
    {
        string AyarAdi { get; }      // "Parlaklık" veya "Hedef sıcaklık"
        string GecerliAralik { get; } // Kullanıcıya gösterilecek aralık bilgisi
        bool Ayarla(int deger);       // Geçerliyse uygular ve true döner; geçersizse değer değişmez, false döner
    }

    // İster 2: Cihaz artık soyut (abstract) bir sınıf.
    // Kimlik, Ad ve AcikMi bilgileri burada tutulmaya devam ediyor.
    public abstract class Cihaz
    {
        public int Kimlik { get; }
        public string Ad { get; }
        public bool AcikMi { get; private set; }

        // Her alt sınıf kendi türünü söyler (Lamba, Klima, Güvenlik Sistemi)
        public abstract string Tur { get; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false; // İster 4: Yeni cihazlar kapalı başlar
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        // Her cihaz türü listelemede kendine özel bilgisini gösterir (İster 11)
        protected abstract string OzelBilgi();

        public void BilgileriGoster()
        {
            Console.WriteLine($"[{Kimlik}] {Ad} ({Tur}) - {OzelBilgi()}");
        }
    }

    // İster 3: Lamba, Cihaz sınıfından türer ve ayarlanabilirdir.
    public class Lamba : Cihaz, IAyarlanabilir
    {
        // İster 5: Başlangıç değeri %50, yalnızca 1-100 arası kabul edilir.
        // Parlaklık, lamba kapatılıp açılsa bile korunur (Ac/Kapat bu değere dokunmaz).
        public int Parlaklik { get; private set; } = 50;

        public override string Tur => "Lamba";
        public string AyarAdi => "Parlaklık";
        public string GecerliAralik => "1-100 (%)";

        public Lamba(int kimlik, string ad) : base(kimlik, ad) { }

        public bool Ayarla(int deger)
        {
            if (deger < 1 || deger > 100)
                return false; // İster 10: Geçersiz değerde mevcut değer korunur

            Parlaklik = deger;
            return true;
        }

        protected override string OzelBilgi()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"{durum}, Parlaklık: %{Parlaklik}";
        }
    }

    // İster 3: Klima, Cihaz sınıfından türer ve ayarlanabilirdir.
    public class Klima : Cihaz, IAyarlanabilir
    {
        // İster 6: Başlangıç değeri 24 °C, yalnızca 16-30 °C arası kabul edilir.
        public int HedefSicaklik { get; private set; } = 24;

        public override string Tur => "Klima";
        public string AyarAdi => "Hedef sıcaklık";
        public string GecerliAralik => "16-30 (°C)";

        public Klima(int kimlik, string ad) : base(kimlik, ad) { }

        public bool Ayarla(int deger)
        {
            if (deger < 16 || deger > 30)
                return false; // İster 10: Geçersiz değerde mevcut değer korunur

            HedefSicaklik = deger;
            return true;
        }

        protected override string OzelBilgi()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"{durum}, Hedef sıcaklık: {HedefSicaklik} °C";
        }
    }

    // İster 3: Güvenlik sistemi Cihaz'dan türer ama IAyarlanabilir DEĞİLDİR.
    // Yalnızca açılıp kapatılabilir.
    public class GuvenlikSistemi : Cihaz
    {
        public override string Tur => "Güvenlik Sistemi";

        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad) { }

        protected override string OzelBilgi()
        {
            return AcikMi ? "Açık" : "Kapalı";
        }
    }

    internal class Program
    {
        static List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba(1, "Salon Lambası"),
            new Klima(2, "Yatak Odası Kliması"),
            new GuvenlikSistemi(3, "Ev Güvenlik Sistemi")
        };

        static void Main(string[] args)
        {
            bool devam = true;

            while (devam)
            {
                Console.WriteLine();
                Console.WriteLine("===== AKILLI EV SİSTEMİ =====");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string? secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele();
                        break;
                    case "2":
                        CihazEkle();
                        break;
                    case "3":
                        CihazAc();
                        break;
                    case "4":
                        CihazKapat();
                        break;
                    case "5":
                        CihazAyarla();
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Programdan çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim!");
                        break;
                }
            }
        }

        static void CihazlariListele()
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Kayıtlı cihaz yok.");
                return;
            }

            Console.WriteLine("--- Cihaz Listesi ---");
            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void CihazEkle()
        {
            int kimlik = SayiAl("Cihaz kimliği: ");

            if (cihazlar.Any(c => c.Kimlik == kimlik))
            {
                Console.WriteLine("Bu kimliğe sahip bir cihaz zaten var!");
                return;
            }

            Console.Write("Cihaz adı: ");
            string? ad = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Cihaz adı boş olamaz!");
                return;
            }

            Console.WriteLine("Cihaz türü:");
            Console.WriteLine("1 - Lamba");
            Console.WriteLine("2 - Klima");
            Console.WriteLine("3 - Güvenlik Sistemi");
            Console.Write("Seçiminiz: ");
            string? turSecim = Console.ReadLine();

            Cihaz? yeniCihaz = turSecim switch
            {
                "1" => new Lamba(kimlik, ad),
                "2" => new Klima(kimlik, ad),
                "3" => new GuvenlikSistemi(kimlik, ad),
                _ => null
            };

            if (yeniCihaz == null)
            {
                Console.WriteLine("Geçersiz cihaz türü!");
                return;
            }

            cihazlar.Add(yeniCihaz);
            Console.WriteLine($"{yeniCihaz.Ad} eklendi (kapalı olarak başlatıldı).");
        }

        static void CihazAc()
        {
            Cihaz? cihaz = CihazBul();
            if (cihaz == null) return;

            cihaz.Ac();
            Console.WriteLine($"{cihaz.Ad} açıldı.");
        }

        static void CihazKapat()
        {
            Cihaz? cihaz = CihazBul();
            if (cihaz == null) return;

            cihaz.Kapat();
            Console.WriteLine($"{cihaz.Ad} kapatıldı.");
        }

        // İster 8-10: Cihaz ayarlama işlemi
        static void CihazAyarla()
        {
            // Önce cihaz kimliği alınır, bulunamazsa kullanıcı bilgilendirilir
            Cihaz? cihaz = CihazBul();
            if (cihaz == null) return;

            // Güvenlik sistemi IAyarlanabilir olmadığı için buraya düşer
            if (cihaz is not IAyarlanabilir ayarlanabilir)
            {
                Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değildir. Yalnızca açılıp kapatılabilir.");
                return;
            }

            // Kapalı bir lamba veya klima ayarlanamaz
            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"{cihaz.Ad} kapalı. Ayarlamak için önce cihazı açınız.");
                return;
            }

            int deger = SayiAl($"Yeni {ayarlanabilir.AyarAdi.ToLower()} değeri ({ayarlanabilir.GecerliAralik}): ");

            if (ayarlanabilir.Ayarla(deger))
            {
                Console.WriteLine($"{cihaz.Ad} için {ayarlanabilir.AyarAdi.ToLower()} güncellendi.");
            }
            else
            {
                Console.WriteLine($"Geçersiz değer! Geçerli aralık: {ayarlanabilir.GecerliAralik}. Mevcut ayar korundu.");
            }

            cihaz.BilgileriGoster();
        }

        // Kimliği alıp cihazı bulan yardımcı metot
        static Cihaz? CihazBul()
        {
            int kimlik = SayiAl("Cihaz kimliği: ");
            Cihaz? cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);

            if (cihaz == null)
            {
                Console.WriteLine("Bu kimliğe sahip bir cihaz bulunamadı!");
            }

            return cihaz;
        }

        // Kullanıcıdan geçerli bir tam sayı alana kadar soran yardımcı metot
        static int SayiAl(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                string? giris = Console.ReadLine();

                if (int.TryParse(giris, out int sayi))
                    return sayi;

                Console.WriteLine("Lütfen geçerli bir sayı giriniz.");
            }
        }
    }
}
