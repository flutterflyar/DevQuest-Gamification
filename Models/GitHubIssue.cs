using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubIssue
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
        // GITHUB ISSUE
        // =====================================================

        [FirestoreProperty]
        public long IssueId { get; set; }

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
        public bool IsLocked { get; set; }

        [FirestoreProperty]
        public string Url { get; set; } = string.Empty;

        [FirestoreProperty]
        public string HtmlUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Author { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Assignee { get; set; } = string.Empty;

        [FirestoreProperty]
        public List<string> Labels { get; set; } = new();

        [FirestoreProperty]
        public int Comments { get; set; }

        // =====================================================
        // GAMEPLAY
        // =====================================================

        [FirestoreProperty]
        public bool XPGranted { get; set; } = false;

        [FirestoreProperty]
        public int XPReward { get; set; } = 20;

        [FirestoreProperty]
        public bool ActivityCreated { get; set; } = false;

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
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;
    }
}