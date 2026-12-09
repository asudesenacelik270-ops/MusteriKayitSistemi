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
    public class EtkinliklerController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public EtkinliklerController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> TumunuGetir()
        {
            var liste = await _context.Etkinlikler
                .AsNoTracking()
                .Select(e => new EtkinlikListeleDto
                {
                    Id = e.Id,
                    EtkinlikAdi = e.EtkinlikAdi,
                    Tur = e.Tur,
                    Aciklama = e.Aciklama,
                    TarihSaat = e.TarihSaat,
                    Konum = e.Konum,
                    BiletFiyati = e.BiletFiyati
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> IdIleGetir(int id)
        {
            var etkinlik = await _context.Etkinlikler
                .AsNoTracking()
                .Where(e => e.Id == id)
                .Select(e => new EtkinlikListeleDto
                {
                    Id = e.Id,
                    EtkinlikAdi = e.EtkinlikAdi,
                    Tur = e.Tur,
                    Aciklama = e.Aciklama,
                    TarihSaat = e.TarihSaat,
                    Konum = e.Konum,
                    BiletFiyati = e.BiletFiyati
                })
                .FirstOrDefaultAsync();

            if (etkinlik == null)
                return NotFound(new { mesaj = "Etkinlik bulunamadı." });

            return Ok(etkinlik);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Guncelle(int id, [FromBody] EtkinlikGuncelleDto dto)
        {
            if (dto == null)
                return BadRequest(new { mesaj = "Geçerli etkinlik verisi gönderilmelidir." });

            if (id != dto.Id)
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen etkinlik Id eşleşmiyor." });

            if (string.IsNullOrWhiteSpace(dto.EtkinlikAdi))
                return BadRequest(new { mesaj = "Etkinlik adı boş bırakılamaz." });

            if (dto.BiletFiyati < 0)
                return BadRequest(new { mesaj = "Bilet fiyatı negatif olamaz." });

            var mevcutEtkinlik = await _context.Etkinlikler.FindAsync(id);
            if (mevcutEtkinlik == null)
                return NotFound(new { mesaj = "Etkinlik bulunamadı." });

            mevcutEtkinlik.EtkinlikAdi = dto.EtkinlikAdi.Trim();
            mevcutEtkinlik.Tur = dto.Tur?.Trim();
            mevcutEtkinlik.Aciklama = dto.Aciklama?.Trim();
            mevcutEtkinlik.TarihSaat = dto.TarihSaat;
            mevcutEtkinlik.Konum = dto.Konum?.Trim();
            mevcutEtkinlik.BiletFiyati = dto.BiletFiyati;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var etkinlikVarMi = await _context.Etkinlikler.AnyAsync(e => e.Id == id);
                if (!etkinlikVarMi)
                    return NotFound(new { mesaj = "Etkinlik bulunamadı." });

                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle([FromBody] EtkinlikOlusturDto dto)
        {
            if (dto == null)
                return BadRequest(new { mesaj = "Geçerli etkinlik verisi gönderilmelidir." });

            if (string.IsNullOrWhiteSpace(dto.EtkinlikAdi))
                return BadRequest(new { mesaj = "Etkinlik adı boş bırakılamaz." });

            if (dto.BiletFiyati < 0)
                return BadRequest(new { mesaj = "Bilet fiyatı negatif olamaz." });

            var yeniEtkinlik = new Etkinlik
            {
                EtkinlikAdi = dto.EtkinlikAdi.Trim(),
                Tur = dto.Tur?.Trim(),
                Aciklama = dto.Aciklama?.Trim(),
                TarihSaat = dto.TarihSaat,
                Konum = dto.Konum?.Trim(),
                BiletFiyati = dto.BiletFiyati
            };

            await _context.Etkinlikler.AddAsync(yeniEtkinlik);
            await _context.SaveChangesAsync();

            var sonuc = new EtkinlikListeleDto
            {
                Id = yeniEtkinlik.Id,
                EtkinlikAdi = yeniEtkinlik.EtkinlikAdi,
                Tur = yeniEtkinlik.Tur,
                Aciklama = yeniEtkinlik.Aciklama,
                TarihSaat = yeniEtkinlik.TarihSaat,
                Konum = yeniEtkinlik.Konum,
                BiletFiyati = yeniEtkinlik.BiletFiyati
            };

            return Ok(sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            var etkinlik = await _context.Etkinlikler.FindAsync(id);
            if (etkinlik == null)
                return NotFound(new { mesaj = "Etkinlik bulunamadı." });

            _context.Etkinlikler.Remove(etkinlik);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Etkinlik silindi." });
        }
    }
}