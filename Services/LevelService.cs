using DevQuest.Models;

namespace DevQuest.Services
{
    public class LevelService
    {
        // =====================================================
        // CALCULATE PLAYER LEVEL
        // =====================================================

        public int CalculateLevel(int xp)
        {
            if (xp < 100) return 1;
            if (xp < 250) return 2;
            if (xp < 450) return 3;
            if (xp < 700) return 4;
            if (xp < 1000) return 5;
            if (xp < 1400) return 6;
            if (xp < 1850) return 7;
            if (xp < 2350) return 8;
            if (xp < 2900) return 9;
            if (xp < 3500) return 10;

            return 10 + ((xp - 3500) / 750);
        }

        // =====================================================
        // LEVEL START XP
        // =====================================================

        public int GetLevelStartXP(int level)
        {
            return level switch
            {
                1 => 0,
                2 => 100,
                3 => 250,
                4 => 450,
                5 => 700,
                6 => 1000,
                7 => 1400,
                8 => 1850,
                9 => 2350,
                10 => 2900,
                _ => 3500 + ((level - 10) * 750)
            };
        }

        // =====================================================
        // NEXT LEVEL XP
        // =====================================================

        public int GetNextLevelXP(int level)
        {
            return GetLevelStartXP(level + 1);
        }

        // =====================================================
        // LEVEL PROGRESS
        // =====================================================

        public int GetLevelProgress(int xp)
        {
            int level = CalculateLevel(xp);

            int currentXP = GetLevelStartXP(level);

            int nextXP = GetNextLevelXP(level);

            int required = nextXP - currentXP;

            if (required <= 0)
            {
                return 100;
            }

            return (int)(((double)(xp - currentXP) / required) * 100);
        }

        // =====================================================
        // RANK TITLE
        // =====================================================

        public string GetRankTitle(int level)
        {
            return level switch
            {
                <= 2 => "Beginner",
                <= 5 => "Coder",
                <= 10 => "Developer",
                <= 15 => "Senior Developer",
                <= 20 => "Software Engineer",
                <= 30 => "Software Architect",
                <= 40 => "Tech Lead",
                <= 50 => "Principal Engineer",
                _ => "Legend"
            };
        }

        // =====================================================
        // UPDATE LEVEL
        // =====================================================

        public async Task UpdateLevelAsync(
            Developer developer)
        {
            developer.Level =
                CalculateLevel(developer.XP);

            developer.RankTitle =
                GetRankTitle(developer.Level);

            await Task.CompletedTask;
        }

        // =====================================================
        // UPDATE DEVELOPER
        // =====================================================

        public Developer UpdateDeveloperLevel(
            Developer developer)
        {
            developer.Level =
                CalculateLevel(developer.XP);

            developer.RankTitle =
                GetRankTitle(developer.Level);

            return developer;
        }

        // =====================================================
        // REFRESH LEVEL
        // =====================================================

        public Developer RefreshLevel(
            Developer developer)
        {
            return UpdateDeveloperLevel(
                developer);
        }

        // =====================================================
        // LEVEL UP CHECK
        // =====================================================

        public bool HasLeveledUp(
            int oldXP,
            int newXP)
        {
            return CalculateLevel(newXP) >
                   CalculateLevel(oldXP);
        }

        // =====================================================
        // XP REQUIRED
        // =====================================================

        public int XPToNextLevel(
            int xp)
        {
            int level =
                CalculateLevel(xp);

            return GetNextLevelXP(level) - xp;
        }

        // =====================================================
        // MAX LEVEL
        // =====================================================

        public bool IsMaxLevel(
            int level)
        {
            return level >= 100;
        }

        // =====================================================
        // ADD XP
        // =====================================================

        public async Task AddXPAsync(
            Developer developer,
            int xp)
        {
            developer.XP += xp;

            await UpdateLevelAsync(
                developer);
        }

        // =====================================================
        // GET XP REQUIRED FOR LEVEL
        // =====================================================

        public int GetXPRequiredForLevel(
            int level)
        {
            return GetLevelStartXP(level);
        }

        // =====================================================
        // CURRENT PROGRESS
        // =====================================================

        public double GetProgressPercentage(
            Developer developer)
        {
            return GetLevelProgress(
                developer.XP);
        }
    }
}