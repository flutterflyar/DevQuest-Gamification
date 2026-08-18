using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class GitHubConnection
    {
        // =====================================================
        // IDENTIFIERS
        // =====================================================

        [FirestoreProperty]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [FirestoreProperty]
        public string DeveloperId { get; set; } = string.Empty;

        [FirestoreProperty]
        public string GitHubId { get; set; } = string.Empty;
        public bool KeepMeConnected { get; set; }

        // =====================================================
        // ACCOUNT
        // =====================================================

        [FirestoreProperty]
        public string Username { get; set; } = string.Empty;

        [FirestoreProperty]
        public string DisplayName { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Email { get; set; } = string.Empty;

        [FirestoreProperty]
        public string AvatarUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public string ProfileUrl { get; set; } = string.Empty;

        // =====================================================
        // AUTHENTICATION
        // =====================================================

        [FirestoreProperty]
        public string AccessToken { get; set; } = string.Empty;

        // Reserved for future OAuth updates if GitHub adds support
        [FirestoreProperty]
        public string RefreshToken { get; set; } = string.Empty;

        [FirestoreProperty]
        public bool IsConnected { get; set; } = false;

        // =====================================================
        // PERMISSIONS
        // =====================================================

        [FirestoreProperty]
        public string Scopes { get; set; } = string.Empty;

        // =====================================================
        // SYNCHRONIZATION
        // =====================================================

        [FirestoreProperty]
        public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime LastSyncAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public bool IsSyncEnabled { get; set; } = true;

        [FirestoreProperty]
        public bool AutoSyncEnabled { get; set; } = true;

        // =====================================================
        // STATUS
        // =====================================================

        [FirestoreProperty]
        public bool IsActive { get; set; } = true;

        [FirestoreProperty]
        public string Status { get; set; } = "Connected";

        // =====================================================
        // AUDIT
        // =====================================================

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [FirestoreProperty]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}