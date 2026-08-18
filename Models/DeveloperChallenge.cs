using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class DeveloperChallenge
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string DeveloperId { get; set; } = string.Empty;

        [FirestoreProperty]
        public string ChallengeId { get; set; } = string.Empty;

        // =====================================================
        // CHALLENGE INFORMATION
        // =====================================================

        [FirestoreProperty]
        public string ChallengeTitle { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Difficulty { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Language { get; set; } = "C#";

        // =====================================================
        // PROGRESS
        // =====================================================

        [FirestoreProperty]
        public bool Started { get; set; }

        [FirestoreProperty]
        public bool Completed { get; set; }

        [FirestoreProperty]
        public bool PassedAllTests { get; set; }

        [FirestoreProperty]
        public bool XPAwarded { get; set; }

        [FirestoreProperty]
        public bool AchievementAwarded { get; set; }

        // =====================================================
        // ATTEMPTS
        // =====================================================

        [FirestoreProperty]
        public int Attempts { get; set; }

        [FirestoreProperty]
        public int SuccessfulAttempts { get; set; }

        [FirestoreProperty]
        public int FailedAttempts { get; set; }

        // =====================================================
        // SCORE
        // =====================================================

        [FirestoreProperty]
        public int Score { get; set; }

        [FirestoreProperty]
        public int BestScore { get; set; }

        [FirestoreProperty]
        public int XPReward { get; set; }

        [FirestoreProperty]
        public int CoinsEarned { get; set; }

        // =====================================================
        // TEST CASES
        // =====================================================

        [FirestoreProperty]
        public int PassedTestCases { get; set; }

        [FirestoreProperty]
        public int TotalTestCases { get; set; }

        // =====================================================
        // EXECUTION
        // =====================================================

        [FirestoreProperty]
        public double ExecutionTimeMs { get; set; }

        [FirestoreProperty]
        public double MemoryUsageMB { get; set; }

        // =====================================================
        // CODE
        // =====================================================

        [FirestoreProperty]
        public string SubmittedCode { get; set; } = string.Empty;

        [FirestoreProperty]
        public string LastOutput { get; set; } = string.Empty;

        [FirestoreProperty]
        public string CompilerMessage { get; set; } = string.Empty;

        // =====================================================
        // STATUS
        // =====================================================

        [FirestoreProperty]
        public string Status { get; set; } = "Not Started";
        // Not Started
        // In Progress
        // Submitted
        // Completed
        // Failed

        // =====================================================
        // TIME
        // =====================================================

        [FirestoreProperty]
        public int TotalCodingMinutes { get; set; }

        [FirestoreProperty]
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime LastSubmissionAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime CompletedAt { get; set; } = DateTime.MinValue;

        // =====================================================
        // DAILY QUEST
        // =====================================================

        [FirestoreProperty]
        public bool CountsTowardsDailyQuest { get; set; }

        // =====================================================
        // FUTURE
        // =====================================================

        [FirestoreProperty]
        public bool SyncedToGitHub { get; set; }

        [FirestoreProperty]
        public bool ReviewedByAI { get; set; }
    }
}