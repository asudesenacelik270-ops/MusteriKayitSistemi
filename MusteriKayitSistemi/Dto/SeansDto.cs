using System;
using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class SeansOlusturDto
    {
        public int FilmId { get; set; }
        public int SalonId { get; set; }

        [Required(ErrorMessage = "Seans tarihi ve saati girilmelidir.")]
        public DateTime? TarihSaat { get; set; }

        [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Seans ücreti 0 ile 1.000.000 arasında olmalıdır.", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Ucret { get; set; }
    }

    public class SeansGuncelleDto
    {
        public int Id { get; set; }
        public int FilmId { get; set; }
        public int SalonId { get; set; }

        [Required(ErrorMessage = "Seans tarihi ve saati girilmelidir.")]
        public DateTime? TarihSaat { get; set; }

        [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Seans ücreti 0 ile 1.000.000 arasında olmalıdır.", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Ucret { get; set; }
    }

    public class SeansListeleDto
    {
        public int Id { get; set; }
        public int FilmId { get; set; }
        public int SalonId { get; set; }
        public DateTime TarihSaat { get; set; }
        public decimal Ucret { get; set; }
    }
}
