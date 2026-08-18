using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class Developer
    {
        // =====================================================
        // BASIC INFORMATION
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Name { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Email { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Username { get; set; } = string.Empty;

        [FirestoreProperty]
        public string AvatarUrl { get; set; } = "/images/default-avatar.jpg";
        [FirestoreProperty]
        public int CompletedChallenges { get; set; } = 0;
        [FirestoreProperty]
        public int Coins { get; set; } = 0;

        [FirestoreProperty]
        public int CompletedQuests { get; set; } = 0;

        // =====================================================
        // GAME PROGRESS
        // =====================================================

        [FirestoreProperty]
        public int XP { get; set; } = 0;

        [FirestoreProperty]
        public int Level { get; set; } = 1;

        [FirestoreProperty]
        public string RankTitle { get; set; } = "Beginner";

        [FirestoreProperty]
        public int Streak { get; set; } = 0;

        [FirestoreProperty]
        public int TotalCommits { get; set; } = 0;

        [FirestoreProperty]
        public int TotalChallengesSolved { get; set; } = 0;

        [FirestoreProperty]
        public int TotalAchievements { get; set; } = 0;

        // =====================================================
        // GITHUB
        // =====================================================

        [FirestoreProperty]
        public bool GitHubConnected { get; set; } = false;

        [FirestoreProperty]
        public string GitHubId { get; set; } = string.Empty;

        [FirestoreProperty]
        public string GitHubUsername { get; set; } = string.Empty;

        [FirestoreProperty]
        public string GitHubAvatarUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public string GitHubProfileUrl { get; set; } = string.Empty;

        // Store securely in production. For a production deployment,
        // consider encrypting this value or storing it in a secure secrets store.
        [FirestoreProperty]
        public string GitHubAccessToken { get; set; } = string.Empty;

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime LastLogin { get; set; } = DateTime.UtcNow;
    }
}