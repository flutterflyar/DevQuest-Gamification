using Google.Cloud.Firestore;

namespace DevQuest.Models
{
       public class GitHubBranch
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
        // GITHUB BRANCH
        // =====================================================

        [FirestoreProperty]
        public string BranchName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string CommitSha { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Url { get; set; } = string.Empty;

        [FirestoreProperty]
        public bool IsProtected { get; set; }

        [FirestoreProperty]
        public bool IsDefault { get; set; }

        // =====================================================
        // GAMEPLAY
        // =====================================================

        [FirestoreProperty]
        public bool XPGranted { get; set; } = false;

        [FirestoreProperty]
        public int XPReward { get; set; } = 15;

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
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime LastProcessedAt { get; set; } = DateTime.MinValue;
    }
}