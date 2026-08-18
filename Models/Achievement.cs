using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class Achievement
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; }
            = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string Code { get; set; }
            = string.Empty;

        // =====================================================
        // BASIC INFORMATION
        // =====================================================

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

        [FirestoreProperty]
        public string BadgeColor { get; set; }
            = "#58A6FF";

        // =====================================================
        // REQUIREMENTS
        // =====================================================

        [FirestoreProperty]
        public string RequirementType { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public int RequirementValue { get; set; }

        // =====================================================
        // REWARDS
        // =====================================================

        [FirestoreProperty]
        public int XPReward { get; set; }

        [FirestoreProperty]
        public int CoinReward { get; set; }

        // =====================================================
        // DISPLAY SETTINGS
        // =====================================================

        [FirestoreProperty]
        public bool IsHidden { get; set; }

        [FirestoreProperty]
        public bool IsSecret { get; set; }

        [FirestoreProperty]
        public bool IsActive { get; set; }
            = true;

        [FirestoreProperty]
        public int DisplayOrder { get; set; }

        // =====================================================
        // STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int UnlockCount { get; set; }

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime UpdatedAt { get; set; }
            = DateTime.UtcNow;

        // =====================================================
        // RUNTIME PROPERTIES
        // =====================================================

        
        public bool IsUnlocked { get; set; }

       
        public DateTime? UnlockedAt { get; set; }

    
        public double CompletionPercentage { get; set; }

        // =====================================================
        // HELPER PROPERTIES
        // =====================================================

 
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