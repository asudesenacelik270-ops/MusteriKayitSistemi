using System;
using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class OdemeOlusturDto
    {
        public int MusteriId { get; set; }

        [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Ödeme tutarı 0,01 ile 1.000.000 arasında olmalıdır.", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Tutar { get; set; }

        [Required(ErrorMessage = "Ödeme tarihi girilmelidir.")]
        public DateTime? OdemeTarihi { get; set; }
    }

    public class OdemeGuncelleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }

        [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Ödeme tutarı 0,01 ile 1.000.000 arasında olmalıdır.", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Tutar { get; set; }

        [Required(ErrorMessage = "Ödeme tarihi girilmelidir.")]
        public DateTime? OdemeTarihi { get; set; }
    }

    public class OdemeListeleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public decimal Tutar { get; set; }
        public DateTime OdemeTarihi { get; set; }
    }
}
