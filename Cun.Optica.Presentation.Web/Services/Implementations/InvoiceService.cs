using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Invoice;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Cun.Optica.Presentation.Web.Services.Implementations
{
    public class InvoiceService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, IOptions<ApiSettings> apiSettings) : IInvoiceService
    {
        #region Globals
        private readonly ApiSettings _apiSettings = apiSettings.Value;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<List<InvoiceDataDto>>> GetInvoices()
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.AllInvoices}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<InvoiceDataDto>>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<List<InvoiceDataDto>>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> CreateInvoice(InvoiceRegisterDto invoiceRegisterDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(invoiceRegisterDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.CreateInvoice}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<List<InvoiceDataDto>>> GetInvoiceByPatient(int idPatient)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.InvoiceByPatient}/{idPatient}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<InvoiceDataDto>>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<List<InvoiceDataDto>>(false, message);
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
