using System;

namespace MusteriKayitSistemi.DTOs
{
    public class SeansOlusturDto
    {
        public int FilmId { get; set; }
        public int SalonId { get; set; }
        public DateTime TarihSaat { get; set; }
        public decimal Ucret { get; set; }
    }

    public class SeansGuncelleDto
    {
        public int Id { get; set; }
        public int FilmId { get; set; }
        public int SalonId { get; set; }
        public DateTime TarihSaat { get; set; }
        public decimal Ucret { get; set; }
    }

    public class SeansListeleDto
    {
        public int Id { get; set; }
        public int FilmId { get; set; }
        public int SalonId { get; set; }
        public DateTime TarihSaat { get; set; }
        public decimal Ucret { get; set; }
    }
}