using System;

namespace MusteriKayitSistemi.DTOs
{
    public class OdemeOlusturDto
    {
        public int MusteriId { get; set; }
        public decimal Tutar { get; set; }
        public DateTime OdemeTarihi { get; set; }
    }

    public class OdemeGuncelleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public decimal Tutar { get; set; }
        public DateTime OdemeTarihi { get; set; }
    }

    public class OdemeListeleDto
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public decimal Tutar { get; set; }
        public DateTime OdemeTarihi { get; set; }
    }
}