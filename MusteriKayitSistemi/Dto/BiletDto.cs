namespace MusteriKayitSistemi.DTOs
{
    public class BiletOlusturDto
    {
        public int? MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public string? IzleyiciAdi { get; set; }
        public string? Telefon { get; set; }
    }

    public class BiletGuncelleDto
    {
        public int Id { get; set; }
        public int? MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public string? IzleyiciAdi { get; set; }
        public string? Telefon { get; set; }
    }

    public class BiletListeleDto
    {
        public int Id { get; set; }
        public int? MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public string IzleyiciAdi { get; set; } = string.Empty;
        public string? Telefon { get; set; }
        public string Durum { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }
    }
}