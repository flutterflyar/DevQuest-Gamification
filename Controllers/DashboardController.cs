using DevQuest.Models;
using DevQuest.Services;
using DevQuest.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevQuest.Controllers
{
    public class DashboardController : Controller
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;
        private readonly XPService _xpService;
        private readonly ActivityService _activityService;
        private readonly QuestService _questService;
        private readonly AchievementService _achievementService;

        private readonly GitHubStatisticsService _statisticsService;
        private readonly GitHubRepositoryService _repositoryService;
        private readonly GitHubCommitService _commitService;
        private readonly GitHubIssueService _issueService;
        private readonly GitHubPullRequestService _pullRequestService;
        private readonly GitHubReleaseService _releaseService;
        private readonly GitHubBranchService _branchService;

        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public DashboardController(
            FirestoreService firestore,
            XPService xpService,
            ActivityService activityService,
            QuestService questService,
            AchievementService achievementService,
            GitHubStatisticsService statisticsService,
            GitHubRepositoryService repositoryService,
            GitHubCommitService commitService,
            GitHubIssueService issueService,
            GitHubPullRequestService pullRequestService,
            GitHubReleaseService releaseService,
            GitHubBranchService branchService)
        {
            _firestore = firestore;
            _xpService = xpService;
            _activityService = activityService;
            _questService = questService;
            _achievementService = achievementService;

            _statisticsService = statisticsService;
            _repositoryService = repositoryService;
            _commitService = commitService;
            _issueService = issueService;
            _pullRequestService = pullRequestService;
            _releaseService = releaseService;
            _branchService = branchService;
        }

        // =====================================================
        // HELPER
        // =====================================================

        private string? DeveloperId =>
            HttpContext.Session.GetString("DeveloperId");

        private async Task<Developer?> GetCurrentDeveloperAsync()
        {
            if (string.IsNullOrWhiteSpace(DeveloperId))
                return null;

            return await _firestore.GetDeveloperAsync(
                DeveloperId);
        }

        // =====================================================
        // PROCESS GAME ACTION
        // =====================================================

        private async Task<IActionResult> ProcessGameAction(
            string activityType,
            string title,
            string description,
            int xp,
            string questType,
            Action<Developer>? updateDeveloper = null)
        {
            Developer? developer =
                await GetCurrentDeveloperAsync();

            if (developer == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            int previousLevel = developer.Level;

            updateDeveloper?.Invoke(developer);

            _xpService.AwardXP(
                developer,
                xp);

            await _firestore.UpdateDeveloperAsync(
                developer);

            DeveloperActivity activity =
                _activityService.CreateActivity(
                    developer,
                    activityType,
                    title,
                    description,
                    xp);

            await _firestore.AddActivityAsync(
                activity);

            await _questService.UpdateQuestProgressAsync(
                developer,
                questType);

            var unlocked =
                _achievementService.CheckAchievements(
                    developer);

            List<Achievement> opened =
      await _achievementService
          .CheckAchievementsAsync(
              developer);

            if (_xpService.HasLeveledUp(
                previousLevel,
                developer))
            {
                DeveloperActivity levelActivity =
                    _activityService.CreateLevelUpActivity(
                        developer);

                await _firestore.AddActivityAsync(
                    levelActivity);
            }

            TempData["Success"] =
                $"{title} completed! +{xp} XP";

            return RedirectToAction(nameof(Index));
        }

        // =====================================================
        // GITHUB COMMIT
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> Commit()
        {
            return await ProcessGameAction(
                "Commit",
                "GitHub Commit",
                "You pushed a commit to GitHub.",
                XPService.CommitXP,
                "Commit",
                developer =>
                {
                    developer.TotalCommits++;
                });
        }

        // =====================================================
        // EASY CHALLENGE
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> EasyChallenge()
        {
            return await ProcessGameAction(
                "Challenge",
                "Easy Challenge",
                "Completed an easy coding challenge.",
                XPService.EasyChallengeXP,
                "Challenge",
                developer =>
                {
                    developer.TotalChallengesSolved++;
                });
        }

        // =====================================================
        // MEDIUM CHALLENGE
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> MediumChallenge()
        {
            return await ProcessGameAction(
                "Challenge",
                "Medium Challenge",
                "Completed a medium coding challenge.",
                XPService.MediumChallengeXP,
                "Challenge",
                developer =>
                {
                    developer.TotalChallengesSolved++;
                });
        }

        // =====================================================
        // HARD CHALLENGE
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> HardChallenge()
        {
            return await ProcessGameAction(
                "Challenge",
                "Hard Challenge",
                "Completed a hard coding challenge.",
                XPService.HardChallengeXP,
                "Challenge",
                developer =>
                {
                    developer.TotalChallengesSolved++;
                });
        }

        // =====================================================
        // PULL REQUEST
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> PullRequest()
        {
            return await ProcessGameAction(
                "Pull Request",
                "Pull Request",
                "Opened and merged a pull request.",
                XPService.PullRequestXP,
                "CodeReview");
        }

        // =====================================================
        // CODE REVIEW
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> CodeReview()
        {
            return await ProcessGameAction(
                "Code Review",
                "Code Review",
                "Reviewed another developer's code.",
                XPService.CodeReviewXP,
                "CodeReview");
        }

        // =====================================================
        // CLOSE ISSUE
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> CloseIssue()
        {
            return await ProcessGameAction(
                "Issue",
                "Issue Closed",
                "Resolved and closed an issue.",
                XPService.IssueClosedXP,
                "Issue");
        }

        // =====================================================
        // DASHBOARD
        // =====================================================

        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrWhiteSpace(DeveloperId))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            Developer? developer =
                await _firestore.GetDeveloperAsync(
                    DeveloperId);

            if (developer == null)
            {
                HttpContext.Session.Clear();

                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // =====================================================
            // LOAD GAME DATA
            // =====================================================

            List<DeveloperActivity> activities =
                await _firestore.GetDeveloperActivitiesAsync(
                    developer.Id);

            List<DailyQuest> quests =
                await _firestore.GetDailyQuestsAsync(
                    developer.Id);

            List<Achievement> achievements =
                await _firestore.GetAchievementsAsync();

            List<DeveloperAchievement> unlocked =
                await _firestore.GetDeveloperAchievementsAsync(
                    developer.Id);

            List<Developer> leaderboard =
                await _firestore.GetLeaderboardAsync();

            // =====================================================
            // LOAD GITHUB DATA
            // =====================================================

            GitHubConnection? connection = null;

            GitHubStatistics? statistics = null;

            List<GitHubRepository> repositories = new();

            List<GitHubCommit> commits = new();

            List<GitHubIssue> issues = new();

            List<GitHubPullRequest> pullRequests = new();

            List<GitHubRelease> releases = new();

            List<GitHubBranch> branches = new();


            if (developer.GitHubConnected)
            {
                connection =
                    await _firestore.GetGitHubConnectionAsync(
                        developer.Id);

                statistics =
                    await _statisticsService.GetDeveloperOverviewAsync(
                        developer.Id);

                repositories =
                    await _repositoryService.GetRepositoriesAsync(
                        developer.Id);

                commits =
                    await _commitService.GetCommitsAsync(
                        developer.Id);

                issues =
                    await _issueService.GetIssuesAsync(
                        developer.Id);

                pullRequests =
                    await _pullRequestService.GetPullRequestsAsync(
                        developer.Id);

                releases =
                    await _releaseService.GetDeveloperReleasesAsync(
                        developer.Id);

                branches =
                    await _branchService.GetDeveloperBranchesAsync(
                        developer.Id);

            }

            // =====================================================
            // BUILD VIEW MODEL
            // =====================================================

            DashboardViewModel model =
     new DashboardViewModel
     {
         Developer = developer,

         Activities = activities,

         DailyQuests = quests,

         Achievements = achievements,

         UnlockedAchievements = unlocked,

         Leaderboard = leaderboard,

         // ==========================================
         // GITHUB
         // ==========================================

         GitHubConnection = connection,

         GitHubStatistics = statistics,

         Repositories = repositories,

         Commits = commits,

         Issues = issues,

         PullRequests = pullRequests,

         Releases = releases,

         Branches = branches,

         MostActiveRepository =
    statistics?.MostActiveRepository
    ?? string.Empty,

         ContributionStreak =
    statistics?.ContributionStreak
    ?? 0,

         LastSync =
    statistics?.LastSync
    ?? DateTime.UtcNow,
     



         // ==========================================
         // PLAYER
         // ==========================================

         TotalAchievements = achievements.Count,

         UnlockedAchievementsCount = unlocked.Count,

         CompletedDailyQuests =
             quests.Count(x => x.IsCompleted),

         TotalDailyQuests =
             quests.Count,

         DailyStreak =
             developer.Streak


     };

            return View(model);
        }
        // =====================================================
        // PROFILE
        // =====================================================

        public async Task<IActionResult> Profile()
        {
            Developer? developer =
                await GetCurrentDeveloperAsync();

            if (developer == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            return View(developer);
        }

        // =====================================================
        // REFRESH
        // =====================================================

        public IActionResult Refresh()
        {
            return RedirectToAction(
                nameof(Index));
        }

        // =====================================================
        // LEADERBOARD
        // =====================================================

        public async Task<IActionResult> Leaderboard()
        {
            List<Developer> leaderboard =
                await _firestore.GetLeaderboardAsync();

            return View(leaderboard);
        }

        // =====================================================
        // ACTIVITY
        // =====================================================

        public async Task<IActionResult> Activity()
        {
            if (string.IsNullOrWhiteSpace(DeveloperId))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            List<DeveloperActivity> activities =
                await _firestore.GetDeveloperActivitiesAsync(
                    DeveloperId);

            return View(activities);
        }

        // =====================================================
        // ACHIEVEMENTS
        // =====================================================

        public async Task<IActionResult> Achievements()
        {
            if (string.IsNullOrWhiteSpace(DeveloperId))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            List<DeveloperAchievement> achievements =
                await _firestore.GetDeveloperAchievementsAsync(
                    DeveloperId);

            return View(achievements);
        }

        // =====================================================
        // DAILY QUESTS
        // =====================================================

        public async Task<IActionResult> Quests()
        {
            if (string.IsNullOrWhiteSpace(DeveloperId))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            List<DailyQuest> quests =
                await _firestore.GetDailyQuestsAsync(
                    DeveloperId);

            return View(quests);
        }
    }
}