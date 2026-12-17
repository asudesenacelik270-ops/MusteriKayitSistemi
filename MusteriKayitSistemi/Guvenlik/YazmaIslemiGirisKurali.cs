using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Routing;

namespace MusteriKayitSistemi.Guvenlik
{
    /// <summary>
    /// GET dışındaki tüm istekler (POST, PUT, DELETE) için giriş (JWT token) zorunlu kılar.
    /// [AllowAnonymous] işaretli action'lar (ör. giriş) hariç tutulur.
    /// Bir controller'ın GET istekleri de kapalı olacaksa controller'a [Authorize] eklenir.
    /// </summary>
    public class YazmaIslemiGirisKurali : IActionModelConvention
    {
        public void Apply(ActionModel action)
        {
            var anonimeAcik = action.Attributes.OfType<IAllowAnonymous>().Any()
                              || action.Controller.Attributes.OfType<IAllowAnonymous>().Any();
            if (anonimeAcik)
            {
                return;
            }

            var httpMetotlari = action.Attributes
                .OfType<IActionHttpMethodProvider>()
                .SelectMany(a => a.HttpMethods)
                .ToList();

            var sadeceOkuma = httpMetotlari.Count > 0 && httpMetotlari.All(m => m == "GET" || m == "HEAD");
            if (sadeceOkuma)
            {
                return;
            }

            foreach (var selector in action.Selectors)
            {
                selector.EndpointMetadata.Add(new AuthorizeAttribute());
            }
        }
    }
}
