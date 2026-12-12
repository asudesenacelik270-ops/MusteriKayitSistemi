using System;

namespace MusteriKayitSistemi.Models
{
    public class Rezervasyon
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public string Durum { get; set; } = "Beklemede";
        public DateTime OlusturmaTarihi { get; set; }

        public Musteri? Musteri { get; set; }
        public Seans? Seans { get; set; }
    }
}