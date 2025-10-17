using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Patient;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Cun.Optica.Presentation.Web.Services.Implementations
{
    public class PatientService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor,
        IOptions<ApiSettings> apiSettings) : IPatientService
    {
        #region Globals
        private readonly ApiSettings _apiSettings = apiSettings.Value;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<List<PatientDataDto>>> GetPatients()
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.AllPatients}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<PatientDataDto>>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<List<PatientDataDto>>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> CreatePatient(PatientRegisterDto patientRegisterDto)
        {
            var generatePass = GeneratedPassword(patientRegisterDto.FirstName!, patientRegisterDto.DocumentNumber!);

            patientRegisterDto.Password = generatePass;
            patientRegisterDto.Profile = 4;
            patientRegisterDto.SecretKey = "";
            
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(patientRegisterDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.CreatePatient}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<PatientDataDto>> GetPatient(int idPatient)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.PatientById}/{idPatient}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<PatientDataDto>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<PatientDataDto>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<PatientDataDto>> UpdatePatient(PatientDataDto patientDataDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(patientDataDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.UpdatePatient}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<PatientDataDto>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<PatientDataDto>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<PatientDataDto>> UpdateStatusPatient(PatientStatusDto patientStatusDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(patientStatusDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.UpdateStatusPatient}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<PatientDataDto>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<PatientDataDto>(false, message);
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

        public string GeneratedPassword(string nombreCompleto, string numeroDocumento)
        {
            var primerNombre = nombreCompleto.Trim().Split(' ')[0];
            var ultimosDigitos = numeroDocumento[^4..];

            return $"{primerNombre}{ultimosDigitos}*";
        }
        #endregion
    }
}
