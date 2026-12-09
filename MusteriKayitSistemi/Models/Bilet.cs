using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MusteriKayitSistemi.Models
{
    public class Bilet
    {
        public int Id { get; set; }

        [Required]
        public int SeansId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(SeansId))]
        public Seans? Seans { get; set; }

        public int? MusteriId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(MusteriId))]
        public Musteri? Musteri { get; set; }

        [Required]
        [MaxLength(10)]
        public string KoltukNo { get; set; } = string.Empty;

        [Required]
        [MaxLength(120)]
        public string IzleyiciAdi { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Telefon { get; set; }

        [Required]
        [MaxLength(20)]
        public string Durum { get; set; } = "Satildi";

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}