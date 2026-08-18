using DevQuest.Models;

namespace DevQuest.Services
{
    public class QuestService
    {
        private readonly FirestoreService _firestore;
        private readonly XPService _xpService;

        public QuestService(
            FirestoreService firestore,
            XPService xpService)
        {
            _firestore = firestore;
            _xpService = xpService;
        }
        // =====================================================
        // UPDATE CODING QUEST
        // =====================================================

        public async Task UpdateCodingQuestAsync(
            string developerId,
            string challengeId)
        {
            // TODO:
            // Update quest progress

            await Task.CompletedTask;
        }

        // =====================================================
        // GENERATE DAILY QUESTS
        // =====================================================

        public async Task GenerateDailyQuestsAsync(string developerId)
        {
            var existing =
                await _firestore.GetDailyQuestsAsync(developerId);

            if (existing.Any(q =>
                q.QuestDate.Date == DateTime.UtcNow.Date))
            {
                return;
            }

            List<DailyQuest> quests = new()
            {
                new DailyQuest
                {
                    DeveloperId = developerId,
                    Title = "Make 3 GitHub Commits",
                    Description = "Push three commits today.",
                    QuestType = "Commit",
                    Difficulty = "Easy",
                    TargetProgress = 3,
                    XPReward = 150
                },

                new DailyQuest
                {
                    DeveloperId = developerId,
                    Title = "Solve 2 Challenges",
                    Description = "Complete two coding challenges.",
                    QuestType = "Challenge",
                    Difficulty = "Medium",
                    TargetProgress = 2,
                    XPReward = 250
                },

                new DailyQuest
                {
                    DeveloperId = developerId,
                    Title = "Review a Pull Request",
                    Description = "Complete one code review.",
                    QuestType = "CodeReview",
                    Difficulty = "Easy",
                    TargetProgress = 1,
                    XPReward = 100
                }
            };

            foreach (var quest in quests)
            {
                await _firestore.AddDailyQuestAsync(quest);
            }
        }

        // =====================================================
        // UPDATE QUEST PROGRESS
        // =====================================================

        public async Task UpdateQuestProgressAsync(
            Developer developer,
            string questType,
            int amount = 1)
        {
            List<DailyQuest> quests =
                await _firestore.GetDailyQuestsAsync(
                    developer.Id);

            foreach (var quest in quests)
            {
                if (quest.IsCompleted)
                    continue;

                if (!quest.QuestType.Equals(
                    questType,
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                quest.CurrentProgress += amount;

                if (quest.CurrentProgress >=
                    quest.TargetProgress)
                {
                    quest.CurrentProgress =
                        quest.TargetProgress;

                    quest.IsCompleted = true;

                    quest.CompletedAt =
                        DateTime.UtcNow;
                }

                await _firestore.UpdateDailyQuestAsync(
                    quest);
            }
        }

        // =====================================================
        // CLAIM REWARD
        // =====================================================

        public async Task ClaimRewardAsync(
            Developer developer,
            string questId)
        {
            var quests =
                await _firestore.GetDailyQuestsAsync(
                    developer.Id);

            var quest =
                quests.FirstOrDefault(x => x.Id == questId);

            if (quest == null)
                return;

            if (!quest.IsCompleted)
                return;

            if (quest.RewardClaimed)
                return;

            _xpService.AwardXP(
                developer,
                quest.XPReward);

            quest.RewardClaimed = true;

            await _firestore.UpdateDeveloperAsync(
                developer);

            await _firestore.UpdateDailyQuestAsync(
                quest);
        }

        // =====================================================
        // RESET DAILY QUESTS
        // =====================================================

        public async Task ResetDailyQuestsAsync(
            string developerId)
        {
            var quests =
                await _firestore.GetDailyQuestsAsync(
                    developerId);

            foreach (var quest in quests)
            {
                await _firestore.DeleteAsync(
                    "DailyQuests",
                    quest.Id);
            }

            await GenerateDailyQuestsAsync(
                developerId);
        }

        // =====================================================
        // COMPLETION %
        // =====================================================

        public int GetCompletionPercentage(
            List<DailyQuest> quests)
        {
            if (quests.Count == 0)
                return 0;

            int completed =
                quests.Count(x => x.IsCompleted);

            return (completed * 100) / quests.Count;
        }

        // =====================================================
        // ALL QUESTS COMPLETED
        // =====================================================

        public bool AllCompleted(
            List<DailyQuest> quests)
        {
            return quests.All(x => x.IsCompleted);
        }

        // =====================================================
        // TOTAL QUEST XP
        // =====================================================

        public int TotalRewardXP(
            List<DailyQuest> quests)
        {
            return quests.Sum(x => x.XPReward);
        }

        // =====================================================
        // GET ACTIVE QUESTS
        // =====================================================

        public async Task<List<DailyQuest>>
            GetActiveQuestsAsync(
            string developerId)
        {
            List<DailyQuest> quests =
                await _firestore
                    .GetDailyQuestsAsync(
                        developerId);

            return quests
                .Where(x => !x.IsCompleted)
                .ToList();
        }

        // =====================================================
        // GET COMPLETED QUESTS
        // =====================================================

        public async Task<List<DailyQuest>>
            GetCompletedQuestsAsync(
            string developerId)
        {
            List<DailyQuest> quests =
                await _firestore
                    .GetDailyQuestsAsync(
                        developerId);

            return quests
                .Where(x => x.IsCompleted)
                .ToList();
        }

        // =====================================================
        // GET QUEST BY ID
        // =====================================================

        public async Task<DailyQuest?>
            GetQuestAsync(
            string developerId,
            string questId)
        {
            List<DailyQuest> quests =
                await _firestore
                    .GetDailyQuestsAsync(
                        developerId);

            return quests
                .FirstOrDefault(x =>
                    x.Id == questId);
        }

        // =====================================================
        // HAS ACTIVE QUESTS
        // =====================================================

        public async Task<bool>
            HasActiveQuestsAsync(
            string developerId)
        {
            return (await GetActiveQuestsAsync(
                developerId))
                .Any();
        }

        // =====================================================
        // CLAIM ALL REWARDS
        // =====================================================

        public async Task ClaimAllRewardsAsync(
            Developer developer)
        {
            List<DailyQuest> quests =
                await _firestore
                    .GetDailyQuestsAsync(
                        developer.Id);

            foreach (DailyQuest quest in quests)
            {
                if (!quest.IsCompleted)
                    continue;

                if (quest.RewardClaimed)
                    continue;

                await ClaimRewardAsync(
                    developer,
                    quest.Id);
            }
        }

        // =====================================================
        // DAILY QUEST STREAK BONUS
        // =====================================================

        public int GetDailyQuestBonus(
            List<DailyQuest> quests)
        {
            if (!AllCompleted(quests))
                return 0;

            return 100;
        }

        // =====================================================
        // TOTAL COMPLETED QUESTS
        // =====================================================

        public int GetCompletedQuestCount(
            List<DailyQuest> quests)
        {
            return quests.Count(x => x.IsCompleted);
        }
    }
}