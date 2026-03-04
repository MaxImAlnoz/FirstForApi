using FirstForApi.ApiRequests.Model;
using System.Net.Http.Json;
using System.Text.Json;


namespace FirstForApi.ApiRequests
{
    public class ApiRequest
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiRequest> _logger;

        public ApiRequest(HttpClient httpClient, ILogger<ApiRequest> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<Authorize> Authorize(Login request)
        {
            var url = "Authorize";

            try
            {
                var response = await _httpClient.PostAsJsonAsync(url, request);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();

                var userAdd = JsonSerializer.Deserialize<Authorize>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return userAdd ?? new Authorize();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                return new Authorize();
            }
        }

        public async Task<StatusResponse> RegistrationAsync(AddNewUserRequest request)
        {
            var url = "Registration";

            try
            {
                var response = await _httpClient.PostAsJsonAsync(url, request) ;
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                var useradd = JsonSerializer.Deserialize<StatusResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                });
                return useradd ?? new StatusResponse();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error:{ex.Message}");
                return new StatusResponse();
            }
        }
    }
}
