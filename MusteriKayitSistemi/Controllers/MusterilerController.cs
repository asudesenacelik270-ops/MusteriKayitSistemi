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
        public async Task<IActionResult> TumunuGetir()
        {
            var liste = await _context.Musteriler
                .Select(m => new MusteriListeleDto
                {
                    Id = m.Id,
                    SirketAdi = m.SirketAdi,
                    YetkiliAdi = m.YetkiliAdi,
                    Eposta = m.Eposta,
                    Durum = m.Durum,
                    Hakkinda = m.Hakkinda
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> IdIleGetir(int id)
        {
            var musteri = await _context.Musteriler
                .Where(m => m.Id == id)
                .Select(m => new MusteriListeleDto
                {
                    Id = m.Id,
                    SirketAdi = m.SirketAdi,
                    YetkiliAdi = m.YetkiliAdi,
                    Eposta = m.Eposta,
                    Durum = m.Durum,
                    Hakkinda = m.Hakkinda
                })
                .FirstOrDefaultAsync();

            if (musteri == null)
                return NotFound(new { mesaj = "Müşteri bulunamadı." });

            return Ok(musteri);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Guncelle(int id, [FromBody] MusteriGuncelleDto dto)
        {
            if (dto == null)
                return BadRequest(new { mesaj = "Geçerli müşteri verisi gönderilmelidir." });

            if (id != dto.Id)
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen müşteri Id eşleşmiyor." });

            if (string.IsNullOrWhiteSpace(dto.SirketAdi) && string.IsNullOrWhiteSpace(dto.YetkiliAdi))
                return BadRequest(new { mesaj = "Şirket adı veya yetkili adı alanlarından en az biri dolu olmalıdır." });

            var mevcutMusteri = await _context.Musteriler.FindAsync(id);
            if (mevcutMusteri == null)
                return NotFound(new { mesaj = "Müşteri bulunamadı." });

            mevcutMusteri.SirketAdi = dto.SirketAdi?.Trim();
            mevcutMusteri.YetkiliAdi = dto.YetkiliAdi?.Trim();
            mevcutMusteri.Eposta = dto.Eposta?.Trim();
            mevcutMusteri.Durum = dto.Durum?.Trim();
            mevcutMusteri.Hakkinda = dto.Hakkinda?.Trim();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var musteriVarMi = await _context.Musteriler.AnyAsync(m => m.Id == id);
                if (!musteriVarMi)
                    return NotFound(new { mesaj = "Müşteri bulunamadı." });

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle([FromBody] MusteriOlusturDto dto)
        {
            if (dto == null)
                return BadRequest(new { mesaj = "Geçerli müşteri verisi gönderilmelidir." });

            if (string.IsNullOrWhiteSpace(dto.SirketAdi) && string.IsNullOrWhiteSpace(dto.YetkiliAdi))
                return BadRequest(new { mesaj = "Şirket adı veya yetkili adı alanlarından en az biri dolu olmalıdır." });

            var yeniMusteri = new Musteri
            {
                SirketAdi = dto.SirketAdi?.Trim(),
                YetkiliAdi = dto.YetkiliAdi?.Trim(),
                Eposta = dto.Eposta?.Trim(),
                Durum = dto.Durum?.Trim(),
                Hakkinda = dto.Hakkinda?.Trim()
            };

            await _context.Musteriler.AddAsync(yeniMusteri);
            await _context.SaveChangesAsync();

            var sonuc = new MusteriListeleDto
            {
                Id = yeniMusteri.Id,
                SirketAdi = yeniMusteri.SirketAdi,
                YetkiliAdi = yeniMusteri.YetkiliAdi,
                Eposta = yeniMusteri.Eposta,
                Durum = yeniMusteri.Durum,
                Hakkinda = yeniMusteri.Hakkinda
            };

            return Ok(sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            var musteri = await _context.Musteriler.FindAsync(id);
            if (musteri == null)
                return NotFound(new { mesaj = "Müşteri bulunamadı." });

            _context.Musteriler.Remove(musteri);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Müşteri silindi." });
        }
    }
}