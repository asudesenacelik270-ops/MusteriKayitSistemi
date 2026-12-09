using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.Models
{
    public class Rezervasyon
    {
        public int Id { get; set; }

        public int MusteriId { get; set; }

        public int SeansId { get; set; }

        [MaxLength(20)]
        public string KoltukNo { get; set; } = string.Empty;

        [MaxLength(30)]
        public string Durum { get; set; } = "Beklemede";

        public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;

        public Musteri? Musteri { get; set; }
        public Seans? Seans { get; set; }
    }
}