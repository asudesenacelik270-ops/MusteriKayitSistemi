namespace MusteriKayitSistemi.Models
{
    public class Bilet
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public int SeansId { get; set; }
        public string KoltukNo { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }

        public Musteri? Musteri { get; set; }
        public Seans? Seans { get; set; }
    }
}