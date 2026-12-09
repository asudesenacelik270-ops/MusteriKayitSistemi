using System;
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
    public class RezervasyonlarController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public RezervasyonlarController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RezervasyonListeleDto>>> GetRezervasyonlar()
        {
            var liste = await _context.Rezervasyonlar
                .Select(r => new RezervasyonListeleDto
                {
                    Id = r.Id,
                    MusteriId = r.MusteriId,
                    SeansId = r.SeansId,
                    KoltukNo = r.KoltukNo,
                    Durum = r.Durum,
                    OlusturmaTarihi = r.OlusturmaTarihi
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RezervasyonListeleDto>> GetRezervasyon(int id)
        {
            var rezervasyon = await _context.Rezervasyonlar
                .Where(r => r.Id == id)
                .Select(r => new RezervasyonListeleDto
                {
                    Id = r.Id,
                    MusteriId = r.MusteriId,
                    SeansId = r.SeansId,
                    KoltukNo = r.KoltukNo,
                    Durum = r.Durum,
                    OlusturmaTarihi = r.OlusturmaTarihi
                })
                .FirstOrDefaultAsync();

            if (rezervasyon == null)
            {
                return NotFound(new { mesaj = "Rezervasyon bulunamadı." });
            }

            return Ok(rezervasyon);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutRezervasyon(int id, [FromBody] RezervasyonGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli rezervasyon verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen rezervasyon Id eşleşmiyor." });
            }

            if (string.IsNullOrWhiteSpace(dto.KoltukNo))
            {
                return BadRequest(new { mesaj = "Koltuk numarası boş bırakılamaz." });
            }

            var musteriVarMi = await _context.Musteriler.AnyAsync(m => m.Id == dto.MusteriId);
            var seansVarMi = await _context.Seanslar.AnyAsync(s => s.Id == dto.SeansId);
            if (!musteriVarMi || !seansVarMi)
            {
                return BadRequest(new { mesaj = "Geçerli bir MusteriId ve SeansId girilmelidir." });
            }

            var mevcutRezervasyon = await _context.Rezervasyonlar.FindAsync(id);
            if (mevcutRezervasyon == null)
            {
                return NotFound(new { mesaj = "Rezervasyon bulunamadı." });
            }

            var koltukTemiz = dto.KoltukNo.Trim();
            var koltukDegistiMi = mevcutRezervasyon.SeansId != dto.SeansId ||
                                  !string.Equals(mevcutRezervasyon.KoltukNo, koltukTemiz, StringComparison.OrdinalIgnoreCase);

            if (koltukDegistiMi)
            {
                var koltukDoluMu = await _context.Rezervasyonlar
                    .AnyAsync(r => r.Id != id &&
                                   r.SeansId == dto.SeansId &&
                                   r.KoltukNo.ToLower() == koltukTemiz.ToLower() &&
                                   r.Durum != "İptal");

                if (koltukDoluMu)
                {
                    return BadRequest(new { mesaj = "Bu koltuk bu seans için zaten rezerve edilmiş." });
                }
            }

            mevcutRezervasyon.MusteriId = dto.MusteriId;
            mevcutRezervasyon.SeansId = dto.SeansId;
            mevcutRezervasyon.KoltukNo = koltukTemiz;
            mevcutRezervasyon.Durum = string.IsNullOrWhiteSpace(dto.Durum) ? "Beklemede" : dto.Durum.Trim();
            mevcutRezervasyon.OlusturmaTarihi = dto.OlusturmaTarihi == null || dto.OlusturmaTarihi == default
                ? mevcutRezervasyon.OlusturmaTarihi
                : dto.OlusturmaTarihi.Value;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var rezervasyonVarMi = await _context.Rezervasyonlar.AnyAsync(r => r.Id == id);
                if (!rezervasyonVarMi)
                {
                    return NotFound(new { mesaj = "Rezervasyon bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<RezervasyonListeleDto>> PostRezervasyon([FromBody] RezervasyonOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli rezervasyon verisi gönderilmelidir." });
            }

            if (string.IsNullOrWhiteSpace(dto.KoltukNo))
            {
                return BadRequest(new { mesaj = "Koltuk numarası boş bırakılamaz." });
            }

            var musteriVarMi = await _context.Musteriler.AnyAsync(m => m.Id == dto.MusteriId);
            var seansVarMi = await _context.Seanslar.AnyAsync(s => s.Id == dto.SeansId);
            if (!musteriVarMi || !seansVarMi)
            {
                return BadRequest(new { mesaj = "Geçerli bir MusteriId ve SeansId girilmelidir." });
            }

            var koltukTemiz = dto.KoltukNo.Trim();
            var durumTemiz = string.IsNullOrWhiteSpace(dto.Durum) ? "Beklemede" : dto.Durum.Trim();

            if (!string.Equals(durumTemiz, "İptal", StringComparison.OrdinalIgnoreCase))
            {
                var koltukDoluMu = await _context.Rezervasyonlar
                    .AnyAsync(r => r.SeansId == dto.SeansId &&
                                   r.KoltukNo.ToLower() == koltukTemiz.ToLower() &&
                                   r.Durum != "İptal");

                if (koltukDoluMu)
                {
                    return BadRequest(new { mesaj = "Bu koltuk bu seans için zaten rezerve edilmiş." });
                }
            }

            var yeniRezervasyon = new Rezervasyon
            {
                MusteriId = dto.MusteriId,
                SeansId = dto.SeansId,
                KoltukNo = koltukTemiz,
                Durum = durumTemiz,
                OlusturmaTarihi = dto.OlusturmaTarihi == null || dto.OlusturmaTarihi == default
                    ? DateTime.UtcNow
                    : dto.OlusturmaTarihi.Value
            };

            _context.Rezervasyonlar.Add(yeniRezervasyon);
            await _context.SaveChangesAsync();

            var sonuc = new RezervasyonListeleDto
            {
                Id = yeniRezervasyon.Id,
                MusteriId = yeniRezervasyon.MusteriId,
                SeansId = yeniRezervasyon.SeansId,
                KoltukNo = yeniRezervasyon.KoltukNo,
                Durum = yeniRezervasyon.Durum,
                OlusturmaTarihi = yeniRezervasyon.OlusturmaTarihi
            };

            return CreatedAtAction(nameof(GetRezervasyon), new { id = yeniRezervasyon.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRezervasyon(int id)
        {
            var rezervasyon = await _context.Rezervasyonlar.FindAsync(id);
            if (rezervasyon == null)
            {
                return NotFound(new { mesaj = "Rezervasyon bulunamadı." });
            }

            _context.Rezervasyonlar.Remove(rezervasyon);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}