using DevQuest.Models;

namespace DevQuest.Services
{
    public class GitHubSyncService
    {
        private readonly GitHubRepositoryService _repositoryService;

        private readonly GitHubCommitService _commitService;

        private readonly GitHubIssueService _issueService;

        private readonly GitHubPullRequestService _pullRequestService;

        private readonly GitHubReleaseService _releaseService;

        private readonly GitHubBranchService _branchService;

        private readonly GitHubStatisticsService _statisticsService;

        private readonly GitHubGameService _gameService;

        private readonly FirestoreService _firestore;

        public GitHubSyncService(
            GitHubRepositoryService repositoryService,
            GitHubCommitService commitService,
            GitHubIssueService issueService,
            GitHubPullRequestService pullRequestService,
            GitHubReleaseService releaseService,
            GitHubBranchService branchService,
            GitHubStatisticsService statisticsService,
            GitHubGameService gameService,
            FirestoreService firestore)
        {
            _repositoryService = repositoryService;

            _commitService = commitService;

            _issueService = issueService;

            _pullRequestService = pullRequestService;

            _releaseService = releaseService;

            _branchService = branchService;

            _statisticsService = statisticsService;

            _gameService = gameService;

            _firestore = firestore;
        }

        // =====================================================
        // FULL GITHUB SYNC
        // =====================================================

        public async Task SyncAsync(
            string developerId)
        {
            await SyncRepositoriesAsync(
                developerId);

            await SyncCommitsAsync(
                developerId);

            await SyncIssuesAsync(
                developerId);

            await SyncPullRequestsAsync(
                developerId);

            await SyncReleasesAsync(
                developerId);

            await SyncBranchesAsync(
                developerId);

            await RefreshStatisticsAsync(
                developerId);

            await ProcessGameAsync(
                developerId);
        }

        // =====================================================
        // PART 2
        // =====================================================
        // =====================================================
        // SYNC REPOSITORIES
        // =====================================================

        private async Task SyncRepositoriesAsync(
            string developerId)
        {
            await _repositoryService
                .SyncRepositoriesAsync(
                    developerId);
        }

        // =====================================================
        // SYNC COMMITS
        // =====================================================

        private async Task SyncCommitsAsync(
            string developerId)
        {
            await _commitService
                .SyncAllRepositoriesAsync(
                    developerId);
        }

        // =====================================================
        // SYNC ISSUES
        // =====================================================

        private async Task SyncIssuesAsync(
            string developerId)
        {
            await _issueService
                .SyncAllRepositoriesAsync(
                    developerId);
        }

        // =====================================================
        // SYNC PULL REQUESTS
        // =====================================================

        private async Task SyncPullRequestsAsync(
            string developerId)
        {
            await _pullRequestService
                .SyncAllRepositoriesAsync(
                    developerId);
        }

        // =====================================================
        // SYNC RELEASES
        // =====================================================

        private async Task SyncReleasesAsync(
            string developerId)
        {
            await _releaseService
                .SyncAllRepositoriesAsync(
                    developerId);
        }

        // =====================================================
        // SYNC BRANCHES
        // =====================================================

        private async Task SyncBranchesAsync(
            string developerId)
        {
            await _branchService
                .SyncAllRepositoriesAsync(
                    developerId);
        }

        // =====================================================
        // PART 3
        // =====================================================
        // =====================================================
        // REFRESH STATISTICS
        // =====================================================

        private async Task RefreshStatisticsAsync(
            string developerId)
        {
            await _statisticsService
                .RefreshStatisticsAsync(
                    developerId);
        }

        // =====================================================
        // PROCESS GAME LOGIC
        // =====================================================

        private async Task ProcessGameAsync(
            string developerId)
        {
            await _gameService
                .ProcessGitHubActivityAsync(
                    developerId);
        }

        // =====================================================
        // GET LAST SYNC
        // =====================================================

        public async Task<DateTime?>
            GetLastSyncAsync(
            string developerId)
        {
            GitHubStatistics statistics =
                await _statisticsService
                    .GetDeveloperOverviewAsync(
                        developerId);

            return statistics.LastSync;
        }

        // =====================================================
        // IS GITHUB CONNECTED
        // =====================================================

        public async Task<bool>
            IsGitHubConnectedAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await _firestore
                    .GetGitHubConnectionAsync(
                        developerId);

            return connection != null;
        }

        // =====================================================
        // GET CONNECTION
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
        // PART 4
        // =====================================================
        // =====================================================
        // QUICK SYNC
        // =====================================================

        public async Task QuickSyncAsync(
            string developerId)
        {
            await SyncRepositoriesAsync(
                developerId);

            await SyncCommitsAsync(
                developerId);

            await RefreshStatisticsAsync(
                developerId);
        }

        // =====================================================
        // FULL REFRESH
        // =====================================================

        public async Task FullRefreshAsync(
            string developerId)
        {
            await SyncAsync(
                developerId);
        }

        // =====================================================
        // VERIFY CONNECTION
        // =====================================================

        public async Task<bool>
            VerifyConnectionAsync(
            string developerId)
        {
            GitHubConnection? connection =
                await GetConnectionAsync(
                    developerId);

            if (connection == null)
                return false;

            if (string.IsNullOrWhiteSpace(
                connection.AccessToken))
                return false;

            return true;
        }

        // =====================================================
        // RESET GITHUB DATA
        // =====================================================

        // =====================================================
        // RESET GITHUB DATA
        // =====================================================

        public async Task ResetGitHubDataAsync(
            string developerId)
        {
            // Reserved for future implementation.
            // Firestore cleanup can be added later if needed.
        }

        // =====================================================
        // RESYNC
        // =====================================================

        public async Task ReSyncAsync(
            string developerId)
        {
            await ResetGitHubDataAsync(
                developerId);

            await SyncAsync(
                developerId);
        }

        // =====================================================
        // GITHUB STATUS
        // =====================================================

        public async Task<string>
            GetStatusAsync(
            string developerId)
        {
            bool connected =
                await IsGitHubConnectedAsync(
                    developerId);

            if (!connected)
                return "Disconnected";

            DateTime? lastSync =
                await GetLastSyncAsync(
                    developerId);

            if (lastSync == null)
                return "Connected";

            return $"Last Sync: {lastSync:yyyy-MM-dd HH:mm}";
        }
    }
}