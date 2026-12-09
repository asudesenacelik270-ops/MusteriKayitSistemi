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
    public class KampanyalarController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public KampanyalarController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<KampanyaListeleDto>>> GetKampanyalar()
        {
            var liste = await _context.Kampanyalar
                .Select(k => new KampanyaListeleDto
                {
                    Id = k.Id,
                    KampanyaAdi = k.KampanyaAdi,
                    IndirimOrani = k.IndirimOrani,
                    AktifMi = k.AktifMi
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<KampanyaListeleDto>> GetKampanya(int id)
        {
            var kampanya = await _context.Kampanyalar
                .Where(k => k.Id == id)
                .Select(k => new KampanyaListeleDto
                {
                    Id = k.Id,
                    KampanyaAdi = k.KampanyaAdi,
                    IndirimOrani = k.IndirimOrani,
                    AktifMi = k.AktifMi
                })
                .FirstOrDefaultAsync();

            if (kampanya == null)
            {
                return NotFound(new { mesaj = "Kampanya bulunamadı." });
            }

            return Ok(kampanya);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutKampanya(int id, [FromBody] KampanyaGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli kampanya verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen kampanya Id eşleşmiyor." });
            }

            if (string.IsNullOrWhiteSpace(dto.KampanyaAdi))
            {
                return BadRequest(new { mesaj = "Kampanya adı boş bırakılamaz." });
            }

            var mevcutKampanya = await _context.Kampanyalar.FindAsync(id);
            if (mevcutKampanya == null)
            {
                return NotFound(new { mesaj = "Kampanya bulunamadı." });
            }

            mevcutKampanya.KampanyaAdi = dto.KampanyaAdi.Trim();
            mevcutKampanya.IndirimOrani = dto.IndirimOrani;
            mevcutKampanya.AktifMi = dto.AktifMi;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var kampanyaVarMi = await _context.Kampanyalar.AnyAsync(k => k.Id == id);
                if (!kampanyaVarMi)
                {
                    return NotFound(new { mesaj = "Kampanya bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<KampanyaListeleDto>> PostKampanya([FromBody] KampanyaOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli kampanya verisi gönderilmelidir." });
            }

            if (string.IsNullOrWhiteSpace(dto.KampanyaAdi))
            {
                return BadRequest(new { mesaj = "Kampanya adı boş bırakılamaz." });
            }

            var yeniKampanya = new Kampanya
            {
                KampanyaAdi = dto.KampanyaAdi.Trim(),
                IndirimOrani = dto.IndirimOrani,
                AktifMi = dto.AktifMi
            };

            _context.Kampanyalar.Add(yeniKampanya);
            await _context.SaveChangesAsync();

            var sonuc = new KampanyaListeleDto
            {
                Id = yeniKampanya.Id,
                KampanyaAdi = yeniKampanya.KampanyaAdi,
                IndirimOrani = yeniKampanya.IndirimOrani,
                AktifMi = yeniKampanya.AktifMi
            };

            return CreatedAtAction(nameof(GetKampanya), new { id = yeniKampanya.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKampanya(int id)
        {
            var kampanya = await _context.Kampanyalar.FindAsync(id);
            if (kampanya == null)
            {
                return NotFound(new { mesaj = "Kampanya bulunamadı." });
            }

            _context.Kampanyalar.Remove(kampanya);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}