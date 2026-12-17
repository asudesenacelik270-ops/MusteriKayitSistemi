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
    public class SalonlarController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public SalonlarController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalonListeleDto>>> GetSalonlar()
        {
            var liste = await _context.Salonlar
                .Select(s => new SalonListeleDto
                {
                    Id = s.Id,
                    SalonAdi = s.SalonAdi,
                    Kapasite = s.Kapasite,
                    Ozellik = s.Ozellik
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SalonListeleDto>> GetSalon(int id)
        {
            var salon = await _context.Salonlar
                .Where(s => s.Id == id)
                .Select(s => new SalonListeleDto
                {
                    Id = s.Id,
                    SalonAdi = s.SalonAdi,
                    Kapasite = s.Kapasite,
                    Ozellik = s.Ozellik
                })
                .FirstOrDefaultAsync();

            if (salon == null)
            {
                return NotFound(new { mesaj = "Salon bulunamadı." });
            }

            return Ok(salon);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutSalon(int id, [FromBody] SalonGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli salon verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen salon Id eşleşmiyor." });
            }

            if (string.IsNullOrWhiteSpace(dto.SalonAdi))
            {
                return BadRequest(new { mesaj = "Salon adı boş bırakılamaz." });
            }

            if (dto.Kapasite <= 0)
            {
                return BadRequest(new { mesaj = "Salon kapasitesi sıfırdan büyük olmalıdır." });
            }

            var mevcutSalon = await _context.Salonlar.FindAsync(id);
            if (mevcutSalon == null)
            {
                return NotFound(new { mesaj = "Salon bulunamadı." });
            }

            mevcutSalon.SalonAdi = dto.SalonAdi.Trim();
            mevcutSalon.Kapasite = dto.Kapasite;
            mevcutSalon.Ozellik = dto.Ozellik?.Trim();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var salonVarMi = await _context.Salonlar.AnyAsync(s => s.Id == id);
                if (!salonVarMi)
                {
                    return NotFound(new { mesaj = "Salon bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<SalonListeleDto>> PostSalon([FromBody] SalonOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli salon verisi gönderilmelidir." });
            }

            if (string.IsNullOrWhiteSpace(dto.SalonAdi))
            {
                return BadRequest(new { mesaj = "Salon adı boş bırakılamaz." });
            }

            if (dto.Kapasite <= 0)
            {
                return BadRequest(new { mesaj = "Salon kapasitesi sıfırdan büyük olmalıdır." });
            }

            var yeniSalon = new Salon
            {
                SalonAdi = dto.SalonAdi.Trim(),
                Kapasite = dto.Kapasite,
                Ozellik = dto.Ozellik?.Trim()
            };

            _context.Salonlar.Add(yeniSalon);
            await _context.SaveChangesAsync();

            var sonuc = new SalonListeleDto
            {
                Id = yeniSalon.Id,
                SalonAdi = yeniSalon.SalonAdi,
                Kapasite = yeniSalon.Kapasite,
                Ozellik = yeniSalon.Ozellik
            };

            return CreatedAtAction(nameof(GetSalon), new { id = yeniSalon.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSalon(int id)
        {
            var salon = await _context.Salonlar.FindAsync(id);
            if (salon == null)
            {
                return NotFound(new { mesaj = "Salon bulunamadı." });
            }

            if (await _context.Seanslar.AnyAsync(s => s.SalonId == id))
            {
                return BadRequest(new { mesaj = "Bu salona ait seans olduğu için silinemez. Önce seansları silin." });
            }

            _context.Salonlar.Remove(salon);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}