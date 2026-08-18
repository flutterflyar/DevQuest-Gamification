using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubUser
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string DeveloperId { get; set; } = string.Empty;

        // =====================================================
        // PROFILE
        // =====================================================

        [FirestoreProperty]
        public string Login { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Name { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Email { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Bio { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Company { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Location { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Blog { get; set; } = string.Empty;

        [FirestoreProperty]
        public string AvatarUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public string ProfileUrl { get; set; } = string.Empty;

        // =====================================================
        // STATISTICS
        // =====================================================

        [FirestoreProperty]
        public int Followers { get; set; }

        [FirestoreProperty]
        public int Following { get; set; }

        [FirestoreProperty]
        public int PublicRepositories { get; set; }

        [FirestoreProperty]
        public int PublicGists { get; set; }

        // =====================================================
        // GAMEPLAY
        // =====================================================

        [FirestoreProperty]
        public int TotalXP { get; set; }

        [FirestoreProperty]
        public int TotalAchievements { get; set; }

        // =====================================================
        // DATES
        // =====================================================

        [FirestoreProperty]
        public DateTime GitHubCreatedAt { get; set; }

        [FirestoreProperty]
        public DateTime SyncedAt { get; set; } = DateTime.UtcNow;
    }
}