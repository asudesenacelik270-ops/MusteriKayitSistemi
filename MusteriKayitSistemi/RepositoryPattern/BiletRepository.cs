using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MusteriKayitSistemi.Models;
using MusteriKayitSistemi.Veri;

namespace MusteriKayitSistemi.Repositories
{
    public class BiletRepository : Repository<Bilet>, IBiletRepository
    {
        public BiletRepository(VeritabaniContext context) : base(context)
        {
        }

        public async Task<List<string>> GetDoluKoltuklarAsync(int seansId)
        {
            return await _context.Biletler
                .AsNoTracking()
                .Where(b => b.SeansId == seansId)
                .Select(b => b.KoltukNo)
                .ToListAsync();
        }

        public async Task<bool> KoltukDoluMuAsync(int seansId, string koltukNo)
        {
            var normalizedKoltuk = koltukNo.Trim().ToLower();

            return await _context.Biletler.AnyAsync(b =>
                b.SeansId == seansId &&
                b.KoltukNo.Trim().ToLower() == normalizedKoltuk);
        }

        public async Task<object> DetayliListeyiGetirAsync()
        {
            return await _context.Biletler
                .AsNoTracking()
                .Include(b => b.Musteri)
                .Include(b => b.Seans)
                    .ThenInclude(s => s!.Film)
                .Include(b => b.Seans)
                    .ThenInclude(s => s!.Salon)
                .Select(b => new
                {
                    b.Id,
                    b.MusteriId,
                    MusteriAdSoyad = b.Musteri != null ? $"{b.Musteri.Ad} {b.Musteri.Soyad}".Trim() : string.Empty,
                    MusteriEmail = b.Musteri != null ? b.Musteri.Email : null,
                    b.SeansId,
                    FilmAdi = b.Seans != null && b.Seans.Film != null ? b.Seans.Film.Ad : string.Empty,
                    SalonAdi = b.Seans != null && b.Seans.Salon != null ? b.Seans.Salon.SalonAdi : string.Empty,
                    TarihSaat = b.Seans != null ? b.Seans.TarihSaat : DateTime.MinValue,
                    b.KoltukNo,
                    b.Fiyat
                })
                .ToListAsync();
        }

        public async Task<Bilet?> IdIleGetirAsync(int id)
        {
            return await GetByIdAsync(id);
        }

        public async Task EkleAsync(Bilet bilet)
        {
            await AddAsync(bilet);
        }

        public void Sil(Bilet bilet)
        {
            Delete(bilet);
        }

        public async Task KaydetAsync()
        {
            try
            {
                await SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                var detay = ex.InnerException?.Message ?? ex.Message;
                throw new InvalidOperationException($"Veritabanına kaydedilirken hata oluştu: {detay}", ex);
            }
        }
    }
}