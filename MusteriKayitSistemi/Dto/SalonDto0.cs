namespace MusteriKayitSistemi.DTOs
{
    public class SalonOlusturDto
    {
        public string SalonAdi { get; set; } = string.Empty;
        public int Kapasite { get; set; }
        public string? Ozellik { get; set; }
    }

    public class SalonGuncelleDto
    {
        public int Id { get; set; }
        public string SalonAdi { get; set; } = string.Empty;
        public int Kapasite { get; set; }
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