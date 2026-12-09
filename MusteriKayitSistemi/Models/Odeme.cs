using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusteriKayitSistemi.Models
{
    public class Odeme
    {
        public int Id { get; set; }

        public int BiletId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Tutar { get; set; }

        [MaxLength(50)]
        public string OdemeYontemi { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Durum { get; set; } = "Beklemede";

        public DateTime OdemeTarihi { get; set; } = DateTime.UtcNow;

        public Bilet? Bilet { get; set; }
    }
}