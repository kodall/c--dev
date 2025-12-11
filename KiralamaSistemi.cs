
using System;
using System.Collections.Generic;
using System.Linq;

public static class KiralamaSistemi
{
    // Veri Depolama
    public static List<Arac> TumAraclar = new List<Arac>();
    public static List<Rezervasyon> TumRezervasyonlar = new List<Rezervasyon>();

    public static void VerileriYukle()
    {
        // Araçlar
        TumAraclar.Add(new Arac("34 ABC 123", "Ford Focus Sedan", 1650.0));
        TumAraclar.Add(new Arac("06 DEF 456", "Fiat Egea 1.4 fire gayışş edişın", 1180.0));
        TumAraclar.Add(new Arac("45 GHI 789", "Nissan Qashqai SUV", 2200.0));
        TumAraclar.Add(new Arac("10 JKL 001", "Renault Clio", 1320.0));

       
        Console.WriteLine("Başlangıç verileri başarıyla yüklendi.");
    }

    //Araç Fonksiyonları

    // 1. AracMusaitMi
    public static bool AracMusaitMi(string plaka, DateTime bas, DateTime bit)
    {
        if (bas >= bit || bas < DateTime.Today)
        {
            return false;
        }

        var cakisanRezervasyon = TumRezervasyonlar.Any(r =>
            r.Plaka.Equals(plaka, StringComparison.OrdinalIgnoreCase) &&
            r.BaslangicTarihi < bit &&
            r.BitisTarihi > bas
        );

        return !cakisanRezervasyon;
    }

    // 2. MusaitAraclariGetir
    public static List<string> MusaitAraclariGetir(DateTime baslangic, DateTime bitis)
    {
        List<string> musaitListesi = new List<string>();
        
        foreach (var arac in TumAraclar)
        {
            if (AracMusaitMi(arac.Plaka, baslangic, bitis))
            {
                musaitListesi.Add(arac.ToString());
            }
        }
        return musaitListesi;
    }

    // 3. AracGunlukFiyatiniGetir
    public static double AracGunlukFiyatiniGetir(string plaka)
    {
        return TumAraclar.FirstOrDefault(a => a.Plaka.Equals(plaka, StringComparison.OrdinalIgnoreCase))?.GunlukFiyat ?? 0.0;
    }

    //  Rezervasyon Fonksiyonları

    // 4. RezervasyonUcretiHesapla
    public static double RezervasyonUcretiHesapla(string plaka, DateTime bas, DateTime bit)
    {
        double gunlukFiyat = AracGunlukFiyatiniGetir(plaka);
        if (gunlukFiyat == 0.0) return 0.0;

        TimeSpan sure = bit - bas;
        int gunSayisi = (int)Math.Ceiling(sure.TotalDays); 

        return gunSayisi * gunlukFiyat;
    }

    // 5. RezervasyonEkle
    public static void RezervasyonEkle(string musteri, string plaka, DateTime bas, DateTime bit)
    {
        if (AracGunlukFiyatiniGetir(plaka) == 0.0)
        {
            Console.WriteLine("HATA: Belirtilen plakaya sahip araç sistemde bulunamadı.");
            return;
        }

        if (!AracMusaitMi(plaka, bas, bit))
        {
            Console.WriteLine("HATA: Seçilen araç, belirtilen tarihler arasında müsait değil.");
            return;
        }

        double ucret = RezervasyonUcretiHesapla(plaka, bas, bit);
        
        TumRezervasyonlar.Add(new Rezervasyon(musteri, plaka, bas, bit, ucret));
        Console.WriteLine($"\n✅ Rezervasyon BAŞARILI! Toplam Ücret: {ucret:C}");
    }

    // 6. RezervasyonIptal
    public static void RezervasyonIptal(string plaka)
    {
        // YALNIZCA aktif rezervasyonları (bitiş tarihi bugünden büyük veya eşit) iptal etme
        var rezervasyon = TumRezervasyonlar.FirstOrDefault(r => r.Plaka.Equals(plaka, StringComparison.OrdinalIgnoreCase) && r.BitisTarihi >= DateTime.Today);

        if (rezervasyon != null)
        {
            TumRezervasyonlar.Remove(rezervasyon);
            Console.WriteLine($"\n '{plaka}' plakalı araca ait rezervasyon başarıyla iptal edildi.");
        }
        else
        {
            Console.WriteLine("\n HATA: İptal edilecek aktif rezervasyon bulunamadı.");
        }
    }

    // 7. MusteriRezervasyonlariniGetir
    public static List<string> MusteriRezervasyonlariniGetir(string musteri)
    {
        var liste = TumRezervasyonlar
            .Where(r => r.MusteriAdSoyad.Equals(musteri, StringComparison.OrdinalIgnoreCase))
            .Select(r => r.ToString())
            .ToList();
        
        return liste;
    }

    // Yeni Fonksiyon: TumRezervasyonlariGetir
    public static List<string> TumRezervasyonlariGetir()
    {
        return TumRezervasyonlar
            .Select(r => r.ToString())
            .ToList();
    }
    
    // Yeni Fonksiyon: AracRezervasyonGecmisiniGetir
    public static List<string> AracRezervasyonGecmisiniGetir(string plaka)
    {
        var liste = TumRezervasyonlar
            .Where(r => r.Plaka.Equals(plaka, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(r => r.BitisTarihi)
            .Select(r => $"Müşteri: {r.MusteriAdSoyad} | Tarih: {r.BaslangicTarihi.ToShortDateString()} - {r.BitisTarihi.ToShortDateString()}")
            .ToList();

        return liste;
    }

    // --- Raporlama Fonksiyonları ---

    // 8. ToplamGelir
    public static double ToplamGelir()
    {
        return TumRezervasyonlar.Sum(r => r.ToplamUcret);
    }

    // 9. EnCokKiralananArac
    public static string EnCokKiralananArac()
    {
        if (!TumRezervasyonlar.Any())
        {
            return "Henüz bir rezervasyon yapılmamış.";
        }

        var enCok = TumRezervasyonlar
            .GroupBy(r => r.Plaka)
            .Select(g => new { Plaka = g.Key, Sayi = g.Count() })
            .OrderByDescending(x => x.Sayi)
            .First();

        var aracModeli = TumAraclar.FirstOrDefault(a => a.Plaka == enCok.Plaka)?.MarkaModel ?? "Bilinmiyor";

        return $"{aracModeli} ({enCok.Plaka}) - Toplam Kiralama Sayısı: {enCok.Sayi}";
    }

    // 10. AracEkle (Bonus / Yardımcı Fonksiyon)
    public static void AracEkle(string plaka, string model, double fiyat)
    {
        if (TumAraclar.Any(a => a.Plaka.Equals(plaka, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("HATA: Bu plaka zaten sistemde kayıtlı.");
            return;
        }
        
        TumAraclar.Add(new Arac(plaka, model, fiyat));
    }
}