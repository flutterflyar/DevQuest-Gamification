using System.Text;
using System.Text.Json;

namespace DevQuest.Services
{
    public class FirebaseAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public FirebaseAuthService(IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = new HttpClient();
        }

        // ==========================
        // REGISTER
        // ==========================
        public async Task<string?> RegisterAsync(
            string email,
            string password)
        {
            string apiKey =
                _configuration["Firebase:ApiKey"]!;

            var request = new
            {
                email,
                password,
                returnSecureToken = true
            };

            var response = await _httpClient.PostAsync(
                $"https://identitytoolkit.googleapis.com/v1/accounts:signUp?key={apiKey}",
                new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                var error =
                    await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Firebase Registration Error: {error}");
            }

            var json =
                await response.Content.ReadAsStringAsync();

            using var doc =
                JsonDocument.Parse(json);

            return doc.RootElement
                      .GetProperty("localId")
                      .GetString();
        }

        // ==========================
        // LOGIN
        // ==========================
        public async Task<string?> LoginAsync(
            string email,
            string password)
        {
            string apiKey =
                _configuration["Firebase:ApiKey"]!;

            var request = new
            {
                email,
                password,
                returnSecureToken = true
            };

            var response = await _httpClient.PostAsync(
                $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={apiKey}",
                new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                var error =
                    await response.Content.ReadAsStringAsync();

                throw new Exception(
                    $"Firebase Login Error: {error}");
            }

            var json =
                await response.Content.ReadAsStringAsync();

            using var doc =
                JsonDocument.Parse(json);

            return doc.RootElement
                      .GetProperty("localId")
                      .GetString();
        }
    }
}