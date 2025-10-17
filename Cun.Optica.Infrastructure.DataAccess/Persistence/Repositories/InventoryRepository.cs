using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Inventory;
using Cun.Optica.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cun.Optica.Infrastructure.DataAccess.Persistence.Repositories
{
    public class InventoryRepository(OpticsDbContext context) : IInventoryRepository
    {
        #region Globals
        private readonly OpticsDbContext _context = context;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<string>> InsertGlassesTypeAsync(GlassesTypeDto glassesTypeDto)
        {
            var getGlasses = await FindGlassesTypeByName(glassesTypeDto.Name);
            if (getGlasses) return new ApiResponse<string>(false, ApplicationConst.GlassesTypeDuplicated);

            var newGlasses = new GlassesTypes
            {
                Name = glassesTypeDto.Name,
                Description = glassesTypeDto.Description,
                Price = glassesTypeDto.Price,
                Status = true
            };

            _context.GlassesTypes.Add(newGlasses);

            await _context.SaveChangesAsync();
            await SaveProductImagesAsync(newGlasses.IdGlassesType, glassesTypeDto.Images, ApplicationConst.Glasses);

            return new ApiResponse<string>(true, ApplicationConst.GlassesTypeSuccess);
        }

        public async Task<ApiResponse<string>> UpdateGlassesTypeAsync(GlassesTypeDto glassesTypeDto)
        {
            var getGlasses = await FindGlassesTypeById(glassesTypeDto.IdGlassesType);
            if (getGlasses == null) return new ApiResponse<string>(false, ApplicationConst.GlassesTypeNotFound);

            getGlasses!.Name = glassesTypeDto.Name;
            getGlasses.Description = glassesTypeDto.Description;
            getGlasses.Price = glassesTypeDto.Price;
            getGlasses.Status = glassesTypeDto.Status;

            await _context.SaveChangesAsync();
            await SaveProductImagesAsync(getGlasses.IdGlassesType, glassesTypeDto.Images, ApplicationConst.Glasses);

            return new ApiResponse<string>(true, ApplicationConst.GlassesTypeUpdate);
        }

        public async Task<ApiResponse<GlassesTypeDto>> GetGlassesTypeByIdAsync(int IdGlasses)
        {
            var getGlasses = await FindGlassesTypeById(IdGlasses);
            if (getGlasses == null) return new ApiResponse<GlassesTypeDto>(false, ApplicationConst.GlassesTypeNotFound);

            var getImages = await GetAllImagesGlasses(IdGlasses);

            var glasses = new GlassesTypeDto()
            {
                IdGlassesType = getGlasses!.IdGlassesType,
                Name = getGlasses.Name,
                Description = getGlasses.Description,
                Price = getGlasses.Price,
                Status = getGlasses.Status,
                Images = MapImages(getImages!, img => new ProductImageDto
                {
                    Image = Convert.ToBase64String(img.Image),
                    ImageType = img.ImageType
                })
            };

            return new ApiResponse<GlassesTypeDto>(true, ApplicationConst.Empty, glasses);
        }

        public async Task<ApiResponse<List<GlassesTypeDto>>> GetGlassesTypesAsync()
        {
            var getGlasses = await GetAllGlassesTypes();
            if (getGlasses == null) return new ApiResponse<List<GlassesTypeDto>>(false, ApplicationConst.GlassesTypeNotData);

            var glassesList = new List<GlassesTypeDto>();

            foreach (var item in getGlasses!)
            {
                var getImages = await GetAllImagesGlasses(item.IdGlassesType);

                var lens = new GlassesTypeDto()
                {
                    IdGlassesType = item.IdGlassesType,
                    Name = item.Name,
                    Description = item.Description,
                    Price = item.Price,
                    Status = item.Status,
                    Images = MapImages(getImages!, img => new ProductImageDto
                    {
                        Image = Convert.ToBase64String(img.Image),
                        ImageType = img.ImageType
                    })
                };
                glassesList.Add(lens);
            }

            return new ApiResponse<List<GlassesTypeDto>>(true, ApplicationConst.Empty, glassesList);
        }

        public async Task<ApiResponse<string>> InsertLensTypeAsync(LensTypeDto lensTypeDto)
        {
            var getLens = await FindLensTypeByName(lensTypeDto.Name);
            if (getLens) return new ApiResponse<string>(false, ApplicationConst.LensTypeDuplicated);

            var newGlass = new LensTypes()
            {
                Name = lensTypeDto.Name,
                Description = lensTypeDto.Description,
                Price = lensTypeDto.Price,
                Status = true
            };

            _context.LensTypes.Add(newGlass);
            await _context.SaveChangesAsync();

            await SaveProductImagesAsync(newGlass.IdLensType, lensTypeDto.Images, ApplicationConst.Lens);

            return new ApiResponse<string>(true, ApplicationConst.LensTypeSuccess);
        }

        public async Task<ApiResponse<string>> UpdateLensTypeAsync(LensTypeDto lensTypeDto)
        {
            var getLens = await FindLensTypeById(lensTypeDto.IdLensType);
            if (getLens == null) return new ApiResponse<string>(false, ApplicationConst.LensTypeNotFound);

            getLens!.Name = lensTypeDto.Name;
            getLens.Description = lensTypeDto.Description;
            getLens.Price = lensTypeDto.Price;
            getLens.Status = lensTypeDto.Status;

            await _context.SaveChangesAsync();
            await SaveProductImagesAsync(getLens.IdLensType, lensTypeDto.Images, ApplicationConst.Lens);

            return new ApiResponse<string>(true, ApplicationConst.LensTypeUpdate);
        }

        public async Task<ApiResponse<LensTypeDto>> GetLensTypeByIdAsync(int IdLens)
        {
            var getLens = await FindLensTypeById(IdLens);
            if (getLens == null) return new ApiResponse<LensTypeDto>(false, ApplicationConst.LensTypeNotFound);

            var getImages = await GetAllImagesLens(IdLens);

            var lens = new LensTypeDto()
            {
                IdLensType = getLens.IdLensType,
                Name = getLens.Name,
                Description = getLens.Description,
                Price = getLens.Price,
                Status = getLens.Status,
                Images = MapImages(getImages!, img => new ProductImageDto
                {
                    Image = Convert.ToBase64String(img.Image),
                    ImageType = img.ImageType
                })
            };

            return new ApiResponse<LensTypeDto>(true, ApplicationConst.Empty, lens);
        }

        public async Task<ApiResponse<List<LensTypeDto>>> GetLensTypesAsync()
        {
            var getLens = await GetAllLensTypes();
            if (getLens == null) return new ApiResponse<List<LensTypeDto>>(false, ApplicationConst.LensTypeNotData);

            var lensList = new List<LensTypeDto>();
            
            foreach (var item in getLens!)
            {
                var getImages = await GetAllImagesLens(item.IdLensType);

                var lens = new LensTypeDto()
                {
                    IdLensType = item.IdLensType,
                    Name = item.Name,
                    Description = item.Description,
                    Price = item.Price,
                    Status = item.Status,
                    Images = MapImages(getImages!, img => new ProductImageDto
                    {
                        Image = Convert.ToBase64String(img.Image),
                        ImageType = img.ImageType
                    })
                };
                lensList.Add(lens);
            }

            return new ApiResponse<List<LensTypeDto>>(true, ApplicationConst.Empty, lensList);
        }

        private async Task SaveProductImagesAsync(int productId, List<ProductImageDto>? imagesDto, string productType)
        {
            var imagesToRemove = productType switch
            {
                ApplicationConst.Glasses => _context.ProductImages.Where(p => p.IdGlassesType == productId),
                ApplicationConst.Lens => _context.ProductImages.Where(p => p.IdLensType == productId),
                _ => null
            };

            if (imagesToRemove != null)
            {
                _context.ProductImages.RemoveRange(imagesToRemove);

                if (imagesDto is not null && imagesDto.Count != 0)
                {
                    var newImages = imagesDto.Select(img => new ProductImages
                    {
                        IdGlassesType = productType == ApplicationConst.Glasses ? productId : null,
                        IdLensType = productType == ApplicationConst.Lens ? productId : null,
                        Image = Convert.FromBase64String(img.Image!),
                        ImageType = img.ImageType!,
                        CreateDate = DateTime.Now
                    });

                    _context.ProductImages.AddRange(newImages);
                }

                await _context.SaveChangesAsync();
            }
        }
        #endregion

        #region Consults Db
        private async Task<GlassesTypes?> FindGlassesTypeById(int idGlassType)
            => await _context.GlassesTypes.FirstOrDefaultAsync(g => g.IdGlassesType == idGlassType);

        private async Task<bool> FindGlassesTypeByName(string glass)
            => await _context.GlassesTypes.AnyAsync(g => g.Name == glass);

        private async Task<List<GlassesTypes>> GetAllGlassesTypes()
            => await _context.GlassesTypes
            .ToListAsync();

        private async Task<List<ProductImages>> GetAllImagesGlasses(int IdGlassesType)
            => await _context.ProductImages.Where(pi => pi.IdGlassesType == IdGlassesType).ToListAsync();

        private async Task<LensTypes?> FindLensTypeById(int idLensType)
            => await _context.LensTypes.FirstOrDefaultAsync(l => l.IdLensType == idLensType);

        private async Task<bool> FindLensTypeByName(string lens)
            => await _context.LensTypes.AnyAsync(l => l.Name == lens);

        private async Task<List<LensTypes>> GetAllLensTypes()
            => await _context.LensTypes
            .ToListAsync();

        private async Task<List<ProductImages>> GetAllImagesLens(int IdLensType)
            => await _context.ProductImages.Where(pi => pi.IdLensType == IdLensType).ToListAsync();
        #endregion

        #region Methods
        private static List<T> MapImages<T>(List<ProductImages> productImages, Func<ProductImages, T> creator)
        {
            return [.. productImages.Select(creator)];
        }
        #endregion
    }
}
