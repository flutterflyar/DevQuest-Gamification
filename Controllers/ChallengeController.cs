using DevQuest.Models;
using DevQuest.Services;
using DevQuest.ViewModels;

using Microsoft.AspNetCore.Mvc;

namespace DevQuest.Controllers
{
    public class ChallengeController : Controller
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;

        private readonly ChallengeService _challengeService;

        public ChallengeController(
            FirestoreService firestore,
            ChallengeService challengeService)
        {
            _firestore = firestore;

            _challengeService = challengeService;
        }

        // =====================================================
        // CURRENT PLAYER
        // =====================================================

        private string? DeveloperId =>
            HttpContext.Session.GetString(
                "DeveloperId");

        private bool IsLoggedIn()
        {
            return !string.IsNullOrWhiteSpace(
                DeveloperId);
        }

        // =====================================================
        // CHALLENGE BROWSER
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        DeveloperId!);

            if (developer == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            CodingChallengeBrowserViewModel model =
                await _challengeService
                    .GetBrowserAsync(
                        developer);

            return View(model);
        }

        // =====================================================
        // OPEN CHALLENGE
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Open(
            string id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            CodingChallenge? challenge =
                await _firestore
                    .GetCodingChallengeAsync(
                        id);

            if (challenge == null)
            {
                return NotFound();
            }

            return RedirectToAction(
                "Index",
                "CodingArena",
                new
                {
                    challengeId = id
                });
        }

       
        // =====================================================
        // CATEGORY
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Category(
            string category)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        DeveloperId!);

            if (developer == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            CodingChallengeBrowserViewModel model =
                await _challengeService
                    .GetBrowserAsync(
                        developer);

            if (!string.Equals(
                    category,
                    "All",
                    StringComparison.OrdinalIgnoreCase))
            {
                model.Challenges =
                    model.Challenges
                        .Where(x =>
                            x.Category == category)
                        .ToList();
            }

            return View(
                "Index",
                model);
        }
        // =====================================================
        // NEXT CHALLENGE
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> ContinueLearning()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        DeveloperId!);

            if (developer == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            CodingChallengeBrowserViewModel model =
                await _challengeService
                    .GetBrowserAsync(
                        developer);

            CodingChallenge? next =
                _challengeService
                    .GetNextChallenge(
                        model.Challenges);

            if (next == null)
            {
                return RedirectToAction(
                    "Index");
            }

            return RedirectToAction(
                "Index",
                "CodingArena",
                new
                {
                    challengeId = next.Id
                });
        }

        // =====================================================
        // SEARCH
        // =====================================================

        // =====================================================
        // SEARCH
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Search(
            string? keyword)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        DeveloperId!);

            if (developer == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            CodingChallengeBrowserViewModel model =
                await _challengeService
                    .GetBrowserAsync(
                        developer);

            if (!string.IsNullOrWhiteSpace(
                keyword))
            {
                model.Challenges =
                    _challengeService
                        .Search(
                            model.Challenges,
                            keyword.Trim());
            }

            return View(
                "Index",
                model);
        }
        // =====================================================
        // FILTER
        // =====================================================

        // =====================================================
        // FILTER BY DIFFICULTY
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Difficulty(
            string? difficulty)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            Developer? developer =
                await _firestore
                    .GetDeveloperAsync(
                        DeveloperId!);

            if (developer == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            CodingChallengeBrowserViewModel model =
                await _challengeService
                    .GetBrowserAsync(
                        developer);

            if (!string.IsNullOrWhiteSpace(
                    difficulty) &&
                !difficulty.Equals(
                    "All",
                    StringComparison.OrdinalIgnoreCase))
            {
                model.Challenges =
                    _challengeService
                        .FilterDifficulty(
                            model.Challenges,
                            difficulty);
            }

            return View(
                "Index",
                model);
        }
    }
}