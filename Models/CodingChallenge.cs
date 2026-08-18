using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class CodingChallenge
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; }
            = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string ChallengeCode { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public int Order { get; set; } = 0;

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
        public string Story { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Instructions { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Category { get; set; }
            = "Programming";

        [FirestoreProperty]
        public string Difficulty { get; set; }
            = "Easy";

        [FirestoreProperty]
        public string Language { get; set; }
            = "C#";

        [FirestoreProperty]
        public string Framework { get; set; }
            = ".NET 10";

        // =====================================================
        // PROGRESSION
        // =====================================================

        [FirestoreProperty]
        public int RequiredLevel { get; set; } = 1;

        [FirestoreProperty]
        public int XPReward { get; set; } = 100;

        [FirestoreProperty]
        public int CoinReward { get; set; } = 25;

        [FirestoreProperty]
        public int BadgeReward { get; set; } = 0;

        [FirestoreProperty]
        public bool UnlockAchievement { get; set; }

        [FirestoreProperty]
        public bool IsBossBattle { get; set; }

        [FirestoreProperty]
        public bool IsDailyChallenge { get; set; }

        [FirestoreProperty]
        public bool IsWeeklyChallenge { get; set; }

        [FirestoreProperty]
        public int EstimatedMinutes { get; set; } = 10;

        // =====================================================
        // PLAYER PROGRESS
        // =====================================================

        [FirestoreProperty]
        public bool IsCompleted { get; set; }

        [FirestoreProperty]
        public bool IsLocked { get; set; }

        [FirestoreProperty]
        public bool IsFavorite { get; set; }

        // =====================================================
        // EDITOR
        // =====================================================

        [FirestoreProperty]
        public string StarterCode { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string TemplateCode { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string SolutionCode { get; set; }
            = string.Empty;
        // =====================================================
        // INPUT / OUTPUT
        // =====================================================

        [FirestoreProperty]
        public string InputDescription { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string OutputDescription { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string SampleInput { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string SampleOutput { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string ExpectedOutput { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Explanation { get; set; }
            = string.Empty;

        // =====================================================
        // TEST CASES
        // =====================================================

        [FirestoreProperty]
        public List<string> TestInputs { get; set; }
            = new();

        [FirestoreProperty]
        public List<string> ExpectedOutputs { get; set; }
            = new();

        [FirestoreProperty]
        public int TotalTestCases { get; set; }

        [FirestoreProperty]
        public int VisibleTestCases { get; set; }

        [FirestoreProperty]
        public int HiddenTestCases { get; set; }

        // =====================================================
        // EXECUTION LIMITS
        // =====================================================

        [FirestoreProperty]
        public int TimeLimitSeconds { get; set; } = 2;

        [FirestoreProperty]
        public int MemoryLimitMB { get; set; } = 256;

        [FirestoreProperty]
        public int MaximumAttempts { get; set; } = 999;

        // =====================================================
        // TAGS
        // =====================================================

        [FirestoreProperty]
        public List<string> Tags { get; set; }
            = new();

        // =====================================================
        // NAVIGATION
        // =====================================================

        [FirestoreProperty]
        public string PreviousChallengeId { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string NextChallengeId { get; set; }
            = string.Empty;

        // =====================================================
        // REWARDS
        // =====================================================

        [FirestoreProperty]
        public int BonusXP { get; set; }

        [FirestoreProperty]
        public int BonusCoins { get; set; }

        [FirestoreProperty]
        public string AchievementId { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string QuestId { get; set; }
            = string.Empty;

        // =====================================================
        // STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int TotalAttempts { get; set; }

        [FirestoreProperty]
        public int TotalCompleted { get; set; }

        [FirestoreProperty]
        public int TotalSuccessfulSubmissions { get; set; }

        [FirestoreProperty]
        public int TotalFailedSubmissions { get; set; }

        [FirestoreProperty]
        public double SuccessRate { get; set; }

        [FirestoreProperty]
        public double AverageExecutionTime { get; set; }

        [FirestoreProperty]
        public double AverageMemoryUsage { get; set; }
        // =====================================================
        // VISIBILITY
        // =====================================================

        [FirestoreProperty]
        public bool IsPublished { get; set; } = true;

        [FirestoreProperty]
        public bool IsActive { get; set; } = true;

        [FirestoreProperty]
        public bool IsFeatured { get; set; }

        [FirestoreProperty]
        public bool IsTutorial { get; set; }

        [FirestoreProperty]
        public bool IsRecommended { get; set; }

        [FirestoreProperty]
        public bool IsHidden { get; set; }

        // =====================================================
        // DAILY / WEEKLY EVENTS
        // =====================================================

        [FirestoreProperty]
        public bool IsDaily { get; set; }

        [FirestoreProperty]
        public bool IsWeekly { get; set; }

        [FirestoreProperty]
        public bool IsMonthly { get; set; }

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime AvailableUntil { get; set; }
    = DateTime.UtcNow.AddYears(100);

        // =====================================================
        // READ-ONLY HELPERS
        // =====================================================


        public bool IsEasy =>
            Difficulty.Equals(
                "Easy",
                StringComparison.OrdinalIgnoreCase);

        
        public bool IsMedium =>
            Difficulty.Equals(
                "Medium",
                StringComparison.OrdinalIgnoreCase);

        public bool IsHard =>
            Difficulty.Equals(
                "Hard",
                StringComparison.OrdinalIgnoreCase);

     
        public bool IsBoss =>
            Difficulty.Equals(
                "Boss",
                StringComparison.OrdinalIgnoreCase);

        
        public bool HasNextChallenge =>
            !string.IsNullOrWhiteSpace(
                NextChallengeId);

       
        public bool HasPreviousChallenge =>
            !string.IsNullOrWhiteSpace(
                PreviousChallengeId);

       
        public bool HasTestCases =>
            TestInputs.Count > 0 &&
            ExpectedOutputs.Count > 0;

                public bool HasTags =>
            Tags.Count > 0;

        public string RewardText =>
            $"{XPReward} XP • {CoinReward} Coins";

        
        public string DifficultyColor =>
            Difficulty switch
            {
                "Easy" => "success",
                "Medium" => "warning",
                "Hard" => "danger",
                "Boss" => "dark",
                _ => "secondary"
            };
    }
}