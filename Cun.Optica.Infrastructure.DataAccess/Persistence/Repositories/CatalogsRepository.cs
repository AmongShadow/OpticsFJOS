using Cun.Optica.Core.Application.Const;
using Cun.Optica.Core.Application.DTOs;
using Cun.Optica.Core.Application.Services.Catalogs;
using Cun.Optica.Core.Domain.Entities;
using Cun.Optica.Core.Domain.Entities.Catalogs;
using Microsoft.EntityFrameworkCore;

namespace Cun.Optica.Infrastructure.DataAccess.Persistence.Repositories
{
    public class CatalogsRepository(OpticsDbContext context) : ICatalogsRepository
    {
        #region Globals
        private readonly OpticsDbContext _context = context;
        #endregion

        #region Profiles
        public Task<ApiResponse<string>> InsertProfileAsync(CatalogDto catalogDto)
            => InsertCatalogAsync<Profiles>(catalogDto, ApplicationConst.ProfileDuplicated, ApplicationConst.ProfileSuccess);

        public Task<ApiResponse<string>> UpdateProfileAsync(CatalogDto catalogDto)
            => UpdateCatalogAsync<Profiles>(catalogDto, ApplicationConst.ProfileNotFound, ApplicationConst.ProfileUpdate);

        public Task<ApiResponse<List<CatalogDto>>> GetProfiles()
            => GetCatalogsAsync<Profiles>(ApplicationConst.ProfileNotFound);
        #endregion

        #region DocumentTypes
        public Task<ApiResponse<string>> InsertDocumentTypeAsync(CatalogDto catalogDto)
            => InsertCatalogAsync<DocumentTypes>(catalogDto, ApplicationConst.DocumentTypeDuplicated, ApplicationConst.DocumentTypeSuccess);

        public Task<ApiResponse<string>> UpdateDocumentTypeAsync(CatalogDto catalogDto)
            => UpdateCatalogAsync<DocumentTypes>(catalogDto, ApplicationConst.DocumentTypeNotFound, ApplicationConst.DocumentTypeUpdate);

        public Task<ApiResponse<List<CatalogDto>>> GetDocumentTypes()
            => GetCatalogsAsync<DocumentTypes>(ApplicationConst.DocumentTypeNotFound);
        #endregion

        #region MaritalStatuses
        public Task<ApiResponse<string>> InsertMaritalStatusAsync(CatalogDto catalogDto)
            => InsertCatalogAsync<MaritalStatuses>(catalogDto, ApplicationConst.MaritalStatusDuplicated, ApplicationConst.MaritalStatusSuccess);

        public Task<ApiResponse<string>> UpdateMaritalStatusAsync(CatalogDto catalogDto)
            => UpdateCatalogAsync<MaritalStatuses>(catalogDto, ApplicationConst.MaritalStatusNotFound, ApplicationConst.MaritalStatusUpdate);

        public Task<ApiResponse<List<CatalogDto>>> GetMaritalStatuses()
            => GetCatalogsAsync<MaritalStatuses>(ApplicationConst.MaritalStatusNotFound);
        #endregion

        #region Genders
        public Task<ApiResponse<string>> InsertGenderAsync(CatalogDto catalogDto)
            => InsertCatalogAsync<Genders>(catalogDto, ApplicationConst.GenderDuplicated, ApplicationConst.GenderSuccess);

        public Task<ApiResponse<string>> UpdateGenderAsync(CatalogDto catalogDto)
            => UpdateCatalogAsync<Genders>(catalogDto, ApplicationConst.GenderNotFound, ApplicationConst.GenderUpdate);

        public Task<ApiResponse<List<CatalogDto>>> GetGenders()
            => GetCatalogsAsync<Genders>(ApplicationConst.GenderNotFound);
        #endregion

        #region LinkageTypes
        public Task<ApiResponse<string>> InsertLinkageTypeAsync(CatalogDto catalogDto)
            => InsertCatalogAsync<LinkageTypes>(catalogDto, ApplicationConst.LinkageTypeDuplicated, ApplicationConst.LinkageTypeSuccess);

        public Task<ApiResponse<string>> UpdateLinkageTypeAsync(CatalogDto catalogDto)
            => UpdateCatalogAsync<LinkageTypes>(catalogDto, ApplicationConst.LinkageTypeNotFound, ApplicationConst.LinkageTypeUpdate);

        public Task<ApiResponse<List<CatalogDto>>> GetLinkageTypes()
            => GetCatalogsAsync<LinkageTypes>(ApplicationConst.LinkageTypeNotFound);
        #endregion

        #region Relationships
        public Task<ApiResponse<string>> InsertRelationshipAsync(CatalogDto catalogDto)
            => InsertCatalogAsync<Relationships>(catalogDto, ApplicationConst.RelationshipDuplicated, ApplicationConst.RelationshipSuccess);

        public Task<ApiResponse<string>> UpdateRelationshipAsync(CatalogDto catalogDto)
            => UpdateCatalogAsync<Relationships>(catalogDto, ApplicationConst.RelationshipNotFound, ApplicationConst.RelationshipUpdate);

        public Task<ApiResponse<List<CatalogDto>>> GetRelationships()
            => GetCatalogsAsync<Relationships>(ApplicationConst.RelationshipNotFound);
        #endregion

        #region PaymentMethods
        public Task<ApiResponse<string>> InsertPaymentMethodAsync(CatalogDto catalogDto)
            => InsertCatalogAsync<PaymentMethods>(catalogDto, ApplicationConst.PaymentMethodDuplicated, ApplicationConst.PaymentMethodSuccess);

        public Task<ApiResponse<string>> UpdatePaymentMethodAsync(CatalogDto catalogDto)
            => UpdateCatalogAsync<PaymentMethods>(catalogDto, ApplicationConst.PaymentMethodNotFound, ApplicationConst.PaymentMethodUpdate);

        public Task<ApiResponse<List<CatalogDto>>> GetPaymentMethods()
            => GetCatalogsAsync<PaymentMethods>(ApplicationConst.PaymentMethodNotFound);
        #endregion

        #region Generic Methods for Catalogs
        private async Task<ApiResponse<string>> InsertCatalogAsync<TEntity>(CatalogDto catalogDto, string duplicatedMessage, string successMessage)
            where TEntity : class, IBaseCatalogEntity, new()
        {
            var entity = await FindByName<TEntity>(catalogDto.Name);
            if (entity != null) return new ApiResponse<string>(false, duplicatedMessage);

            var result = await InsertAsync<TEntity>(catalogDto);

            return result.Status
                ? new ApiResponse<string>(true, successMessage)
                : new ApiResponse<string>(false, result.Message);
        }

        private async Task<ApiResponse<string>> UpdateCatalogAsync<TEntity>(CatalogDto catalogDto, string notFoundMessage, string updateSuccessMessage)
            where TEntity : class, IBaseCatalogEntity
        {
            var entity = await FindById<TEntity>(catalogDto.Id);
            if (entity == null) return new ApiResponse<string>(false, notFoundMessage);

            var result = await UpdateAsync<TEntity>(catalogDto);

            return result.Status
                ? new ApiResponse<string>(true, updateSuccessMessage)
                : new ApiResponse<string>(false, result.Message);
        }

        private async Task<ApiResponse<List<CatalogDto>>> GetCatalogsAsync<TEntity>(string notFoundMessage)
            where TEntity : class, IBaseCatalogEntity
        {
            var result = await GetAllAsync<TEntity>();
            if (!result.Status) return new ApiResponse<List<CatalogDto>>(false, notFoundMessage);

            return new ApiResponse<List<CatalogDto>>(true, ApplicationConst.Empty, result.Data);
        }
        #endregion

        #region Methods Generic Async
        private async Task<ApiResponse<string>> InsertAsync<T>(CatalogDto catalogDto)
            where T : class, IBaseCatalogEntity, new()
        {
            var dbSet = _context.Set<T>();
            var list = await dbSet.ToListAsync();
            var existing = list.FirstOrDefault(x => x.Name == catalogDto.Name);
            if (existing != null) return new ApiResponse<string>(false, ApplicationConst.CatalogsDuplicated);

            var entity = new T
            {
                Name = catalogDto.Name,
                Status = true
            };

            dbSet.Add(entity);
            await _context.SaveChangesAsync();

            return new ApiResponse<string>(true, ApplicationConst.CatalogsSuccess);
        }

        private async Task<ApiResponse<string>> UpdateAsync<T>(CatalogDto catalogDto)
            where T : class, IBaseCatalogEntity
        {
            var dbSet = _context.Set<T>();
            var list = await dbSet.ToListAsync();
            var existing = list.FirstOrDefault(x => x.Id == catalogDto.Id);
            if (existing == null) return new ApiResponse<string>(false, ApplicationConst.CatalogsNotData);

            existing.Name = catalogDto.Name;
            existing.Status = catalogDto.Status;

            await _context.SaveChangesAsync();
            return new ApiResponse<string>(true, ApplicationConst.CatalogsUpdate);
        }

        private async Task<ApiResponse<List<CatalogDto>>> GetAllAsync<T>() 
            where T : class, IBaseCatalogEntity
        {
            var dbSet = _context.Set<T>();
            var list = await dbSet.ToListAsync();

            if (list.Count == 0)
                return new ApiResponse<List<CatalogDto>>(false, ApplicationConst.CatalogsNotData);

            var dtoList = list.Select(x => new CatalogDto
            {
                Id = x.Id,
                Name = x.Name,
                Status = x.Status
            }).ToList();

            return new ApiResponse<List<CatalogDto>>(true, ApplicationConst.Empty, dtoList);
        }
        #endregion

        #region Consults Generic Db
        private async Task<T?> FindById<T>(int id) where T : class, IBaseCatalogEntity
        {
            var list = await _context.Set<T>().ToListAsync();
            return list.FirstOrDefault(x => x.Id == id);
        }

        private async Task<T?> FindByName<T>(string name) where T : class, IBaseCatalogEntity
        {
            var list = await _context.Set<T>().ToListAsync();
            return list.FirstOrDefault(x => x.Name == name);
        }
        #endregion
    }
}
