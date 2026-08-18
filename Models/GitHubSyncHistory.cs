using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubSyncHistory
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string DeveloperId { get; set; } = string.Empty;

        // =====================================================
        // SYNC DETAILS
        // =====================================================

        [FirestoreProperty]
        public bool IsSuccessful { get; set; }

        [FirestoreProperty]
        public string Status { get; set; } = "Completed";

        [FirestoreProperty]
        public string ErrorMessage { get; set; } = string.Empty;

        // =====================================================
        // SYNCHRONIZED DATA
        // =====================================================

        [FirestoreProperty]
        public int RepositoriesSynced { get; set; }

        [FirestoreProperty]
        public int CommitsSynced { get; set; }

        [FirestoreProperty]
        public int PullRequestsSynced { get; set; }

        [FirestoreProperty]
        public int IssuesSynced { get; set; }

        [FirestoreProperty]
        public int ReleasesSynced { get; set; }

        [FirestoreProperty]
        public int BranchesSynced { get; set; }

        // =====================================================
        // PERFORMANCE
        // =====================================================

        [FirestoreProperty]
        public double DurationSeconds { get; set; }

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime StartedAt { get; set; }

        [FirestoreProperty]
        public DateTime CompletedAt { get; set; }
    }
}