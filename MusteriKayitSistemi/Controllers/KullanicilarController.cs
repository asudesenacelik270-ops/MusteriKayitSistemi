using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusteriKayitSistemi.DTOs;
using MusteriKayitSistemi.Models;
using MusteriKayitSistemi.Veri;

namespace MusteriKayitSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KullanicilarController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public KullanicilarController(VeritabaniContext context)
        {
            _context = context;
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

            var yeniKullanici = new Kullanici
            {
                KullaniciAdi = dto.KullaniciAdi.Trim(),
                Email = dto.Email.Trim(),
                Sifre = dto.Sifre
            };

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
    }
}