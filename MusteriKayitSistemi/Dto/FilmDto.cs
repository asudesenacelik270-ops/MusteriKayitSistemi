namespace MusteriKayitSistemi.DTOs
{
    public class FilmOlusturDto
    {
        public string Ad { get; set; } = string.Empty;
        public string? Tur { get; set; }
        public int SureDakika { get; set; }
    }

    public class FilmGuncelleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string? Tur { get; set; }
        public int SureDakika { get; set; }
    }

    public class FilmListeleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string? Tur { get; set; }
        public int SureDakika { get; set; }
    }
}