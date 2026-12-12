using System.Collections.Generic;
using System.Threading.Tasks;
using MusteriKayitSistemi.Models;

namespace MusteriKayitSistemi.Repositories
{
    public interface IBiletRepository : IRepository<Bilet>
    {
        Task<List<string>> GetDoluKoltuklarAsync(int seansId);
        Task<bool> KoltukDoluMuAsync(int seansId, string koltukNo);
        Task<object> DetayliListeyiGetirAsync();
        Task<Bilet?> IdIleGetirAsync(int id);
        Task EkleAsync(Bilet bilet);
        void Sil(Bilet bilet);
        Task KaydetAsync();
    }
}