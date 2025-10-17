using Cun.Optica.Core.Application.DTOs;

namespace Cun.Optica.Core.Application.Services.Catalogs
{
    public class CatalogsService(ICatalogsRepository catalogsRepository) : ICatalogsService
    {
        #region Globals
        private readonly ICatalogsRepository _catalogsRepository = catalogsRepository;
        #endregion

        #region Methods Async
        #region Profiles
        public async Task<ApiResponse<string>> InsertProfileAsync(CatalogDto catalogDto)
            => await _catalogsRepository.InsertProfileAsync(catalogDto);

        public async Task<ApiResponse<string>> UpdateProfileAsync(CatalogDto catalogDto)
            => await _catalogsRepository.UpdateProfileAsync(catalogDto);

        public async Task<ApiResponse<List<CatalogDto>>> GetProfiles()
            => await _catalogsRepository.GetProfiles();
        #endregion

        #region DocumentTypes
        public async Task<ApiResponse<string>> InsertDocumentTypeAsync(CatalogDto catalogDto)
            => await _catalogsRepository.InsertDocumentTypeAsync(catalogDto);

        public async Task<ApiResponse<string>> UpdateDocumentTypeAsync(CatalogDto catalogDto)
            => await _catalogsRepository.UpdateDocumentTypeAsync(catalogDto);

        public async Task<ApiResponse<List<CatalogDto>>> GetDocumentTypes()
            => await _catalogsRepository.GetDocumentTypes();
        #endregion

        #region MaritalStatuses
        public async Task<ApiResponse<string>> InsertMaritalStatusAsync(CatalogDto catalogDto)
            => await _catalogsRepository.InsertMaritalStatusAsync(catalogDto);

        public async Task<ApiResponse<string>> UpdateMaritalStatusAsync(CatalogDto catalogDto)
            => await _catalogsRepository.UpdateMaritalStatusAsync(catalogDto);

        public async Task<ApiResponse<List<CatalogDto>>> GetMaritalStatuses()
            => await _catalogsRepository.GetMaritalStatuses();
        #endregion

        #region Genders
        public async Task<ApiResponse<string>> InsertGenderAsync(CatalogDto catalogDto)
            => await _catalogsRepository.InsertGenderAsync(catalogDto);

        public async Task<ApiResponse<string>> UpdateGenderAsync(CatalogDto catalogDto)
            => await _catalogsRepository.UpdateGenderAsync(catalogDto);

        public async Task<ApiResponse<List<CatalogDto>>> GetGenders()
            => await _catalogsRepository.GetGenders();
        #endregion

        #region LinkageTypes
        public async Task<ApiResponse<string>> InsertLinkageTypeAsync(CatalogDto catalogDto)
            => await _catalogsRepository.InsertLinkageTypeAsync(catalogDto);

        public async Task<ApiResponse<string>> UpdateLinkageTypeAsync(CatalogDto catalogDto)
            => await _catalogsRepository.UpdateLinkageTypeAsync(catalogDto);

        public async Task<ApiResponse<List<CatalogDto>>> GetLinkageTypes()
            => await _catalogsRepository.GetLinkageTypes();
        #endregion

        #region Relationships
        public async Task<ApiResponse<string>> InsertRelationshipAsync(CatalogDto catalogDto)
            => await _catalogsRepository.InsertRelationshipAsync(catalogDto);

        public async Task<ApiResponse<string>> UpdateRelationshipAsync(CatalogDto catalogDto)
            => await _catalogsRepository.UpdateRelationshipAsync(catalogDto);

        public async Task<ApiResponse<List<CatalogDto>>> GetRelationships()
            => await _catalogsRepository.GetRelationships();
        #endregion

        #region PaymentMethods
        public async Task<ApiResponse<string>> InsertPaymentMethodAsync(CatalogDto catalogDto)
            => await _catalogsRepository.InsertPaymentMethodAsync(catalogDto);

        public async Task<ApiResponse<string>> UpdatePaymentMethodAsync(CatalogDto catalogDto)
            => await _catalogsRepository.UpdatePaymentMethodAsync(catalogDto);

        public async Task<ApiResponse<List<CatalogDto>>> GetPaymentMethods()
            => await _catalogsRepository.GetPaymentMethods();
        #endregion
        #endregion
    }
}
