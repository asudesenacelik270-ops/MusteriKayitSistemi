using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusteriKayitSistemi.Models
{
    public class Kampanya
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string KampanyaAdi { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal IndirimOrani { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}