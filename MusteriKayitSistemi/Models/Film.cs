using System;
using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.Models
{
    public class Film
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FilmAdi { get; set; } = string.Empty;

        [MaxLength(120)]
        public string? Yonetmen { get; set; }

        public int? YayinYili { get; set; }

        [MaxLength(80)]
        public string? Tur { get; set; }

        public int? SureDakika { get; set; }

        public double? Puan { get; set; }

        [MaxLength(1000)]
        public string? Aciklama { get; set; }

        public DateTime EklenmeTarihi { get; set; } = DateTime.UtcNow;
    }
}