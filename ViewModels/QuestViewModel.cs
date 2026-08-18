using DevQuest.Models;

namespace DevQuest.ViewModels
{
    public class QuestViewModel
    {
        // =====================================================
        // PLAYER
        // =====================================================

        public Developer Developer { get; set; } = new();

        // =====================================================
        // QUESTS
        // =====================================================

        public List<DailyQuest> DailyQuests { get; set; } = new();

        public List<DailyQuest> WeeklyQuests { get; set; } = new();

        public List<DailyQuest> CompletedQuests { get; set; } = new();

        // =====================================================
        // STATISTICS
        // =====================================================

        public int TotalQuests { get; set; }

        public int CompletedCount { get; set; }

        public int RemainingCount { get; set; }

        public int CompletionPercentage { get; set; }

        public int TotalRewardXP { get; set; }

        public int ClaimedRewardXP { get; set; }

        // =====================================================
        // CURRENT QUEST
        // =====================================================

        public DailyQuest? SelectedQuest { get; set; }

        // =====================================================
        // UI HELPERS
        // =====================================================

        public bool AllQuestsCompleted =>
            TotalQuests > 0 &&
            CompletedCount == TotalQuests;

        public bool HasQuests =>
            DailyQuests.Any();
    }
}