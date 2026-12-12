using System.Collections.Generic;

namespace MusteriKayitSistemi.Models
{
    public class Salon
    {
        public int Id { get; set; }
        public string SalonAdi { get; set; } = string.Empty;
        public int Kapasite { get; set; }
        public string? Ozellik { get; set; }

        public ICollection<Seans> Seanslar { get; set; } = new List<Seans>();
    }
}