using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubRepository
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
        // REPOSITORY INFORMATION
        // =====================================================

        [FirestoreProperty]
        public string RepositoryName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string FullName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Description { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Url { get; set; } = string.Empty;

        [FirestoreProperty]
        public string HtmlUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public string CloneUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public string DefaultBranch { get; set; } = "main";

        [FirestoreProperty]
        public string Language { get; set; } = string.Empty;

        [FirestoreProperty]
        public string License { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Homepage { get; set; } = string.Empty;

        // =====================================================
        // VISIBILITY
        // =====================================================

        [FirestoreProperty]
        public bool IsPrivate { get; set; }

        [FirestoreProperty]
        public bool IsFork { get; set; }

        [FirestoreProperty]
        public bool IsArchived { get; set; }

        [FirestoreProperty]
        public bool IsTemplate { get; set; }

        // Octokit 14 no longer exposes Disabled
        [FirestoreProperty]
        public bool IsSelected { get; set; } = false;

        // =====================================================
        // STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int Stars { get; set; }

        [FirestoreProperty]
        public int Forks { get; set; }

        [FirestoreProperty]
        public int Watchers { get; set; }

        [FirestoreProperty]
        public int Subscribers { get; set; }

        [FirestoreProperty]
        public int OpenIssues { get; set; }

        // Size is returned as long by GitHub
        [FirestoreProperty]
        public long Size { get; set; }

        // =====================================================
        // GAMEPLAY
        // =====================================================

        [FirestoreProperty]
        public int TotalCommits { get; set; }

        [FirestoreProperty]
        public int TotalPullRequests { get; set; }

        [FirestoreProperty]
        public int TotalIssues { get; set; }

        [FirestoreProperty]
        public int TotalReleases { get; set; }

        [FirestoreProperty]
        public int TotalBranches { get; set; }

        [FirestoreProperty]
        public int XPGranted { get; set; }

        // =====================================================
        // SYNCHRONIZATION
        // =====================================================

        [FirestoreProperty]
        public bool IsSynced { get; set; }

        [FirestoreProperty]
        public DateTime LastSyncAt { get; set; }
            = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime LastCommitSync { get; set; }
            = DateTime.SpecifyKind(
                DateTime.MinValue,
                DateTimeKind.Utc);

        [FirestoreProperty]
        public DateTime LastIssueSync { get; set; }
            = DateTime.SpecifyKind(
                DateTime.MinValue,
                DateTimeKind.Utc);

        [FirestoreProperty]
        public DateTime LastPullRequestSync { get; set; }
            = DateTime.SpecifyKind(
                DateTime.MinValue,
                DateTimeKind.Utc);

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime UpdatedAt { get; set; }
            = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime PushedAt { get; set; }
            = DateTime.UtcNow;
    }
    }