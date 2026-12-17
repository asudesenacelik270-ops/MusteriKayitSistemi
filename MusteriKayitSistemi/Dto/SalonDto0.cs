using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class SalonOlusturDto
    {
        [Required(ErrorMessage = "Salon adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Salon adı en fazla 100 karakter olabilir.")]
        public string SalonAdi { get; set; } = string.Empty;

        [Range(1, 1000, ErrorMessage = "Salon kapasitesi 1 ile 1000 arasında olmalıdır.")]
        public int Kapasite { get; set; }

        [StringLength(200, ErrorMessage = "Özellik en fazla 200 karakter olabilir.")]
        public string? Ozellik { get; set; }
    }

    public class SalonGuncelleDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Salon adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Salon adı en fazla 100 karakter olabilir.")]
        public string SalonAdi { get; set; } = string.Empty;

        [Range(1, 1000, ErrorMessage = "Salon kapasitesi 1 ile 1000 arasında olmalıdır.")]
        public int Kapasite { get; set; }

        [StringLength(200, ErrorMessage = "Özellik en fazla 200 karakter olabilir.")]
        public string? Ozellik { get; set; }
    }

    public class SalonListeleDto
    {
        public int Id { get; set; }
        public string SalonAdi { get; set; } = string.Empty;
        public int Kapasite { get; set; }
        public string? Ozellik { get; set; }
    }
}
