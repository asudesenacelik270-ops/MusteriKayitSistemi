using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.Models
{
    public class Kullanici
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Eposta { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Sifre { get; set; } = string.Empty;

        [MaxLength(30)]
        public string Rol { get; set; } = "Personel";

        public bool AktifMi { get; set; } = true;
    }
}