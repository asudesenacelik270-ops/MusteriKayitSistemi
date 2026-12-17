using System;
using System.ComponentModel.DataAnnotations;

namespace MusteriKayitSistemi.DTOs
{
    public class KullaniciOlusturDto
    {
        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3 ile 50 karakter arasında olmalıdır.")]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girilmelidir.")]
        [StringLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre boş bırakılamaz.")]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Şifre 4 ile 100 karakter arasında olmalıdır.")]
        public string Sifre { get; set; } = string.Empty;
    }

    public class KullaniciGuncelleDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3 ile 50 karakter arasında olmalıdır.")]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta boş bırakılamaz.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girilmelidir.")]
        [StringLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
        public string Email { get; set; } = string.Empty;
    }

    public class KullaniciGirisDto
    {
        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz.")]
        public string KullaniciAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre boş bırakılamaz.")]
        public string Sifre { get; set; } = string.Empty;
    }

    public class SifreDegistirDto
    {
        [Required(ErrorMessage = "Eski şifre boş bırakılamaz.")]
        public string EskiSifre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifre boş bırakılamaz.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Yeni şifre 8 ile 100 karakter arasında olmalıdır.")]
        public string YeniSifre { get; set; } = string.Empty;
    }

    public class GirisSonucDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime GecerlilikBitis { get; set; }
        public KullaniciListeleDto Kullanici { get; set; } = new();
    }

    public class KullaniciListeleDto
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
