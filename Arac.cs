// Arac.cs
using System;

public class Arac
{
    public string Plaka { get; set; }
    public string MarkaModel { get; set; }
    public double GunlukFiyat { get; set; }

    public Arac(string plaka, string markaModel, double gunlukFiyat)
    {
        Plaka = plaka;
        MarkaModel = markaModel;
        GunlukFiyat = gunlukFiyat;
    }

    public override string ToString()
    {
        return $"Plaka: {Plaka} | Model: {MarkaModel} | Günlük Fiyat: {GunlukFiyat:C}";
    }
}