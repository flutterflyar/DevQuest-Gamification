using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class DailyQuest
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string DeveloperId { get; set; } = string.Empty;

        // =====================================================
        // QUEST INFORMATION
        // =====================================================

        [FirestoreProperty]
        public string Title { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Description { get; set; } = string.Empty;

        // Commit
        // Challenge
        // PullRequest
        // CodeReview
        // Issue
        // XP
        // Level
        // Streak

        [FirestoreProperty]
        public string QuestType { get; set; } = string.Empty;

        // Easy
        // Medium
        // Hard
        // Legendary

        [FirestoreProperty]
        public string Difficulty { get; set; } = "Easy";

        // =====================================================
        // PROGRESS
        // =====================================================

        [FirestoreProperty]
        public int CurrentProgress { get; set; } = 0;

        [FirestoreProperty]
        public int TargetProgress { get; set; } = 1;

        [FirestoreProperty]
        public bool IsCompleted { get; set; } = false;

        [FirestoreProperty]
        public bool RewardClaimed { get; set; } = false;

        // =====================================================
        // REWARDS
        // =====================================================

        [FirestoreProperty]
        public int XPReward { get; set; } = 0;

        [FirestoreProperty]
        public int CoinReward { get; set; } = 0;

        [FirestoreProperty]
        public string BadgeReward { get; set; } = string.Empty;

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime QuestDate { get; set; } = DateTime.UtcNow.Date;

        [FirestoreProperty]
        public DateTime? CompletedAt { get; set; }

        // =====================================================
        // UI HELPERS
        // =====================================================

        public int ProgressPercentage
        {
            get
            {
                if (TargetProgress <= 0)
                    return 0;

                return Math.Min(
                    (CurrentProgress * 100) / TargetProgress,
                    100);
            }
        }
    }
}