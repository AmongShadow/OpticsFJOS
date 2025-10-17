using Cun.Optica.Presentation.Web.Models.Inventory;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Cun.Optica.Presentation.Web.Pages.Inventory
{
    public class LensTypesModel(IInventoryService inventoryService) : PageModel
    {
        #region Globals
        private readonly IInventoryService _inventoryService = inventoryService;
        #endregion

        #region Properties
        [BindProperty]
        public LensTypeDto NewLensType { get; set; } = new();

        [BindProperty]
        public LensTypeDto LensType { get; set; } = new();

        [BindProperty]
        public IFormFile? ImageLens { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public List<LensTypeDto> LensTypes { get; set; } = [];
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

            if (ImageLens != null && ImageLens.Length > 0)
            {
                var acceptedTypes = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(ImageLens.FileName).ToLowerInvariant();

                if (!acceptedTypes.Contains(extension))
                {
                    ModelState.AddModelError("", "La imagen debe ser válida (.jpg, .jpeg, .png).");
                    return Page();
                }

                using var memoryStream = new MemoryStream();
                await ImageLens.CopyToAsync(memoryStream);
                var imageBytes = memoryStream.ToArray();

                var image = new ProductImageDto()
                {
                    Image = Convert.ToBase64String(imageBytes),
                    ImageType = ImageLens.ContentType
                };

                NewLensType.Images = [image];
            }

            var result = await _inventoryService.InsertLensType(NewLensType);

            if (result.Status)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToPage();
            }

            ErrorMessage = result.Message;
            await LoadPageDataAsync();
            return Page();
        }

        public async Task<JsonResult> OnGetLoadDataLensAsync(int idLensType)
        {
            var response = await _inventoryService.GetLensTypeById(idLensType);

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

            if (ImageLens != null && ImageLens.Length > 0)
            {
                var acceptedTypes = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(ImageLens.FileName).ToLowerInvariant();

                if (!acceptedTypes.Contains(extension))
                {
                    ModelState.AddModelError("", "La imagen debe ser válida (.jpg, .jpeg, .png).");
                    return Page();
                }

                using var memoryStream = new MemoryStream();
                await ImageLens.CopyToAsync(memoryStream);
                var imageBytes = memoryStream.ToArray();

                var image = new ProductImageDto()
                {
                    Image = Convert.ToBase64String(imageBytes),
                    ImageType = ImageLens.ContentType
                };

                LensType.Images = [image];
            }

            var result = await _inventoryService.UpdateLensType(LensType);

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
            LensTypes = (await _inventoryService.GetLensType()).Data ?? [];
        }
        #endregion
    }
}
