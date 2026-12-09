using System;

namespace MusteriKayitSistemi.DTOs
{
    public class EtkinlikOlusturDto
    {
        public string EtkinlikAdi { get; set; } = string.Empty;
        public string? Tur { get; set; }
        public string? Aciklama { get; set; }
        public DateTime TarihSaat { get; set; }
        public string? Konum { get; set; }
        public decimal BiletFiyati { get; set; }
    }

    public class EtkinlikGuncelleDto
    {
        public int Id { get; set; }
        public string EtkinlikAdi { get; set; } = string.Empty;
        public string? Tur { get; set; }
        public string? Aciklama { get; set; }
        public DateTime TarihSaat { get; set; }
        public string? Konum { get; set; }
        public decimal BiletFiyati { get; set; }
    }

    public class EtkinlikListeleDto
    {
        public int Id { get; set; }
        public string EtkinlikAdi { get; set; } = string.Empty;
        public string? Tur { get; set; }
        public string? Aciklama { get; set; }
        public DateTime TarihSaat { get; set; }
        public string? Konum { get; set; }
        public decimal BiletFiyati { get; set; }
    }
}