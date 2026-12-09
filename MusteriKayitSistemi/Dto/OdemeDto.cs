using System;

namespace MusteriKayitSistemi.DTOs
{
    public class OdemeOlusturDto
    {
        public int BiletId { get; set; }
        public decimal Tutar { get; set; }
        public string OdemeYontemi { get; set; } = string.Empty;
        public string Durum { get; set; } = "Beklemede";
        public DateTime? OdemeTarihi { get; set; }
    }

    public class OdemeGuncelleDto
    {
        public int Id { get; set; }
        public int BiletId { get; set; }
        public decimal Tutar { get; set; }
        public string OdemeYontemi { get; set; } = string.Empty;
        public string Durum { get; set; } = "Beklemede";
        public DateTime? OdemeTarihi { get; set; }
    }

    public class OdemeListeleDto
    {
        public int Id { get; set; }
        public int BiletId { get; set; }
        public decimal Tutar { get; set; }
        public string OdemeYontemi { get; set; } = string.Empty;
        public string Durum { get; set; } = string.Empty;
        public DateTime OdemeTarihi { get; set; }
    }
}