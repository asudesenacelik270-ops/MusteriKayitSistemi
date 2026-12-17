using System;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using MusteriKayitSistemi.Models;

namespace MusteriKayitSistemi.Guvenlik
{
    public class JwtAyarlari
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = "MusteriKayitSistemi";
        public string Audience { get; set; } = "MusteriKayitSistemi";
        public int SureDakika { get; set; } = 120;

        public SymmetricSecurityKey ImzaAnahtari() => new(Encoding.UTF8.GetBytes(Key));

        public static JwtAyarlari Oku(IConfiguration configuration)
        {
            var ayarlar = configuration.GetSection("Jwt").Get<JwtAyarlari>() ?? new JwtAyarlari();
            if (string.IsNullOrWhiteSpace(ayarlar.Key) || ayarlar.Key.Length < 32)
            {
                throw new InvalidOperationException(
                    "Jwt:Key ayari bulunamadi ya da 32 karakterden kisa. appsettings.Local.json dosyasina ekleyin.");
            }

            return ayarlar;
        }
    }

    public class TokenServisi
    {
        private readonly JwtAyarlari _ayarlar;

        public TokenServisi(JwtAyarlari ayarlar)
        {
            _ayarlar = ayarlar;
        }

        public (string Token, DateTime GecerlilikBitis) TokenOlustur(Kullanici kullanici)
        {
            var bitis = DateTime.UtcNow.AddMinutes(_ayarlar.SureDakika);

            var tanim = new SecurityTokenDescriptor
            {
                Issuer = _ayarlar.Issuer,
                Audience = _ayarlar.Audience,
                Expires = bitis,
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, kullanici.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.UniqueName, kullanici.KullaniciAdi),
                    new Claim(JwtRegisteredClaimNames.Email, kullanici.Email)
                }),
                SigningCredentials = new SigningCredentials(_ayarlar.ImzaAnahtari(), SecurityAlgorithms.HmacSha256)
            };

            return (new JsonWebTokenHandler().CreateToken(tanim), bitis);
        }
    }
}
