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
    public class EtkinliklerController : ControllerBase
    {
        private readonly VeritabaniContext _context;

        public EtkinliklerController(VeritabaniContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EtkinlikListeleDto>>> GetEtkinlikler()
        {
            var liste = await _context.Etkinlikler
                .Select(e => new EtkinlikListeleDto
                {
                    Id = e.Id,
                    Ad = e.Ad,
                    Tarih = e.Tarih
                })
                .ToListAsync();

            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EtkinlikListeleDto>> GetEtkinlik(int id)
        {
            var etkinlik = await _context.Etkinlikler
                .Where(e => e.Id == id)
                .Select(e => new EtkinlikListeleDto
                {
                    Id = e.Id,
                    Ad = e.Ad,
                    Tarih = e.Tarih
                })
                .FirstOrDefaultAsync();

            if (etkinlik == null)
            {
                return NotFound(new { mesaj = "Etkinlik bulunamadı." });
            }

            return Ok(etkinlik);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutEtkinlik(int id, [FromBody] EtkinlikGuncelleDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli etkinlik verisi gönderilmelidir." });
            }

            if (id != dto.Id)
            {
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen etkinlik Id eşleşmiyor." });
            }

            if (string.IsNullOrWhiteSpace(dto.Ad))
            {
                return BadRequest(new { mesaj = "Etkinlik adı boş bırakılamaz." });
            }

            var mevcutEtkinlik = await _context.Etkinlikler.FindAsync(id);
            if (mevcutEtkinlik == null)
            {
                return NotFound(new { mesaj = "Etkinlik bulunamadı." });
            }

            mevcutEtkinlik.Ad = dto.Ad.Trim();
            mevcutEtkinlik.Tarih = dto.Tarih!.Value;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var etkinlikVarMi = await _context.Etkinlikler.AnyAsync(e => e.Id == id);
                if (!etkinlikVarMi)
                {
                    return NotFound(new { mesaj = "Etkinlik bulunamadı." });
                }
                throw;
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<EtkinlikListeleDto>> PostEtkinlik([FromBody] EtkinlikOlusturDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { mesaj = "Geçerli etkinlik verisi gönderilmelidir." });
            }

            if (string.IsNullOrWhiteSpace(dto.Ad))
            {
                return BadRequest(new { mesaj = "Etkinlik adı boş bırakılamaz." });
            }

            var yeniEtkinlik = new Etkinlik
            {
                Ad = dto.Ad.Trim(),
                Tarih = dto.Tarih!.Value
            };

            _context.Etkinlikler.Add(yeniEtkinlik);
            await _context.SaveChangesAsync();

            var sonuc = new EtkinlikListeleDto
            {
                Id = yeniEtkinlik.Id,
                Ad = yeniEtkinlik.Ad,
                Tarih = yeniEtkinlik.Tarih
            };

            return CreatedAtAction(nameof(GetEtkinlik), new { id = yeniEtkinlik.Id }, sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEtkinlik(int id)
        {
            var etkinlik = await _context.Etkinlikler.FindAsync(id);
            if (etkinlik == null)
            {
                return NotFound(new { mesaj = "Etkinlik bulunamadı." });
            }

            _context.Etkinlikler.Remove(etkinlik);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}