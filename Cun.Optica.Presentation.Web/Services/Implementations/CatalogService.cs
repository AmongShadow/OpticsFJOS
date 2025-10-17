using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Catalog;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Cun.Optica.Presentation.Web.Services.Implementations
{
    public class CatalogService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, IOptions<ApiSettings> apiSettings) : ICatalogService
    {
        #region Globals
        private readonly ApiSettings _apiSettings = apiSettings.Value;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        #endregion

        #region Properties
        #endregion

        #region Methods Async
        public async Task<ApiResponse<List<CatalogDto>>> GetCatalogAsync(string relativeUrl)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{relativeUrl}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<CatalogDto>>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<List<CatalogDto>>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> InsertCatalogAsync(string relativeUrl, CatalogDto catalogDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(catalogDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{relativeUrl}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> UpdateCatalogAsync(string relativeUrl, CatalogDto catalogDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(catalogDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{relativeUrl}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }
        #endregion

        #region Methods
        public JsonSerializerOptions GetOptions()
        {
            return new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }
        #endregion
    }
}
