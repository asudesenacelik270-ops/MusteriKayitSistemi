using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.Models
{
    public class Salon
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string SalonAdi { get; set; } = string.Empty;

        public int Kapasite { get; set; }

        [MaxLength(100)]
        public string? Ozellik { get; set; }

        public ICollection<Seans> Seanslar { get; set; } = new List<Seans>();
    }
}