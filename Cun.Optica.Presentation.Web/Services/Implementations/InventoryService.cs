using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Inventory;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Cun.Optica.Presentation.Web.Services.Implementations
{
    public class InventoryService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, IOptions<ApiSettings> apiSettings) : IInventoryService
    {
        #region Globals
        private readonly ApiSettings _apiSettings = apiSettings.Value;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<List<LensTypeDto>>> GetLensType()
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.LensType}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<LensTypeDto>>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<List<LensTypeDto>>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> InsertLensType(LensTypeDto lensTypeDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(lensTypeDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.CreateLens}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> UpdateLensType(LensTypeDto lensTypeDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(lensTypeDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.UpdateLens}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<LensTypeDto>> GetLensTypeById(int idLensType)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.LensById}/{idLensType}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<LensTypeDto>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<LensTypeDto>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<List<GlassesTypeDto>>> GetGlassesType()
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.GlassesType}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<GlassesTypeDto>>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<List<GlassesTypeDto>>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> InsertGlassesType(GlassesTypeDto glassesTypeDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(glassesTypeDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.CreateGlasses}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> UpdateGlassesType(GlassesTypeDto glassesTypeDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(glassesTypeDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.UpdateGlasses}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<GlassesTypeDto>> GetGlassesTypeById(int idGlassesType)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.GlassesById}/{idGlassesType}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<GlassesTypeDto>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<GlassesTypeDto>(false, message);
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
