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
        public async Task<IActionResult> TumunuGetir()
        {
            var liste = await _context.Seanslar
                .Include(s => s.Film)
                .Select(s => new SeansListeleDto
                {
                    Id = s.Id,
                    FilmId = s.FilmId,
                    FilmAdi = s.Film != null ? s.Film.FilmAdi : "",
                    SalonAdi = s.SalonAdi,
                    TarihSaat = s.TarihSaat,
                    BiletFiyati = s.BiletFiyati
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> IdIleGetir(int id)
        {
            var seans = await _context.Seanslar
                .Include(s => s.Film)
                .Where(s => s.Id == id)
                .Select(s => new SeansListeleDto
                {
                    Id = s.Id,
                    FilmId = s.FilmId,
                    FilmAdi = s.Film != null ? s.Film.FilmAdi : "",
                    SalonAdi = s.SalonAdi,
                    TarihSaat = s.TarihSaat,
                    BiletFiyati = s.BiletFiyati
                })
                .FirstOrDefaultAsync();

            if (seans == null)
                return NotFound(new { mesaj = "Seans bulunamadı." });

            return Ok(seans);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Guncelle(int id, [FromBody] Seans seans)
        {
            if (seans == null)
                return BadRequest(new { mesaj = "Geçerli seans verisi gönderilmelidir." });

            if (id != seans.Id)
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen seans Id eşleşmiyor." });

            var filmVarMi = await _context.Filmler.AnyAsync(f => f.Id == seans.FilmId);
            if (!filmVarMi)
                return BadRequest(new { mesaj = "Geçerli bir FilmId girilmelidir." });

            _context.Entry(seans).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var seansVarMi = await _context.Seanslar.AnyAsync(s => s.Id == id);
                if (!seansVarMi)
                    return NotFound(new { mesaj = "Seans bulunamadı." });

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle([FromBody] SeansOlusturDto dto)
        {
            if (dto == null)
                return BadRequest(new { mesaj = "Geçerli seans verisi gönderilmelidir." });

            if (string.IsNullOrWhiteSpace(dto.SalonAdi))
                return BadRequest(new { mesaj = "Salon adı boş bırakılamaz." });

            var filmVarMi = await _context.Filmler.AnyAsync(f => f.Id == dto.FilmId);
            if (!filmVarMi)
                return BadRequest(new { mesaj = "Geçerli bir FilmId girilmelidir." });

            var yeniSeans = new Seans
            {
                FilmId = dto.FilmId,
                SalonAdi = dto.SalonAdi.Trim(),
                TarihSaat = dto.TarihSaat,
                BiletFiyati = dto.BiletFiyati
            };

            await _context.Seanslar.AddAsync(yeniSeans);
            await _context.SaveChangesAsync();

            var filmAdi = await _context.Filmler
                .Where(f => f.Id == yeniSeans.FilmId)
                .Select(f => f.FilmAdi)
                .FirstOrDefaultAsync() ?? "";

            var sonuc = new SeansListeleDto
            {
                Id = yeniSeans.Id,
                FilmId = yeniSeans.FilmId,
                FilmAdi = filmAdi,
                SalonAdi = yeniSeans.SalonAdi,
                TarihSaat = yeniSeans.TarihSaat,
                BiletFiyati = yeniSeans.BiletFiyati
            };

            return Ok(sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            var seans = await _context.Seanslar.FindAsync(id);
            if (seans == null)
                return NotFound(new { mesaj = "Seans bulunamadı." });

            _context.Seanslar.Remove(seans);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Seans silindi." });
        }
    }
}