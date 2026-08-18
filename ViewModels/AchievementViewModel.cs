using DevQuest.Models;

namespace DevQuest.ViewModels
{
    public class AchievementViewModel
    {
        // =====================================================
        // PLAYER
        // =====================================================

        public string DeveloperId
        { get; set; }
            = string.Empty;

        public string DeveloperName
        { get; set; }
            = string.Empty;

        public int Level
        { get; set; }

        public int XP
        { get; set; }

        public int Coins
        { get; set; }

        // =====================================================
        // ACHIEVEMENTS
        // =====================================================

        public List<Achievement>
            Achievements
        { get; set; }
            = new();

        public List<DeveloperAchievement>
            UnlockedAchievements
        { get; set; }
            = new();

        public List<DeveloperAchievement>
            RecentAchievements
        { get; set; }
            = new();

        // =====================================================
        // CATEGORIES
        // =====================================================

        public List<Achievement>
            CodingAchievements
        { get; set; }
            = new();

        public List<Achievement>
            LevelAchievements
        { get; set; }
            = new();

        public List<Achievement>
            GitHubAchievements
        { get; set; }
            = new();

        public List<Achievement>
            StreakAchievements
        { get; set; }
            = new();

        public List<Achievement>
            CoinAchievements
        { get; set; }
            = new();

        public List<Achievement>
            XPAchievements
        { get; set; }
            = new();
        // =====================================================
        // STATISTICS
        // =====================================================

        public int TotalAchievements
        { get; set; }

        public int UnlockedCount
        { get; set; }

        public int LockedCount
        { get; set; }

        public int CompletionPercentage
        { get; set; }

        public int TotalXPRewards
        { get; set; }

        public int TotalCoinRewards
        { get; set; }

        // =====================================================
        // SEARCH & FILTERS
        // =====================================================

        public string SearchKeyword
        { get; set; }
            = string.Empty;

        public string SelectedCategory
        { get; set; }
            = "All";

        public string SelectedDifficulty
        { get; set; }
            = "All";

        public string SelectedStatus
        { get; set; }
            = "All";

        // =====================================================
        // DROPDOWNS
        // =====================================================

        public List<string>
            Categories
        { get; set; }
            = new()
            {
                "All",
                "Coding",
                "Level",
                "GitHub",
                "XP",
                "Coins",
                "Streak"
            };

        public List<string>
            Difficulties
        { get; set; }
            = new()
            {
                "All",
                "Common",
                "Rare",
                "Epic",
                "Legendary"
            };

        public List<string>
            Statuses
        { get; set; }
            = new()
            {
                "All",
                "Unlocked",
                "Locked"
            };

        // =====================================================
        // HELPER PROPERTIES
        // =====================================================

        public string ProgressText
        {
            get
            {
                return
                    $"{UnlockedCount} / {TotalAchievements}";
            }
        }

        public bool HasAchievements
        {
            get
            {
                return TotalAchievements > 0;
            }
        }

        public bool HasUnlockedAchievements
        {
            get
            {
                return UnlockedCount > 0;
            }
        }

        public bool HasLockedAchievements
        {
            get
            {
                return LockedCount > 0;
            }
        }
    }
}