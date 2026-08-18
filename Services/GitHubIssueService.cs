using DevQuest.Models;
using Octokit;

using GitHubIssueModel = DevQuest.Models.GitHubIssue;
using GitHubRepositoryModel = DevQuest.Models.GitHubRepository;

namespace DevQuest.Services
{
    public class GitHubIssueService
    {
        private readonly FirestoreService _firestore;

        private readonly GitHubService _gitHubService;

        private readonly GitHubRepositoryService _repositoryService;

        public GitHubIssueService(
            FirestoreService firestore,
            GitHubService gitHubService,
            GitHubRepositoryService repositoryService)
        {
            _firestore = firestore;
            _gitHubService = gitHubService;
            _repositoryService = repositoryService;
        }

        // =====================================================
        // CREATE CLIENT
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
        // DOWNLOAD ISSUES
        // =====================================================

        public async Task<List<GitHubIssueModel>>
            DownloadIssuesAsync(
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

            RepositoryIssueRequest request =
                new RepositoryIssueRequest
                {
                    State = ItemStateFilter.All
                };

            IReadOnlyList<Issue> apiIssues =
                await client.Issue
                    .GetAllForRepository(
                        owner,
                        repo,
                        request);

            List<GitHubIssueModel> issues =
                new();

            foreach (Issue apiIssue in apiIssues)
            {
                GitHubIssueModel issue =
                    new GitHubIssueModel
                    {
                        Id = Guid.NewGuid().ToString(),

                        RepositoryId =
                            repository.RepositoryId,

                        DeveloperId =
                            developerId,

                        Number =
                            apiIssue.Number,

                        Title =
                            apiIssue.Title,

                        State =
                            apiIssue.State.StringValue,

                        Url =
                            apiIssue.HtmlUrl,

                        XPGranted = false,

                        UpdatedAt =
                            apiIssue.UpdatedAt?.UtcDateTime
                            ?? DateTime.UtcNow,
                    };

                issues.Add(issue);
            }

            return issues;
        }

        // =====================================================
        // SYNC REPOSITORY
        // =====================================================

        public async Task<List<GitHubIssueModel>>
            SyncRepositoryIssuesAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            List<GitHubIssueModel> issues =
                await DownloadIssuesAsync(
                    developerId,
                    repository);

            foreach (GitHubIssueModel issue in issues)
            {
                bool exists =
                    await _firestore
                        .IssueExistsAsync(
                            repository.RepositoryId,
                            issue.Number);

                if (exists)
                    continue;

                await _firestore
                    .SaveIssueAsync(
                        issue);
            }

            repository.TotalIssues =
                issues.Count;

            await _firestore
                .SaveRepositoryAsync(
                    repository);

            return issues;
        }

        // =====================================================
        // SYNC ALL REPOSITORIES
        // =====================================================

        public async Task<List<GitHubIssueModel>>
            SyncAllRepositoriesAsync(
            string developerId)
        {
            List<GitHubIssueModel> allIssues =
                new();

            List<GitHubRepositoryModel> repositories =
                await GetSelectedRepositoriesAsync(
                    developerId);

            foreach (GitHubRepositoryModel repository
                in repositories)
            {
                List<GitHubIssueModel> issues =
                    await SyncRepositoryIssuesAsync(
                        developerId,
                        repository);

                allIssues.AddRange(issues);
            }

            return allIssues;
        }

        // =====================================================
        // PART 2
        // =====================================================

        // =====================================================
        // SAVE ISSUES
        // =====================================================

        public async Task SaveIssuesAsync(
            List<GitHubIssueModel> issues)
        {
            foreach (GitHubIssueModel issue in issues)
            {
                bool exists =
                    await _firestore
                        .IssueExistsAsync(
                            issue.RepositoryId,
                            issue.Number);

                if (exists)
                    continue;

                await _firestore
                    .SaveIssueAsync(
                        issue);
            }
        }

        // =====================================================
        // GET ALL ISSUES
        // =====================================================

        public async Task<List<GitHubIssueModel>>
            GetIssuesAsync(
            string developerId)
        {
            return await _firestore
                .GetIssuesAsync(
                    developerId);
        }

        // =====================================================
        // GET REPOSITORY ISSUES
        // =====================================================

        public async Task<List<GitHubIssueModel>>
            GetRepositoryIssuesAsync(
            string repositoryId)
        {
            return await _firestore
                .GetRepositoryIssuesAsync(
                    repositoryId);
        }

        // =====================================================
        // GET SINGLE ISSUE
        // =====================================================

        public async Task<GitHubIssueModel?>
            GetIssueAsync(
            string repositoryId,
            int issueNumber)
        {
            List<GitHubIssueModel> issues =
                await GetRepositoryIssuesAsync(
                    repositoryId);

            return issues.FirstOrDefault(
                x => x.Number == issueNumber);
        }

        // =====================================================
        // ISSUE EXISTS
        // =====================================================

        public async Task<bool>
            IssueExistsAsync(
            string repositoryId,
            int issueNumber)
        {
            return await _firestore
                .IssueExistsAsync(
                    repositoryId,
                    issueNumber);
        }

        // =====================================================
        // TOTAL ISSUES
        // =====================================================

        public async Task<int>
            GetIssueCountAsync(
            string developerId)
        {
            return (await GetIssuesAsync(
                developerId)).Count;
        }

        // =====================================================
        // OPEN ISSUES
        // =====================================================

        public async Task<int>
            GetOpenIssueCountAsync(
            string developerId)
        {
            return (await GetIssuesAsync(
                developerId))
                .Count(x =>
                    x.State.Equals(
                        "open",
                        StringComparison.OrdinalIgnoreCase));
        }

        // =====================================================
        // CLOSED ISSUES
        // =====================================================

        public async Task<int>
            GetClosedIssueCountAsync(
            string developerId)
        {
            return (await GetIssuesAsync(
                developerId))
                .Count(x =>
                    x.State.Equals(
                        "closed",
                        StringComparison.OrdinalIgnoreCase));
        }

        // =====================================================
        // RECENT ISSUES
        // =====================================================

        public async Task<List<GitHubIssueModel>>
            GetRecentIssuesAsync(
            string developerId,
            int count = 10)
        {
            return (await GetIssuesAsync(
                developerId))
                .OrderByDescending(x => x.UpdatedAt)
                .Take(count)
                .ToList();
        }

        // =====================================================
        // PART 3
        // =====================================================

        // =====================================================
        // SEARCH ISSUES
        // =====================================================

        public async Task<List<GitHubIssueModel>>
            SearchIssuesAsync(
            string developerId,
            string keyword)
        {
            List<GitHubIssueModel> issues =
                await GetIssuesAsync(
                    developerId);

            if (string.IsNullOrWhiteSpace(keyword))
                return issues;

            keyword = keyword.ToLower();

            return issues
                .Where(x =>

                    x.Title
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.State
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
        // REFRESH REPOSITORY ISSUES
        // =====================================================

        public async Task<List<GitHubIssueModel>>
            RefreshRepositoryIssuesAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            return await SyncRepositoryIssuesAsync(
                developerId,
                repository);
        }

        // =====================================================
        // DELETE ISSUE
        // =====================================================

        public async Task DeleteIssueAsync(
            string issueId)
        {
            await _firestore
                .DeleteIssueAsync(
                    issueId);
        }

        // =====================================================
        // DELETE REPOSITORY ISSUES
        // =====================================================

        public async Task DeleteRepositoryIssuesAsync(
            string repositoryId)
        {
            List<GitHubIssueModel> issues =
                await GetRepositoryIssuesAsync(
                    repositoryId);

            foreach (GitHubIssueModel issue in issues)
            {
                await _firestore
                    .DeleteIssueAsync(
                        issue.Id);
            }
        }

        // =====================================================
        // UPDATE REPOSITORY STATISTICS
        // =====================================================

        public async Task UpdateRepositoryStatisticsAsync(
            GitHubRepositoryModel repository)
        {
            List<GitHubIssueModel> issues =
                await GetRepositoryIssuesAsync(
                    repository.RepositoryId);

            repository.TotalIssues =
                issues.Count;

            repository.UpdatedAt =
                DateTime.UtcNow;

            await _firestore
                .SaveRepositoryAsync(
                    repository);
        }

        // =====================================================
        // VALIDATE ISSUE
        // =====================================================

        public bool ValidateIssue(
            GitHubIssueModel issue)
        {
            if (issue == null)
                return false;

            if (string.IsNullOrWhiteSpace(
                issue.RepositoryId))
                return false;

            if (string.IsNullOrWhiteSpace(
                issue.DeveloperId))
                return false;

            if (string.IsNullOrWhiteSpace(
                issue.Title))
                return false;

            return true;
        }

        // =====================================================
        // ISSUE STATISTICS
        // =====================================================

        public async Task<(int Total, int Open, int Closed)>
            GetIssueStatisticsAsync(
            string developerId)
        {
            int total =
                await GetIssueCountAsync(
                    developerId);

            int open =
                await GetOpenIssueCountAsync(
                    developerId);

            int closed =
                await GetClosedIssueCountAsync(
                    developerId);

            return (total, open, closed);
        }

        // =====================================================
        // FUTURE FEATURES
        // =====================================================

        // AI Issue Classification

        // Bug Detection

        // Priority Detection

        // Duplicate Issue Detection

        // Issue Recommendations

        // Issue Assignment Suggestions

        // Issue Difficulty Prediction

        // Issue Timeline

        // Issue Heatmap

        // =====================================================
    }
}