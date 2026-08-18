using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubContribution
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string DeveloperId { get; set; } = string.Empty;

        // =====================================================
        // CONTRIBUTION
        // =====================================================

        [FirestoreProperty]
        public DateTime Date { get; set; }

        [FirestoreProperty]
        public int CommitCount { get; set; }

        [FirestoreProperty]
        public int PullRequestCount { get; set; }

        [FirestoreProperty]
        public int IssueCount { get; set; }

        [FirestoreProperty]
        public int ReviewCount { get; set; }

        [FirestoreProperty]
        public int TotalContribution { get; set; }

        // =====================================================
        // GAMEPLAY
        // =====================================================

        [FirestoreProperty]
        public int XPReward { get; set; }

        [FirestoreProperty]
        public bool XPGranted { get; set; }

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;
    }
}