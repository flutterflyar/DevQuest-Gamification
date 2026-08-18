using DevQuest.Models;
using Microsoft.Extensions.Options;
using Octokit;
using System.Net.Http.Headers;
using System.Text.Json;

namespace DevQuest.Services
{
    public class GitHubService
    {
        private readonly GitHubSettings _settings;

        private readonly FirestoreService _firestore;

        private readonly IHttpClientFactory _httpClientFactory;

        public GitHubService(
            IOptions<GitHubSettings> options,
            FirestoreService firestore,
            IHttpClientFactory httpClientFactory)
        {
            _settings = options.Value;

            _firestore = firestore;

            _httpClientFactory = httpClientFactory;
        }

        // =====================================================
        // CREATE GITHUB CLIENT
        // =====================================================

        private GitHubClient CreateClient(
            string accessToken)
        {
            GitHubClient client =
                new GitHubClient(
                    new Octokit.ProductHeaderValue(_settings.ApplicationName));

            client.Credentials =
                new Credentials(accessToken);

            return client;
        }

        // =====================================================
        // GITHUB AUTHORIZATION URL
        // =====================================================

        public string GetAuthorizationUrl(
            string state)
        {
            return
                $"{_settings.AuthorizationUrl}" +
                $"?client_id={_settings.ClientId}" +
                $"&redirect_uri={Uri.EscapeDataString(_settings.RedirectUri)}" +
                $"&scope={Uri.EscapeDataString(_settings.Scopes)}" +
                $"&state={state}";
        }

        // =====================================================
        // EXCHANGE CODE
        // =====================================================

        public async Task<string>
            ExchangeCodeAsync(
            string code)
        {
            HttpClient client =
                _httpClientFactory.CreateClient();

            HttpRequestMessage request =
                new(
                    HttpMethod.Post,
                    _settings.TokenUrl);

            request.Headers.Accept.Add(
                new MediaTypeWithQualityHeaderValue(
                    "application/json"));

            request.Content =
                new FormUrlEncodedContent(
                    new Dictionary<string, string>
                    {
                        { "client_id", _settings.ClientId },

                        { "client_secret", _settings.ClientSecret },

                        { "code", code },

                        { "redirect_uri", _settings.RedirectUri }
                    });

            HttpResponseMessage response =
                await client.SendAsync(
                    request);

            if (!response.IsSuccessStatusCode)
                return string.Empty;

            string json =
                await response.Content
                    .ReadAsStringAsync();

            using JsonDocument document =
                JsonDocument.Parse(json);

            if (!document.RootElement.TryGetProperty(
                "access_token",
                out JsonElement token))
            {
                return string.Empty;
            }

            return token.GetString()
                   ?? string.Empty;
        }

        // =====================================================
        // PART 2
        // =====================================================

        // =====================================================
        // GET CURRENT GITHUB USER
        // =====================================================

        public async Task<GitHubUser>
            GetCurrentUserAsync(
            string accessToken)
        {
            GitHubClient client =
                CreateClient(accessToken);
            Octokit.User user =
    await client.User.Current();

            return new GitHubUser
            {
                Id = user.Id.ToString(),

                Login = user.Login,

                Name = user.Name ?? string.Empty,

                Email = user.Email ?? string.Empty,

                Bio = user.Bio ?? string.Empty,

                Company = user.Company ?? string.Empty,

                Location = user.Location ?? string.Empty,

                Blog = user.Blog ?? string.Empty,

                AvatarUrl = user.AvatarUrl,

                ProfileUrl = user.HtmlUrl,

                Followers = user.Followers,

                Following = user.Following,

                PublicRepositories = user.PublicRepos,

                PublicGists = user.PublicGists,

                GitHubCreatedAt = user.CreatedAt.UtcDateTime,

                SyncedAt = DateTime.UtcNow
            };
        }

        // =====================================================
        // SAVE GITHUB CONNECTION
        // =====================================================

        public async Task SaveConnectionAsync(
            string developerId,
            GitHubUser githubUser,
            string accessToken)
        {
            GitHubConnection connection =
                new GitHubConnection
                {
                    DeveloperId = developerId,

                    GitHubId = githubUser.Id,

                    Username = githubUser.Login,

                    DisplayName = githubUser.Name,

                    Email = githubUser.Email,

                    AvatarUrl = githubUser.AvatarUrl,

                    ProfileUrl = githubUser.ProfileUrl,

                    AccessToken = accessToken,

                    IsConnected = true,

                    ConnectedAt = DateTime.UtcNow,

                    LastSyncAt = DateTime.UtcNow,

                    CreatedAt = DateTime.UtcNow,

                    UpdatedAt = DateTime.UtcNow
                };

            await _firestore
                .SaveGitHubConnectionAsync(
                    connection);
        }

        // =====================================================
        // SAVE GITHUB USER
        // =====================================================

        public async Task SaveGitHubUserAsync(
            string developerId,
            GitHubUser githubUser)
        {
            githubUser.DeveloperId =
                developerId;

            githubUser.SyncedAt =
                DateTime.UtcNow;

            await _firestore
                .SaveGitHubUserAsync(
                    githubUser);
        }

        // =====================================================
        // SAVE COMPLETE GITHUB ACCOUNT
        // =====================================================

        public async Task SaveAccountAsync(
            string developerId,
            GitHubUser githubUser,
            string accessToken)
        {
            await SaveConnectionAsync(
                developerId,
                githubUser,
                accessToken);

            await SaveGitHubUserAsync(
                developerId,
                githubUser);
        }

        // =====================================================
        // PART 3
        // =====================================================

        // =====================================================
        // GET GITHUB CONNECTION
        // =====================================================

        public async Task<GitHubConnection?>
            GetConnectionAsync(
            string developerId)
        {
            return await _firestore
                .GetGitHubConnectionAsync(
                    developerId);
        }

        // =====================================================
        // GET GITHUB USER
        // =====================================================

        public async Task<GitHubUser?>
            GetGitHubUserAsync(
            string developerId)
        {
            return await _firestore
                .GetGitHubUserAsync(
                    developerId);
        }

        // =====================================================
        // IS GITHUB CONNECTED
        // =====================================================

        public async Task<bool>
            IsConnectedAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            if (connection == null)
                return false;

            return connection.IsConnected;
        }

        // =====================================================
        // REFRESH GITHUB PROFILE
        // =====================================================

        public async Task RefreshProfileAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            if (connection == null)
                return;

            GitHubUser githubUser =
                await GetCurrentUserAsync(
                    connection.AccessToken);

            githubUser.DeveloperId =
                developerId;

            await _firestore
                .SaveGitHubUserAsync(
                    githubUser);

            connection.Username =
                githubUser.Login;

            connection.DisplayName =
                githubUser.Name;

            connection.Email =
                githubUser.Email;

            connection.AvatarUrl =
                githubUser.AvatarUrl;

            connection.ProfileUrl =
                githubUser.ProfileUrl;

            connection.LastSyncAt =
                DateTime.UtcNow;

            connection.UpdatedAt =
                DateTime.UtcNow;

            await _firestore
                .UpdateGitHubConnectionAsync(
                    connection);
        }

        // =====================================================
        // DISCONNECT GITHUB
        // =====================================================

        public async Task DisconnectAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            if (connection == null)
                return;

            connection.IsConnected = false;

            connection.AccessToken =
                string.Empty;

            connection.Status =
                "Disconnected";

            connection.UpdatedAt =
                DateTime.UtcNow;

            await _firestore
                .UpdateGitHubConnectionAsync(
                    connection);
        }

        // =====================================================
        // PART 4
        // =====================================================

        // =====================================================
        // GET ACCESS TOKEN
        // =====================================================

        public async Task<string?> GetAccessTokenAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            if (connection == null)
                return null;

            if (!connection.IsConnected)
                return null;

            return connection.AccessToken;
        }

        // =====================================================
        // CREATE AUTHENTICATED GITHUB CLIENT
        // =====================================================

        public async Task<GitHubClient?>
            GetGitHubClientAsync(
            string developerId)
        {
            string? accessToken =
                await GetAccessTokenAsync(
                    developerId);

            if (string.IsNullOrWhiteSpace(accessToken))
                return null;

            return CreateClient(accessToken);
        }

        // =====================================================
        // VALIDATE ACCESS TOKEN
        // =====================================================

        public async Task<bool> ValidateAccessTokenAsync(
            string developerId)
        {
            try
            {
                GitHubClient? client =
                    await GetGitHubClientAsync(
                        developerId);

                if (client == null)
                    return false;

                await client.User.Current();

                return true;
            }
            catch
            {
                return false;
            }
        }

        // =====================================================
        // UPDATE LAST SYNC
        // =====================================================

        public async Task UpdateLastSyncAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            if (connection == null)
                return;

            connection.LastSyncAt =
                DateTime.UtcNow;

            connection.UpdatedAt =
                DateTime.UtcNow;

            await _firestore.UpdateGitHubConnectionAsync(
                connection);
        }

        // =====================================================
        // RECONNECT GITHUB
        // =====================================================

        public async Task ReconnectAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            if (connection == null)
                return;

            connection.IsConnected = true;

            connection.Status = "Connected";

            connection.UpdatedAt =
                DateTime.UtcNow;

            await _firestore.UpdateGitHubConnectionAsync(
                connection);
        }

        // =====================================================
        // DELETE CONNECTION
        // =====================================================

        public async Task DeleteConnectionAsync(
            string developerId)
        {
            await _firestore.DeleteGitHubConnectionAsync(
                developerId);

            await _firestore.DeleteGitHubUserAsync(
                developerId);
        }

        // =====================================================
        // GET GITHUB PROFILE URL
        // =====================================================

        public async Task<string?> GetProfileUrlAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            return connection?.ProfileUrl;
        }

        // =====================================================
        // GET USERNAME
        // =====================================================

        public async Task<string?> GetUsernameAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            return connection?.Username;
        }

        // =====================================================
        // GET AVATAR
        // =====================================================

        public async Task<string?> GetAvatarAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            return connection?.AvatarUrl;
        }
    }
}