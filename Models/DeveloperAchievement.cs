using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class DeveloperAchievement
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; }
            = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string DeveloperId { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string AchievementId { get; set; }
            = string.Empty;

        // =====================================================
        // ACHIEVEMENT INFORMATION
        // =====================================================

        [FirestoreProperty]
        public string AchievementCode { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Title { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Description { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Category { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Difficulty { get; set; }
            = "Common";

        [FirestoreProperty]
        public string Icon { get; set; }
            = "🏆";

        // =====================================================
        // REWARDS
        // =====================================================

        [FirestoreProperty]
        public int XPReward { get; set; }

        [FirestoreProperty]
        public int CoinReward { get; set; }

        // =====================================================
        // STATUS
        // =====================================================

        [FirestoreProperty]
        public bool IsUnlocked { get; set; }

        [FirestoreProperty]
        public bool RewardClaimed { get; set; }

        // =====================================================
        // PROGRESS
        // =====================================================

        [FirestoreProperty]
        public int CurrentProgress { get; set; }

        [FirestoreProperty]
        public int RequiredProgress { get; set; }

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime? UnlockedAt { get; set; }

        [FirestoreProperty]
        public DateTime? RewardClaimedAt { get; set; }

        // =====================================================
        // HELPER PROPERTIES
        // =====================================================

        
        public bool IsCompleted =>
            CurrentProgress >= RequiredProgress;

      
        public double ProgressPercentage
        {
            get
            {
                if (RequiredProgress <= 0)
                {
                    return 0;
                }

                return (double)CurrentProgress
                    / RequiredProgress
                    * 100;
            }
        }

            public bool IsRare =>
            Difficulty.Equals(
                "Rare",
                StringComparison.OrdinalIgnoreCase);

               public bool IsEpic =>
            Difficulty.Equals(
                "Epic",
                StringComparison.OrdinalIgnoreCase);

               public bool IsLegendary =>
            Difficulty.Equals(
                "Legendary",
                StringComparison.OrdinalIgnoreCase);
    }
}