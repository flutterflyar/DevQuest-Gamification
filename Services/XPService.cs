using DevQuest.Models;

namespace DevQuest.Services
{
    public class XPService
    {
        private readonly LevelService _levelService;

        public XPService(LevelService levelService)
        {
            _levelService = levelService;
        }

        // =====================================================
        // XP VALUES
        // =====================================================

        public const int CommitXP = 10;
        public const int PullRequestXP = 40;
        public const int CodeReviewXP = 25;
        public const int IssueClosedXP = 20;

        public const int EasyChallengeXP = 100;
        public const int MediumChallengeXP = 250;
        public const int HardChallengeXP = 500;

        public const int DailyQuestXP = 300;
        public const int WeeklyQuestXP = 1000;

        public const int AchievementXP = 150;

        // =====================================================
        // ADD XP
        // =====================================================

        public void AwardXP(
            Developer developer,
            int xp)
        {
            developer.XP += xp;

            _levelService.UpdateDeveloperLevel(developer);
        }

        // =====================================================
        // REMOVE XP
        // =====================================================

        public void RemoveXP(
            Developer developer,
            int xp)
        {
            developer.XP -= xp;

            if (developer.XP < 0)
                developer.XP = 0;

            _levelService.UpdateDeveloperLevel(developer);
        }

        // =====================================================
        // RESET XP
        // =====================================================

        public void ResetXP(
            Developer developer)
        {
            developer.XP = 0;

            developer.Level = 1;

            developer.RankTitle = "Beginner";
        }

        // =====================================================
        // BONUS XP
        // =====================================================

        public void AwardBonusXP(
            Developer developer,
            int bonusXP)
        {
            developer.XP += bonusXP;

            _levelService.UpdateDeveloperLevel(developer);
        }

        // =====================================================
        // LEVEL UP CHECK
        // =====================================================

        public bool HasLeveledUp(
            int previousLevel,
            Developer developer)
        {
            return developer.Level > previousLevel;
        }

        // =====================================================
        // XP TO NEXT LEVEL
        // =====================================================

        public int XPToNextLevel(
            Developer developer)
        {
            return _levelService.GetNextLevelXP(developer.Level)
                   - developer.XP;
        }

        // =====================================================
        // PROGRESS
        // =====================================================

        public int GetProgressPercentage(
            Developer developer)
        {
            return _levelService.GetLevelProgress(developer.XP);
        }
    }
}