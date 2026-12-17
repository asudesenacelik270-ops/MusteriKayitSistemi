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
    public class BiletlerController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public BiletlerController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BiletListeleDto>>> GetBiletler()
        {
            var liste = await _context.Biletler
                .Select(b => new BiletListeleDto
                {
                    Id = b.Id,
                    MusteriId = b.MusteriId,
                    SeansId = b.SeansId,
                    KoltukNo = b.KoltukNo,
                    Fiyat = b.Fiyat
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BiletListeleDto>> GetBilet(int id)
        {
            var bilet = await _context.Biletler
                .Where(b => b.Id == id)
                .Select(b => new BiletListeleDto
                {
                    Id = b.Id,
                    MusteriId = b.MusteriId,
                    SeansId = b.SeansId,
                    KoltukNo = b.KoltukNo,
                    Fiyat = b.Fiyat
                })
                .FirstOrDefaultAsync();

            if (bilet == null)
            {
                return NotFound(new { mesaj = "Bilet bulunamadı." });
            }

            return Ok(bilet);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBilet(int id, [FromBody] BiletGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli bilet verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen bilet Id eşleşmiyor." });
            }

            var musteriVarMi = await _context.Musteriler.AnyAsync(m => m.Id == dto.MusteriId);
            var seansVarMi = await _context.Seanslar.AnyAsync(s => s.Id == dto.SeansId);
            if (!musteriVarMi || !seansVarMi)
            {
                return BadRequest(new { mesaj = "Geçerli bir MusteriId ve SeansId girilmelidir." });
            }

            var mevcutBilet = await _context.Biletler.FindAsync(id);
            if (mevcutBilet == null)
            {
                return NotFound(new { mesaj = "Bilet bulunamadı." });
            }

            var koltukTemiz = dto.KoltukNo.Trim();
            if (await KoltukDoluMu(dto.SeansId, koltukTemiz, haricBiletId: id))
            {
                return BadRequest(new { mesaj = "Bu koltuk için bu seansta zaten bilet kesilmiş." });
            }

            mevcutBilet.MusteriId = dto.MusteriId;
            mevcutBilet.SeansId = dto.SeansId;
            mevcutBilet.KoltukNo = koltukTemiz;
            mevcutBilet.Fiyat = dto.Fiyat;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var biletVarMi = await _context.Biletler.AnyAsync(b => b.Id == id);
                if (!biletVarMi)
                {
                    return NotFound(new { mesaj = "Bilet bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<BiletListeleDto>> PostBilet([FromBody] BiletOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli bilet verisi gönderilmelidir." });
            }

            var musteriVarMi = await _context.Musteriler.AnyAsync(m => m.Id == dto.MusteriId);
            var seansVarMi = await _context.Seanslar.AnyAsync(s => s.Id == dto.SeansId);
            if (!musteriVarMi || !seansVarMi)
            {
                return BadRequest(new { mesaj = "Geçerli bir MusteriId ve SeansId girilmelidir." });
            }

            var koltukTemiz = dto.KoltukNo.Trim();
            if (await KoltukDoluMu(dto.SeansId, koltukTemiz))
            {
                return BadRequest(new { mesaj = "Bu koltuk için bu seansta zaten bilet kesilmiş." });
            }

            var yeniBilet = new Bilet
            {
                MusteriId = dto.MusteriId,
                SeansId = dto.SeansId,
                KoltukNo = koltukTemiz,
                Fiyat = dto.Fiyat
            };

            _context.Biletler.Add(yeniBilet);
            await _context.SaveChangesAsync();

            var sonuc = new BiletListeleDto
            {
                Id = yeniBilet.Id,
                MusteriId = yeniBilet.MusteriId,
                SeansId = yeniBilet.SeansId,
                KoltukNo = yeniBilet.KoltukNo,
                Fiyat = yeniBilet.Fiyat
            };

            return CreatedAtAction(nameof(GetBilet), new { id = yeniBilet.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBilet(int id)
        {
            var bilet = await _context.Biletler.FindAsync(id);
            if (bilet == null)
            {
                return NotFound(new { mesaj = "Bilet bulunamadı." });
            }

            _context.Biletler.Remove(bilet);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private Task<bool> KoltukDoluMu(int seansId, string koltukNo, int? haricBiletId = null)
        {
            var koltukKucuk = koltukNo.ToLower();
            return _context.Biletler.AnyAsync(b =>
                b.SeansId == seansId &&
                b.KoltukNo.ToLower() == koltukKucuk &&
                (haricBiletId == null || b.Id != haricBiletId));
        }
    }
}
//yorum satırı