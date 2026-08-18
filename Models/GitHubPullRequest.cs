using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubPullRequest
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
        // GITHUB PULL REQUEST
        // =====================================================

        [FirestoreProperty]
        public long PullRequestId { get; set; }

        [FirestoreProperty]
        public int Number { get; set; }

        [FirestoreProperty]
        public string Title { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Description { get; set; } = string.Empty;

        [FirestoreProperty]
        public string State { get; set; } = string.Empty;

        [FirestoreProperty]
        public bool IsOpen { get; set; }

        [FirestoreProperty]
        public bool IsMerged { get; set; }

        [FirestoreProperty]
        public bool IsDraft { get; set; }

        [FirestoreProperty]
        public bool IsLocked { get; set; }

        [FirestoreProperty]
        public string Author { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Assignee { get; set; } = string.Empty;

        [FirestoreProperty]
        public string BaseBranch { get; set; } = string.Empty;

        [FirestoreProperty]
        public string HeadBranch { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Url { get; set; } = string.Empty;

        [FirestoreProperty]
        public string HtmlUrl { get; set; } = string.Empty;

        // =====================================================
        // STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int ChangedFiles { get; set; }

        [FirestoreProperty]
        public int Additions { get; set; }

        [FirestoreProperty]
        public int Deletions { get; set; }

        [FirestoreProperty]
        public int Comments { get; set; }

        [FirestoreProperty]
        public int ReviewComments { get; set; }

        [FirestoreProperty]
        public int Commits { get; set; }

        // =====================================================
        // GAMEPLAY
        // =====================================================

        [FirestoreProperty]
        public bool XPGranted { get; set; } = false;

        [FirestoreProperty]
        public int XPReward { get; set; } = 30;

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
        public DateTime? ClosedAt { get; set; }

        [FirestoreProperty]
        public DateTime? MergedAt { get; set; }

        [FirestoreProperty]
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime LastProcessedAt { get; set; } = DateTime.MinValue;
    }
}