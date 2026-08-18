using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubCommit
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
        // GITHUB COMMIT
        // =====================================================

        [FirestoreProperty]
        public string CommitSha { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Message { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Url { get; set; } = string.Empty;

        [FirestoreProperty]
        public string HtmlUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Branch { get; set; } = "main";

        [FirestoreProperty]
        public string AuthorName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string AuthorEmail { get; set; } = string.Empty;

        [FirestoreProperty]
        public string CommitterName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string CommitterEmail { get; set; } = string.Empty;

        // =====================================================
        // COMMIT STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int Additions { get; set; }

        [FirestoreProperty]
        public int Deletions { get; set; }

        [FirestoreProperty]
        public int ChangedFiles { get; set; }

        // =====================================================
        // GAMEPLAY
        // =====================================================

        [FirestoreProperty]
        public bool XPGranted { get; set; } = false;

        [FirestoreProperty]
        public int XPReward { get; set; } = 10;

        [FirestoreProperty]
        public bool ActivityCreated { get; set; } = false;

        [FirestoreProperty]
        public bool AchievementChecked { get; set; } = false;

        [FirestoreProperty]
        public bool QuestProcessed { get; set; } = false;

        // =====================================================
        // STATUS
        // =====================================================

        [FirestoreProperty]
        public bool IsMergeCommit { get; set; }

        [FirestoreProperty]
        public bool IsVerified { get; set; }

        // =====================================================
        // REPOSITORY
        // =====================================================

        [FirestoreProperty]
        public string RepositoryFullName { get; set; } = string.Empty;

        [FirestoreProperty]
        public bool IsProcessed { get; set; } = false;

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime CommitDate { get; set; }

        [FirestoreProperty]
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime LastProcessedAt { get; set; } = DateTime.MinValue;
    }
}