using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class BiletOlusturDto
    {
        public int MusteriId { get; set; }
        public int SeansId { get; set; }

        [Required(ErrorMessage = "Koltuk numarası boş bırakılamaz.")]
        [StringLength(10, ErrorMessage = "Koltuk numarası en fazla 10 karakter olabilir.")]
        public string KoltukNo { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Bilet fiyatı 0 ile 1.000.000 arasında olmalıdır.", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Fiyat { get; set; }
    }

    public class BiletGuncelleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int SeansId { get; set; }

        [Required(ErrorMessage = "Koltuk numarası boş bırakılamaz.")]
        [StringLength(10, ErrorMessage = "Koltuk numarası en fazla 10 karakter olabilir.")]
        public string KoltukNo { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "1000000", ErrorMessage = "Bilet fiyatı 0 ile 1.000.000 arasında olmalıdır.", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal Fiyat { get; set; }
    }

    public class BiletListeleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
    }
}