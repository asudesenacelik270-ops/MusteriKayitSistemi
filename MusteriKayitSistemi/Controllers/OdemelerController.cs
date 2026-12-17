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
    public class OdemelerController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public OdemelerController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OdemeListeleDto>>> GetOdemeler()
        {
            var liste = await _context.Odemeler
                .Select(o => new OdemeListeleDto
                {
                    Id = o.Id,
                    MusteriId = o.MusteriId,
                    Tutar = o.Tutar,
                    OdemeTarihi = o.OdemeTarihi
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OdemeListeleDto>> GetOdeme(int id)
        {
            var odeme = await _context.Odemeler
                .Where(o => o.Id == id)
                .Select(o => new OdemeListeleDto
                {
                    Id = o.Id,
                    MusteriId = o.MusteriId,
                    Tutar = o.Tutar,
                    OdemeTarihi = o.OdemeTarihi
                })
                .FirstOrDefaultAsync();

            if (odeme == null)
            {
                return NotFound(new { mesaj = "Ödeme bulunamadı." });
            }

            return Ok(odeme);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutOdeme(int id, [FromBody] OdemeGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli ödeme verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen ödeme Id eşleşmiyor." });
            }

            var musteriVarMi = await _context.Musteriler.AnyAsync(m => m.Id == dto.MusteriId);
            if (!musteriVarMi)
            {
                return BadRequest(new { mesaj = "Geçerli bir MusteriId girilmelidir." });
            }

            var mevcutOdeme = await _context.Odemeler.FindAsync(id);
            if (mevcutOdeme == null)
            {
                return NotFound(new { mesaj = "Ödeme bulunamadı." });
            }

            mevcutOdeme.MusteriId = dto.MusteriId;
            mevcutOdeme.Tutar = dto.Tutar;
            mevcutOdeme.OdemeTarihi = dto.OdemeTarihi!.Value;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var odemeVarMi = await _context.Odemeler.AnyAsync(o => o.Id == id);
                if (!odemeVarMi)
                {
                    return NotFound(new { mesaj = "Ödeme bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<OdemeListeleDto>> PostOdeme([FromBody] OdemeOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli ödeme verisi gönderilmelidir." });
            }

            var musteriVarMi = await _context.Musteriler.AnyAsync(m => m.Id == dto.MusteriId);
            if (!musteriVarMi)
            {
                return BadRequest(new { mesaj = "Geçerli bir MusteriId girilmelidir." });
            }

            var yeniOdeme = new Odeme
            {
                MusteriId = dto.MusteriId,
                Tutar = dto.Tutar,
                OdemeTarihi = dto.OdemeTarihi!.Value
            };

            _context.Odemeler.Add(yeniOdeme);
            await _context.SaveChangesAsync();

            var sonuc = new OdemeListeleDto
            {
                Id = yeniOdeme.Id,
                MusteriId = yeniOdeme.MusteriId,
                Tutar = yeniOdeme.Tutar,
                OdemeTarihi = yeniOdeme.OdemeTarihi
            };

            return CreatedAtAction(nameof(GetOdeme), new { id = yeniOdeme.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOdeme(int id)
        {
            var odeme = await _context.Odemeler.FindAsync(id);
            if (odeme == null)
            {
                return NotFound(new { mesaj = "Ödeme bulunamadı." });
            }

            _context.Odemeler.Remove(odeme);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}