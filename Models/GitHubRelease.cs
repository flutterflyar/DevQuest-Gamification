using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubRelease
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

        [FirestoreProperty]
        public string RepositoryName { get; set; } = string.Empty;

        // =====================================================
        // GITHUB RELEASE
        // =====================================================

        [FirestoreProperty]
        public long ReleaseId { get; set; }

        [FirestoreProperty]
        public string TagName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string ReleaseName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Description { get; set; } = string.Empty;

        [FirestoreProperty]
        public bool IsDraft { get; set; }

        [FirestoreProperty]
        public bool IsPrerelease { get; set; }

        [FirestoreProperty]
        public string Author { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Url { get; set; } = string.Empty;

        [FirestoreProperty]
        public string HtmlUrl { get; set; } = string.Empty;

        // =====================================================
        // RELEASE STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int AssetCount { get; set; }

        // =====================================================
        // GAMEPLAY
        // =====================================================

        [FirestoreProperty]
        public int XPReward { get; set; } = 50;

        [FirestoreProperty]
        public bool XPGranted { get; set; } = false;

        [FirestoreProperty]
        public bool ActivityCreated { get; set; } = false;

        [FirestoreProperty]
        public bool AchievementChecked { get; set; } = false;

        [FirestoreProperty]
        public bool QuestProcessed { get; set; } = false;

        [FirestoreProperty]
        public bool IsProcessed { get; set; } = false;

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }

        [FirestoreProperty]
        public DateTime UpdatedAt { get; set; }

        [FirestoreProperty]
        public DateTime PublishedAt { get; set; }

        [FirestoreProperty]
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime LastProcessedAt { get; set; } = DateTime.MinValue;
    }
}