using DevQuest.Models;
using DevQuest.ViewModels;

namespace DevQuest.Services
{
    public class ChallengeService
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;

        private readonly SubmissionService _submissionService;

        public ChallengeService(
            FirestoreService firestore,
            SubmissionService submissionService)
        {
            _firestore = firestore;

            _submissionService = submissionService;
        }

        // =====================================================
        // LOAD CHALLENGE BROWSER
        // =====================================================

        public async Task<CodingChallengeBrowserViewModel>
            GetBrowserAsync(
            Developer developer)
        {
            List<CodingChallenge> challenges =
                await _firestore
                    .GetCodingChallengesAsync();

            List<ChallengeSubmission> submissions =
                await _submissionService
                    .GetDeveloperSubmissionsAsync(
                        developer.Id);

            foreach (CodingChallenge challenge
                in challenges)
            {
                challenge.IsCompleted =
                    submissions.Any(s =>
                        s.ChallengeId == challenge.Id &&
                        s.Passed);
challenge.IsLocked =
    !challenge.IsActive ||
    developer.Level <
    challenge.RequiredLevel;
            }

            CodingChallengeBrowserViewModel model =
                new();

            model.DeveloperId =
                developer.Id;

            model.Level =
                developer.Level;

            model.XP =
                developer.XP;

            model.Coins =
                developer.Coins;

            model.Challenges =
                challenges;

            model.TotalChallenges =
                challenges.Count;

            model.CompletedChallenges =
                challenges.Count(x =>
                    x.IsCompleted);

            model.LockedChallenges =
                challenges.Count(x =>
                    x.IsLocked);

            model.AvailableChallenges =
                challenges.Count(x =>
                    !x.IsLocked);

            if (model.TotalChallenges > 0)
            {
                model.CompletionPercentage =
                    (double)model.CompletedChallenges /
                    model.TotalChallenges * 100;
            }

            model.EasyChallenges =
                challenges
                    .Where(x =>
                        x.Difficulty == "Easy")
                    .ToList();

            model.MediumChallenges =
                challenges
                    .Where(x =>
                        x.Difficulty == "Medium")
                    .ToList();

            model.HardChallenges =
                challenges
                    .Where(x =>
                        x.Difficulty == "Hard")
                    .ToList();

            model.BossChallenges =
                challenges
                    .Where(x =>
                        x.Difficulty == "Boss")
                    .ToList();
            model.Challenges =
    model.Challenges
        .OrderBy(x => x.Order)
        .ThenBy(x => x.RequiredLevel)
        .ToList();

            return model;
        }

        // =====================================================
        // SEARCH
        // =====================================================

        public List<CodingChallenge>
    Search(
    List<CodingChallenge> challenges,
    string keyword)
        {
            if (string.IsNullOrWhiteSpace(
                keyword))
            {
                return challenges;
            }

            keyword =
                keyword.Trim()
                       .ToLowerInvariant();

            return challenges
                .Where(c =>
                    (c.Title ?? string.Empty)
                        .ToLowerInvariant()
                        .Contains(keyword)

                    ||

                    (c.Description ?? string.Empty)
                        .ToLowerInvariant()
                        .Contains(keyword))
                .ToList();
        }

        // =====================================================
        // FILTER
        // =====================================================

        public List<CodingChallenge>
            FilterDifficulty(
            List<CodingChallenge> challenges,
            string difficulty)
        {
            if (difficulty == "All")
            {
                return challenges;
            }

            return challenges
                .Where(x =>
                    x.Difficulty == difficulty)
                .ToList();
        }

        // =====================================================
        // NEXT CHALLENGE
        // =====================================================

        public CodingChallenge?
            GetNextChallenge(
            List<CodingChallenge> challenges)
        {
            return challenges
                .Where(x =>
                    !x.IsCompleted &&
                    !x.IsLocked)
                .OrderBy(x =>
                    x.RequiredLevel)
                .FirstOrDefault();
        }

        // =====================================================
        // NEXT AVAILABLE CHALLENGE
        // =====================================================

        public async Task<CodingChallenge?>
            GetNextChallengeAsync(
            Developer developer)
        {
            List<CodingChallenge> challenges =
                await _firestore
                    .GetCodingChallengesAsync();

            List<ChallengeSubmission> submissions =
                await _submissionService
                    .GetDeveloperSubmissionsAsync(
                        developer.Id);

            HashSet<string> completed =
                submissions
                    .Where(x => x.Passed)
                    .Select(x => x.ChallengeId)
                    .ToHashSet();

            return challenges
                .Where(x =>
                    x.IsPublished &&
                    x.IsActive &&
                    !completed.Contains(x.Id) &&
                    developer.Level >= x.RequiredLevel)
                .OrderBy(x => x.Order)
                .FirstOrDefault();
        }
    }
}