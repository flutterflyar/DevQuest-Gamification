using DevQuest.Models;

namespace DevQuest.Services
{
    public class AchievementService
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService
            _firestore;

        private readonly RewardService
            _rewardService;

        public AchievementService(
            FirestoreService firestore,
            RewardService rewardService)
        {
            _firestore =
                firestore;

            _rewardService =
                rewardService;
        }

        // =====================================================
        // CHECK ACHIEVEMENTS
        // =====================================================

        public async Task<List<Achievement>>
            CheckAchievementsAsync(
            Developer developer)
        {
            List<Achievement>
                newlyUnlocked =
                    new();

            List<Achievement>
                achievements =
                    await _firestore
                        .GetAchievementsAsync();

            List<DeveloperAchievement>
                unlocked =
                    await _firestore
                        .GetDeveloperAchievementsAsync(
                            developer.Id);

            foreach (Achievement achievement
                in achievements)
            {
                bool alreadyUnlocked =
                    unlocked.Any(x =>
                        x.AchievementId ==
                        achievement.Id);

                if (alreadyUnlocked)
                {
                    continue;
                }

                bool completed =
                    CheckRequirement(
                        achievement,
                        developer);

                if (!completed)
                {
                    continue;
                }

                await UnlockAchievementAsync(
                    developer,
                    achievement);

                newlyUnlocked.Add(
                    achievement);
            }

            developer.TotalAchievements +=
                newlyUnlocked.Count;

            await _firestore
                .UpdateDeveloperAsync(
                    developer);

            return newlyUnlocked;
        }
        // =====================================================
        // CHECK REQUIREMENT
        // =====================================================

        private bool CheckRequirement(
            Achievement achievement,
            Developer developer)
        {
            switch (achievement.RequirementType)
            {
                case "Level":

                    return developer.Level >=
                        achievement.RequirementValue;

                case "XP":

                    return developer.XP >=
                        achievement.RequirementValue;

                case "Coins":

                    return developer.Coins >=
                        achievement.RequirementValue;

                case "Challenges":

                    return developer.TotalChallengesSolved >=
                        achievement.RequirementValue;

                case "Commits":

                    return developer.TotalCommits >=
                        achievement.RequirementValue;

                case "Achievements":

                    return developer.TotalAchievements >=
                        achievement.RequirementValue;

                case "Streak":

                    return developer.Streak >=
                        achievement.RequirementValue;

                case "Quests":

                    return developer.CompletedQuests >=
                        achievement.RequirementValue;

                default:

                    return false;
            }
        }
        // =====================================================
        // UNLOCK ACHIEVEMENT
        // =====================================================

        private async Task UnlockAchievementAsync(
            Developer developer,
            Achievement achievement)
        {
            DeveloperAchievement unlocked =
                new DeveloperAchievement
                {
                    DeveloperId =
                        developer.Id,

                    AchievementId =
                        achievement.Id,

                    AchievementCode =
                        achievement.Code,

                    Title =
                        achievement.Title,

                    Description =
                        achievement.Description,

                    Category =
                        achievement.Category,

                    Difficulty =
                        achievement.Difficulty,

                    Icon =
                        achievement.Icon,

                    XPReward =
                        achievement.XPReward,

                    CoinReward =
                        achievement.CoinReward,

                    CurrentProgress =
                        achievement.RequirementValue,

                    RequiredProgress =
                        achievement.RequirementValue,

                    IsUnlocked =
                        true,

                    RewardClaimed =
                        true,

                    CreatedAt =
                        DateTime.UtcNow,

                    UnlockedAt =
                        DateTime.UtcNow,

                    RewardClaimedAt =
                        DateTime.UtcNow
                };

            //--------------------------------------------------
            // SAVE ACHIEVEMENT
            //--------------------------------------------------

            await _firestore
                .SaveDeveloperAchievementAsync(
                    unlocked);

            //--------------------------------------------------
            // GIVE REWARDS
            //--------------------------------------------------

            developer.XP +=
                achievement.XPReward;

            developer.Coins +=
                achievement.CoinReward;

            developer.TotalAchievements++;

            await _firestore
                .UpdateDeveloperAsync(
                    developer);

            //--------------------------------------------------
            // UPDATE ACHIEVEMENT STATISTICS
            //--------------------------------------------------

            achievement.UnlockCount++;

            achievement.UpdatedAt =
                DateTime.UtcNow;

            await _firestore
                .SaveAchievementAsync(
                    achievement);
        }
        // =====================================================
        // GET PLAYER ACHIEVEMENTS
        // =====================================================

        public async Task<List<DeveloperAchievement>>
            GetDeveloperAchievementsAsync(
            string developerId)
        {
            return await _firestore
                .GetDeveloperAchievementsAsync(
                    developerId);
        }

        // =====================================================
        // GET ALL ACHIEVEMENTS
        // =====================================================

        public async Task<List<Achievement>>
            GetAchievementsAsync()
        {
            return await _firestore
                .GetAchievementsAsync();
        }

        // =====================================================
        // HAS ACHIEVEMENT
        // =====================================================

        public async Task<bool>
            HasAchievementAsync(
            string developerId,
            string achievementId)
        {
            List<DeveloperAchievement>
                achievements =
                    await _firestore
                        .GetDeveloperAchievementsAsync(
                            developerId);

            return achievements.Any(x =>
                x.AchievementId ==
                achievementId);
        }

        // =====================================================
        // UNLOCKED COUNT
        // =====================================================

        public async Task<int>
            GetUnlockedCountAsync(
            string developerId)
        {
            List<DeveloperAchievement>
                achievements =
                    await _firestore
                        .GetDeveloperAchievementsAsync(
                            developerId);

            return achievements.Count;
        }

        // =====================================================
        // COMPLETION
        // =====================================================

        public async Task<int>
            GetCompletionPercentageAsync(
            string developerId)
        {
            int unlocked =
                await GetUnlockedCountAsync(
                    developerId);

            int total =
                (await _firestore
                    .GetAchievementsAsync())
                    .Count;

            if (total == 0)
            {
                return 0;
            }

            return (int)
                ((double)unlocked /
                 total * 100);
        }

        // =====================================================
        // RECENT ACHIEVEMENTS
        // =====================================================

        public async Task<List<DeveloperAchievement>>
            GetRecentAchievementsAsync(
            string developerId,
            int count = 5)
        {
            List<DeveloperAchievement>
                achievements =
                    await _firestore
                        .GetDeveloperAchievementsAsync(
                            developerId);

            return achievements
                .OrderByDescending(x =>
                    x.UnlockedAt)
                .Take(count)
                .ToList();
        }

        // =====================================================
        // TOTAL XP REWARDS
        // =====================================================

        public async Task<int>
            GetTotalAchievementXPAsync(
            string developerId)
        {
            List<DeveloperAchievement>
                achievements =
                    await _firestore
                        .GetDeveloperAchievementsAsync(
                            developerId);

            return achievements.Sum(x =>
                x.XPReward);
        }

        // =====================================================
        // TOTAL COIN REWARDS
        // =====================================================

        public async Task<int>
            GetTotalAchievementCoinsAsync(
            string developerId)
        {
            List<DeveloperAchievement>
                achievements =
                    await _firestore
                        .GetDeveloperAchievementsAsync(
                            developerId);

            return achievements.Sum(x =>
                x.CoinReward);
        }

        // =====================================================
        // SEED DEFAULT ACHIEVEMENTS
        // =====================================================

        public async Task SeedAchievementsAsync()
        {
            List<Achievement> achievements =
                await _firestore
                    .GetAchievementsAsync();

            if (achievements.Any())
            {
                return;
            }

            List<Achievement> defaults =
                CreateDefaultAchievements();

            foreach (Achievement achievement
                in defaults)
            {
                await _firestore
                    .SaveAchievementAsync(
                        achievement);
            }
        }

        // =====================================================
        // DEFAULT ACHIEVEMENTS
        // =====================================================

        private List<Achievement>
            CreateDefaultAchievements()
        {
            return new List<Achievement>
            {
                //------------------------------------------------
                // BEGINNER
                //------------------------------------------------

                CreateAchievement(
                    "FIRST_CHALLENGE",
                    "First Challenge",
                    "Complete your first coding challenge.",
                    "Beginner",
                    "🏆",
                    "Challenges",
                    1,
                    100,
                    25),

                CreateAchievement(
                    "LEVEL_5",
                    "Level 5",
                    "Reach Level 5.",
                    "Level",
                    "⭐",
                    "Level",
                    5,
                    200,
                    50),

                CreateAchievement(
                    "LEVEL_10",
                    "Level 10",
                    "Reach Level 10.",
                    "Level",
                    "⭐⭐",
                    "Level",
                    10,
                    500,
                    100),

                CreateAchievement(
                    "FIRST_COMMIT",
                    "First Commit",
                    "Push your first GitHub commit.",
                    "GitHub",
                    "💻",
                    "Commits",
                    1,
                    150,
                    30),

                CreateAchievement(
                    "COMMIT_100",
                    "100 Commits",
                    "Reach 100 commits.",
                    "GitHub",
                    "🚀",
                    "Commits",
                    100,
                    1000,
                    300),

                CreateAchievement(
                    "STREAK_7",
                    "7 Day Streak",
                    "Maintain a 7 day streak.",
                    "Streak",
                    "🔥",
                    "Streak",
                    7,
                    350,
                    75),

                CreateAchievement(
                    "COINS_500",
                    "Treasure Hunter",
                    "Earn 500 coins.",
                    "Coins",
                    "🪙",
                    "Coins",
                    500,
                    250,
                    0),

                CreateAchievement(
                    "XP_10000",
                    "Master Developer",
                    "Earn 10,000 XP.",
                    "XP",
                    "👑",
                    "XP",
                    10000,
                    1500,
                    500)
            };
        }

        // =====================================================
        // CREATE ACHIEVEMENT
        // =====================================================

        private Achievement
            CreateAchievement(
            string code,
            string title,
            string description,
            string category,
            string icon,
            string requirementType,
            int requirementValue,
            int xpReward,
            int coinReward)
        {
            return new Achievement
            {
                Code = code,

                Title = title,

                Description = description,

                Category = category,

                Difficulty = "Common",

                Icon = icon,

                RequirementType =
                    requirementType,

                RequirementValue =
                    requirementValue,

                XPReward =
                    xpReward,

                CoinReward =
                    coinReward,

                IsActive = true,

                DisplayOrder = 0
            };

        }
        // =====================================================
        // CHECK ACHIEVEMENTS (COMPATIBILITY)
        // =====================================================

        public async Task CheckAchievements(
            Developer developer)
        {
            await CheckAchievementsAsync(
                developer);
        }
    }
}