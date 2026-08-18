using DevQuest.Models;

namespace DevQuest.ViewModels
{
    public class GitHubViewModel
    {
        // ==========================================
        // CONNECTION
        // ==========================================

        public bool IsConnected { get; set; }

        public DateTime? LastSync { get; set; }

        // ==========================================
        // USER
        // ==========================================

        public string Name { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string AvatarUrl { get; set; } = string.Empty;

        public string Bio { get; set; } = string.Empty;

        public string Company { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        public string Blog { get; set; } = string.Empty;

        // ==========================================
        // PROFILE
        // ==========================================

        public int Followers { get; set; }

        public int Following { get; set; }

        public int Repositories { get; set; }

        public int PublicGists { get; set; }

        // ==========================================
        // STATISTICS
        // ==========================================

        public int TotalCommits { get; set; }

        public int PullRequests { get; set; }

        public int Issues { get; set; }

        public int Releases { get; set; }

        public int Branches { get; set; }

        public int Stars { get; set; }

        public int Forks { get; set; }

        // ==========================================
        // DEVQUEST
        // ==========================================

        public int XPEarned { get; set; }

        public int Level { get; set; }

        public int Streak { get; set; }

        public int Achievements { get; set; }

        // ==========================================
        // COLLECTIONS
        // ==========================================

        public List<GitHubRepository> RepositoriesList { get; set; }
            = new();

        public List<GitHubCommit> RecentCommits { get; set; }
            = new();

        public List<GitHubPullRequest> RecentPullRequests { get; set; }
            = new();

        public List<GitHubIssue> RecentIssues { get; set; }
            = new();

        public List<GitHubBranch> BranchesList { get; set; }
            = new();

        public List<GitHubRelease> ReleasesList { get; set; }
            = new();

        public List<GitHubLanguage> Languages { get; set; }
            = new();

        public GitHubStatistics? Statistics { get; set; }
    }
}