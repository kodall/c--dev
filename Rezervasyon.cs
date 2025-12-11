// Rezervasyon.cs
using System;

public class Rezervasyon
{
    public string MusteriAdSoyad { get; set; }
    public string Plaka { get; set; }
    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public double ToplamUcret { get; set; }

    public Rezervasyon(string musteri, string plaka, DateTime bas, DateTime bit, double ucret)
    {
        MusteriAdSoyad = musteri;
        Plaka = plaka;
        BaslangicTarihi = bas;
        BitisTarihi = bit;
        ToplamUcret = ucret;
    }

    public override string ToString()
    {
        int gunSayisi = (int)Math.Ceiling((BitisTarihi - BaslangicTarihi).TotalDays);
        return $"Müşteri: {MusteriAdSoyad} | Araç: {Plaka} | Tarih: {BaslangicTarihi.ToShortDateString()} - {BitisTarihi.ToShortDateString()} ({gunSayisi} Gün) | TOPLAM ÜCRET: {ToplamUcret:C}";
    }
}