using System;

namespace MusteriKayitSistemi.DTOs
{
    public class RezervasyonOlusturDto
    {
        public int MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public string Durum { get; set; } = "Beklemede";
        public DateTime? OlusturmaTarihi { get; set; }
    }

    public class RezervasyonGuncelleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public string Durum { get; set; } = "Beklemede";
        public DateTime? OlusturmaTarihi { get; set; }
    }

    public class RezervasyonListeleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public string Durum { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }
    }
}