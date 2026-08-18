using DevQuest.Models;

namespace DevQuest.Services
{
    public class GitHubGameService
    {
        private readonly GitHubStatisticsService _statisticsService;

        private readonly XPService _xpService;

        private readonly LevelService _levelService;

        private readonly AchievementService _achievementService;

        private readonly QuestService _questService;

        private readonly ActivityService _activityService;

        private readonly FirestoreService _firestore;

        public GitHubGameService(
            GitHubStatisticsService statisticsService,
            XPService xpService,
            LevelService levelService,
            AchievementService achievementService,
            QuestService questService,
            ActivityService activityService,
            FirestoreService firestore)
        {
            _statisticsService = statisticsService;

            _xpService = xpService;

            _levelService = levelService;

            _achievementService = achievementService;

            _questService = questService;

            _activityService = activityService;

            _firestore = firestore;
        }

        // =====================================================
        // PROCESS GITHUB ACTIVITY
        // =====================================================

        public async Task ProcessGitHubActivityAsync(
            string developerId)
        {
            GitHubStatistics statistics =
                await _statisticsService
                    .GetDeveloperOverviewAsync(
                        developerId);

            await AwardGitHubXPAsync(
                developerId,
                statistics);

            await UpdateDeveloperLevelAsync(
                developerId);

            await CheckAchievementsAsync(
                developerId);

            await UpdateDailyQuestsAsync(
                developerId);

            await CreateActivityAsync(
                developerId,
                statistics);
        }

        // =====================================================
        // AWARD GITHUB XP
        // =====================================================

        private async Task AwardGitHubXPAsync(
            string developerId,
            GitHubStatistics statistics)
        {
            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        developerId);

            if (developer == null)
                return;

            developer.XP =
                statistics.TotalXPFromGitHub;

            await _firestore
                .UpdateDeveloperAsync(
                    developer);
        }

            // =====================================================
        // UPDATE LEVEL
        // =====================================================

        private async Task UpdateDeveloperLevelAsync(
            string developerId)
        {
            Developer? developer =
                await _firestore.GetDeveloperAsync(
                    developerId);

            if (developer == null)
                return;

            developer =
                _levelService.UpdateDeveloperLevel(
                    developer);

            await _firestore.UpdateDeveloperAsync(
                developer);
        }


        // =====================================================
        // CHECK ACHIEVEMENTS
        // =====================================================

        private async Task CheckAchievementsAsync(
            string developerId)
        {
            Developer? developer =
                await _firestore.GetDeveloperAsync(
                    developerId);

            if (developer == null)
            {
                return;
            }

            await _achievementService
                .CheckAchievementsAsync(
                    developer);
        }
        // =====================================================
        // UPDATE DAILY QUESTS
        // =====================================================

        private async Task UpdateDailyQuestsAsync(
            string developerId)
        {
            await _questService
                .GenerateDailyQuestsAsync(
                    developerId);
        }

        // =====================================================
        // CREATE ACTIVITY
        // =====================================================

        private async Task CreateActivityAsync(
            string developerId,
            GitHubStatistics statistics)
        {
            Developer? developer =
                await _firestore.GetDeveloperAsync(
                    developerId);

            if (developer == null)
                return;

            DeveloperActivity activity =
                _activityService.CreateGitHubActivity(
                    developer,
                    "GitHub Sync Completed",
                    $"Processed {statistics.TotalCommits} commits, " +
                    $"{statistics.TotalPullRequests} pull requests and " +
                    $"{statistics.TotalIssues} issues.",
                    statistics.TotalXPFromGitHub);

            await _firestore.SaveActivityAsync(
                activity);
        }

        // =====================================================
        // GET DEVELOPER XP
        // =====================================================

        public async Task<int>
            GetDeveloperXPAsync(
            string developerId)
        {
            GitHubStatistics statistics =
                await _statisticsService
                    .GetDeveloperOverviewAsync(
                        developerId);

            return statistics.TotalXPFromGitHub;
        }

        // =====================================================
        // GET DEVELOPER LEVEL
        // =====================================================

        public async Task<int>
            GetDeveloperLevelAsync(
            string developerId)
        {
            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        developerId);

            if (developer == null)
                return 1;

            return developer.Level;
        }

        // =====================================================
        // GET CONTRIBUTION STREAK
        // =====================================================

        public async Task<int>
            GetContributionStreakAsync(
            string developerId)
        {
            return await _statisticsService
                .GetContributionStreakAsync(
                    developerId);
        }

        // =====================================================
        // PART 3
        // =====================================================

        // =====================================================
        // GET GAME SUMMARY
        // =====================================================

        public async Task<GitHubStatistics>
            GetGameSummaryAsync(
            string developerId)
        {
            return await _statisticsService
                .GetDeveloperOverviewAsync(
                    developerId);
        }

        // =====================================================
        // GET PLAYER RANK
        // =====================================================

        public async Task<string>
            GetPlayerRankAsync(
            string developerId)
        {
            int xp =
                await GetDeveloperXPAsync(
                    developerId);

            if (xp >= 10000)
                return "Legend";

            if (xp >= 7500)
                return "Master";

            if (xp >= 5000)
                return "Diamond";

            if (xp >= 3000)
                return "Platinum";

            if (xp >= 2000)
                return "Gold";

            if (xp >= 1000)
                return "Silver";

            if (xp >= 500)
                return "Bronze";

            return "Beginner";
        }

        // =====================================================
        // GET PLAYER PROGRESS
        // =====================================================

        public async Task<double>
            GetLevelProgressAsync(
            string developerId)
        {
            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        developerId);

            if (developer == null)
                return 0;

            int currentXP =
                developer.XP;

            int currentLevel =
                developer.Level;

            int currentLevelXP =
                currentLevel * 100;

            int nextLevelXP =
                (currentLevel + 1) * 100;

            return
                ((double)(currentXP - currentLevelXP) /
                (nextLevelXP - currentLevelXP))
                * 100;
        }

        // =====================================================
        // GET GITHUB SCORE
        // =====================================================

        public async Task<int>
            GetGitHubScoreAsync(
            string developerId)
        {
            GitHubStatistics statistics =
                await _statisticsService
                    .GetDeveloperOverviewAsync(
                        developerId);

            int score = 0;

            score += statistics.TotalCommits * 2;

            score += statistics.TotalPullRequests * 10;

            score += statistics.TotalIssues * 5;

            score += statistics.TotalReleases * 20;

            score += statistics.TotalBranches;

            return score;
        }

        // =====================================================
        // GET PRODUCTIVITY RATING
        // =====================================================

        public async Task<string>
            GetProductivityRatingAsync(
            string developerId)
        {
            int score =
                await GetGitHubScoreAsync(
                    developerId);

            if (score >= 2000)
                return "Excellent";

            if (score >= 1200)
                return "Very Good";

            if (score >= 700)
                return "Good";

            if (score >= 300)
                return "Average";

            return "Needs Improvement";
        }

        // =====================================================
        // PART 4
        // =====================================================

        // =====================================================
        // APPLY DAILY BONUS
        // =====================================================

        public async Task<int>
            ApplyDailyBonusAsync(
            string developerId)
        {
            int streak =
                await GetContributionStreakAsync(
                    developerId);

            if (streak < 1)
                return 0;

            int bonus =
                Math.Min(streak * 5, 100);

            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        developerId);

            if (developer == null)
                return 0;

            developer.XP += bonus;

            await _firestore
                .UpdateDeveloperAsync(
                    developer);

            return bonus;
        }

        // =====================================================
        // APPLY WEEKLY BONUS
        // =====================================================

        public async Task<int>
            ApplyWeeklyBonusAsync(
            string developerId)
        {
            GitHubStatistics statistics =
                await _statisticsService
                    .GetDeveloperOverviewAsync(
                        developerId);

            if (statistics.WeekCommits < 25)
                return 0;

            const int bonus = 250;

            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        developerId);

            if (developer == null)
                return 0;

            developer.XP += bonus;

            await _firestore
                .UpdateDeveloperAsync(
                    developer);

            return bonus;
        }

        // =====================================================
        // RESET GITHUB PROGRESS
        // =====================================================

        public async Task ResetGitHubProgressAsync(
            string developerId)
        {
            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        developerId);

            if (developer == null)
                return;

            developer.XP = 0;

            developer.Level = 1;

            developer.Streak = 0;

            await _firestore
                .UpdateDeveloperAsync(
                    developer);
        }

        // =====================================================
        // VALIDATE DEVELOPER
        // =====================================================

        public async Task<bool>
            ValidateDeveloperAsync(
            string developerId)
        {
            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        developerId);

            return developer != null;
        }

        // =====================================================
        // GAME INITIALIZATION
        // =====================================================

        public async Task InitializeGameAsync(
            string developerId)
        {
            bool valid =
                await ValidateDeveloperAsync(
                    developerId);

            if (!valid)
                return;

            await ProcessGitHubActivityAsync(
                developerId);
        }

        // =====================================================
        // FUTURE FEATURES
        // =====================================================

        // AI Coaching

        // XP Multipliers

        // Combo Rewards

        // Seasonal Events

        // Boss Battles

        // Guild System

        // Coding Challenges

        // Prestige Levels

        // Daily Login Rewards

        // Weekly Missions

        // Leaderboard Rewards

        // Team Competitions

        // =====================================================
    }
}