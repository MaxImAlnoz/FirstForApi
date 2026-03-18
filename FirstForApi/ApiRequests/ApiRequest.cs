using FirstForApi.ApiRequests.Model;
using System.Net.Http;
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

        public async Task<UserListResponse> GetAllUsersAsync()
        {
            var url = "GetAllUsers";
            try
            {
                var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (string.IsNullOrEmpty(content))
                {
                    _logger.LogWarning("Ответ от сервера пуст.");
                    return new UserListResponse();
                }

                var userlist = JsonSerializer.Deserialize<UserListResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                });

                return userlist ?? new UserListResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при запросе");
                return new UserListResponse();
            }
        }


         public async Task<Authorize> UpdateUser(UpdateUserRequest request)
        {
            var url = "UpdateUser";
            var response = await _httpClient.PutAsJsonAsync(url, request);
            try
            {
                var content = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();
                var userUpdate = JsonSerializer.Deserialize<Authorize>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return userUpdate ?? new Authorize();
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Ошибка при запросе: {ex.Message}");
                return new Authorize();
            }
        }

        public async Task<StatusResponse?> DeleteUserAsync(int id)
        {
            var url = $"/DeleteUsers/?user_id={id}";
            var resp = await _httpClient.DeleteAsync(url);
            if (!resp.IsSuccessStatusCode) return null;
            return await resp.Content.ReadFromJsonAsync<StatusResponse>();
        }

        public async Task<StatusResponse?> UpdateUserAsync(User user)
        {
            var url = "/UpdateUser";
            var resp = await _httpClient.PutAsJsonAsync(url, user);
            if (!resp.IsSuccessStatusCode) return null;
            return await resp.Content.ReadFromJsonAsync<StatusResponse>();
        }

        public async Task<MovieListResponse> GetAllMoviesAsync()
        {
            var url = "GetAllMovies";
            try
            {
                var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                if (string.IsNullOrEmpty(content))
                {
                    _logger.LogWarning("Ответ от сервера пуст.");
                    return new MovieListResponse();
                }

                var movielist = JsonSerializer.Deserialize<MovieListResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                });

                return movielist ?? new MovieListResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при запросе");
                return new MovieListResponse();
            }
        }

       



    }
}
