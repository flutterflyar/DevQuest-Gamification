namespace DevQuest.Models
{
    public class GitHubSettings
    {
        // =====================================================
        // APPLICATION
        // =====================================================

        public string ClientId { get; set; } = string.Empty;

        public string ClientSecret { get; set; } = string.Empty;

        public string RedirectUri { get; set; } = string.Empty;

        // =====================================================
        // API
        // =====================================================

        public string AuthorizationUrl { get; set; }
            = "https://github.com/login/oauth/authorize";

        public string TokenUrl { get; set; }
            = "https://github.com/login/oauth/access_token";

        public string ApiBaseUrl { get; set; }
            = "https://api.github.com";

        // =====================================================
        // PERMISSIONS
        // =====================================================

        public string Scopes { get; set; }
            = "read:user user:email repo";

        // =====================================================
        // APPLICATION
        // =====================================================

        public string ApplicationName { get; set; }
            = "DevQuest";

        public string UserAgent { get; set; }
            = "DevQuest";

        // =====================================================
        // SYNC
        // =====================================================

        public int SyncIntervalMinutes { get; set; } = 30;

        public int RepositoryPageSize { get; set; } = 100;

        public int CommitPageSize { get; set; } = 100;

        // =====================================================
        // FEATURES
        // =====================================================

        public bool EnableAutoSync { get; set; } = true;

        public bool EnableIssueSync { get; set; } = true;

        public bool EnablePullRequestSync { get; set; } = true;

        public bool EnableReleaseSync { get; set; } = true;

        public bool EnableBranchSync { get; set; } = true;

        public bool EnableContributionSync { get; set; } = true;
    }
}