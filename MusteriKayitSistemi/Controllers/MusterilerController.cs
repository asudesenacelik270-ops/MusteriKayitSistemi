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
    public class MusterilerController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public MusterilerController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MusteriListeleDto>>> GetMusteriler()
        {
            var liste = await _context.Musteriler
                .Select(m => new MusteriListeleDto
                {
                    Id = m.Id,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Email = m.Email
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MusteriListeleDto>> GetMusteri(int id)
        {
            var musteri = await _context.Musteriler
                .Where(m => m.Id == id)
                .Select(m => new MusteriListeleDto
                {
                    Id = m.Id,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Email = m.Email
                })
                .FirstOrDefaultAsync();

            if (musteri == null)
            {
                return NotFound(new { mesaj = "Müşteri bulunamadı." });
            }

            return Ok(musteri);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutMusteri(int id, [FromBody] MusteriGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli müşteri verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen müşteri Id eşleşmiyor." });
            }

            if (string.IsNullOrWhiteSpace(dto.Ad) || string.IsNullOrWhiteSpace(dto.Soyad))
            {
                return BadRequest(new { mesaj = "Müşteri adı ve soyadı boş bırakılamaz." });
            }

            var mevcutMusteri = await _context.Musteriler.FindAsync(id);
            if (mevcutMusteri == null)
            {
                return NotFound(new { mesaj = "Müşteri bulunamadı." });
            }

            mevcutMusteri.Ad = dto.Ad.Trim();
            mevcutMusteri.Soyad = dto.Soyad.Trim();
            mevcutMusteri.Email = dto.Email?.Trim();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var musteriVarMi = await _context.Musteriler.AnyAsync(m => m.Id == id);
                if (!musteriVarMi)
                {
                    return NotFound(new { mesaj = "Müşteri bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<MusteriListeleDto>> PostMusteri([FromBody] MusteriOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli müşteri verisi gönderilmelidir." });
            }

            if (string.IsNullOrWhiteSpace(dto.Ad) || string.IsNullOrWhiteSpace(dto.Soyad))
            {
                return BadRequest(new { mesaj = "Müşteri adı ve soyadı boş bırakılamaz." });
            }

            var yeniMusteri = new Musteri
            {
                Ad = dto.Ad.Trim(),
                Soyad = dto.Soyad.Trim(),
                Email = dto.Email?.Trim()
            };

            _context.Musteriler.Add(yeniMusteri);
            await _context.SaveChangesAsync();

            var sonuc = new MusteriListeleDto
            {
                Id = yeniMusteri.Id,
                Ad = yeniMusteri.Ad,
                Soyad = yeniMusteri.Soyad,
                Email = yeniMusteri.Email
            };

            return CreatedAtAction(nameof(GetMusteri), new { id = yeniMusteri.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMusteri(int id)
        {
            var musteri = await _context.Musteriler.FindAsync(id);
            if (musteri == null)
            {
                return NotFound(new { mesaj = "Müşteri bulunamadı." });
            }

            var biletVarMi = await _context.Biletler.AnyAsync(b => b.MusteriId == id);
            var odemeVarMi = await _context.Odemeler.AnyAsync(o => o.MusteriId == id);
            var rezervasyonVarMi = await _context.Rezervasyonlar.AnyAsync(r => r.MusteriId == id);
            if (biletVarMi || odemeVarMi || rezervasyonVarMi)
            {
                return BadRequest(new { mesaj = "Bu müşteriye ait bilet, ödeme veya rezervasyon olduğu için silinemez. Önce onları silin." });
            }

            _context.Musteriler.Remove(musteri);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}