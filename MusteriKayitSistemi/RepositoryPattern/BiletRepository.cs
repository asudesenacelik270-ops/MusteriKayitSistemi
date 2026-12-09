using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MusteriKayitSistemi.Models;
using MusteriKayitSistemi.Veri;

namespace MusteriKayitSistemi.Repositories
{
    public class BiletRepository : IBiletRepository
    {
        private readonly VeritabaniContext _context;

        public BiletRepository(VeritabaniContext context)
        {
            _context = context;
        }

        public async Task<List<string>> GetDoluKoltuklarAsync(int seansId)
        {
            return await _context.Biletler
                .Where(b => b.SeansId == seansId && b.Durum != "Iptal")
                .Select(b => b.KoltukNo)
                .ToListAsync();
        }

        public async Task<bool> KoltukDoluMuAsync(int seansId, string koltukNo)
        {
            var normalizedKoltuk = koltukNo.Trim().ToUpperInvariant();

            return await _context.Biletler.AnyAsync(b =>
                b.SeansId == seansId &&
                b.KoltukNo.ToUpper() == normalizedKoltuk &&
                b.Durum != "Iptal");
        }

        public async Task<object> DetayliListeyiGetirAsync()
        {
            return await _context.Biletler
                .AsNoTracking()
                .Include(b => b.Seans)
                    .ThenInclude(s => s!.Film)
                .Select(b => new
                {
                    b.Id,
                    b.SeansId,
                    FilmAdi = b.Seans != null && b.Seans.Film != null ? b.Seans.Film.FilmAdi : string.Empty,
                    SalonAdi = b.Seans != null ? b.Seans.SalonAdi : string.Empty,
                    TarihSaat = b.Seans != null ? b.Seans.TarihSaat : DateTime.MinValue,
                    b.KoltukNo,
                    b.IzleyiciAdi,
                    b.Telefon,
                    b.Durum,
                    b.OlusturmaTarihi
                })
                .ToListAsync();
        }

        public async Task<Bilet?> IdIleGetirAsync(int id)
        {
            return await _context.Biletler.FindAsync(id);
        }

        public async Task EkleAsync(Bilet bilet)
        {
            await _context.Biletler.AddAsync(bilet);
        }

        public void Sil(Bilet bilet)
        {
            _context.Biletler.Remove(bilet);
        }

        public async Task KaydetAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                var detay = ex.InnerException?.Message ?? ex.Message;
                throw new InvalidOperationException($"Veritabanına kaydedilirken hata oluştu: {detay}", ex);
            }
        }
    }
}