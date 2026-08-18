using DevQuest.Models;
using Octokit;

using GitHubCommitModel = DevQuest.Models.GitHubCommit;
using GitHubRepositoryModel = DevQuest.Models.GitHubRepository;
using GitHubApiCommit = Octokit.GitHubCommit;

namespace DevQuest.Services
{
    public class GitHubCommitService
    {
        private readonly FirestoreService _firestore;

        private readonly GitHubService _gitHubService;

        private readonly GitHubRepositoryService _repositoryService;

        public GitHubCommitService(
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
                .GetGitHubClientAsync(developerId);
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
        // DOWNLOAD COMMITS FROM GITHUB
        // =====================================================

        public async Task<List<GitHubCommitModel>>
            DownloadCommitsAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            GitHubClient? client =
                await CreateClientAsync(developerId);

            if (client == null)
                return new();

            string[] parts =
                repository.FullName.Split('/');

            if (parts.Length != 2)
                return new();

            string owner = parts[0];

            string repo = parts[1];

            IReadOnlyList<GitHubApiCommit> apiCommits =
                await client.Repository.Commit.GetAll(
                    owner,
                    repo);

            List<GitHubCommitModel> commits = new();
            foreach (GitHubApiCommit apiCommit in apiCommits)
            {
                GitHubCommitModel commit =
                    new GitHubCommitModel
                    {
                        Id = Guid.NewGuid().ToString(),

                        DeveloperId =
                            developerId,

                        RepositoryId =
                            repository.RepositoryId,

                        RepositoryName =
                            repository.RepositoryName,

                        RepositoryFullName =
                            repository.FullName,

                        CommitSha =
                            apiCommit.Sha,

                        Message =
                            apiCommit.Commit.Message,

                        Url =
                            apiCommit.Url,

                        HtmlUrl =
                            apiCommit.HtmlUrl,

                        Branch =
                            repository.DefaultBranch,

                        AuthorName =
                            apiCommit.Commit.Author?.Name
                            ?? string.Empty,

                        AuthorEmail =
                            apiCommit.Commit.Author?.Email
                            ?? string.Empty,

                        CommitterName =
                            apiCommit.Commit.Committer?.Name
                            ?? string.Empty,

                        CommitterEmail =
                            apiCommit.Commit.Committer?.Email
                            ?? string.Empty,

                        CommitDate =
                            apiCommit.Commit.Author?.Date
                                .UtcDateTime
                            ?? DateTime.UtcNow,

                        IsMergeCommit =
                            apiCommit.Parents.Count > 1,

                        IsVerified =
                            apiCommit.Commit.Verification?.Verified
                            ?? false,

                        XPGranted = false,

                        XPReward = 10,

                        ActivityCreated = false,

                        AchievementChecked = false,

                        QuestProcessed = false,

                        IsProcessed = false,

                        SyncedAt =
                            DateTime.UtcNow,

                        CreatedAt =
                            DateTime.UtcNow,

                        UpdatedAt =
                            DateTime.UtcNow
                    };

                commits.Add(commit);
            }

            return commits;
        }

        // =====================================================
        // SYNC SINGLE REPOSITORY
        // =====================================================

        public async Task<List<GitHubCommitModel>>
            SyncRepositoryAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            List<GitHubCommitModel> commits =
                await DownloadCommitsAsync(
                    developerId,
                    repository);

            foreach (GitHubCommitModel commit
                in commits)
            {
                bool exists =
                    await _firestore
                        .CommitExistsAsync(
                            commit.CommitSha);

                if (exists)
                    continue;

                await _firestore
                    .SaveCommitAsync(commit);
            }

            repository.TotalCommits =
                commits.Count;

            repository.LastCommitSync =
                DateTime.UtcNow;

            await _firestore
                .SaveRepositoryAsync(
                    repository);

            return commits;
        }

        // =====================================================
        // SYNC ALL SELECTED REPOSITORIES
        // =====================================================

        public async Task<List<GitHubCommitModel>>
            SyncAllRepositoriesAsync(
            string developerId)
        {
            List<GitHubCommitModel> allCommits =
                new();

            List<GitHubRepositoryModel> repositories =
                await GetSelectedRepositoriesAsync(
                    developerId);

            foreach (GitHubRepositoryModel repository
                in repositories)
            {
                List<GitHubCommitModel> commits =
                    await SyncRepositoryAsync(
                        developerId,
                        repository);

                allCommits.AddRange(commits);
            }

            return allCommits;
        }

        // =====================================================
        // PART 2
        // =====================================================

        // =====================================================
        // SAVE COMMITS
        // =====================================================

        public async Task SaveCommitsAsync(
            List<GitHubCommitModel> commits)
        {
            foreach (GitHubCommitModel commit in commits)
            {
                bool exists =
                    await _firestore.CommitExistsAsync(
                        commit.CommitSha);

                if (exists)
                    continue;

                await _firestore.SaveCommitAsync(
                    commit);
            }
        }

        // =====================================================
        // GET ALL COMMITS
        // =====================================================

        public async Task<List<GitHubCommitModel>>
            GetCommitsAsync(
            string developerId)
        {
            return await _firestore
                .GetCommitsAsync(
                    developerId);
        }

        // =====================================================
        // GET COMMITS OF A REPOSITORY
        // =====================================================

        public async Task<List<GitHubCommitModel>>
            GetRepositoryCommitsAsync(
            string repositoryId)
        {
            return await _firestore
                .GetRepositoryCommitsAsync(
                    repositoryId);
        }

        // =====================================================
        // GET SINGLE COMMIT
        // =====================================================

        public async Task<GitHubCommitModel?>
            GetCommitAsync(
            string commitSha)
        {
            return await _firestore
                .GetCommitAsync(
                    commitSha);
        }

        // =====================================================
        // CHECK COMMIT EXISTS
        // =====================================================

        public async Task<bool>
            CommitExistsAsync(
            string commitSha)
        {
            return await _firestore
                .CommitExistsAsync(
                    commitSha);
        }

        // =====================================================
        // GET LATEST COMMIT
        // =====================================================

        public async Task<GitHubCommitModel?>
            GetLatestCommitAsync(
            string developerId)
        {
            List<GitHubCommitModel> commits =
                await GetCommitsAsync(
                    developerId);

            return commits
                .OrderByDescending(x => x.CommitDate)
                .FirstOrDefault();
        }

        // =====================================================
        // GET REPOSITORY LATEST COMMIT
        // =====================================================

        public async Task<GitHubCommitModel?>
            GetLatestRepositoryCommitAsync(
            string repositoryId)
        {
            List<GitHubCommitModel> commits =
                await GetRepositoryCommitsAsync(
                    repositoryId);

            return commits
                .OrderByDescending(x => x.CommitDate)
                .FirstOrDefault();
        }

        // =====================================================
        // GET TOTAL COMMIT COUNT
        // =====================================================

        public async Task<int>
            GetCommitCountAsync(
            string developerId)
        {
            return (await GetCommitsAsync(
                developerId)).Count;
        }

        // =====================================================
        // GET REPOSITORY COMMIT COUNT
        // =====================================================

        public async Task<int>
            GetRepositoryCommitCountAsync(
            string repositoryId)
        {
            return (await GetRepositoryCommitsAsync(
                repositoryId)).Count;
        }

        // =====================================================
        // GET TODAY COMMIT COUNT
        // =====================================================

        public async Task<int>
            GetTodayCommitCountAsync(
            string developerId)
        {
            DateTime today =
                DateTime.UtcNow.Date;

            return (await GetCommitsAsync(
                developerId))
                .Count(x =>
                    x.CommitDate.Date == today);
        }

        // =====================================================
        // GET THIS WEEK COMMIT COUNT
        // =====================================================

        public async Task<int>
            GetWeekCommitCountAsync(
            string developerId)
        {
            DateTime start =
                DateTime.UtcNow.Date.AddDays(-7);

            return (await GetCommitsAsync(
                developerId))
                .Count(x =>
                    x.CommitDate >= start);
        }

        // =====================================================
        // GET THIS MONTH COMMIT COUNT
        // =====================================================

        public async Task<int>
            GetMonthCommitCountAsync(
            string developerId)
        {
            DateTime start =
                new DateTime(
                    DateTime.UtcNow.Year,
                    DateTime.UtcNow.Month,
                    1);

            return (await GetCommitsAsync(
                developerId))
                .Count(x =>
                    x.CommitDate >= start);
        }

        // =====================================================
        // PART 3
        // =====================================================

        // =====================================================
        // SEARCH COMMITS
        // =====================================================

        public async Task<List<GitHubCommitModel>>
            SearchCommitsAsync(
            string developerId,
            string keyword)
        {
            List<GitHubCommitModel> commits =
                await GetCommitsAsync(
                    developerId);

            if (string.IsNullOrWhiteSpace(keyword))
                return commits;

            keyword = keyword.ToLower();

            return commits
                .Where(x =>

                    x.Message.ToLower().Contains(keyword)

                    ||

                    x.AuthorName.ToLower().Contains(keyword)

                    ||

                    x.RepositoryName.ToLower().Contains(keyword)

                    ||

                    x.CommitSha.ToLower().Contains(keyword)

                )
                .ToList();
        }

        // =====================================================
        // REFRESH REPOSITORY COMMITS
        // =====================================================

        public async Task<List<GitHubCommitModel>>
            RefreshRepositoryCommitsAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            return await SyncRepositoryAsync(
                developerId,
                repository);
        }

        // =====================================================
        // DELETE SINGLE COMMIT
        // =====================================================

        public async Task DeleteCommitAsync(
            string commitId)
        {
            await _firestore
                .DeleteCommitAsync(
                    commitId);
        }

        // =====================================================
        // DELETE REPOSITORY COMMITS
        // =====================================================

        public async Task DeleteRepositoryCommitsAsync(
            string repositoryId)
        {
            List<GitHubCommitModel> commits =
                await GetRepositoryCommitsAsync(
                    repositoryId);

            foreach (GitHubCommitModel commit
                in commits)
            {
                await _firestore
                    .DeleteCommitAsync(
                        commit.Id);
            }
        }

        // =====================================================
        // UPDATE REPOSITORY STATISTICS
        // =====================================================

        public async Task UpdateRepositoryStatisticsAsync(
            GitHubRepositoryModel repository)
        {
            List<GitHubCommitModel> commits =
                await GetRepositoryCommitsAsync(
                    repository.RepositoryId);

            repository.TotalCommits =
                commits.Count;

            repository.LastCommitSync =
                DateTime.UtcNow;

            repository.UpdatedAt =
                DateTime.UtcNow;

            await _firestore
                .SaveRepositoryAsync(
                    repository);
        }

        // =====================================================
        // VALIDATE COMMIT
        // =====================================================

        public bool ValidateCommit(
            GitHubCommitModel commit)
        {
            if (commit == null)
                return false;

            if (string.IsNullOrWhiteSpace(
                commit.CommitSha))
                return false;

            if (string.IsNullOrWhiteSpace(
                commit.RepositoryId))
                return false;

            if (string.IsNullOrWhiteSpace(
                commit.DeveloperId))
                return false;

            return true;
        }

        // =====================================================
        // GET COMMIT STATISTICS
        // =====================================================

        public async Task<(int Total, int Today, int Week, int Month)>
            GetCommitStatisticsAsync(
            string developerId)
        {
            int total =
                await GetCommitCountAsync(
                    developerId);

            int today =
                await GetTodayCommitCountAsync(
                    developerId);

            int week =
                await GetWeekCommitCountAsync(
                    developerId);

            int month =
                await GetMonthCommitCountAsync(
                    developerId);

            return (total, today, week, month);
        }

        // =====================================================
        // FUTURE FEATURES
        // =====================================================

        // Sync Commit Files

        // Sync Changed Files

        // Sync Diff

        // Sync Patch

        // AI Commit Analysis

        // AI Commit Classification

        // Commit Quality Score

        // Commit Difficulty Score

        // Bug Fix Detection

        // Feature Detection

        // Refactoring Detection

        // Code Review Suggestions

        // Productivity Analysis

        // =====================================================
    }
}