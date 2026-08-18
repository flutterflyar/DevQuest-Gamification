using DevQuest.Models;

namespace DevQuest.ViewModels
{
    public class ProfileViewModel
    {
        public Developer Developer { get; set; } = new();

        public bool GitHubConnected =>
            Developer.GitHubConnected;

        public string GitHubUsername =>
            Developer.GitHubUsername;

        public int TotalXP =>
            Developer.XP;

        public int TotalCommits =>
            Developer.TotalCommits;

        public int Level =>
            Developer.Level;

        public int Streak =>
            Developer.Streak;

        public int TotalAchievements =>
            Developer.TotalAchievements;

        public int TotalChallengesSolved =>
            Developer.TotalChallengesSolved;

        public int ProgressPercentage { get; set; }

        public string PlayerRank { get; set; } = "Bronze";
    }
}