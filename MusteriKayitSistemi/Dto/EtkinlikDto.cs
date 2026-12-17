using System;
using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class EtkinlikOlusturDto
    {
        [Required(ErrorMessage = "Etkinlik adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Etkinlik adı en fazla 150 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Etkinlik tarihi girilmelidir.")]
        public DateTime? Tarih { get; set; }
    }

    public class EtkinlikGuncelleDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Etkinlik adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Etkinlik adı en fazla 150 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Etkinlik tarihi girilmelidir.")]
        public DateTime? Tarih { get; set; }
    }

    public class EtkinlikListeleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
    }
}
