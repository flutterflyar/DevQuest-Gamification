namespace DevQuest.Models
{
    public class CodeExecutionResult
    {
        // =====================================================
        // EXECUTION STATUS
        // =====================================================

        public bool Success { get; set; }

        public bool CompilationSucceeded { get; set; }

        public bool RuntimeSucceeded { get; set; }

        // =====================================================
        // COMPILER
        // =====================================================

        public string CompilerOutput { get; set; }
            = string.Empty;

        public List<string> Diagnostics { get; set; }
            = new();

        public List<string> Warnings { get; set; }
            = new();

        // =====================================================
        // OUTPUT
        // =====================================================

        public string Output { get; set; }
            = string.Empty;

        public string Error { get; set; }
            = string.Empty;

        // =====================================================
        // PERFORMANCE
        // =====================================================

        public double ExecutionTimeMs { get; set; }

        public double MemoryUsageMB { get; set; }

        // =====================================================
        // TEST RESULTS
        // =====================================================

        public int PassedTests { get; set; }

        public int FailedTests { get; set; }

        public int TotalTests { get; set; }

        public int Score { get; set; }

        // =====================================================
        // GAMEPLAY
        // =====================================================

        public int XPEarned { get; set; }

        public int CoinsEarned { get; set; }

        public bool Completed { get; set; }

        public bool ChallengeCompleted { get; set; }

        public bool AlreadyCompleted { get; set; }

        public bool LevelUp { get; set; }

        public bool AchievementUnlocked { get; set; }

        public bool QuestCompleted { get; set; }

        public string AchievementName { get; set; }
            = string.Empty;

        public string QuestName { get; set; }
            = string.Empty;

        // =====================================================
        // PLAYER
        // =====================================================

        public int CurrentXP { get; set; }

        public int CurrentCoins { get; set; }

        public int CurrentLevel { get; set; }

        public string NextChallengeId { get; set; }
            = string.Empty;

        // =====================================================
        // UI FLAGS
        // =====================================================

        public bool ShowRewardPopup { get; set; }

        public bool ShowLevelUpPopup { get; set; }

        public bool ShowAchievementPopup { get; set; }

        public bool ShowQuestPopup { get; set; }

        // =====================================================
        // EXECUTION INFORMATION
        // =====================================================

        public DateTime ExecutedAt { get; set; }
            = DateTime.UtcNow;

        public string Language { get; set; }
            = "C#";

        public string CompilerVersion { get; set; }
            = string.Empty;

        // =====================================================
        // HELPERS
        // =====================================================

        public bool HasCompilerErrors =>
            !CompilationSucceeded;

        public bool HasRuntimeErrors =>
            !RuntimeSucceeded;

        public bool PassedAllTests =>
            TotalTests > 0 &&
            PassedTests == TotalTests;

        public bool FailedAnyTests =>
            FailedTests > 0;

        public double SuccessPercentage =>
            TotalTests == 0
                ? 0
                : (double)PassedTests / TotalTests * 100;
    }
}