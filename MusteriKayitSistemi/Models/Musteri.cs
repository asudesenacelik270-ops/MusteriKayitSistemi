using System.Collections.Generic;

namespace MusteriKayitSistemi.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string? Email { get; set; }

        public ICollection<Bilet> Biletler { get; set; } = new List<Bilet>();
        public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
        public ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();
    }
}