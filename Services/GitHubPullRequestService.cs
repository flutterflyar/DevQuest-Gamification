using DevQuest.Models;
using Octokit;

using GitHubRepositoryModel = DevQuest.Models.GitHubRepository;
using GitHubPullRequestModel = DevQuest.Models.GitHubPullRequest;

using GitHubApiPullRequest = Octokit.PullRequest;

namespace DevQuest.Services
{
    public class GitHubPullRequestService
    {
        private readonly FirestoreService _firestore;

        private readonly GitHubService _gitHubService;

        private readonly GitHubRepositoryService _repositoryService;

        public GitHubPullRequestService(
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
        // DOWNLOAD PULL REQUESTS
        // =====================================================

        public async Task<List<GitHubPullRequestModel>>
            DownloadPullRequestsAsync(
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

            PullRequestRequest request =
                new PullRequestRequest
                {
                    State = ItemStateFilter.All
                };

            IReadOnlyList<GitHubApiPullRequest> apiPullRequests =
                await client.PullRequest
                    .GetAllForRepository(
                        owner,
                        repo,
                        request);

            List<GitHubPullRequestModel> pullRequests =
                new();

            foreach (GitHubApiPullRequest apiPullRequest in apiPullRequests)
            {
                GitHubPullRequestModel pullRequest =
                    new GitHubPullRequestModel
                    {
                        Id =
                            Guid.NewGuid().ToString(),

                        DeveloperId =
                            developerId,

                        RepositoryId =
                            repository.RepositoryId,

                        RepositoryName =
                            repository.RepositoryName,

                        PullRequestId =
                            apiPullRequest.Id,

                        Number =
                            apiPullRequest.Number,

                        Title =
                            apiPullRequest.Title,

                        Description =
                            apiPullRequest.Body
                            ?? string.Empty,

                        State =
                            apiPullRequest.State.StringValue,

                        IsOpen =
                            apiPullRequest.State.Value
                            == ItemState.Open,

                        IsMerged =
                            apiPullRequest.Merged,

                        IsDraft =
                            apiPullRequest.Draft,

                        IsLocked =
                            apiPullRequest.Locked,

                        Author =
                            apiPullRequest.User?.Login
                            ?? string.Empty,

                        Assignee =
                            apiPullRequest.Assignee?.Login
                            ?? string.Empty,

                        BaseBranch =
                            apiPullRequest.Base.Ref,

                        HeadBranch =
                            apiPullRequest.Head.Ref,

                        Url =
                            apiPullRequest.Url,

                        HtmlUrl =
                            apiPullRequest.HtmlUrl,

                        Comments =
                            apiPullRequest.Comments,

                        Commits =
                            apiPullRequest.Commits,

                        Additions =
                            apiPullRequest.Additions,

                        Deletions =
                            apiPullRequest.Deletions,

                        ChangedFiles =
                            apiPullRequest.ChangedFiles,

                        XPGranted = false,

                        XPReward = 30,

                        ActivityCreated = false,

                        AchievementChecked = false,

                        QuestProcessed = false,

                        IsProcessed = false,

                        CreatedAt =
    apiPullRequest.CreatedAt.UtcDateTime,

                        UpdatedAt =
    apiPullRequest.UpdatedAt.UtcDateTime,

                        ClosedAt =
    apiPullRequest.ClosedAt?.UtcDateTime,

                        MergedAt =
    apiPullRequest.MergedAt?.UtcDateTime,

                        SyncedAt =
                            DateTime.UtcNow
                    };

                pullRequests.Add(
                    pullRequest);
            }

            return pullRequests;
        }

        // =====================================================
        // SYNC REPOSITORY PULL REQUESTS
        // =====================================================

        public async Task<List<GitHubPullRequestModel>>
            SyncRepositoryPullRequestsAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            List<GitHubPullRequestModel> pullRequests =
                await DownloadPullRequestsAsync(
                    developerId,
                    repository);

            foreach (GitHubPullRequestModel pullRequest
                in pullRequests)
            {
                bool exists =
                    await _firestore
                        .PullRequestExistsAsync(
                            repository.RepositoryId,
                            pullRequest.Number);

                if (exists)
                    continue;

                await _firestore
                    .SavePullRequestAsync(
                        pullRequest);
            }

            repository.TotalPullRequests =
                pullRequests.Count;

            await _firestore
                .SaveRepositoryAsync(
                    repository);

            return pullRequests;
        }

        // =====================================================
        // SYNC ALL REPOSITORIES
        // =====================================================

        public async Task<List<GitHubPullRequestModel>>
            SyncAllRepositoriesAsync(
            string developerId)
        {
            List<GitHubPullRequestModel> allPullRequests =
                new();

            List<GitHubRepositoryModel> repositories =
                await GetSelectedRepositoriesAsync(
                    developerId);

            foreach (GitHubRepositoryModel repository
                in repositories)
            {
                List<GitHubPullRequestModel> pullRequests =
                    await SyncRepositoryPullRequestsAsync(
                        developerId,
                        repository);

                allPullRequests.AddRange(
                    pullRequests);
            }

            return allPullRequests;
        }

        // =====================================================
        // PART 2

        // =====================================================
        // SAVE PULL REQUESTS
        // =====================================================

        public async Task SavePullRequestsAsync(
            List<GitHubPullRequestModel> pullRequests)
        {
            foreach (GitHubPullRequestModel pullRequest
                in pullRequests)
            {
                bool exists =
                    await _firestore
                        .PullRequestExistsAsync(
                            pullRequest.RepositoryId,
                            pullRequest.Number);

                if (exists)
                    continue;

                await _firestore
                    .SavePullRequestAsync(
                        pullRequest);
            }
        }

        // =====================================================
        // GET ALL PULL REQUESTS
        // =====================================================

        public async Task<List<GitHubPullRequestModel>>
            GetPullRequestsAsync(
            string developerId)
        {
            return await _firestore
                .GetPullRequestsAsync(
                    developerId);
        }

        // =====================================================
        // GET REPOSITORY PULL REQUESTS
        // =====================================================

        public async Task<List<GitHubPullRequestModel>>
            GetRepositoryPullRequestsAsync(
            string repositoryId)
        {
            return await _firestore
                .GetRepositoryPullRequestsAsync(
                    repositoryId);
        }

        // =====================================================
        // GET SINGLE PULL REQUEST
        // =====================================================

        public async Task<GitHubPullRequestModel?>
            GetPullRequestAsync(
            string repositoryId,
            int number)
        {
            List<GitHubPullRequestModel> pullRequests =
                await GetRepositoryPullRequestsAsync(
                    repositoryId);

            return pullRequests.FirstOrDefault(
                x => x.Number == number);
        }

        // =====================================================
        // PULL REQUEST EXISTS
        // =====================================================

        public async Task<bool>
            PullRequestExistsAsync(
            string repositoryId,
            int number)
        {
            return await _firestore
                .PullRequestExistsAsync(
                    repositoryId,
                    number);
        }

        // =====================================================
        // GET TOTAL PULL REQUESTS
        // =====================================================

        public async Task<int>
            GetPullRequestCountAsync(
            string developerId)
        {
            return (await GetPullRequestsAsync(
                developerId))
                .Count;
        }

        // =====================================================
        // GET OPEN PULL REQUESTS
        // =====================================================

        public async Task<int>
            GetOpenPullRequestCountAsync(
            string developerId)
        {
            return (await GetPullRequestsAsync(
                developerId))
                .Count(x => x.IsOpen);
        }

        // =====================================================
        // GET MERGED PULL REQUESTS
        // =====================================================

        public async Task<int>
            GetMergedPullRequestCountAsync(
            string developerId)
        {
            return (await GetPullRequestsAsync(
                developerId))
                .Count(x => x.IsMerged);
        }

        // =====================================================
        // GET DRAFT PULL REQUESTS
        // =====================================================

        public async Task<int>
            GetDraftPullRequestCountAsync(
            string developerId)
        {
            return (await GetPullRequestsAsync(
                developerId))
                .Count(x => x.IsDraft);
        }

        // =====================================================
        // GET RECENT PULL REQUESTS
        // =====================================================

        public async Task<List<GitHubPullRequestModel>>
            GetRecentPullRequestsAsync(
            string developerId,
            int count = 10)
        {
            return (await GetPullRequestsAsync(
                developerId))
                .OrderByDescending(x => x.CreatedAt)
                .Take(count)
                .ToList();
        }

        // =====================================================
        // PART 3
        // =====================================================

        // =====================================================
        // SEARCH PULL REQUESTS
        // =====================================================

        public async Task<List<GitHubPullRequestModel>>
            SearchPullRequestsAsync(
            string developerId,
            string keyword)
        {
            List<GitHubPullRequestModel> pullRequests =
                await GetPullRequestsAsync(
                    developerId);

            if (string.IsNullOrWhiteSpace(keyword))
                return pullRequests;

            keyword = keyword.ToLower();

            return pullRequests
                .Where(x =>

                    x.Title
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.Author
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.BaseBranch
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.HeadBranch
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.Number
                        .ToString()
                        .Contains(keyword)

                )
                .ToList();
        }

        // =====================================================
        // REFRESH REPOSITORY PULL REQUESTS
        // =====================================================

        public async Task<List<GitHubPullRequestModel>>
            RefreshRepositoryPullRequestsAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            return await SyncRepositoryPullRequestsAsync(
                developerId,
                repository);
        }

        // =====================================================
        // DELETE PULL REQUEST
        // =====================================================

        public async Task DeletePullRequestAsync(
            string pullRequestId)
        {
            await _firestore
                .DeletePullRequestAsync(
                    pullRequestId);
        }

        // =====================================================
        // DELETE REPOSITORY PULL REQUESTS
        // =====================================================

        public async Task DeleteRepositoryPullRequestsAsync(
            string repositoryId)
        {
            List<GitHubPullRequestModel> pullRequests =
                await GetRepositoryPullRequestsAsync(
                    repositoryId);

            foreach (GitHubPullRequestModel pullRequest
                in pullRequests)
            {
                await _firestore
                    .DeletePullRequestAsync(
                        pullRequest.Id);
            }
        }

        // =====================================================
        // UPDATE REPOSITORY STATISTICS
        // =====================================================

        public async Task UpdateRepositoryStatisticsAsync(
            GitHubRepositoryModel repository)
        {
            List<GitHubPullRequestModel> pullRequests =
                await GetRepositoryPullRequestsAsync(
                    repository.RepositoryId);

            repository.TotalPullRequests =
                pullRequests.Count;

            repository.UpdatedAt =
                DateTime.UtcNow;

            await _firestore
                .SaveRepositoryAsync(
                    repository);
        }

        // =====================================================
        // VALIDATE PULL REQUEST
        // =====================================================

        public bool ValidatePullRequest(
            GitHubPullRequestModel pullRequest)
        {
            if (pullRequest == null)
                return false;

            if (string.IsNullOrWhiteSpace(
                pullRequest.DeveloperId))
                return false;

            if (string.IsNullOrWhiteSpace(
                pullRequest.RepositoryId))
                return false;

            if (string.IsNullOrWhiteSpace(
                pullRequest.Title))
                return false;

            return true;
        }

        // =====================================================
        // PULL REQUEST STATISTICS
        // =====================================================

        public async Task<(int Total, int Open, int Merged, int Draft)>
            GetPullRequestStatisticsAsync(
            string developerId)
        {
            int total =
                await GetPullRequestCountAsync(
                    developerId);

            int open =
                await GetOpenPullRequestCountAsync(
                    developerId);

            int merged =
                await GetMergedPullRequestCountAsync(
                    developerId);

            int draft =
                await GetDraftPullRequestCountAsync(
                    developerId);

            return (
                total,
                open,
                merged,
                draft);
        }

        // =====================================================
        // FUTURE FEATURES
        // =====================================================

        // AI Review Quality

        // Merge Success Prediction

        // Reviewer Statistics

        // Review Time Analysis

        // Pull Request Complexity

        // Code Review Score

        // Auto XP Distribution

        // Auto Achievement Unlock

        // Merge Streak

        // Review Heatmap

        // =====================================================
    }
}
// =====================================================