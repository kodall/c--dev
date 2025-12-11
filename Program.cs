// Program.cs
using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        KiralamaSistemi.VerileriYukle();

        bool calisiyor = true;
        while (calisiyor)
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("🚗 AKILLI ARAÇ KİRALAMA SİSTEMİ - ANA MENÜ");
            Console.WriteLine(new string('=', 50));
            Console.WriteLine("1. Yeni Rezervasyon Yap");
            Console.WriteLine("2. Kendi Rezervasyonlarımı Yönet (Kullanıcı Sayfası)");
            Console.WriteLine("3. Raporları Görüntüle");
            Console.WriteLine("4. Tüm Kiralamaları Görüntüle (Yönetici Görünümü)");
            Console.WriteLine("5. Çıkış");
            Console.WriteLine(new string('-', 50));
            Console.Write("Lütfen seçiminizi yapın (1-5): ");

            if (int.TryParse(Console.ReadLine(), out int secim))
            {
                switch (secim)
                {
                    case 1:
                        YeniRezervasyonYap();
                        break;
                    case 2:
                        MusteriSayfasi();
                        break;
                    case 3:
                        RaporlamaMenusu();
                        break;
                    case 4:
                        TumKiralamalariGoruntule();
                        break;
                    case 5:
                        calisiyor = false;
                        Console.WriteLine("Uygulamadan çıkılıyor. İyi günler dileriz!");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim. Lütfen 1 ile 5 arasında bir sayı girin.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("HATA: Yanlış giriş formatı. Lütfen bir sayı girin.");
            }
        }
    }

    // --- Menü İşlevleri ---

    static void YeniRezervasyonYap()
    {
        Console.WriteLine("\n--- 1. Yeni Rezervasyon ---");
        
        Console.Write("Müşteri Ad Soyad: ");
        string musteri = Console.ReadLine();

        DateTime baslangic, bitis;

        Console.Write("Başlangıç Tarihi (YYYY-MM-DD): ");
        while (!DateTime.TryParse(Console.ReadLine(), out baslangic) || baslangic < DateTime.Today)
        {
            Console.Write("Geçersiz tarih. Bugün veya sonrası için YYYY-MM-DD formatında girin: ");
        }
        
        Console.Write("Bitiş Tarihi (YYYY-MM-DD): ");
        while (!DateTime.TryParse(Console.ReadLine(), out bitis) || bitis <= baslangic)
        {
            Console.Write("Geçersiz tarih. Başlangıç tarihinden sonraki bir tarihi YYYY-MM-DD formatında girin: ");
        }

        var musaitler = KiralamaSistemi.MusaitAraclariGetir(baslangic, bitis);
        
        if (musaitler.Any())
        {
            Console.WriteLine("\n--- MÜSAİT ARAÇLAR LİSTESİ ---");
            musaitler.ForEach(Console.WriteLine);
            Console.WriteLine(new string('-', 30));
            
            Console.Write("Kiralamak istediğiniz aracın plakasını girin: ");
            string plaka = Console.ReadLine();
            
            KiralamaSistemi.RezervasyonEkle(musteri, plaka, baslangic, bitis);
        }
        else
        {
            Console.WriteLine("\n😔 Üzgünüz, seçilen tarihlerde kiralanabilir araç bulunmamaktadır.");
        }
    }

    static void MusteriSayfasi()
    {
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("👤 KULLANICI SAYFASI - REZERVASYONLARIM");
        Console.WriteLine(new string('=', 50));

        Console.Write("Lütfen rezervasyonlarınızı görmek için AD SOYAD bilginizi girin: ");
        string musteri = Console.ReadLine();
        
        var rezervasyonlar = KiralamaSistemi.MusteriRezervasyonlariniGetir(musteri);

        if (rezervasyonlar.Any())
        {
            Console.WriteLine($"\n--- {musteri} Ait Rezervasyonlar ---");
            rezervasyonlar.ForEach(Console.WriteLine);
            Console.WriteLine(new string('-', 30));

            Console.Write("Bir rezervasyonu iptal etmek ister misiniz? (E/H): ");
            if (Console.ReadLine().ToUpper() == "E")
            {
                // Mevcut iptal fonksiyonunu çağır
                RezervasyonIptalEt();
            }
        }
        else
        {
            Console.WriteLine($"'{musteri}' adına kayıtlı aktif veya geçmiş rezervasyon bulunamadı.");
        }
    }

    static void RezervasyonIptalEt()
    {
        Console.WriteLine("\n--- Rezervasyon İptal Etme ---");
        Console.Write("İptal etmek istediğiniz aktif rezervasyona ait aracın plakasını girin: ");
        string plaka = Console.ReadLine();
        
        KiralamaSistemi.RezervasyonIptal(plaka);
    }
    
    static void RaporlamaMenusu()
    {
        Console.WriteLine("\n--- 3. RAPORLAR ---");
        Console.WriteLine($"✅ Toplam Firma Geliri: {KiralamaSistemi.ToplamGelir():C}");
        Console.WriteLine($"🏆 En Çok Kiralanan Araç: {KiralamaSistemi.EnCokKiralananArac()}");
        Console.WriteLine(new string('-', 30));
        
        // Bu kısım artık MusteriSayfasi'na taşındı, sadece hızlı erişim için bırakılabilir.
    }

    static void TumKiralamalariGoruntule()
    {
        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("🗓️ TÜM KİRALAMALAR - YÖNETİCİ GÖRÜNÜMÜ");
        Console.WriteLine(new string('=', 50));
        
        var tumRezervasyonlar = KiralamaSistemi.TumRezervasyonlariGetir();

        if (tumRezervasyonlar.Any())
        {
            Console.WriteLine("Kiralanan tüm araçların müşteri ve tarih bilgisi:");
            tumRezervasyonlar.ForEach(Console.WriteLine);
            Console.WriteLine(new string('-', 50));

            Console.Write("Belirli bir aracın tüm kiralama geçmişini görmek ister misiniz? Plaka girin (Ana menü için Çıkış): ");
            string plaka = Console.ReadLine();
            
            if (!string.IsNullOrWhiteSpace(plaka) && plaka.ToUpper() != "ÇIKIŞ")
            {
                var gecmis = KiralamaSistemi.AracRezervasyonGecmisiniGetir(plaka);
                if (gecmis.Any())
                {
                    Console.WriteLine($"\n--- {plaka} Plakalı Aracın Tüm Rezervasyonları ---");
                    gecmis.ForEach(Console.WriteLine);
                }
                else
                {
                    Console.WriteLine($"'{plaka}' plakalı araca ait geçmiş rezervasyon bulunamadı.");
                }
            }
        }
        else
        {
            Console.WriteLine("Sistemde henüz hiç rezervasyon yapılmamıştır.");
        }
    }
}