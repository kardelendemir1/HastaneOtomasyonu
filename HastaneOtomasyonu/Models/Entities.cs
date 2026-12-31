using System;

namespace HastaneOtomasyonu.Models
{
    public class Hasta
    {
        public int Id { get; set; }
        public string TcKimlikNo { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public DateTime DogumTarihi { get; set; }
        public string Cinsiyet { get; set; }
        public int? Boy { get; set; }
        public int? Kilo { get; set; }
        public string Telefon { get; set; }
        public string Eposta { get; set; }

        public string TamAd => $"{Ad} {Soyad}".Trim();

        public int Yas
        {
            get
            {
                var today = DateTime.Today;
                int age = today.Year - DogumTarihi.Year;
                if (DogumTarihi.Date > today.AddYears(-age)) age--;
                return Math.Max(0, age);
            }
        }
    }

    public class Hastane
    {
        public int Id { get; set; }
        public string Il { get; set; }
        public string Ilce { get; set; }
        public string Ad { get; set; }

        public string GorunenAd => $"{Ad} ({Ilce})";
    }

    public class Poliklinik
    {
        public int Id { get; set; }
        public string Ad { get; set; }
    }

    public class Doktor
    {
        public int Id { get; set; }
        public int HastaneId { get; set; }
        public int PoliklinikId { get; set; }
        public string Unvan { get; set; }
        public string AdSoyad { get; set; }
        public string KullaniciKodu { get; set; }
        public string HastaneAd { get; set; }
        public string PoliklinikAd { get; set; }

        public string TamAd => $"{Unvan} {AdSoyad}".Trim();
    }

    public class RandevuDetay
    {
        public int Id { get; set; }
        public int HastaId { get; set; }
        public int DoktorId { get; set; }
        public string Il { get; set; }
        public string HastaneAd { get; set; }
        public string PoliklinikAd { get; set; }
        public string DoktorTamAd { get; set; }
        public string HastaTamAd { get; set; }
        public string HastaTc { get; set; }
        public DateTime RandevuTarihi { get; set; }
        public string RandevuSaati { get; set; }
        public string Durum { get; set; }
        public string Notlar { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }
}
