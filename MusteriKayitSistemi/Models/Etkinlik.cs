using System;

namespace MusteriKayitSistemi.Models
{
    public class Etkinlik
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
    }
}