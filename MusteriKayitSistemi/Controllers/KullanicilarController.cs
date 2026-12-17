using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using MusteriKayitSistemi.DTOs;
using MusteriKayitSistemi.Guvenlik;
using MusteriKayitSistemi.Models;
using MusteriKayitSistemi.Veri;

namespace MusteriKayitSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Kullanıcı listesi dahil tüm işlemler giriş gerektirir; sadece "giris" açık
    public class KullanicilarController : ControllerBase
    {
        private readonly VeritabaniContext _context;
        private readonly TokenServisi _tokenServisi;

        // Şifreleri tek yönlü hash'ler (PBKDF2 + rastgele salt). Hash'ten şifre geri elde edilemez.
        private static readonly PasswordHasher<Kullanici> SifreHasher = new();

        public KullanicilarController(VeritabaniContext context, TokenServisi tokenServisi)
        {
            _context = context;
            _tokenServisi = tokenServisi;
        }

        [HttpPost("giris")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(GirisSonucDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<GirisSonucDto>> Giris([FromBody] KullaniciGirisDto dto)
        {
            var adKucuk = dto.KullaniciAdi.Trim().ToLower();
            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(k => k.KullaniciAdi.ToLower() == adKucuk);

            var hataMesaji = new { mesaj = "Kullanıcı adı veya şifre hatalı." };
            if (kullanici == null)
            {
                return Unauthorized(hataMesaji);
            }

            var sonuc = SifreDogrula(kullanici, dto.Sifre);
            if (sonuc == PasswordVerificationResult.Failed)
            {
                return Unauthorized(hataMesaji);
            }

            // Eski (düz metin) şifre ya da eski hash formatıysa, girişte güvenli hash'e çevir
            if (sonuc == PasswordVerificationResult.SuccessRehashNeeded)
            {
                kullanici.Sifre = SifreHasher.HashPassword(kullanici, dto.Sifre);
                await _context.SaveChangesAsync();
            }

            var (token, bitis) = _tokenServisi.TokenOlustur(kullanici);

            return Ok(new GirisSonucDto
            {
                Token = token,
                GecerlilikBitis = bitis,
                Kullanici = new KullaniciListeleDto
                {
                    Id = kullanici.Id,
                    KullaniciAdi = kullanici.KullaniciAdi,
                    Email = kullanici.Email
                }
            });
        }

        /// <summary>Giriş yapmış kullanıcının kendi şifresini değiştirir. Eski şifre doğru girilmelidir.</summary>
        [HttpPost("sifre-degistir")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> SifreDegistir([FromBody] SifreDegistirDto dto)
        {
            // Hangi kullanıcı olduğu token'dan alınır; başkasının şifresi değiştirilemez
            var kullaniciIdMetni = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            if (!int.TryParse(kullaniciIdMetni, out var kullaniciId))
            {
                return Unauthorized(new { mesaj = "Token geçersiz." });
            }

            var kullanici = await _context.Kullanicilar.FindAsync(kullaniciId);
            if (kullanici == null)
            {
                return Unauthorized(new { mesaj = "Kullanıcı bulunamadı. Tekrar giriş yapın." });
            }

            if (SifreDogrula(kullanici, dto.EskiSifre) == PasswordVerificationResult.Failed)
            {
                return BadRequest(new { mesaj = "Eski şifre hatalı." });
            }

            if (dto.EskiSifre == dto.YeniSifre)
            {
                return BadRequest(new { mesaj = "Yeni şifre eski şifreyle aynı olamaz." });
            }

            kullanici.Sifre = SifreHasher.HashPassword(kullanici, dto.YeniSifre);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static PasswordVerificationResult SifreDogrula(Kullanici kullanici, string girilenSifre)
        {
            if (HashMi(kullanici.Sifre))
            {
                return SifreHasher.VerifyHashedPassword(kullanici, kullanici.Sifre, girilenSifre);
            }

            // Kayıtlı değer hash değil: hashleme eklenmeden önce düz metin kaydedilmiş eski bir şifre
            return string.Equals(kullanici.Sifre, girilenSifre, StringComparison.Ordinal)
                ? PasswordVerificationResult.SuccessRehashNeeded
                : PasswordVerificationResult.Failed;
        }

        // PasswordHasher çıktısını biçiminden tanır: base64, ilk bayt sürüm (0x00 = v2, 0x01 = v3)
        private static bool HashMi(string kayitliDeger)
        {
            if (string.IsNullOrEmpty(kayitliDeger) || kayitliDeger.Length < 60)
            {
                return false;
            }

            try
            {
                var baytlar = Convert.FromBase64String(kayitliDeger);
                return (baytlar[0] == 0x01 && baytlar.Length >= 61) || (baytlar[0] == 0x00 && baytlar.Length == 49);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<KullaniciListeleDto>>> GetKullanicilar()
        {
            var liste = await _context.Kullanicilar
                .Select(k => new KullaniciListeleDto
                {
                    Id = k.Id,
                    KullaniciAdi = k.KullaniciAdi,
                    Email = k.Email
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<KullaniciListeleDto>> GetKullanici(int id)
        {
            var kullanici = await _context.Kullanicilar
                .Where(k => k.Id == id)
                .Select(k => new KullaniciListeleDto
                {
                    Id = k.Id,
                    KullaniciAdi = k.KullaniciAdi,
                    Email = k.Email
                })
                .FirstOrDefaultAsync();

            if (kullanici == null)
            {
                return NotFound(new { mesaj = "Kullanıcı bulunamadı." });
            }

            return Ok(kullanici);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutKullanici(int id, [FromBody] KullaniciGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli kullanıcı verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen kullanıcı Id eşleşmiyor." });
            }

            if (string.IsNullOrWhiteSpace(dto.KullaniciAdi) || string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest(new { mesaj = "Kullanıcı adı ve e-posta boş bırakılamaz." });
            }

            var mevcutKullanici = await _context.Kullanicilar.FindAsync(id);
            if (mevcutKullanici == null)
            {
                return NotFound(new { mesaj = "Kullanıcı bulunamadı." });
            }

            if (await KullaniciAdiAlinmisMi(dto.KullaniciAdi.Trim(), haricId: id))
            {
                return BadRequest(new { mesaj = "Bu kullanıcı adı zaten kullanılıyor." });
            }

            mevcutKullanici.KullaniciAdi = dto.KullaniciAdi.Trim();
            mevcutKullanici.Email = dto.Email.Trim();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var kullaniciVarMi = await _context.Kullanicilar.AnyAsync(k => k.Id == id);
                if (!kullaniciVarMi)
                {
                    return NotFound(new { mesaj = "Kullanıcı bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<KullaniciListeleDto>> PostKullanici([FromBody] KullaniciOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli kullanıcı verisi gönderilmelidir." });
            }

            if (string.IsNullOrWhiteSpace(dto.KullaniciAdi) || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Sifre))
            {
                return BadRequest(new { mesaj = "Kullanıcı adı, e-posta ve şifre zorunludur." });
            }

            if (await KullaniciAdiAlinmisMi(dto.KullaniciAdi.Trim()))
            {
                return BadRequest(new { mesaj = "Bu kullanıcı adı zaten kullanılıyor." });
            }

            var yeniKullanici = new Kullanici
            {
                KullaniciAdi = dto.KullaniciAdi.Trim(),
                Email = dto.Email.Trim()
            };
            yeniKullanici.Sifre = SifreHasher.HashPassword(yeniKullanici, dto.Sifre);

            _context.Kullanicilar.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            var sonuc = new KullaniciListeleDto
            {
                Id = yeniKullanici.Id,
                KullaniciAdi = yeniKullanici.KullaniciAdi,
                Email = yeniKullanici.Email
            };

            return CreatedAtAction(nameof(GetKullanici), new { id = yeniKullanici.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKullanici(int id)
        {
            var kullanici = await _context.Kullanicilar.FindAsync(id);
            if (kullanici == null)
            {
                return NotFound(new { mesaj = "Kullanıcı bulunamadı." });
            }

            _context.Kullanicilar.Remove(kullanici);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private Task<bool> KullaniciAdiAlinmisMi(string kullaniciAdi, int? haricId = null)
        {
            var adKucuk = kullaniciAdi.ToLower();
            return _context.Kullanicilar.AnyAsync(k =>
                k.KullaniciAdi.ToLower() == adKucuk &&
                (haricId == null || k.Id != haricId));
        }
    }
}