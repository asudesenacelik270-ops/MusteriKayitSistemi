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
    public class SeanslarController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public SeanslarController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SeansListeleDto>>> GetSeanslar()
        {
            var liste = await _context.Seanslar
                .Select(s => new SeansListeleDto
                {
                    Id = s.Id,
                    FilmId = s.FilmId,
                    SalonId = s.SalonId,
                    TarihSaat = s.TarihSaat,
                    Ucret = s.Ucret
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SeansListeleDto>> GetSeans(int id)
        {
            var seans = await _context.Seanslar
                .Where(s => s.Id == id)
                .Select(s => new SeansListeleDto
                {
                    Id = s.Id,
                    FilmId = s.FilmId,
                    SalonId = s.SalonId,
                    TarihSaat = s.TarihSaat,
                    Ucret = s.Ucret
                })
                .FirstOrDefaultAsync();

            if (seans == null)
            {
                return NotFound(new { mesaj = "Seans bulunamadı." });
            }

            return Ok(seans);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutSeans(int id, [FromBody] SeansGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli seans verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen seans Id eşleşmiyor." });
            }

            var filmVarMi = await _context.Filmler.AnyAsync(f => f.Id == dto.FilmId);
            var salonVarMi = await _context.Salonlar.AnyAsync(s => s.Id == dto.SalonId);
            if (!filmVarMi || !salonVarMi)
            {
                return BadRequest(new { mesaj = "Geçerli bir FilmId ve SalonId girilmelidir." });
            }

            var mevcutSeans = await _context.Seanslar.FindAsync(id);
            if (mevcutSeans == null)
            {
                return NotFound(new { mesaj = "Seans bulunamadı." });
            }

            mevcutSeans.FilmId = dto.FilmId;
            mevcutSeans.SalonId = dto.SalonId;
            mevcutSeans.TarihSaat = dto.TarihSaat!.Value;
            mevcutSeans.Ucret = dto.Ucret;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var seansVarMi = await _context.Seanslar.AnyAsync(s => s.Id == id);
                if (!seansVarMi)
                {
                    return NotFound(new { mesaj = "Seans bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<SeansListeleDto>> PostSeans([FromBody] SeansOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli seans verisi gönderilmelidir." });
            }

            var filmVarMi = await _context.Filmler.AnyAsync(f => f.Id == dto.FilmId);
            var salonVarMi = await _context.Salonlar.AnyAsync(s => s.Id == dto.SalonId);
            if (!filmVarMi || !salonVarMi)
            {
                return BadRequest(new { mesaj = "Geçerli bir FilmId ve SalonId girilmelidir." });
            }

            var yeniSeans = new Seans
            {
                FilmId = dto.FilmId,
                SalonId = dto.SalonId,
                TarihSaat = dto.TarihSaat!.Value,
                Ucret = dto.Ucret
            };

            _context.Seanslar.Add(yeniSeans);
            await _context.SaveChangesAsync();

            var sonuc = new SeansListeleDto
            {
                Id = yeniSeans.Id,
                FilmId = yeniSeans.FilmId,
                SalonId = yeniSeans.SalonId,
                TarihSaat = yeniSeans.TarihSaat,
                Ucret = yeniSeans.Ucret
            };

            return CreatedAtAction(nameof(GetSeans), new { id = yeniSeans.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSeans(int id)
        {
            var seans = await _context.Seanslar.FindAsync(id);
            if (seans == null)
            {
                return NotFound(new { mesaj = "Seans bulunamadı." });
            }

            var biletVarMi = await _context.Biletler.AnyAsync(b => b.SeansId == id);
            var rezervasyonVarMi = await _context.Rezervasyonlar.AnyAsync(r => r.SeansId == id);
            if (biletVarMi || rezervasyonVarMi)
            {
                return BadRequest(new { mesaj = "Bu seansa ait bilet veya rezervasyon olduğu için silinemez. Önce onları silin." });
            }

            _context.Seanslar.Remove(seans);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}