using DevQuest.Models;

namespace DevQuest.ViewModels
{
    public class StatisticsViewModel
    {
        public Developer Developer { get; set; } = new();

        public int CurrentXP { get; set; }

        public int RequiredXP { get; set; }

        public int ProgressPercentage { get; set; }

        public string PlayerRank { get; set; } = "Bronze";
    }
}