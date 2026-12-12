namespace MusteriKayitSistemi.DTOs
{
    public class KampanyaOlusturDto
    {
        public string Ad { get; set; } = string.Empty;
        public decimal IndirimOrani { get; set; }
    }

    public class KampanyaGuncelleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public decimal IndirimOrani { get; set; }
    }

    public class KampanyaListeleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public decimal IndirimOrani { get; set; }
    }
}