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
            return await _context.Biletler.AnyAsync(b =>
                b.SeansId == seansId &&
                b.KoltukNo == koltukNo &&
                b.Durum != "Iptal");
        }

        public async Task<object> DetayliListeyiGetirAsync()
        {
            return await _context.Biletler
                .Include(b => b.Seans)
                .ThenInclude(s => s!.Film)
                .Select(b => new
                {
                    b.Id,
                    b.SeansId,
                    FilmAdi = b.Seans != null && b.Seans.Film != null ? b.Seans.Film.FilmAdi : "",
                    SalonAdi = b.Seans != null ? b.Seans.SalonAdi : "",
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
            var v = await _context.SaveChangesAsync();
        }
    }
}