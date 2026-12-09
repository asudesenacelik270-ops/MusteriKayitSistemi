namespace MusteriKayitSistemi.DTOs
{
    public class KullaniciOlusturDto
    {
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        public string Rol { get; set; } = "Personel";
        public bool AktifMi { get; set; } = true;
    }

    public class KullaniciGuncelleDto
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string? Sifre { get; set; }
        public string Rol { get; set; } = "Personel";
        public bool AktifMi { get; set; }
    }

    public class KullaniciListeleDto
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public bool AktifMi { get; set; }
    }
}