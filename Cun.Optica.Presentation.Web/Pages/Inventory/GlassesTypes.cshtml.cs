using Cun.Optica.Presentation.Web.Models.Inventory;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cun.Optica.Presentation.Web.Pages.Inventory
{
    public class GlassesTypeModel(IInventoryService inventoryService) : PageModel
    {
        #region Globals
        private readonly IInventoryService _inventoryService = inventoryService;
        #endregion

        #region Properties
        [BindProperty]
        public GlassesTypeDto NewGlassesType { get; set; } = new();

        [BindProperty]
        public GlassesTypeDto GlassesType { get; set; } = new();

        [BindProperty]
        public IFormFile? ImageGlasses { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public List<GlassesTypeDto> GlassesTypes { get; set; } = [];
        #endregion

        #region Methods Async
        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
                return RedirectToPage("/Account/Login");

            Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
            Response.Headers.Pragma = "no-cache";
            Response.Headers.Expires = "0";

            await LoadPageDataAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            if (ImageGlasses != null && ImageGlasses.Length > 0)
            {
                var acceptedTypes = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(ImageGlasses.FileName).ToLowerInvariant();

                if (!acceptedTypes.Contains(extension))
                {
                    ModelState.AddModelError("", "La imagen debe ser válida (.jpg, .jpeg, .png).");
                    return Page();
                }

                using var memoryStream = new MemoryStream();
                await ImageGlasses.CopyToAsync(memoryStream);
                var imageBytes = memoryStream.ToArray();

                var image = new ProductImageDto()
                {
                    Image = Convert.ToBase64String(imageBytes),
                    ImageType = ImageGlasses.ContentType
                };

                NewGlassesType.Images = [image];
            }

            var result = await _inventoryService.InsertGlassesType(NewGlassesType);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }

        public async Task<JsonResult> OnGetLoadDataGlassesAsync(int idGlassesType)
        {
            var response = await _inventoryService.GetGlassesTypeById(idGlassesType);

            if (response.Status && response.Data != null)
                return new JsonResult(response.Data);

            return new JsonResult(new { error = true, message = response.Message });
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadPageDataAsync();
                return Page();
            }

            if (ImageGlasses != null && ImageGlasses.Length > 0)
            {
                var acceptedTypes = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(ImageGlasses.FileName).ToLowerInvariant();

                if (!acceptedTypes.Contains(extension))
                {
                    ModelState.AddModelError("", "La imagen debe ser válida (.jpg, .jpeg, .png).");
                    return Page();
                }

                using var memoryStream = new MemoryStream();
                await ImageGlasses.CopyToAsync(memoryStream);
                var imageBytes = memoryStream.ToArray();

                var image = new ProductImageDto()
                {
                    Image = Convert.ToBase64String(imageBytes),
                    ImageType = ImageGlasses.ContentType
                };

                GlassesType.Images = [image];
            }

            var result = await _inventoryService.UpdateGlassesType(GlassesType);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }
        #endregion

        #region Methods
        private async Task LoadPageDataAsync()
        {
            GlassesTypes = (await _inventoryService.GetGlassesType()).Data ?? [];
        }
        #endregion
    }
}
