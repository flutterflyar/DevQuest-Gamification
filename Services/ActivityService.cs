using DevQuest.Models;

namespace DevQuest.Services
{
    public class ActivityService
    {
        // =====================================================
        // CREATE ACTIVITY
        // =====================================================

        public DeveloperActivity CreateActivity(
            Developer developer,
            string activityType,
            string title,
            string description,
            int xpEarned)
        {
            return new DeveloperActivity
            {
                Id = Guid.NewGuid().ToString(),

                DeveloperId = developer.Id,

                ActivityType = activityType,

                Title = title,

                Description = description,

                XPEarned = xpEarned,

                CreatedAt = DateTime.UtcNow
            };
        }
        // =====================================================
        // ADD ACTIVITY
        // =====================================================

        public async Task AddActivityAsync(
            string developerId,
            string title,
            string category)
        {
            // TODO

            await Task.CompletedTask;
        }
        // =====================================================
        // GITHUB ACTIVITY
        // =====================================================

        public DeveloperActivity CreateGitHubActivity(
            Developer developer,
            string title,
            string description,
            int xpEarned)
        {
            return CreateActivity(
                developer,
                "GitHub",
                title,
                description,
                xpEarned);
        }

        // =====================================================
        //
        // ACTIVITY
        // =====================================================

        public DeveloperActivity CreateChallengeActivity(
            Developer developer,
            string title,
            string description,
            int xpEarned)
        {
            return CreateActivity(
                developer,
                "Challenge",
                title,
                description,
                xpEarned);
        }

        // =====================================================
        // QUEST ACTIVITY
        // =====================================================

        public DeveloperActivity CreateQuestActivity(
            Developer developer,
            string title,
            string description,
            int xpEarned)
        {
            return CreateActivity(
                developer,
                "Quest",
                title,
                description,
                xpEarned);
        }

        // =====================================================
        // ACHIEVEMENT ACTIVITY
        // =====================================================

        public DeveloperActivity CreateAchievementActivity(
            Developer developer,
            string title,
            string description,
            int xpEarned)
        {
            return CreateActivity(
                developer,
                "Achievement",
                title,
                description,
                xpEarned);
        }

        // =====================================================
        // LEVEL UP ACTIVITY
        // =====================================================

        public DeveloperActivity CreateLevelUpActivity(
            Developer developer)
        {
            return CreateActivity(
                developer,
                "Level",
                $"Reached Level {developer.Level}",
                $"Congratulations! You reached Level {developer.Level}.",
                0);
        }

        // =====================================================
        // DAILY QUEST ACTIVITY
        // =====================================================

        public DeveloperActivity CreateDailyQuestActivity(
            Developer developer,
            DailyQuest quest)
        {
            return CreateActivity(
                developer,
                "Daily Quest",
                quest.Title,
                quest.Description,
                quest.XPReward);
        }

        // =====================================================
        // VALIDATE
        // =====================================================

        public bool ValidateActivity(
            DeveloperActivity activity)
        {
            if (activity == null)
                return false;

            if (string.IsNullOrWhiteSpace(activity.DeveloperId))
                return false;

            if (string.IsNullOrWhiteSpace(activity.Title))
                return false;

            if (string.IsNullOrWhiteSpace(activity.ActivityType))
                return false;

            return true;
        }
    }
}