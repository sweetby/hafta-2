using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEv
{
    public enum CihazTuru
    {
        Lamba,
        Klima,
        GuvenlikSistemi
    }

    public class Cihaz
    {
        public int Kimlik { get; }
        public string Ad { get; }
        public CihazTuru Tur { get; }
        public bool AcikMi { get; private set; }

  
        public Cihaz(int kimlik, string ad, CihazTuru tur)
        {
            Kimlik = kimlik;
            Ad = ad;
            Tur = tur;
            AcikMi = false;
        }


        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        public void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
        }
    }

    class Program
    {

        static List<Cihaz> cihazlar = new List<Cihaz>();

        static void Main(string[] args)
        {

            cihazlar.Add(new Cihaz(1, "Salon Lambası", CihazTuru.Lamba));
            cihazlar.Add(new Cihaz(2, "Yatak Odası Kliması", CihazTuru.Klima));
            cihazlar.Add(new Cihaz(3, "Giriş Güvenlik Sistemi", CihazTuru.GuvenlikSistemi));

            bool devam = true;
            while (devam)
            {
                Console.WriteLine();
                Console.WriteLine("=== 1. Hafta - Evdeki Cihazları Yönetme ===");
                Console.WriteLine("1 - Cihazları listele");
                Console.WriteLine("2 - Yeni cihaz ekle");
                Console.WriteLine("3 - Cihaz aç");
                Console.WriteLine("4 - Cihaz kapat");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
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
                        CihazAcKapat(true);
                        break;
                    case "4":
                        CihazAcKapat(false);
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Çıkılıyor...");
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

            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        static void CihazEkle()
        {
            Console.Write("Cihaz kimliği (sayı): ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayı olmalıdır.");
                return;
            }


            if (cihazlar.Any(c => c.Kimlik == kimlik))
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz zaten var!");
                return;
            }

            Console.Write("Cihaz adı: ");
            string ad = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Hata: Cihaz adı boş olamaz.");
                return;
            }

            Console.WriteLine("Cihaz türü seçin:");
            foreach (CihazTuru t in Enum.GetValues(typeof(CihazTuru)))
            {
                Console.WriteLine($"  {(int)t} - {t}");
            }
            Console.Write("Tür numarası: ");

            if (!int.TryParse(Console.ReadLine(), out int turNo) ||
                !Enum.IsDefined(typeof(CihazTuru), turNo))
            {
                Console.WriteLine("Hata: Geçersiz cihaz türü.");
                return;
            }

            cihazlar.Add(new Cihaz(kimlik, ad, (CihazTuru)turNo));
            Console.WriteLine("Cihaz eklendi (başlangıçta kapalı).");
        }

        static void CihazAcKapat(bool ac)
        {
            Console.Write("Cihaz kimliği: ");
            if (!int.TryParse(Console.ReadLine(), out int kimlik))
            {
                Console.WriteLine("Hata: Kimlik sayı olmalıdır.");
                return;
            }

            Cihaz cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);


            if (cihaz == null)
            {
                Console.WriteLine($"Hata: {kimlik} kimliğine sahip bir cihaz bulunamadı!");
                return;
            }

            if (ac)
            {
                cihaz.Ac();
                Console.WriteLine($"{cihaz.Ad} açıldı.");
            }
            else
            {
                cihaz.Kapat();
                Console.WriteLine($"{cihaz.Ad} kapatıldı.");
            }
        }
    }
}
