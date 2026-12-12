using System.Collections.Generic;

namespace MusteriKayitSistemi.Models
{
    public class Film
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string? Tur { get; set; }
        public int SureDakika { get; set; }

        public ICollection<Seans> Seanslar { get; set; } = new List<Seans>();
    }
}