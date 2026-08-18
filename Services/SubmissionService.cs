using DevQuest.Models;

namespace DevQuest.Services
{
    public class SubmissionService
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;

        public SubmissionService(
            FirestoreService firestore)
        {
            _firestore = firestore;
        }

        // =====================================================
        // SAVE SUBMISSION
        // =====================================================

        public async Task SaveSubmissionAsync(
            ChallengeSubmission submission)
        {
            await _firestore
                .SaveSubmissionAsync(
                    submission);
        }

        // =====================================================
        // GET SUBMISSION
        // =====================================================

        public async Task<ChallengeSubmission?>
            GetSubmissionAsync(
            string submissionId)
        {
            return await _firestore
                .GetSubmissionAsync(
                    submissionId);
        }

        // =====================================================
        // GET DEVELOPER SUBMISSIONS
        // =====================================================

        public async Task<List<ChallengeSubmission>>
            GetDeveloperSubmissionsAsync(
            string developerId)
        {
            return await _firestore
                .GetDeveloperSubmissionsAsync(
                    developerId);
        }

        // =====================================================
        // GET CHALLENGE SUBMISSIONS
        // =====================================================

        public async Task<List<ChallengeSubmission>>
            GetChallengeSubmissionsAsync(
            string developerId,
            string challengeId)
        {
            List<ChallengeSubmission> submissions =
                await _firestore
                    .GetDeveloperSubmissionsAsync(
                        developerId);

            return submissions
                .Where(s =>
                    s.ChallengeId == challengeId)
                .OrderByDescending(s =>
                    s.SubmittedAt)
                .ToList();
        }

        // =====================================================
        // HAS ALREADY COMPLETED
        // =====================================================

        public async Task<bool>
            HasCompletedChallengeAsync(
            string developerId,
            string challengeId)
        {
            List<ChallengeSubmission> submissions =
                await GetChallengeSubmissionsAsync(
                    developerId,
                    challengeId);

            return submissions.Any(
                s => s.Passed);
        }

        // =====================================================
        // GET BEST SUBMISSION
        // =====================================================

        public async Task<ChallengeSubmission?>
            GetBestSubmissionAsync(
            string developerId,
            string challengeId)
        {
            List<ChallengeSubmission> submissions =
                await GetChallengeSubmissionsAsync(
                    developerId,
                    challengeId);

            return submissions
                .Where(s => s.Passed)
                .OrderByDescending(s =>
                    s.PassedTests)
                .ThenBy(s =>
                    s.ExecutionTimeMs)
                .FirstOrDefault();
        }

        // =====================================================
        // TOTAL COMPLETED CHALLENGES
        // =====================================================

        public async Task<int>
            GetCompletedChallengeCountAsync(
            string developerId)
        {
            List<ChallengeSubmission> submissions =
                await _firestore
                    .GetDeveloperSubmissionsAsync(
                        developerId);

            return submissions
                .Where(s => s.Passed)
                .Select(s => s.ChallengeId)
                .Distinct()
                .Count();
        }

        // =====================================================
        // TOTAL SUBMISSIONS
        // =====================================================

        public async Task<int>
            GetSubmissionCountAsync(
            string developerId)
        {
            List<ChallengeSubmission> submissions =
                await _firestore
                    .GetDeveloperSubmissionsAsync(
                        developerId);

            return submissions.Count;
        }
    }
}