namespace MusteriKayitSistemi.DTOs
{
    public class KampanyaOlusturDto
    {
        public string KampanyaAdi { get; set; } = string.Empty;
        public decimal IndirimOrani { get; set; }
        public bool AktifMi { get; set; } = true;
    }

    public class KampanyaGuncelleDto
    {
        public int Id { get; set; }
        public string KampanyaAdi { get; set; } = string.Empty;
        public decimal IndirimOrani { get; set; }
        public bool AktifMi { get; set; }
    }

    public class KampanyaListeleDto
    {
        public int Id { get; set; }
        public string KampanyaAdi { get; set; } = string.Empty;
        public decimal IndirimOrani { get; set; }
        public bool AktifMi { get; set; }
    }
}