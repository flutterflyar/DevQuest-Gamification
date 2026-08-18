using DevQuest.Models;

namespace DevQuest.ViewModels
{
    public class CodingChallengeBrowserViewModel
    {
        // =====================================================
        // PLAYER
        // =====================================================

        public string DeveloperId
        { get; set; }
            = string.Empty;

        public int Level
        { get; set; }

        public int XP
        { get; set; }

        public int Coins
        { get; set; }

        // =====================================================
        // CHALLENGES
        // =====================================================

        public List<CodingChallenge>
            Challenges
        { get; set; }
            = new();

        public List<CodingChallenge>
            EasyChallenges
        { get; set; }
            = new();

        public List<CodingChallenge>
            MediumChallenges
        { get; set; }
            = new();

        public List<CodingChallenge>
            HardChallenges
        { get; set; }
            = new();

        public List<CodingChallenge>
            BossChallenges
        { get; set; }
            = new();

        // =====================================================
        // FEATURED
        // =====================================================

        public CodingChallenge?
            FeaturedChallenge
        { get; set; }

        public CodingChallenge?
            DailyChallenge
        { get; set; }

        // =====================================================
        // STATISTICS
        // =====================================================

        public int TotalChallenges
        { get; set; }

        public int CompletedChallenges
        { get; set; }

        public int AvailableChallenges
        { get; set; }

        public int LockedChallenges
        { get; set; }

        public double CompletionPercentage
        { get; set; }

        // =====================================================
        // PROGRESS
        // =====================================================

        public string ProgressText
        {
            get
            {
                return $"{CompletedChallenges} / {TotalChallenges}";
            }
        }

        // =====================================================
        // TOTAL REWARDS
        // =====================================================

        public int TotalXPAvailable
        { get; set; }

        public int TotalCoinsAvailable
        { get; set; }

        // =====================================================
        // SEARCH & FILTERS
        // =====================================================

        public string SearchKeyword
        { get; set; }
            = string.Empty;

        public string SelectedDifficulty
        { get; set; }
            = "All";

        public string SelectedCategory
        { get; set; }
            = "All";

        public string SelectedStatus
        { get; set; }
            = "All";

        // =====================================================
        // DROPDOWNS
        // =====================================================

        public List<string>
            Difficulties
        { get; set; }
            = new()
            {
                "All",
                "Easy",
                "Medium",
                "Hard",
                "Boss"
            };

        public List<string>
            Categories
        { get; set; }
            = new();

        public List<string>
            Statuses
        { get; set; }
            = new()
            {
                "All",
                "Available",
                "Completed",
                "Locked"
            };
    }
}