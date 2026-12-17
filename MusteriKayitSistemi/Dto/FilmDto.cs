using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class FilmOlusturDto
    {
        [Required(ErrorMessage = "Film adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Film adı en fazla 150 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Film türü en fazla 50 karakter olabilir.")]
        public string? Tur { get; set; }

        [Range(1, 600, ErrorMessage = "Film süresi 1 ile 600 dakika arasında olmalıdır.")]
        public int SureDakika { get; set; }
    }

    public class FilmGuncelleDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Film adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Film adı en fazla 150 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Film türü en fazla 50 karakter olabilir.")]
        public string? Tur { get; set; }

        [Range(1, 600, ErrorMessage = "Film süresi 1 ile 600 dakika arasında olmalıdır.")]
        public int SureDakika { get; set; }
    }

    public class FilmListeleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string? Tur { get; set; }
        public int SureDakika { get; set; }
    }
}
