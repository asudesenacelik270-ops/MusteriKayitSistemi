using System;

namespace MusteriKayitSistemi.Models
{
    public class Odeme
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public decimal Tutar { get; set; }
        public DateTime OdemeTarihi { get; set; }

        public Musteri? Musteri { get; set; }
    }
}