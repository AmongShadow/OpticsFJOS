using Cun.Optica.Core.Application.DTOs;

namespace Cun.Optica.Core.Application.Services.Catalogs
{
    public interface ICatalogsRepository
    {
        #region Profiles
        Task<ApiResponse<string>> InsertProfileAsync(CatalogDto catalogDto);
        Task<ApiResponse<string>> UpdateProfileAsync(CatalogDto catalogDto);
        Task<ApiResponse<List<CatalogDto>>> GetProfiles();
        #endregion

        #region DocumentTypes
        Task<ApiResponse<string>> InsertDocumentTypeAsync(CatalogDto catalogDto);
        Task<ApiResponse<string>> UpdateDocumentTypeAsync(CatalogDto catalogDto);
        Task<ApiResponse<List<CatalogDto>>> GetDocumentTypes();
        #endregion

        #region MaritalStatuses
        Task<ApiResponse<string>> InsertMaritalStatusAsync(CatalogDto catalogDto);
        Task<ApiResponse<string>> UpdateMaritalStatusAsync(CatalogDto catalogDto);
        Task<ApiResponse<List<CatalogDto>>> GetMaritalStatuses();
        #endregion

        #region Genders
        Task<ApiResponse<string>> InsertGenderAsync(CatalogDto catalogDto);
        Task<ApiResponse<string>> UpdateGenderAsync(CatalogDto catalogDto);
        Task<ApiResponse<List<CatalogDto>>> GetGenders();
        #endregion

        #region LinkageTypes
        Task<ApiResponse<string>> InsertLinkageTypeAsync(CatalogDto catalogDto);
        Task<ApiResponse<string>> UpdateLinkageTypeAsync(CatalogDto catalogDto);
        Task<ApiResponse<List<CatalogDto>>> GetLinkageTypes();
        #endregion

        #region Relationships
        Task<ApiResponse<string>> InsertRelationshipAsync(CatalogDto catalogDto);
        Task<ApiResponse<string>> UpdateRelationshipAsync(CatalogDto catalogDto);
        Task<ApiResponse<List<CatalogDto>>> GetRelationships();
        #endregion

        #region PaymentMethods
        Task<ApiResponse<string>> InsertPaymentMethodAsync(CatalogDto catalogDto);
        Task<ApiResponse<string>> UpdatePaymentMethodAsync(CatalogDto catalogDto);
        Task<ApiResponse<List<CatalogDto>>> GetPaymentMethods();
        #endregion
    }
}
