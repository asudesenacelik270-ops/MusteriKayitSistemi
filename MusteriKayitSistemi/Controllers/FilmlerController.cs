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
        public async Task<IActionResult> TumunuGetir()
        {
            var liste = await _context.Filmler
                .Select(f => new FilmListeleDto
                {
                    Id = f.Id,
                    FilmAdi = f.FilmAdi,
                    Yonetmen = f.Yonetmen,
                    YayinYili = f.YayinYili,
                    Tur = f.Tur,
                    SureDakika = f.SureDakika,
                    Puan = f.Puan,
                    Aciklama = f.Aciklama,
                    EklenmeTarihi = f.EklenmeTarihi
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> IdIleGetir(int id)
        {
            var film = await _context.Filmler
                .Where(f => f.Id == id)
                .Select(f => new FilmListeleDto
                {
                    Id = f.Id,
                    FilmAdi = f.FilmAdi,
                    Yonetmen = f.Yonetmen,
                    YayinYili = f.YayinYili,
                    Tur = f.Tur,
                    SureDakika = f.SureDakika,
                    Puan = f.Puan,
                    Aciklama = f.Aciklama,
                    EklenmeTarihi = f.EklenmeTarihi
                })
                .FirstOrDefaultAsync();

            if (film == null)
                return NotFound(new { mesaj = "Film bulunamadı." });

            return Ok(film);
        }

        [HttpPost]
        public async Task<IActionResult> Ekle([FromBody] FilmOlusturDto dto)
        {
            if (dto == null)
                return BadRequest(new { mesaj = "Geçerli film verisi gönderilmelidir." });

            if (string.IsNullOrWhiteSpace(dto.FilmAdi))
                return BadRequest(new { mesaj = "Film adı boş bırakılamaz." });

            var yeniFilm = new Film
            {
                FilmAdi = dto.FilmAdi.Trim(),
                Yonetmen = dto.Yonetmen?.Trim(),
                YayinYili = dto.YayinYili,
                Tur = dto.Tur?.Trim(),
                SureDakika = dto.SureDakika,
                Puan = dto.Puan,
                Aciklama = dto.Aciklama?.Trim()
            };

            await _context.Filmler.AddAsync(yeniFilm);
            int v = await _context.SaveChangesAsync();

            var sonuc = new FilmListeleDto
            {
                Id = yeniFilm.Id,
                FilmAdi = yeniFilm.FilmAdi,
                Yonetmen = yeniFilm.Yonetmen,
                YayinYili = yeniFilm.YayinYili,
                Tur = yeniFilm.Tur,
                SureDakika = yeniFilm.SureDakika,
                Puan = yeniFilm.Puan,
                Aciklama = yeniFilm.Aciklama,
                EklenmeTarihi = yeniFilm.EklenmeTarihi
            };

            return CreatedAtAction(nameof(IdIleGetir), new { id = yeniFilm.Id }, sonuc);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Guncelle(int id, [FromBody] FilmGuncelleDto dto)
        {
            if (dto == null)
                return BadRequest(new { mesaj = "Geçerli film verisi gönderilmelidir." });

            if (id != dto.Id)
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen film Id eşleşmiyor." });

            if (string.IsNullOrWhiteSpace(dto.FilmAdi))
                return BadRequest(new { mesaj = "Film adı boş bırakılamaz." });

            var film = await _context.Filmler.FirstOrDefaultAsync(f => f.Id == id);
            if (film == null)
                return NotFound(new { mesaj = "Film bulunamadı." });

            film.FilmAdi = dto.FilmAdi.Trim();
            film.Yonetmen = dto.Yonetmen?.Trim();
            film.YayinYili = dto.YayinYili;
            film.Tur = dto.Tur?.Trim();
            film.SureDakika = dto.SureDakika;
            film.Puan = dto.Puan;
            film.Aciklama = dto.Aciklama?.Trim();

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            var film = await _context.Filmler.FindAsync(id);
            if (film == null)
                return NotFound(new { mesaj = "Film bulunamadı." });

            _context.Filmler.Remove(film);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Film silindi." });
        }
    }
}