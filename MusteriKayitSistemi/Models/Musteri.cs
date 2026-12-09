namespace MusteriKayitSistemi.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string? SirketAdi { get; set; }
        public string? YetkiliAdi { get; set; }
        public string? Eposta { get; set; }
        public string? Durum { get; set; }
        public string? Hakkinda { get; set; }
    }
}