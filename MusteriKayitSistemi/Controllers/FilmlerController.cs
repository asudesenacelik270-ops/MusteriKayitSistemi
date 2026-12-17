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
    public class FilmlerController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public FilmlerController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FilmListeleDto>>> GetFilmler()
        {
            var liste = await _context.Filmler
                .Select(f => new FilmListeleDto
                {
                    Id = f.Id,
                    Ad = f.Ad,
                    Tur = f.Tur,
                    SureDakika = f.SureDakika
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FilmListeleDto>> GetFilm(int id)
        {
            var film = await _context.Filmler
                .Where(f => f.Id == id)
                .Select(f => new FilmListeleDto
                {
                    Id = f.Id,
                    Ad = f.Ad,
                    Tur = f.Tur,
                    SureDakika = f.SureDakika
                })
                .FirstOrDefaultAsync();

            if (film == null)
            {
                return NotFound(new { mesaj = "Film bulunamadı." });
            }

            return Ok(film);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFilm(int id, [FromBody] FilmGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli film verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen film Id eşleşmiyor." });
            }

            if (string.IsNullOrWhiteSpace(dto.Ad))
            {
                return BadRequest(new { mesaj = "Film adı boş bırakılamaz." });
            }

            var mevcutFilm = await _context.Filmler.FindAsync(id);
            if (mevcutFilm == null)
            {
                return NotFound(new { mesaj = "Film bulunamadı." });
            }

            mevcutFilm.Ad = dto.Ad.Trim();
            mevcutFilm.Tur = dto.Tur?.Trim();
            mevcutFilm.SureDakika = dto.SureDakika;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var filmVarMi = await _context.Filmler.AnyAsync(f => f.Id == id);
                if (!filmVarMi)
                {
                    return NotFound(new { mesaj = "Film bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<FilmListeleDto>> PostFilm([FromBody] FilmOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli film verisi gönderilmelidir." });
            }

            if (string.IsNullOrWhiteSpace(dto.Ad))
            {
                return BadRequest(new { mesaj = "Film adı boş bırakılamaz." });
            }

            var yeniFilm = new Film
            {
                Ad = dto.Ad.Trim(),
                Tur = dto.Tur?.Trim(),
                SureDakika = dto.SureDakika
            };

            _context.Filmler.Add(yeniFilm);
            await _context.SaveChangesAsync();

            var sonuc = new FilmListeleDto
            {
                Id = yeniFilm.Id,
                Ad = yeniFilm.Ad,
                Tur = yeniFilm.Tur,
                SureDakika = yeniFilm.SureDakika
            };

            return CreatedAtAction(nameof(GetFilm), new { id = yeniFilm.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFilm(int id)
        {
            var film = await _context.Filmler.FindAsync(id);
            if (film == null)
            {
                return NotFound(new { mesaj = "Film bulunamadı." });
            }

            if (await _context.Seanslar.AnyAsync(s => s.FilmId == id))
            {
                return BadRequest(new { mesaj = "Bu filme ait seans olduğu için silinemez. Önce seansları silin." });
            }

            _context.Filmler.Remove(film);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}