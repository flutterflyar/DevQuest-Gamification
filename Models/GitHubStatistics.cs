using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubStatistics
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string DeveloperId { get; set; } = string.Empty;

        // =====================================================
        // REPOSITORY STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int TotalRepositories { get; set; }

        [FirestoreProperty]
        public int PublicRepositories { get; set; }

        [FirestoreProperty]
        public int PrivateRepositories { get; set; }

        [FirestoreProperty]
        public int ArchivedRepositories { get; set; }

        // =====================================================
        // COMMIT STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int TotalCommits { get; set; }

        [FirestoreProperty]
        public int TodayCommits { get; set; }

        [FirestoreProperty]
        public int WeekCommits { get; set; }

        [FirestoreProperty]
        public int MonthCommits { get; set; }

        [FirestoreProperty]
        public int TotalAdditions { get; set; }

        [FirestoreProperty]
        public int TotalDeletions { get; set; }

        [FirestoreProperty]
        public int TotalChangedFiles { get; set; }

        // =====================================================
        // ISSUE STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int TotalIssues { get; set; }

        [FirestoreProperty]
        public int OpenIssues { get; set; }

        [FirestoreProperty]
        public int ClosedIssues { get; set; }

        // =====================================================
        // PULL REQUEST STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int TotalPullRequests { get; set; }

        [FirestoreProperty]
        public int OpenPullRequests { get; set; }

        [FirestoreProperty]
        public int MergedPullRequests { get; set; }

        [FirestoreProperty]
        public int DraftPullRequests { get; set; }

        // =====================================================
        // RELEASE STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int TotalReleases { get; set; }

        [FirestoreProperty]
        public int DraftReleases { get; set; }

        [FirestoreProperty]
        public int Prereleases { get; set; }

        // =====================================================
        // BRANCH STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int TotalBranches { get; set; }

        [FirestoreProperty]
        public int ProtectedBranches { get; set; }

        // =====================================================
        // ACTIVITY
        // =====================================================

        [FirestoreProperty]
        public int ActivityScore { get; set; }

        [FirestoreProperty]
        public int WeeklyContributions { get; set; }

        [FirestoreProperty]
        public int MonthlyContributions { get; set; }

        [FirestoreProperty]
        public int TodayContributions { get; set; }

        [FirestoreProperty]
        public string MostActiveRepository { get; set; } = string.Empty;

        [FirestoreProperty]
        public DateTime? LastContribution { get; set; }

        // =====================================================
        // GAMIFICATION
        // =====================================================

        [FirestoreProperty]
        public int TotalXPFromGitHub { get; set; }

        [FirestoreProperty]
        public int ContributionStreak { get; set; }

        [FirestoreProperty]
        public int GitHubLevel { get; set; }

        [FirestoreProperty]
        public int GitHubAchievements { get; set; }

        // =====================================================
        // SYNCHRONIZATION
        // =====================================================

        [FirestoreProperty]
        public DateTime LastSync { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}