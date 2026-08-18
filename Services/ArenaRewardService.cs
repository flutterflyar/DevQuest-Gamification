using DevQuest.Models;

namespace DevQuest.Services
{
    public class ArenaRewardService
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;

        private readonly XPService _xpService;

        private readonly LevelService _levelService;

        private readonly AchievementService _achievementService;

        private readonly ActivityService _activityService;

        private readonly QuestService _questService;

        private readonly LeaderboardService _leaderboardService;

        public ArenaRewardService(
            FirestoreService firestore,
            XPService xpService,
            LevelService levelService,
            AchievementService achievementService,
            ActivityService activityService,
            QuestService questService,
            LeaderboardService leaderboardService)
        {
            _firestore = firestore;

            _xpService = xpService;

            _levelService = levelService;

            _achievementService = achievementService;

            _activityService = activityService;

            _questService = questService;

            _leaderboardService = leaderboardService;
        }

        // =====================================================
        // REWARD PLAYER
        // =====================================================

        public async Task RewardAsync(
            Developer developer,
            CodingChallenge challenge,
            ChallengeSubmission submission)
        {
            // ---------------------------------------------
            // Don't reward failed submissions
            // ---------------------------------------------

            if (!submission.Passed)
            {
                return;
            }

            // ---------------------------------------------
            // Don't reward twice
            // ---------------------------------------------

            if (submission.RewardsGranted)
            {
                return;
            }

            // ---------------------------------------------
            // XP
            // ---------------------------------------------

            developer.XP += challenge.XPReward;

            // ---------------------------------------------
            // Coins
            // ---------------------------------------------

            developer.Coins += challenge.CoinReward;

            // ---------------------------------------------
            // Challenge Count
            // ---------------------------------------------

            developer.CompletedChallenges++;

            // ---------------------------------------------
            // Statistics
            // ---------------------------------------------

            developer.TotalChallengesSolved++;

            // ---------------------------------------------
            // Level
            // ---------------------------------------------

            await _levelService.UpdateLevelAsync(
                developer);

            // ---------------------------------------------
            // Quest Progress
            // ---------------------------------------------

            await _questService.UpdateCodingQuestAsync(
                developer.Id,
                challenge.Id);

            // ---------------------------------------------
            // Achievement Check
            // ---------------------------------------------

            await _achievementService.CheckAchievementsAsync(
                developer);

            // ---------------------------------------------
            // Activity Feed
            // ---------------------------------------------

            await _activityService.AddActivityAsync(

                developer.Id,

                $"Completed challenge: {challenge.Title}",

                "Coding Challenge"

            );

            // ---------------------------------------------
            // Leaderboard
            // ---------------------------------------------

            await _leaderboardService.UpdateAsync(
                developer);

            // ---------------------------------------------
            // Save Developer
            // ---------------------------------------------

            await _firestore.UpdateDeveloperAsync(
                developer);

            // ---------------------------------------------
            // Mark Reward Given
            // ---------------------------------------------

            submission.RewardsGranted = true;

            submission.EarnedXP =
                challenge.XPReward;

            submission.EarnedCoins =
                challenge.CoinReward;

            await _firestore.SaveSubmissionAsync(
                submission);
        }
    }
}