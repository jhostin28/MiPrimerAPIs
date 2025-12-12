using System.Text.Json;

namespace MiPrimerAPI.Services
{
    public class ExternalApiService
    {
        private readonly HttpClient _httpClient;

        public ExternalApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetUsersAsync()
        {
            var response = await _httpClient.GetAsync("https://reqres.in/api/users?page=1");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Error al consumir la API externa de usuarios");

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<List<User>> GetUsersDeserializedAsync()
        {
            var response = await _httpClient.GetAsync("https://reqres.in/api/users?page=1");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var userResponse = JsonSerializer.Deserialize<UserResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return userResponse?.Data ?? new List<User>();
        }
    }

    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string First_Name { get; set; } = string.Empty;
        public string Last_Name { get; set; } = string.Empty;
        public string Avatar { get; set; } = string.Empty;
    }

    public class UserResponse
    {
        public List<User> Data { get; set; } = new List<User>();
    }
}