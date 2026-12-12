using System;

namespace MusteriKayitSistemi.DTOs
{
    public class EtkinlikOlusturDto
    {
        public string Ad { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
    }

    public class EtkinlikGuncelleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
    }

    public class EtkinlikListeleDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
    }
}