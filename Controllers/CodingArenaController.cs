using DevQuest.Models;
using DevQuest.Services;
using DevQuest.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevQuest.Controllers
{
    public class CodingArenaController : Controller
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;

        private readonly CodeExecutionService _codeExecutionService;

        private readonly TestCaseRunnerService _testRunnerService;

        private readonly SubmissionService _submissionService;

        private readonly ArenaRewardService _rewardService;

        public CodingArenaController(
            FirestoreService firestore,
            CodeExecutionService codeExecutionService,
            TestCaseRunnerService testRunnerService,
            SubmissionService submissionService,
            ArenaRewardService rewardService)
        {
            _firestore = firestore;

            _codeExecutionService = codeExecutionService;

            _testRunnerService = testRunnerService;

            _submissionService = submissionService;

            _rewardService = rewardService;
        }

        // =====================================================
        // CURRENT PLAYER
        // =====================================================

        private string? DeveloperId =>
            HttpContext.Session.GetString("DeveloperId");

        private bool IsLoggedIn()
        {
            return !string.IsNullOrWhiteSpace(
                DeveloperId);
        }

        private async Task<Developer?> GetDeveloperAsync()
        {
            if (!IsLoggedIn())
            {
                return null;
            }

            return await _firestore
                .GetDeveloperAsync(
                    DeveloperId!);
        }

        // =====================================================
        // COMPLETED CHALLENGES
        // =====================================================

        private async Task<HashSet<string>>
            GetCompletedChallengeIdsAsync(
                string developerId)
        {
            List<ChallengeSubmission> submissions =
                await _submissionService
                    .GetDeveloperSubmissionsAsync(
                        developerId);

            return submissions
                .Where(x => x.Passed)
                .Select(x => x.ChallengeId)
                .ToHashSet();
        }

        // =====================================================
        // NEXT AVAILABLE CHALLENGE
        // =====================================================

        private async Task<CodingChallenge?>
            GetNextChallengeAsync(
                Developer developer)
        {
            List<CodingChallenge> challenges =
                await _firestore
                    .GetCodingChallengesAsync();

            HashSet<string> completed =
                await GetCompletedChallengeIdsAsync(
                    developer.Id);

            return challenges
                .Where(c =>
                    c.IsPublished &&
                    c.IsActive &&
                    c.RequiredLevel <= developer.Level &&
                    !completed.Contains(c.Id))
                .OrderBy(c => c.Order)
                .FirstOrDefault();
        }

        // =====================================================
        // NEXT CHALLENGE AFTER CURRENT
        // =====================================================

        private async Task<CodingChallenge?>
            GetNextChallengeAfterAsync(
                Developer developer,
                CodingChallenge currentChallenge)
        {
            List<CodingChallenge> challenges =
                await _firestore
                    .GetCodingChallengesAsync();

            HashSet<string> completed =
                await GetCompletedChallengeIdsAsync(
                    developer.Id);

            return challenges
                .Where(c =>
                    c.IsPublished &&
                    c.IsActive &&
                    c.RequiredLevel <= developer.Level &&
                    c.Order > currentChallenge.Order &&
                    !completed.Contains(c.Id))
                .OrderBy(c => c.Order)
                .FirstOrDefault();
        }

        // =====================================================
        // CODING ARENA
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? challengeId)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            Developer? developer =
                await GetDeveloperAsync();

            if (developer == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            CodingChallenge? challenge = null;

            //--------------------------------------------------
            // User clicked a specific challenge
            //--------------------------------------------------

            if (!string.IsNullOrWhiteSpace(
                challengeId))
            {
                challenge =
                    await _firestore
                        .GetCodingChallengeAsync(
                            challengeId);
            }

            //--------------------------------------------------
            // Otherwise load next available challenge
            //--------------------------------------------------

            if (challenge == null)
            {
                challenge =
                    await GetNextChallengeAsync(
                        developer);
            }

            //--------------------------------------------------
            // Everything completed
            //--------------------------------------------------

            if (challenge == null)
            {
                ViewBag.AllCompleted = true;

                challenge =
                    CreateWelcomeChallenge();

                challenge.Title =
                    "Congratulations!";

                challenge.Description =
                    "You have completed every coding challenge in DevQuest.";

                challenge.ExpectedOutput =
                    "Mission Complete";
            }

            return View(challenge);
        }

        // =====================================================
        // DAILY CHALLENGE
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Daily()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            Developer? developer =
                await GetDeveloperAsync();

            if (developer == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            CodingChallenge? challenge =
                await GetNextChallengeAsync(
                    developer);

            if (challenge == null)
            {
                return RedirectToAction(
                    nameof(Index));
            }

            return RedirectToAction(
                nameof(Index),
                new
                {
                    challengeId = challenge.Id
                });
        }

        // =====================================================
        // RUN CODE
        // =====================================================
        // =====================================================
        // RUN CODE
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> Run(
    [FromBody] RunCodeRequest request)
        {
            if (!IsLoggedIn())
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Please login first."
                });
            }

            if (request == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid request."
                });
            }

            if (string.IsNullOrWhiteSpace(
                request.SourceCode))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Source code cannot be empty."
                });
            }

            if (string.IsNullOrWhiteSpace(
                request.Language))
            {
                request.Language = "C#";
            }

            CodeExecutionResult result;

            try
            {
                result =
                    await _codeExecutionService
                        .RunAsync(
                            request.SourceCode);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,

                    compilationSucceeded = false,

                    runtimeSucceeded = false,

                    output = string.Empty,

                    error = ex.Message,

                    compilerOutput = ex.ToString(),

                    executionTimeMs = 0,

                    memoryUsageMB = 0,

                    passedTests = 0,

                    failedTests = 0,

                    totalTests = 0
                });
            }

            return Json(new
            {
                success =
                    result.Success,

                compilationSucceeded =
                    result.CompilationSucceeded,

                runtimeSucceeded =
                    result.RuntimeSucceeded,

                output =
                    result.Output,

                error =
                    result.Error,

                compilerOutput =
                    result.CompilerOutput,

                executionTimeMs =
                    result.ExecutionTimeMs,

                memoryUsageMB =
                    result.MemoryUsageMB,

                passedTests =
                    result.PassedTests,

                failedTests =
                    result.FailedTests,

                totalTests =
                    result.TotalTests,

                score =
                    result.Score
            });
        }

        // =====================================================
        // SUBMIT SOLUTION
        // =====================================================

        // =====================================================
        // SUBMIT SOLUTION
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> Submit(
            [FromBody] RunCodeRequest request)
        {
            // =================================================
            // LOGIN
            // =================================================

            if (!IsLoggedIn())
            {
                return Unauthorized(new
                {
                    success = false,
                    message = "Please login first."
                });
            }

            // =================================================
            // REQUEST VALIDATION
            // =================================================

            if (!IsValidRequest(request))
            {
                return JsonError(
                    "Invalid request.");
            }

            // =================================================
            // CURRENT PLAYER
            // =================================================

            Developer? developer =
                await GetDeveloperAsync();

            if (developer == null)
            {
                return JsonError(
                    "Developer not found.");
            }

            // =================================================
            // LOAD CHALLENGE
            // =================================================

            CodingChallenge? challenge =
                await _firestore
                    .GetCodingChallengeAsync(
                        request.ChallengeId);

            if (challenge == null)
            {
                return JsonError(
                    "Challenge not found.");
            }

            // =================================================
            // EXECUTE SOLUTION
            // =================================================

            CodeExecutionResult result;

            try
            {
                result =
                    await _testRunnerService
                        .RunChallengeAsync(
                            challenge,
                            request.SourceCode);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Execution failed.",
                    error = ex.Message
                });
            }

            // =================================================
            // CHECK IF ALREADY COMPLETED
            // =================================================

            bool alreadyCompleted =
                await _submissionService
                    .HasCompletedChallengeAsync(
                        developer.Id,
                        challenge.Id);

            // =================================================
            // CREATE SUBMISSION
            // =================================================

            ChallengeSubmission submission =
                new ChallengeSubmission
                {
                    DeveloperId =
                        developer.Id,

                    ChallengeId =
                        challenge.Id,

                    SourceCode =
                        request.SourceCode,

                    Language =
                        GetLanguage(request),

                    SubmittedAt =
                        DateTime.UtcNow,

                    Passed =
                        IsChallengeSolved(
                            result,
                            challenge),

                    CompilationSucceeded =
                        result.CompilationSucceeded,

                    RuntimeSucceeded =
                        result.RuntimeSucceeded,

                    Output =
                        result.Output,

                    Error =
                        result.Error,

                    PassedTests =
                        result.PassedTests,

                    FailedTests =
                        result.FailedTests,

                    TotalTests =
                        result.TotalTests,

                    ExecutionTimeMs =
                        result.ExecutionTimeMs,

                    MemoryUsageMB =
                        result.MemoryUsageMB,

                    EarnedXP = 0,

                    EarnedCoins = 0
                };

            // =================================================
            // GIVE REWARDS
            // =================================================

            bool challengeCompleted = false;

            if (submission.Passed &&
                !alreadyCompleted)
            {
                await _rewardService
                    .RewardAsync(
                        developer,
                        challenge,
                        submission);

                challengeCompleted = true;

                UpdateSubmissionRewards(
                    submission,
                    challenge,
                    true);
            }
            else
            {
                UpdateSubmissionRewards(
                    submission,
                    challenge,
                    false);
            }

            // =================================================
            // SAVE SUBMISSION
            // =================================================

            await _submissionService
                .SaveSubmissionAsync(
                    submission);

            // =================================================
            // REFRESH PLAYER
            // =================================================

            developer =
                await RefreshDeveloperAsync();

            if (developer == null)
            {
                return JsonError(
                    "Unable to refresh developer.");
            }

            // =================================================
            // NEXT AVAILABLE CHALLENGE
            // =================================================

            CodingChallenge? nextChallenge = null;

            if (challengeCompleted)
            {
                nextChallenge =
                    await GetNextChallengeAfterAsync(
                        developer,
                        challenge);

                // If there isn't another challenge after the
                // current one, look for any remaining unlocked
                // unfinished challenge.

                if (nextChallenge == null)
                {
                    nextChallenge =
                        await GetNextChallengeAsync(
                            developer);
                }
            }

            // =================================================
            // RETURN RESULT
            // =================================================

            return Json(new
            {
                // -----------------------------
                // STATUS
                // -----------------------------

                success =
                    result.Success,

                challengeCompleted =
                    challengeCompleted,

                alreadyCompleted =
                    alreadyCompleted,

                // -----------------------------
                // EXECUTION
                // -----------------------------

                compilationSucceeded =
                    result.CompilationSucceeded,

                runtimeSucceeded =
                    result.RuntimeSucceeded,

                output =
                    result.Output,

                error =
                    result.Error,

                // -----------------------------
                // TEST CASES
                // -----------------------------

                passedTests =
                    result.PassedTests,

                failedTests =
                    result.FailedTests,

                totalTests =
                    result.TotalTests,

                score =
                    result.Score,

                // -----------------------------
                // PERFORMANCE
                // -----------------------------

                executionTimeMs =
                    result.ExecutionTimeMs,

                memoryUsageMB =
                    result.MemoryUsageMB,

                // -----------------------------
                // REWARDS
                // -----------------------------

                xpEarned =
                    submission.EarnedXP,

                coinsEarned =
                    submission.EarnedCoins,

                // -----------------------------
                // PLAYER
                // -----------------------------

                currentXP =
                    developer.XP,

                currentLevel =
                    developer.Level,

                currentCoins =
                    developer.Coins,

                // -----------------------------
                // NEXT CHALLENGE
                // -----------------------------

                hasNextChallenge =
                    nextChallenge != null,

                nextChallengeId =
                    nextChallenge?.Id,

                nextChallengeTitle =
                    nextChallenge?.Title,

                nextChallengeOrder =
                    nextChallenge?.Order,

                // -----------------------------
                // GAME COMPLETED
                // -----------------------------

                allChallengesCompleted =
                    nextChallenge == null &&
                    challengeCompleted,

                // -----------------------------
                // UI FLAGS
                // -----------------------------

                showRewardPopup =
                    challengeCompleted,

                showLevelUpPopup =
                    false,

                showAchievementPopup =
                    false,

                showQuestPopup =
                    false
            });
        }

        // =====================================================
        // DEFAULT CHALLENGE
        // =====================================================

        private CodingChallenge CreateWelcomeChallenge()
        {
            return new CodingChallenge
            {
                Id =
                    Guid.NewGuid().ToString(),

                ChallengeCode =
                    "WELCOME-001",

                Order = 1,

                Title =
                    "Welcome to DevQuest",

                Category =
                    "Introduction",

                Difficulty =
                    "Easy",

                Language =
                    "C#",

                Framework =
                    ".NET 10",

                RequiredLevel = 1,

                XPReward = 100,

                CoinReward = 25,

                Story =
                    "Welcome to DevQuest. Complete your first coding challenge to begin your journey.",

                Description =
                    "Write a C# program that prints 'Hello DevQuest'.",

                Instructions =
                    "Use Console.WriteLine() to print exactly 'Hello DevQuest'.",

                StarterCode =
@"using System;

class Program
{
    static void Main()
    {

    }
}",

                SolutionCode =
@"using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(""Hello DevQuest"");
    }
}",

                ExpectedOutput =
                    "Hello DevQuest",

                SampleOutput =
                    "Hello DevQuest",

                Tags =
                    new List<string>
                    {
                        "Introduction",
                        "Console",
                        "Basics"
                    },

                IsPublished = true,

                IsActive = true
            };
        }

        // =====================================================
        // REQUEST VALIDATION
        // =====================================================

        private bool IsValidRequest(
            RunCodeRequest request)
        {
            if (request == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                request.SourceCode))
            {
                return false;
            }

            if (request.SourceCode.Length > 50000)
            {
                return false;
            }

            return true;
        }

        // =====================================================
        // REFRESH PLAYER
        // =====================================================

        private async Task<Developer?>
            RefreshDeveloperAsync()
        {
            if (!IsLoggedIn())
            {
                return null;
            }

            return await _firestore
                .GetDeveloperAsync(
                    DeveloperId!);
        }

        // =====================================================
        // JSON ERROR
        // =====================================================

        private IActionResult JsonError(
            string message)
        {
            return Json(new
            {
                success = false,

                message = message
            });
        }

        // =====================================================
        // OUTPUT HELPERS
        // =====================================================

        private string NormalizeOutput(
            string? output)
        {
            if (string.IsNullOrWhiteSpace(
                output))
            {
                return string.Empty;
            }

            return output
                .Replace("\r\n", "\n")
                .Replace("\r", "\n")
                .Trim();
        }

        // =====================================================
        // CHALLENGE VALIDATION
        // =====================================================

        private bool IsChallengeSolved(
            CodeExecutionResult result,
            CodingChallenge challenge)
        {
            if (!result.Success)
            {
                return false;
            }

            if (!result.CompilationSucceeded)
            {
                return false;
            }

            if (!result.RuntimeSucceeded)
            {
                return false;
            }

            if (result.TotalTests > 0)
            {
                return result.PassedTests ==
                       result.TotalTests;
            }

            return NormalizeOutput(
                       result.Output)
                   ==
                   NormalizeOutput(
                       challenge.ExpectedOutput);
        }

        // =====================================================
        // LANGUAGE
        // =====================================================

        private string GetLanguage(
            RunCodeRequest request)
        {
            if (string.IsNullOrWhiteSpace(
                request.Language))
            {
                return "C#";
            }

            return request.Language;
        }

        // =====================================================
        // REWARD HELPERS
        // =====================================================
        private void UpdateSubmissionRewards(
    ChallengeSubmission submission,
    CodingChallenge challenge,
    bool completed)
        {
            if (!completed)
            {
                submission.EarnedXP = 0;

                submission.EarnedCoins = 0;

                return;
            }

            submission.EarnedXP =
                challenge.XPReward;

            submission.EarnedCoins =
                challenge.CoinReward;
        }

        // =====================================================
        // CREATE JSON RESULT
        // =====================================================

        private object CreateResult(
            CodeExecutionResult result,
            ChallengeSubmission submission,
            Developer developer,
            bool challengeCompleted,
            bool alreadyCompleted)
        {
            return new
            {
                // =============================================
                // STATUS
                // =============================================

                success =
                    result.Success,

                challengeCompleted =
                    challengeCompleted,

                alreadyCompleted =
                    alreadyCompleted,

                // =============================================
                // EXECUTION
                // =============================================

                compilationSucceeded =
                    result.CompilationSucceeded,

                runtimeSucceeded =
                    result.RuntimeSucceeded,

                output =
                    result.Output,

                error =
                    result.Error,

                // =============================================
                // TEST CASES
                // =============================================

                passedTests =
                    result.PassedTests,

                failedTests =
                    result.FailedTests,

                totalTests =
                    result.TotalTests,

                score =
                    result.Score,

                // =============================================
                // PERFORMANCE
                // =============================================

                executionTimeMs =
                    result.ExecutionTimeMs,

                memoryUsageMB =
                    result.MemoryUsageMB,

                // =============================================
                // REWARDS
                // =============================================

                xpEarned =
                    submission.EarnedXP,

                coinsEarned =
                    submission.EarnedCoins,

                // =============================================
                // PLAYER
                // =============================================

                currentXP =
                    developer.XP,

                currentLevel =
                    developer.Level,

                currentCoins =
                    developer.Coins,

                // =============================================
                // UI FLAGS
                // =============================================

                showRewardPopup =
                    challengeCompleted,

                showLevelUpPopup =
                    false,

                showAchievementPopup =
                    false,

                showQuestPopup =
                    false
            };
        }
    }
}