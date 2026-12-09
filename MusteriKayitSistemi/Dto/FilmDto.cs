using System;
using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class FilmOlusturDto
    {
        [Required(ErrorMessage = "Film adı zorunludur.")]
        [MaxLength(200, ErrorMessage = "Film adı en fazla 200 karakter olabilir.")]
        public string FilmAdi { get; set; } = string.Empty;

        [MaxLength(120, ErrorMessage = "Yönetmen adı en fazla 120 karakter olabilir.")]
        public string? Yonetmen { get; set; }

        [Range(1888, 2100, ErrorMessage = "Geçerli bir yayın yılı giriniz.")]
        public int? YayinYili { get; set; }

        [MaxLength(80, ErrorMessage = "Tür en fazla 80 karakter olabilir.")]
        public string? Tur { get; set; }

        [Range(1, 1000, ErrorMessage = "Süre 1 ile 1000 dakika arasında olmalıdır.")]
        public int? SureDakika { get; set; }

        [Range(0, 10, ErrorMessage = "Puan 0 ile 10 arasında olmalıdır.")]
        public double? Puan { get; set; }

        [MaxLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
        public string? Aciklama { get; set; }
    }

    public class FilmGuncelleDto : FilmOlusturDto
    {
        [Required]
        public int Id { get; set; }
    }

    public class FilmListeleDto
    {
        public int Id { get; set; }
        public string FilmAdi { get; set; } = string.Empty;
        public string? Yonetmen { get; set; }
        public int? YayinYili { get; set; }
        public string? Tur { get; set; }
        public int? SureDakika { get; set; }
        public double? Puan { get; set; }
        public string? Aciklama { get; set; }
        public DateTime EklenmeTarihi { get; set; }
    }
}