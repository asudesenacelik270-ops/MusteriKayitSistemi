using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class KampanyaOlusturDto
    {
        [Required(ErrorMessage = "Kampanya adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Kampanya adı en fazla 150 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "100", ErrorMessage = "İndirim oranı 0 ile 100 arasında olmalıdır.", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal IndirimOrani { get; set; }
    }

    public class KampanyaGuncelleDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kampanya adı boş bırakılamaz.")]
        [StringLength(150, ErrorMessage = "Kampanya adı en fazla 150 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "100", ErrorMessage = "İndirim oranı 0 ile 100 arasında olmalıdır.", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
        public decimal IndirimOrani { get; set; }
    }

    public class KampanyaListeleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public decimal IndirimOrani { get; set; }
    }
}
