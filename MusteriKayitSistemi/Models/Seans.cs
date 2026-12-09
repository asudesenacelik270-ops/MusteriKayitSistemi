using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MusteriKayitSistemi.Models
{
    public class Seans
    {
        public int Id { get; set; }

        public int FilmId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(FilmId))]
        public Film? Film { get; set; }

        [Required]
        [MaxLength(60)]
        public string SalonAdi { get; set; } = string.Empty;

        public DateTime TarihSaat { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal BiletFiyati { get; set; }

        [JsonIgnore]
        public List<Bilet> Biletler { get; set; } = new();
    }
}