using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class MusteriOlusturDto
    {
        [Required(ErrorMessage = "Müşteri adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Müşteri adı en fazla 100 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Müşteri soyadı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Müşteri soyadı en fazla 100 karakter olabilir.")]
        public string Soyad { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girilmelidir.")]
        [StringLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
        public string? Email { get; set; }
    }

    public class MusteriGuncelleDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Müşteri adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Müşteri adı en fazla 100 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Müşteri soyadı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Müşteri soyadı en fazla 100 karakter olabilir.")]
        public string Soyad { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girilmelidir.")]
        [StringLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
        public string? Email { get; set; }
    }

    public class MusteriListeleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}
