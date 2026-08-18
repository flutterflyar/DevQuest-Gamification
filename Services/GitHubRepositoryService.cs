using DevQuest.Models;
using Octokit;

namespace DevQuest.Services
{
    public class GitHubRepositoryService
    {
        private readonly FirestoreService _firestore;

        private readonly GitHubService _gitHubService;

        public GitHubRepositoryService(
            FirestoreService firestore,
            GitHubService gitHubService)
        {
            _firestore = firestore;

            _gitHubService = gitHubService;
        }

        // =====================================================
        // CREATE CLIENT
        // =====================================================

        private async Task<GitHubClient?>
            CreateClientAsync(
            string developerId)
        {
            return await _gitHubService
                .GetGitHubClientAsync(
                    developerId);
        }

        // =====================================================
        // GET CONNECTION
        // =====================================================

        private async Task<GitHubConnection?>
            GetConnectionAsync(
            string developerId)
        {
            return await _gitHubService
                .GetConnectionAsync(
                    developerId);
        }

        // =====================================================
        // DOWNLOAD REPOSITORIES
        // =====================================================

        public async Task<List<GitHubRepository>>
            GetRepositoriesFromGitHubAsync(
            string developerId)
        {
            GitHubClient? client =
                await CreateClientAsync(
                    developerId);

            if (client == null)
                return new();

            IReadOnlyList<Repository> repositories =
                await client.Repository
                    .GetAllForCurrent();

            List<GitHubRepository> result =
                new();

            foreach (Repository repository in repositories)
            {
                result.Add(new GitHubRepository
                {
                    Id = Guid.NewGuid().ToString(),

                    RepositoryId =
                        repository.Id.ToString(),

                    DeveloperId =
                        developerId,

                    RepositoryName =
                        repository.Name,

                    FullName =
                        repository.FullName,

                    Description =
                        repository.Description
                        ?? string.Empty,

                    Url =
                        repository.Url,

                    HtmlUrl =
                        repository.HtmlUrl,

                    CloneUrl =
                        repository.CloneUrl,

                    DefaultBranch =
                        repository.DefaultBranch,

                    Language =
                        repository.Language
                        ?? string.Empty,

                    License =
                        repository.License?.Name
                        ?? string.Empty,

                    IsPrivate =
                        repository.Private,

                    IsFork =
                        repository.Fork,

                    IsArchived =
                        repository.Archived,

                    IsTemplate =
                        repository.IsTemplate,

                    

                    Stars =
                        repository.StargazersCount,

                    Forks =
                        repository.ForksCount,

                    Watchers =
                        repository.WatchersCount,

                    Subscribers = 0,

                    OpenIssues =
                        repository.OpenIssuesCount,

                     Size =
                        repository.Size,

                    CreatedAt =
                        repository.CreatedAt.UtcDateTime,

                    UpdatedAt =
                        repository.UpdatedAt.UtcDateTime,

                    PushedAt =
                        repository.PushedAt?.UtcDateTime
                        ?? DateTime.UtcNow,

                    LastSyncAt =
                        DateTime.UtcNow,

                    IsSynced = true
                });
            }

            return result;
        }

        // =====================================================
        // SYNC REPOSITORIES
        // =====================================================

        public async Task<List<GitHubRepository>>
            SyncRepositoriesAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesFromGitHubAsync(
                    developerId);

            foreach (GitHubRepository repository
                in repositories)
            {
                await _firestore
                    .SaveRepositoryAsync(
                        repository);
            }

            await _gitHubService
                .UpdateLastSyncAsync(
                    developerId);

            return repositories;
        }

        // =====================================================
        // PART 2
        // =====================================================

        // =====================================================
        // GET ALL REPOSITORIES
        // =====================================================

        public async Task<List<GitHubRepository>>
            GetRepositoriesAsync(
            string developerId)
        {
            return await _firestore
                .GetRepositoriesAsync(
                    developerId);
        }

        // =====================================================
        // GET REPOSITORY BY ID
        // =====================================================

        public async Task<GitHubRepository?>
            GetRepositoryAsync(
            string repositoryId)
        {
            return await _firestore
                .GetRepositoryAsync(
                    repositoryId);
        }

        // =====================================================
        // GET SELECTED REPOSITORIES
        // =====================================================

        public async Task<List<GitHubRepository>>
            GetSelectedRepositoriesAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .Where(x => x.IsSelected)
                .ToList();
        }

        // =====================================================
        // SELECT REPOSITORY
        // =====================================================

        public async Task SelectRepositoryAsync(
            string repositoryId)
        {
            GitHubRepository? repository =
                await GetRepositoryAsync(
                    repositoryId);

            if (repository == null)
                return;

            repository.IsSelected = true;

            await _firestore
                .SaveRepositoryAsync(
                    repository);
        }

        // =====================================================
        // UNSELECT REPOSITORY
        // =====================================================

        public async Task UnselectRepositoryAsync(
            string repositoryId)
        {
            GitHubRepository? repository =
                await GetRepositoryAsync(
                    repositoryId);

            if (repository == null)
                return;

            repository.IsSelected = false;

            await _firestore
                .SaveRepositoryAsync(
                    repository);
        }

        // =====================================================
        // SELECT ALL REPOSITORIES
        // =====================================================

        public async Task SelectAllRepositoriesAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            foreach (GitHubRepository repository
                in repositories)
            {
                repository.IsSelected = true;

                await _firestore
                    .SaveRepositoryAsync(
                        repository);
            }
        }

        // =====================================================
        // UNSELECT ALL REPOSITORIES
        // =====================================================

        public async Task UnselectAllRepositoriesAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            foreach (GitHubRepository repository
                in repositories)
            {
                repository.IsSelected = false;

                await _firestore
                    .SaveRepositoryAsync(
                        repository);
            }
        }

        // =====================================================
        // DELETE REPOSITORY
        // =====================================================

        public async Task DeleteRepositoryAsync(
            string repositoryId)
        {
            await _firestore
                .DeleteRepositoryAsync(
                    repositoryId);
        }

        // =====================================================
        // DELETE ALL REPOSITORIES
        // =====================================================

        public async Task DeleteAllRepositoriesAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            foreach (GitHubRepository repository
                in repositories)
            {
                await _firestore
                    .DeleteRepositoryAsync(
                        repository.Id);
            }
        }

        // =====================================================
        // REPOSITORY EXISTS
        // =====================================================

        public async Task<bool>
            RepositoryExistsAsync(
            string repositoryId)
        {
            GitHubRepository? repository =
                await GetRepositoryAsync(
                    repositoryId);

            return repository != null;
        }

        // =====================================================
        // PART 3
        // =====================================================

        // =====================================================
        // GET REPOSITORY COUNT
        // =====================================================

        public async Task<int>
            GetRepositoryCountAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories.Count;
        }

        // =====================================================
        // GET PUBLIC REPOSITORY COUNT
        // =====================================================

        public async Task<int>
            GetPublicRepositoryCountAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .Count(x => !x.IsPrivate);
        }

        // =====================================================
        // GET PRIVATE REPOSITORY COUNT
        // =====================================================

        public async Task<int>
            GetPrivateRepositoryCountAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .Count(x => x.IsPrivate);
        }

        // =====================================================
        // GET TOP REPOSITORIES BY STARS
        // =====================================================

        public async Task<List<GitHubRepository>>
            GetTopRepositoriesAsync(
            string developerId,
            int count = 5)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .OrderByDescending(x => x.Stars)
                .ThenByDescending(x => x.Forks)
                .Take(count)
                .ToList();
        }

        // =====================================================
        // SEARCH REPOSITORIES
        // =====================================================

        public async Task<List<GitHubRepository>>
            SearchRepositoriesAsync(
            string developerId,
            string keyword)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            if (string.IsNullOrWhiteSpace(keyword))
                return repositories;

            keyword = keyword.ToLower();

            return repositories
                .Where(x =>

                    x.RepositoryName
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.FullName
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.Description
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.Language
                        .ToLower()
                        .Contains(keyword))
                .ToList();
        }

        // =====================================================
        // GET RECENTLY UPDATED REPOSITORIES
        // =====================================================

        public async Task<List<GitHubRepository>>
            GetRecentlyUpdatedRepositoriesAsync(
            string developerId,
            int count = 5)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .OrderByDescending(x => x.UpdatedAt)
                .Take(count)
                .ToList();
        }

        // =====================================================
        // GET LARGEST REPOSITORIES
        // =====================================================

        public async Task<List<GitHubRepository>>
            GetLargestRepositoriesAsync(
            string developerId,
            int count = 5)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .OrderByDescending(x => x.Size)
                .Take(count)
                .ToList();
        }

        // =====================================================
        // UPDATE REPOSITORY STATISTICS
        // =====================================================

        public async Task UpdateRepositoryStatisticsAsync(
            GitHubRepository repository)
        {
            repository.LastSyncAt =
                DateTime.UtcNow;

            repository.IsSynced = true;

            await _firestore
                .SaveRepositoryAsync(
                    repository);
        }

        // =====================================================
        // PART 4
        // =====================================================

        // =====================================================
        // REFRESH SINGLE REPOSITORY
        // =====================================================

        public async Task<GitHubRepository?>
            RefreshRepositoryAsync(
            string developerId,
            string repositoryId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesFromGitHubAsync(
                    developerId);

            GitHubRepository? repository =
                repositories.FirstOrDefault(x =>
                    x.RepositoryId == repositoryId);

            if (repository == null)
                return null;

            await _firestore.SaveRepositoryAsync(
                repository);

            await _gitHubService.UpdateLastSyncAsync(
                developerId);

            return repository;
        }

        // =====================================================
        // REFRESH ALL REPOSITORIES
        // =====================================================

        public async Task RefreshAllRepositoriesAsync(
            string developerId)
        {
            await SyncRepositoriesAsync(
                developerId);
        }

        // =====================================================
        // GET DEFAULT REPOSITORY
        // =====================================================

        public async Task<GitHubRepository?>
            GetDefaultRepositoryAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .OrderByDescending(x => x.IsSelected)
                .ThenByDescending(x => x.Stars)
                .FirstOrDefault();
        }

        // =====================================================
        // GET REPOSITORY BY GITHUB ID
        // =====================================================

        public async Task<GitHubRepository?>
            GetRepositoryByGitHubIdAsync(
            string developerId,
            string githubRepositoryId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .FirstOrDefault(x =>
                    x.RepositoryId == githubRepositoryId);
        }

        // =====================================================
        // GET REPOSITORY LANGUAGES
        // =====================================================

        public async Task<List<GitHubLanguage>>
            GetRepositoryLanguagesAsync(
            string repositoryId)
        {
            return await _firestore
                .GetLanguagesAsync(
                    repositoryId);
        }

        // =====================================================
        // VALIDATE REPOSITORY
        // =====================================================

        public bool ValidateRepository(
            GitHubRepository repository)
        {
            if (repository == null)
                return false;

            if (string.IsNullOrWhiteSpace(
                repository.RepositoryId))
                return false;

            if (string.IsNullOrWhiteSpace(
                repository.RepositoryName))
                return false;

            return true;
        }

        // =====================================================
        // GET DASHBOARD REPOSITORIES
        // =====================================================

        public async Task<List<GitHubRepository>>
            GetDashboardRepositoriesAsync(
            string developerId,
            int count = 6)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .OrderByDescending(x => x.IsSelected)
                .ThenByDescending(x => x.Stars)
                .ThenByDescending(x => x.UpdatedAt)
                .Take(count)
                .ToList();
        }

        // =====================================================
        // GET MOST ACTIVE REPOSITORY
        // =====================================================

        public async Task<GitHubRepository?>
            GetMostActiveRepositoryAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .OrderByDescending(x => x.TotalCommits)
                .ThenByDescending(x => x.TotalPullRequests)
                .FirstOrDefault();
        }

        // =====================================================
        // GET FAVORITE REPOSITORY
        // =====================================================

        public async Task<GitHubRepository?>
            GetFavoriteRepositoryAsync(
            string developerId)
        {
            List<GitHubRepository> repositories =
                await GetRepositoriesAsync(
                    developerId);

            return repositories
                .OrderByDescending(x => x.Stars)
                .ThenByDescending(x => x.Watchers)
                .FirstOrDefault();
        }

        // =====================================================
        // FUTURE FEATURES
        // =====================================================

        // Sync Repository Languages

        // Repository Insights

        // Repository Health Score

        // AI Repository Review

        // Repository Difficulty Score

        // Repository Recommendations

        // Repository Contribution Graph

        // Repository Activity Heatmap

        // Repository Milestones

        // Repository Code Quality

        // =====================================================
    }
}