using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubLanguage
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string DeveloperId { get; set; } = string.Empty;

        [FirestoreProperty]
        public string RepositoryId { get; set; } = string.Empty;

        // =====================================================
        // LANGUAGE
        // =====================================================

        [FirestoreProperty]
        public string Name { get; set; } = string.Empty;

        [FirestoreProperty]
        public long BytesOfCode { get; set; }

        [FirestoreProperty]
        public double Percentage { get; set; }

        [FirestoreProperty]
        public string Color { get; set; } = "#000000";

        // =====================================================
        // STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int Rank { get; set; }

        [FirestoreProperty]
        public bool IsPrimary { get; set; }

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;
    }
}