using DevQuest.Models;
using Octokit;

using GitHubReleaseModel = DevQuest.Models.GitHubRelease;
using GitHubRepositoryModel = DevQuest.Models.GitHubRepository;
using GitHubApiRelease = Octokit.Release;

namespace DevQuest.Services
{
    public class GitHubReleaseService
    {
        private readonly FirestoreService _firestore;

        private readonly GitHubService _gitHubService;

        private readonly GitHubRepositoryService _repositoryService;

        public GitHubReleaseService(
            FirestoreService firestore,
            GitHubService gitHubService,
            GitHubRepositoryService repositoryService)
        {
            _firestore = firestore;

            _gitHubService = gitHubService;

            _repositoryService = repositoryService;
        }

        // =====================================================
        // CREATE GITHUB CLIENT
        // =====================================================

        private async Task<GitHubClient?> CreateClientAsync(
            string developerId)
        {
            return await _gitHubService
                .GetGitHubClientAsync(
                    developerId);
        }

        // =====================================================
        // GET SELECTED REPOSITORIES
        // =====================================================

        private async Task<List<GitHubRepositoryModel>>
            GetSelectedRepositoriesAsync(
            string developerId)
        {
            return await _repositoryService
                .GetSelectedRepositoriesAsync(
                    developerId);
        }

        // =====================================================
        // DOWNLOAD RELEASES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            DownloadReleasesAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            GitHubClient? client =
                await CreateClientAsync(
                    developerId);

            if (client == null)
                return new();

            string[] parts =
                repository.FullName.Split('/');

            if (parts.Length != 2)
                return new();

            string owner = parts[0];

            string repo = parts[1];

            IReadOnlyList<GitHubApiRelease> apiReleases =
                await client.Repository.Release
                    .GetAll(
                        owner,
                        repo);

            List<GitHubReleaseModel> releases =
                new();

            foreach (GitHubApiRelease apiRelease
                in apiReleases)
            {
                GitHubReleaseModel release =
                    new GitHubReleaseModel
                    {
                        Id =
                            Guid.NewGuid().ToString(),

                        DeveloperId =
                            developerId,

                        RepositoryId =
                            repository.RepositoryId,

                        RepositoryName =
                            repository.RepositoryName,

                        ReleaseId =
                            apiRelease.Id,

                        TagName =
                            apiRelease.TagName,

                        ReleaseName =
                            apiRelease.Name
                            ?? string.Empty,

                        Description =
                            apiRelease.Body
                            ?? string.Empty,

                        IsDraft =
                            apiRelease.Draft,

                        IsPrerelease =
                            apiRelease.Prerelease,

                        Author =
                            apiRelease.Author?.Login
                            ?? string.Empty,

                        Url =
                            apiRelease.Url,

                        HtmlUrl =
                            apiRelease.HtmlUrl,

                        AssetCount =
                            apiRelease.Assets.Count,

                        XPReward = 50,

                        XPGranted = false,

                        ActivityCreated = false,

                        AchievementChecked = false,

                        QuestProcessed = false,

                        IsProcessed = false,

                        CreatedAt =
                            apiRelease.CreatedAt.DateTime,

                        UpdatedAt =
                            apiRelease.CreatedAt.DateTime,

                        PublishedAt =
                            apiRelease.PublishedAt?.DateTime
                            ?? DateTime.UtcNow,

                        SyncedAt =
                            DateTime.UtcNow
                    };

                releases.Add(
                    release);
            }

            return releases;
        }
        // =====================================================
        // GET DEVELOPER RELEASES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            GetDeveloperReleasesAsync(
            string developerId)
        {
            List<GitHubRepositoryModel> repositories =
                await _repositoryService
                    .GetRepositoriesAsync(
                        developerId);

            List<GitHubReleaseModel> releases =
                new();

            foreach (GitHubRepositoryModel repository
                in repositories)
            {
                releases.AddRange(
                    await _firestore
                        .GetRepositoryReleasesAsync(
                            repository.RepositoryId));
            }

            return releases;
        }
        // =====================================================
        // SYNC REPOSITORY RELEASES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            SyncRepositoryReleasesAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            List<GitHubReleaseModel> releases =
                await DownloadReleasesAsync(
                    developerId,
                    repository);

            foreach (GitHubReleaseModel release
                in releases)
            {
                bool exists =
                    await _firestore
                        .ReleaseExistsAsync(
                            repository.RepositoryId,
                            release.TagName);

                if (exists)
                    continue;

                await _firestore
                    .SaveReleaseAsync(
                        release);
            }

            repository.TotalReleases =
                releases.Count;

            await _firestore
                .SaveRepositoryAsync(
                    repository);

            return releases;
        }

        // =====================================================
        // SYNC ALL REPOSITORIES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            SyncAllRepositoriesAsync(
            string developerId)
        {
            List<GitHubReleaseModel> allReleases =
                new();

            List<GitHubRepositoryModel> repositories =
                await GetSelectedRepositoriesAsync(
                    developerId);

            foreach (GitHubRepositoryModel repository
                in repositories)
            {
                List<GitHubReleaseModel> releases =
                    await SyncRepositoryReleasesAsync(
                        developerId,
                        repository);

                allReleases.AddRange(
                    releases);
            }

            return allReleases;
        }

        // =====================================================
        // PART 2
        // =====================================================
        // =====================================================
        // SAVE RELEASES
        // =====================================================

        public async Task SaveReleasesAsync(
            List<GitHubReleaseModel> releases)
        {
            await _firestore
                .SaveReleasesAsync(
                    releases);
        }

        // =====================================================
        // GET ALL RELEASES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            GetReleasesAsync(
            string repositoryId)
        {
            return await _firestore
                .GetReleasesAsync(
                    repositoryId);
        }

        // =====================================================
        // GET SINGLE RELEASE
        // =====================================================

        public async Task<GitHubReleaseModel?>
            GetReleaseAsync(
            string repositoryId,
            string tagName)
        {
            List<GitHubReleaseModel> releases =
                await GetReleasesAsync(
                    repositoryId);

            return releases.FirstOrDefault(
                x => x.TagName.Equals(
                    tagName,
                    StringComparison.OrdinalIgnoreCase));
        }

        // =====================================================
        // GET RELEASE COUNT
        // =====================================================

        public async Task<int>
            GetReleaseCountAsync(
            string repositoryId)
        {
            return (await GetReleasesAsync(
                repositoryId))
                .Count;
        }

        // =====================================================
        // GET DRAFT RELEASES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            GetDraftReleasesAsync(
            string repositoryId)
        {
            return (await GetReleasesAsync(
                repositoryId))
                .Where(x => x.IsDraft)
                .ToList();
        }

        // =====================================================
        // GET PRERELEASES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            GetPrereleasesAsync(
            string repositoryId)
        {
            return (await GetReleasesAsync(
                repositoryId))
                .Where(x => x.IsPrerelease)
                .ToList();
        }

        // =====================================================
        // GET PUBLISHED RELEASES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            GetPublishedReleasesAsync(
            string repositoryId)
        {
            return (await GetReleasesAsync(
                repositoryId))
                .Where(x =>
                    !x.IsDraft &&
                    !x.IsPrerelease)
                .ToList();
        }

        // =====================================================
        // GET LATEST RELEASE
        // =====================================================

        public async Task<GitHubReleaseModel?>
            GetLatestReleaseAsync(
            string repositoryId)
        {
            return (await GetReleasesAsync(
                repositoryId))
                .OrderByDescending(x => x.PublishedAt)
                .FirstOrDefault();
        }

        // =====================================================
        // SEARCH RELEASES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            SearchReleasesAsync(
            string repositoryId,
            string keyword)
        {
            List<GitHubReleaseModel> releases =
                await GetReleasesAsync(
                    repositoryId);

            if (string.IsNullOrWhiteSpace(keyword))
                return releases;

            keyword = keyword.ToLower();

            return releases
                .Where(x =>

                    x.ReleaseName
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.TagName
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.Description
                        .ToLower()
                        .Contains(keyword)

                )
                .ToList();
        }

        // =====================================================
        // DELETE RELEASE
        // =====================================================

        public async Task DeleteReleaseAsync(
            string releaseId)
        {
            await _firestore
                .DeleteReleaseAsync(
                    releaseId);
        }

        // =====================================================
        // REFRESH RELEASES
        // =====================================================

        public async Task<List<GitHubReleaseModel>>
            RefreshRepositoryReleasesAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            return await SyncRepositoryReleasesAsync(
                developerId,
                repository);
        }

        // =====================================================
        // UPDATE REPOSITORY STATISTICS
        // =====================================================

        public async Task UpdateRepositoryStatisticsAsync(
            GitHubRepositoryModel repository)
        {
            repository.TotalReleases =
                await GetReleaseCountAsync(
                    repository.RepositoryId);

            repository.UpdatedAt =
                DateTime.UtcNow;

            await _firestore
                .SaveRepositoryAsync(
                    repository);
        }

        // =====================================================
        // VALIDATE RELEASE
        // =====================================================

        public bool ValidateRelease(
            GitHubReleaseModel release)
        {
            if (release == null)
                return false;

            if (string.IsNullOrWhiteSpace(
                release.RepositoryId))
                return false;

            if (string.IsNullOrWhiteSpace(
                release.TagName))
                return false;

            return true;
        }

        // =====================================================
        // FUTURE FEATURES
        // =====================================================

        // Release Notes Generator

        // Semantic Version Analyzer

        // Release Frequency

        // Changelog Generator

        // Version Timeline

        // Deployment Statistics

        // XP Bonus For Stable Releases

        // Achievement Unlock

        // Release Dashboard

        // AI Release Summary

        // =====================================================
    }
}