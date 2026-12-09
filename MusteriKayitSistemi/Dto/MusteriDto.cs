namespace MusteriKayitSistemi.DTOs
{
    public class MusteriOlusturDto
    {
        public string? SirketAdi { get; set; }
        public string? YetkiliAdi { get; set; }
        public string? Eposta { get; set; }
        public string? Durum { get; set; }
        public string? Hakkinda { get; set; }
    }

    public class MusteriGuncelleDto
    {
        public int Id { get; set; }
        public string? SirketAdi { get; set; }
        public string? YetkiliAdi { get; set; }
        public string? Eposta { get; set; }
        public string? Durum { get; set; }
        public string? Hakkinda { get; set; }
    }

    public class MusteriListeleDto
    {
        public int Id { get; set; }
        public string? SirketAdi { get; set; }
        public string? YetkiliAdi { get; set; }
        public string? Eposta { get; set; }
        public string? Durum { get; set; }
        public string? Hakkinda { get; set; }
    }
}