using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class ChallengeSubmission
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
        public string ChallengeId { get; set; }
            = string.Empty;

        // =====================================================
        // SOURCE CODE
        // =====================================================

        [FirestoreProperty]
        public string SourceCode { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Language { get; set; }
            = "C#";

        // =====================================================
        // EXECUTION RESULT
        // =====================================================

        [FirestoreProperty]
        public bool Passed { get; set; }

        [FirestoreProperty]
        public bool CompilationSucceeded { get; set; }

        [FirestoreProperty]
        public bool RuntimeSucceeded { get; set; }

        [FirestoreProperty]
        public string Output { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Error { get; set; }
            = string.Empty;

        // =====================================================
        // TEST CASES
        // =====================================================

        [FirestoreProperty]
        public int PassedTests { get; set; }

        [FirestoreProperty]
        public int FailedTests { get; set; }

        [FirestoreProperty]
        public int TotalTests { get; set; }

        // =====================================================
        // REWARDS
        // =====================================================

        [FirestoreProperty]
        public int EarnedXP { get; set; }

        [FirestoreProperty]
        public int EarnedCoins { get; set; }

        [FirestoreProperty]
        public bool RewardsGranted { get; set; }

        // =====================================================
        // PERFORMANCE
        // =====================================================

        [FirestoreProperty]
        public double ExecutionTimeMs { get; set; }

        [FirestoreProperty]
        public double MemoryUsageMB { get; set; }

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime SubmittedAt { get; set; }
            = DateTime.UtcNow;
    }
}