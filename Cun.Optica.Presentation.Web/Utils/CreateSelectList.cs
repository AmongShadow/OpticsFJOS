using Cun.Optica.Presentation.Web.Models.Catalog;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cun.Optica.Presentation.Web.Utils
{
    public class CreateSelectList
    {
        public static SelectList CreateCatalogSelectList(IEnumerable<CatalogDto> data)
        {
            var items = data.Select(c => new
            {
                c.Id,
                Name = c.Status ? c.Name : $"{c.Name} (Inactivo)"
            });

            return new SelectList(items, "Id", "Name");
        }
    }
}
