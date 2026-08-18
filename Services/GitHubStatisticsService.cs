using DevQuest.Models;

namespace DevQuest.Services
{
    public class GitHubStatisticsService
    {
        private readonly GitHubRepositoryService _repositoryService;

        private readonly GitHubCommitService _commitService;

        private readonly GitHubIssueService _issueService;

        private readonly GitHubPullRequestService _pullRequestService;

        private readonly GitHubReleaseService _releaseService;

        private readonly GitHubBranchService _branchService;

        public GitHubStatisticsService(
            GitHubRepositoryService repositoryService,
            GitHubCommitService commitService,
            GitHubIssueService issueService,
            GitHubPullRequestService pullRequestService,
            GitHubReleaseService releaseService,
            GitHubBranchService branchService)
        {
            _repositoryService = repositoryService;

            _commitService = commitService;

            _issueService = issueService;

            _pullRequestService = pullRequestService;

            _releaseService = releaseService;

            _branchService = branchService;
        }

        // =====================================================
        // BUILD COMPLETE DASHBOARD
        // =====================================================

        public async Task<GitHubStatistics>
            BuildStatisticsAsync(
            string developerId)
        {
            GitHubStatistics statistics =
                new GitHubStatistics
                {
                    DeveloperId =
                        developerId,

                    UpdatedAt =
                        DateTime.UtcNow,

                    LastSync =
                        DateTime.UtcNow
                };

            await LoadRepositoryStatisticsAsync(
                statistics,
                developerId);

            await LoadCommitStatisticsAsync(
                statistics,
                developerId);

            await LoadIssueStatisticsAsync(
                statistics,
                developerId);

            await LoadPullRequestStatisticsAsync(
                statistics,
                developerId);

            await LoadReleaseStatisticsAsync(
                statistics,
                developerId);

            await LoadBranchStatisticsAsync(
                statistics,
                developerId);

            return statistics;
        }

        // =====================================================
        // DASHBOARD
        // =====================================================

        public async Task<GitHubStatistics>
            GetDashboardStatisticsAsync(
            string developerId)
        {
            return await BuildStatisticsAsync(
                developerId);
        }

        // =====================================================
        // REPOSITORY STATISTICS
        // =====================================================

        private async Task
            LoadRepositoryStatisticsAsync(
            GitHubStatistics statistics,
            string developerId)
        {
            List<GitHubRepository> repositories =
                await _repositoryService
                    .GetRepositoriesAsync(
                        developerId);

            statistics.TotalRepositories =
                repositories.Count;

            statistics.PublicRepositories =
                repositories.Count(x => !x.IsPrivate);

            statistics.PrivateRepositories =
                repositories.Count(x => x.IsPrivate);

            statistics.ArchivedRepositories =
                repositories.Count(x => x.IsArchived);
        }

        // =====================================================
        // PUBLIC HELPERS
        // =====================================================

        public async Task<int>
            GetRepositoryCountAsync(
            string developerId)
        {
            return (await _repositoryService
                .GetRepositoriesAsync(
                    developerId))
                .Count;
        }

        public async Task<int>
            GetPublicRepositoryCountAsync(
            string developerId)
        {
            return (await _repositoryService
                .GetRepositoriesAsync(
                    developerId))
                .Count(x => !x.IsPrivate);
        }

        public async Task<int>
            GetPrivateRepositoryCountAsync(
            string developerId)
        {
            return (await _repositoryService
                .GetRepositoriesAsync(
                    developerId))
                .Count(x => x.IsPrivate);
        }

        public async Task<int>
            GetArchivedRepositoryCountAsync(
            string developerId)
        {
            return (await _repositoryService
                .GetRepositoriesAsync(
                    developerId))
                .Count(x => x.IsArchived);
        }

        // =====================================================
        // PART 2
        // =====================================================
        // =====================================================
        // COMMIT STATISTICS
        // =====================================================

        private async Task
            LoadCommitStatisticsAsync(
            GitHubStatistics statistics,
            string developerId)
        {
            List<GitHubCommit> commits =
                await _commitService
                    .GetCommitsAsync(
                        developerId);

            statistics.TotalCommits =
                commits.Count;

            statistics.TodayCommits =
                commits.Count(x =>
                    x.CommitDate.Date ==
                    DateTime.UtcNow.Date);

            statistics.WeekCommits =
                commits.Count(x =>
                    x.CommitDate >=
                    DateTime.UtcNow.AddDays(-7));

            statistics.MonthCommits =
                commits.Count(x =>
                    x.CommitDate >=
                    DateTime.UtcNow.AddDays(-30));

            statistics.TotalAdditions =
                commits.Sum(x => x.Additions);

            statistics.TotalDeletions =
                commits.Sum(x => x.Deletions);

            statistics.TotalChangedFiles =
                commits.Sum(x => x.ChangedFiles);
        }

        // =====================================================
        // ISSUE STATISTICS
        // =====================================================

        private async Task
            LoadIssueStatisticsAsync(
            GitHubStatistics statistics,
            string developerId)
        {
            List<GitHubIssue> issues =
                await _issueService
                    .GetIssuesAsync(
                        developerId);

            statistics.TotalIssues =
                issues.Count;

            statistics.OpenIssues =
                issues.Count(x => x.IsOpen);

            statistics.ClosedIssues =
                issues.Count(x => !x.IsOpen);
        }

        // =====================================================
        // PULL REQUEST STATISTICS
        // =====================================================

        private async Task
            LoadPullRequestStatisticsAsync(
            GitHubStatistics statistics,
            string developerId)
        {
            List<GitHubPullRequest> pullRequests =
                await _pullRequestService
                    .GetPullRequestsAsync(
                        developerId);

            statistics.TotalPullRequests =
                pullRequests.Count;

            statistics.OpenPullRequests =
                pullRequests.Count(x => x.IsOpen);

            statistics.MergedPullRequests =
                pullRequests.Count(x => x.IsMerged);

            statistics.DraftPullRequests =
                pullRequests.Count(x => x.IsDraft);
        }

        // =====================================================
        // PUBLIC HELPERS
        // =====================================================

        public async Task<int>
            GetCommitCountAsync(
            string developerId)
        {
            return (await _commitService
                .GetCommitsAsync(
                    developerId))
                .Count;
        }

        public async Task<int>
            GetIssueCountAsync(
            string developerId)
        {
            return (await _issueService
                .GetIssuesAsync(
                    developerId))
                .Count;
        }

        public async Task<int>
            GetPullRequestCountAsync(
            string developerId)
        {
            return (await _pullRequestService
                .GetPullRequestsAsync(
                    developerId))
                .Count;
        }

        // =====================================================
        // PART 3
        // =====================================================
        // =====================================================
        // RELEASE STATISTICS
        // =====================================================

        private async Task
            LoadReleaseStatisticsAsync(
            GitHubStatistics statistics,
            string developerId)
        {
            List<GitHubRelease> releases =
                await _releaseService
                    .GetDeveloperReleasesAsync(
                        developerId);

            statistics.TotalReleases =
                releases.Count;

            statistics.DraftReleases =
                releases.Count(x => x.IsDraft);

            statistics.Prereleases =
                releases.Count(x => x.IsPrerelease);
        }

        // =====================================================
        // BRANCH STATISTICS
        // =====================================================

        private async Task
            LoadBranchStatisticsAsync(
            GitHubStatistics statistics,
            string developerId)
        {
            List<GitHubBranch> branches =
                await _branchService
                    .GetDeveloperBranchesAsync(
                        developerId);

            statistics.TotalBranches =
                branches.Count;

            statistics.ProtectedBranches =
                branches.Count(x => x.IsProtected);
        }

        // =====================================================
        // WEEKLY CONTRIBUTIONS
        // =====================================================

        public async Task<int>
            GetWeeklyContributionCountAsync(
            string developerId)
        {
            List<GitHubCommit> commits =
                await _commitService
                    .GetCommitsAsync(
                        developerId);

            return commits.Count(x =>
                x.CommitDate >=
                DateTime.UtcNow.AddDays(-7));
        }

        // =====================================================
        // MONTHLY CONTRIBUTIONS
        // =====================================================

        public async Task<int>
            GetMonthlyContributionCountAsync(
            string developerId)
        {
            List<GitHubCommit> commits =
                await _commitService
                    .GetCommitsAsync(
                        developerId);

            return commits.Count(x =>
                x.CommitDate >=
                DateTime.UtcNow.AddDays(-30));
        }

        // =====================================================
        // TODAY CONTRIBUTIONS
        // =====================================================

        public async Task<int>
            GetTodayContributionCountAsync(
            string developerId)
        {
            List<GitHubCommit> commits =
                await _commitService
                    .GetCommitsAsync(
                        developerId);

            return commits.Count(x =>
                x.CommitDate.Date ==
                DateTime.UtcNow.Date);
        }

        // =====================================================
        // LAST CONTRIBUTION
        // =====================================================

        public async Task<DateTime?>
            GetLastContributionAsync(
            string developerId)
        {
            List<GitHubCommit> commits =
                await _commitService
                    .GetCommitsAsync(
                        developerId);

            return commits
                .OrderByDescending(x => x.CommitDate)
                .Select(x => (DateTime?)x.CommitDate)
                .FirstOrDefault();
        }

        // =====================================================
        // MOST ACTIVE REPOSITORY
        // =====================================================

        public async Task<string>
            GetMostActiveRepositoryAsync(
            string developerId)
        {
            List<GitHubCommit> commits =
                await _commitService
                    .GetCommitsAsync(
                        developerId);

            var repository =
                commits
                .GroupBy(x => x.RepositoryName)
                .OrderByDescending(x => x.Count())
                .FirstOrDefault();

            return repository?.Key
                ?? string.Empty;
        }

        // =====================================================
        // ACTIVITY SCORE
        // =====================================================

        public async Task<int>
            GetActivityScoreAsync(
            string developerId)
        {
            int commits =
                await GetCommitCountAsync(
                    developerId);

            int pullRequests =
                await GetPullRequestCountAsync(
                    developerId);

            int issues =
                await GetIssueCountAsync(
                    developerId);

            return
                (commits * 2)
                + (pullRequests * 5)
                + (issues * 3);
        }

        // =====================================================
        // PART 4
        // =====================================================
        // =====================================================
        // REFRESH STATISTICS
        // =====================================================

        public async Task<GitHubStatistics>
            RefreshStatisticsAsync(
            string developerId)
        {
            return await BuildStatisticsAsync(
                developerId);
        }

        // =====================================================
        // GITHUB XP
        // =====================================================

        public async Task<int>
            GetGitHubXPAsync(
            string developerId)
        {
            List<GitHubCommit> commits =
                await _commitService
                    .GetCommitsAsync(
                        developerId);

            List<GitHubIssue> issues =
                await _issueService
                    .GetIssuesAsync(
                        developerId);

            List<GitHubPullRequest> pullRequests =
                await _pullRequestService
                    .GetPullRequestsAsync(
                        developerId);

            List<GitHubRelease> releases =
                await _releaseService
                    .GetDeveloperReleasesAsync(
                        developerId);

            List<GitHubBranch> branches =
                await _branchService
                    .GetDeveloperBranchesAsync(
                        developerId);

            int xp = 0;

            xp += commits.Sum(x => x.XPReward);

            xp += issues.Sum(x => x.XPReward);

            xp += pullRequests.Sum(x => x.XPReward);

            xp += releases.Sum(x => x.XPReward);

            xp += branches.Sum(x => x.XPReward);

            return xp;
        }

        // =====================================================
        // CONTRIBUTION STREAK
        // =====================================================

        public async Task<int>
            GetContributionStreakAsync(
            string developerId)
        {
            List<GitHubCommit> commits =
                await _commitService
                    .GetCommitsAsync(
                        developerId);

            if (!commits.Any())
                return 0;

            List<DateTime> dates =
                commits
                .Select(x => x.CommitDate.Date)
                .Distinct()
                .OrderByDescending(x => x)
                .ToList();

            int streak = 0;

            DateTime current =
                DateTime.UtcNow.Date;

            foreach (DateTime date in dates)
            {
                if (date == current)
                {
                    streak++;

                    current =
                        current.AddDays(-1);
                }
                else
                {
                    break;
                }
            }

            return streak;
        }

        // =====================================================
        // DEVELOPER OVERVIEW
        // =====================================================

        public async Task<GitHubStatistics>
            GetDeveloperOverviewAsync(
            string developerId)
        {
            GitHubStatistics statistics =
                await BuildStatisticsAsync(
                    developerId);

            statistics.TotalXPFromGitHub =
                await GetGitHubXPAsync(
                    developerId);

            statistics.ContributionStreak =
                await GetContributionStreakAsync(
                    developerId);

            return statistics;
        }

        // =====================================================
        // VALIDATE
        // =====================================================

        public bool ValidateStatistics(
            GitHubStatistics statistics)
        {
            if (statistics == null)
                return false;

            if (string.IsNullOrWhiteSpace(
                statistics.DeveloperId))
                return false;

            return true;
        }

        // =====================================================
        // DASHBOARD SUMMARY
        // =====================================================

        public async Task<string>
            GetDashboardSummaryAsync(
            string developerId)
        {
            GitHubStatistics statistics =
                await GetDeveloperOverviewAsync(
                    developerId);

            return
                $"Repositories: {statistics.TotalRepositories} | " +
                $"Commits: {statistics.TotalCommits} | " +
                $"PRs: {statistics.TotalPullRequests} | " +
                $"Issues: {statistics.TotalIssues} | " +
                $"XP: {statistics.TotalXPFromGitHub}";
        }

        // =====================================================
        // FUTURE FEATURES
        // =====================================================

        // AI Productivity Score

        // Weekly Trend Analysis

        // Monthly Trend Analysis

        // Repository Health

        // Language Statistics

        // Coding Heatmap

        // Commit Calendar

        // GitHub Insights

        // Productivity Prediction

        // Team Analytics
    }
}