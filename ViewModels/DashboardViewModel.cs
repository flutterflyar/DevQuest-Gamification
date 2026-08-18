using DevQuest.Models;

namespace DevQuest.ViewModels
{
    public class DashboardViewModel
    {
        // =====================================================
        // PLAYER
        // =====================================================

        public Developer Developer { get; set; } = new();

        // =====================================================
        // ACTIVITIES
        // =====================================================

        public List<DeveloperActivity> Activities { get; set; }
            = new();

        // =====================================================
        // DAILY QUESTS
        // =====================================================

        public List<DailyQuest> DailyQuests { get; set; }
            = new();

        // =====================================================
        // ACHIEVEMENTS
        // =====================================================

        public List<Achievement> Achievements { get; set; }
            = new();

        public List<DeveloperAchievement> UnlockedAchievements { get; set; }
            = new();

        // =====================================================
        // LEADERBOARD
        // =====================================================

        public List<Developer> Leaderboard { get; set; }
            = new();

        // =====================================================
        // GITHUB
        // =====================================================

        public GitHubConnection? GitHubConnection { get; set; }

        public GitHubStatistics? GitHubStatistics { get; set; }

        public List<GitHubRepository> Repositories { get; set; }
            = new();

        public List<GitHubCommit> Commits { get; set; }
            = new();

        public List<GitHubIssue> Issues { get; set; }
            = new();

        public List<GitHubPullRequest> PullRequests { get; set; }
            = new();

        public List<GitHubRelease> Releases { get; set; }
            = new();

        public List<GitHubBranch> Branches { get; set; }
            = new();
        // =====================================================
        // GITHUB SUMMARY
        // =====================================================

        public string MostActiveRepository { get; set; } = string.Empty;

        public DateTime LastSync { get; set; }

        public int ContributionStreak { get; set; }

        // =====================================================
        // PLAYER PROGRESSION
        // =====================================================

        public int LevelProgress { get; set; }

        public int XPToNextLevel { get; set; }

        public int CurrentRank { get; set; }

        public int TotalDevelopers { get; set; }

        // =====================================================
        // DASHBOARD SUMMARY
        // =====================================================

        public int TotalXP => Developer.XP;

        public int Level => Developer.Level;

        public string RankTitle => Developer.RankTitle;

        public bool GitHubConnected => Developer.GitHubConnected;

        public string GitHubUsername => Developer.GitHubUsername;

        public int RepositoryCount => Repositories.Count;

        public int CommitCount => Commits.Count;

        public int PullRequestCount => PullRequests.Count;

        public int IssueCount => Issues.Count;

        public int ReleaseCount => Releases.Count;

        public int BranchCount => Branches.Count;

        // =====================================================
        // CODING CHALLENGES
        // =====================================================

        public int EasyChallenges { get; set; }

        public int MediumChallenges { get; set; }

        public int HardChallenges { get; set; }

        // =====================================================
        // PRODUCTIVITY
        // =====================================================

        public int WeeklyXP { get; set; }

        public int MonthlyXP { get; set; }

        public int DailyStreak { get; set; }

        public int TotalHoursCoded { get; set; }

        // =====================================================
        // ACHIEVEMENT SUMMARY
        // =====================================================

        public int TotalAchievements { get; set; }

        public int UnlockedAchievementsCount { get; set; }

        public double AchievementProgress
        {
            get
            {
                if (TotalAchievements == 0)
                    return 0;

                return (double)UnlockedAchievementsCount /
                       TotalAchievements * 100;
            }
        }

        // =====================================================
        // LEADERBOARD
        // =====================================================

        public int NextRankXP { get; set; }

        public string NextRankPlayer { get; set; }
            = string.Empty;

        // =====================================================
        // DAILY QUESTS
        // =====================================================

        public int CompletedDailyQuests { get; set; }

        public int TotalDailyQuests { get; set; }

        // =====================================================
        // NOTIFICATIONS
        // =====================================================

        public int NotificationCount { get; set; }

        // =====================================================
        // FUTURE INTEGRATIONS
        // =====================================================

        public bool DiscordConnected { get; set; }

        public bool SteamConnected { get; set; }
    }
}