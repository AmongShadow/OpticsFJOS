using Cun.Optica.Presentation.Web.Models;
using Cun.Optica.Presentation.Web.Models.Account;
using Cun.Optica.Presentation.Web.Services.Interfaces;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Cun.Optica.Presentation.Web.Services.Implementations
{
    public class UserService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, 
        IOptions<ApiSettings> apiSettings) : IUserService
    {
        #region Globals
        private readonly ApiSettings _apiSettings = apiSettings.Value;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        #endregion

        #region Methods Async
        public async Task<ApiResponse<UserDataDto>> LoginAsync(LoginDto loginRequest)
        {
            var client = httpClientFactory.CreateClient();
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.LoginUrl}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<UserDataDto>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<UserDataDto>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> CreateUser(UserRegisterDto userRegisterDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var generatePass = GeneratedPassword(userRegisterDto.FirstName!, userRegisterDto.DocumentNumber!);

            userRegisterDto.Password = generatePass;
            userRegisterDto.SecretKey = userRegisterDto.SecretKey ?? "";

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(userRegisterDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.CreateUser}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> UpdateUser(UserDataDto userDataDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(userDataDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.UpdateUser}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> UpdatePassword(UserDataDto userDataDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var generatePass = GeneratedPassword(userDataDto.FirstName!, userDataDto.DocumentNumber!);

            userDataDto.Password = generatePass;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(userDataDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.UpdatePassword}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> UpdateProfile(UserDataDto userDataDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            userDataDto.SecretKey = userDataDto.SecretKey ?? "";

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(userDataDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.UpdateProfile}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<string>> UpdateStatusUser(UserDataDto userDataDto)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var content = new StringContent(
                JsonSerializer.Serialize(userDataDto),
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync($"{_apiSettings.BaseUrl}{_apiSettings.UpdateStatusUser}", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<string>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<string>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<UserDataDto>> GetUserByDocument(string numberDocument)
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.UserByDocument}/{numberDocument}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<UserDataDto>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<UserDataDto>(false, message);
            }

            return apiResponse;
        }

        public async Task<ApiResponse<List<UserDataDto>>> GetAllUsers()
        {
            string token = _httpContextAccessor!.HttpContext!.Session.GetString("Token")!;

            var client = httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"{_apiSettings.BaseUrl}{_apiSettings.AllUsers}");
            var responseString = await response.Content.ReadAsStringAsync();

            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<UserDataDto>>>(responseString, GetOptions());

            if (!response.IsSuccessStatusCode || apiResponse == null)
            {
                var message = apiResponse?.Message ?? $"Error HTTP: {(int)response.StatusCode} - {response.ReasonPhrase}";
                return new ApiResponse<List<UserDataDto>>(false, message);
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
