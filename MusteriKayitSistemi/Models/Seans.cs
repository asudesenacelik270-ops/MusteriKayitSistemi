using System;
using System.Collections.Generic;

namespace MusteriKayitSistemi.Models
{
    public class Seans
    {
        public int Id { get; set; }
        public int FilmId { get; set; }
        public int SalonId { get; set; }
        public DateTime TarihSaat { get; set; }
        public decimal Ucret { get; set; }

        public Film? Film { get; set; }
        public Salon? Salon { get; set; }
        public ICollection<Bilet> Biletler { get; set; } = new List<Bilet>();
        public ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();
    }
}