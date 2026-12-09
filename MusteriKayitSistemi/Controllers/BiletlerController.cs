using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MusteriKayitSistemi.DTOs;
using MusteriKayitSistemi.Models;
using MusteriKayitSistemi.Repositories;

namespace MusteriKayitSistemi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BiletlerController : ControllerBase
    {
        private readonly IBiletRepository _biletRepo;

        public BiletlerController(IBiletRepository biletRepo)
        {
            _biletRepo = biletRepo;
        }

        [HttpGet]
        public async Task<IActionResult> TumunuGetir()
        {
            var liste = await _biletRepo.DetayliListeyiGetirAsync();
            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> IdIleGetir(int id)
        {
            var bilet = await _biletRepo.IdIleGetirAsync(id);
            if (bilet == null)
                return NotFound(new { mesaj = "Bilet bulunamadı." });

            var dto = new BiletListeleDto
            {
                Id = bilet.Id,
                MusteriId = bilet.MusteriId,
                SeansId = bilet.SeansId,
                KoltukNo = bilet.KoltukNo,
                IzleyiciAdi = bilet.IzleyiciAdi,
                Telefon = bilet.Telefon,
                Durum = bilet.Durum,
                OlusturmaTarihi = bilet.OlusturmaTarihi
            };

            return Ok(dto);
        }

        [HttpGet("seans/{seansId}/dolu-koltuklar")]
        public async Task<IActionResult> DoluKoltuklar(int seansId)
        {
            var koltuklar = await _biletRepo.GetDoluKoltuklarAsync(seansId);
            return Ok(koltuklar);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Guncelle(int id, [FromBody] BiletGuncelleDto dto)
        {
            if (dto == null)
                return BadRequest(new { mesaj = "Geçerli bilet verisi gönderilmelidir." });

            if (id != dto.Id)
                return BadRequest(new { mesaj = "URL'deki id ile gönderilen bilet Id eşleşmiyor." });

            var mevcutBilet = await _biletRepo.IdIleGetirAsync(id);
            if (mevcutBilet == null)
                return NotFound(new { mesaj = "Bilet bulunamadı." });

            var hedefMusteriId = dto.MusteriId == 0 ? null : dto.MusteriId;

            // Koltuk veya seans değişiyorsa aynı seansta başka biletle çakışıyor mu kontrol et
            var koltukDegistiMi = mevcutBilet.SeansId != dto.SeansId || mevcutBilet.KoltukNo != dto.KoltukNo;
            if (koltukDegistiMi)
            {
                var doluMu = await _biletRepo.KoltukDoluMuAsync(dto.SeansId, dto.KoltukNo);
                if (doluMu)
                    return BadRequest(new { mesaj = "Bu koltuk bu seans için zaten dolu." });
            }

            mevcutBilet.MusteriId = hedefMusteriId;
            mevcutBilet.SeansId = dto.SeansId;
            mevcutBilet.KoltukNo = dto.KoltukNo;
            if (dto.IzleyiciAdi != null)
                mevcutBilet.IzleyiciAdi = dto.IzleyiciAdi.Trim();
            if (dto.Telefon != null)
                mevcutBilet.Telefon = dto.Telefon.Trim();

            await _biletRepo.KaydetAsync();
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Ekle([FromBody] BiletOlusturDto dto)
        {
            if (dto == null)
                return BadRequest(new { mesaj = "Geçerli bilet verisi gönderilmelidir." });

            var hedefMusteriId = dto.MusteriId == 0 ? null : dto.MusteriId;

            var doluMu = await _biletRepo.KoltukDoluMuAsync(dto.SeansId, dto.KoltukNo);
            if (doluMu)
                return BadRequest(new { mesaj = "Bu koltuk bu seans için zaten dolu." });

            var yeniBilet = new Bilet
            {
                MusteriId = hedefMusteriId,
                SeansId = dto.SeansId,
                KoltukNo = dto.KoltukNo,
                IzleyiciAdi = dto.IzleyiciAdi?.Trim() ?? string.Empty,
                Telefon = dto.Telefon?.Trim()
            };

            await _biletRepo.EkleAsync(yeniBilet);
            await _biletRepo.KaydetAsync();

            var sonuc = new BiletListeleDto
            {
                Id = yeniBilet.Id,
                MusteriId = yeniBilet.MusteriId,
                SeansId = yeniBilet.SeansId,
                KoltukNo = yeniBilet.KoltukNo,
                IzleyiciAdi = yeniBilet.IzleyiciAdi,
                Telefon = yeniBilet.Telefon,
                Durum = yeniBilet.Durum,
                OlusturmaTarihi = yeniBilet.OlusturmaTarihi
            };

            return Ok(sonuc);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            var bilet = await _biletRepo.IdIleGetirAsync(id);
            if (bilet == null)
                return NotFound(new { mesaj = "Bilet bulunamadı." });

            _biletRepo.Sil(bilet);
            await _biletRepo.KaydetAsync();

            return Ok(new { mesaj = "Bilet silindi." });
        }
    }
}
//yorum
//aaa
