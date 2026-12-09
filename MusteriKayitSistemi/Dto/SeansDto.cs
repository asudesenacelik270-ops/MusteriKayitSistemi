namespace MusteriKayitSistemi.DTOs
{
    public class SeansOlusturDto
    {
        public int FilmId { get; set; }
        public string SalonAdi { get; set; } = string.Empty;
        public DateTime TarihSaat { get; set; }
        public decimal BiletFiyati { get; set; }
    }

    public class SeansListeleDto
    {
        public int Id { get; set; }
        public int FilmId { get; set; }
        public string FilmAdi { get; set; } = string.Empty;
        public string SalonAdi { get; set; } = string.Empty;
        public DateTime TarihSaat { get; set; }
        public decimal BiletFiyati { get; set; }
    }
}