using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class ChallengeTestCase
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; }
            = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string ChallengeId { get; set; }
            = string.Empty;

        // =====================================================
        // TEST CASE
        // =====================================================

        [FirestoreProperty]
        public string Name { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Input { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string ExpectedOutput { get; set; }
            = string.Empty;

        // =====================================================
        // DISPLAY
        // =====================================================

        [FirestoreProperty]
        public bool IsHidden { get; set; }

        [FirestoreProperty]
        public bool IsSample { get; set; }

        // =====================================================
        // SCORING
        // =====================================================

        [FirestoreProperty]
        public int Points { get; set; } = 10;

        [FirestoreProperty]
        public bool Required { get; set; } = true;

        // =====================================================
        // LIMITS
        // =====================================================

        [FirestoreProperty]
        public int TimeLimitMs { get; set; } = 5000;

        [FirestoreProperty]
        public int MemoryLimitMB { get; set; } = 128;

        // =====================================================
        // ORDER
        // =====================================================

        [FirestoreProperty]
        public int Order { get; set; }

        // =====================================================
        // STATUS
        // =====================================================

        [FirestoreProperty]
        public bool IsActive { get; set; } = true;

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
    }
}