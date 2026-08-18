using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class LeaderboardEntry
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; }
            = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string DeveloperId { get; set; }
            = string.Empty;

        // =====================================================
        // PLAYER
        // =====================================================

        [FirestoreProperty]
        public string Name { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string Username { get; set; }
            = string.Empty;

        [FirestoreProperty]
        public string AvatarUrl { get; set; }
            = "/images/default-avatar.png";

        // =====================================================
        // PROGRESSION
        // =====================================================

        [FirestoreProperty]
        public int Level { get; set; }

        [FirestoreProperty]
        public int XP { get; set; }

        [FirestoreProperty]
        public int Coins { get; set; }

        [FirestoreProperty]
        public string RankTitle { get; set; }
            = string.Empty;

        // =====================================================
        // CODING
        // =====================================================

        [FirestoreProperty]
        public int CompletedChallenges { get; set; }

        [FirestoreProperty]
        public int CompletedQuests { get; set; }

        [FirestoreProperty]
        public int TotalCommits { get; set; }

        [FirestoreProperty]
        public int TotalAchievements { get; set; }

        [FirestoreProperty]
        public int Streak { get; set; }

        // =====================================================
        // LEADERBOARD
        // =====================================================

        [FirestoreProperty]
        public int Score { get; set; }

        [FirestoreProperty]
        public int Position { get; set; }

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime UpdatedAt { get; set; }
            = DateTime.UtcNow;
    }
}