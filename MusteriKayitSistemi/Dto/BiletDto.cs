namespace MusteriKayitSistemi.DTOs
{
    public class BiletOlusturDto
    {
        public int? MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
    }

    public class BiletGuncelleDto
    {
        public int Id { get; set; }
        public int? MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
    }

    public class BiletListeleDto
    {
        public int Id { get; set; }
        public int? MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
    }
}