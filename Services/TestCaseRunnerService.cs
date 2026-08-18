using DevQuest.Models;

namespace DevQuest.Services
{
    public class TestCaseRunnerService
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;

        private readonly CodeExecutionService _executionService;

        public TestCaseRunnerService(
            FirestoreService firestore,
            CodeExecutionService executionService)
        {
            _firestore = firestore;

            _executionService = executionService;
        }

        // =====================================================
        // RUN CHALLENGE
        // =====================================================

        public async Task<CodeExecutionResult>
            RunChallengeAsync(
            CodingChallenge challenge,
            string sourceCode)
        {
            CodeExecutionResult result =
                await _executionService.RunAsync(
                    sourceCode);

            if (!result.Success)
            {
                return result;
            }

            List<ChallengeTestCase> testCases =
                await _firestore
                    .GetChallengeTestCasesAsync(
                        challenge.Id);

            if (!testCases.Any())
            {
                result.Success = true;

                result.PassedTests = 1;

                result.TotalTests = 1;

                result.Score = 100;

                return result;
            }

            int passed = 0;

            int score = 0;

            foreach (ChallengeTestCase testCase
                in testCases)
            {
                if (IsOutputCorrect(
                    testCase.ExpectedOutput,
                    result.Output))
                {
                    passed++;

                    score += testCase.Points;
                }
            }

            result.TotalTests =
                testCases.Count;

            result.PassedTests =
                passed;

            result.FailedTests =
                testCases.Count - passed;

            result.Score =
                score;

            result.Success =
                passed == testCases.Count;

            return result;
        }

        // =====================================================
        // OUTPUT COMPARISON
        // =====================================================

        private bool IsOutputCorrect(
            string expected,
            string actual)
        {
            expected =
                Normalize(expected);

            actual =
                Normalize(actual);

            return expected == actual;
        }

        // =====================================================
        // NORMALIZE
        // =====================================================

        private string Normalize(
            string text)
        {
            return text
                .Replace("\r\n", "\n")
                .Trim();
        }
    }
}