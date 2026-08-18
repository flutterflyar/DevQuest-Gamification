using DevQuest.Models;
using DevQuest.Services;
using DevQuest.ViewModels;

using Microsoft.AspNetCore.Mvc;

namespace DevQuest.Controllers
{
    public class AchievementController
        : Controller
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService
            _firestore;

        private readonly AchievementService
            _achievementService;

        public AchievementController(
            FirestoreService firestore,
            AchievementService achievementService)
        {
            _firestore =
                firestore;

            _achievementService =
                achievementService;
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
        // ACHIEVEMENT GALLERY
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

            AchievementViewModel model =
                new AchievementViewModel();

            model.DeveloperId =
                developer.Id;

            model.DeveloperName =
                developer.Name;

            model.Level =
                developer.Level;

            model.XP =
                developer.XP;

            model.Coins =
                developer.Coins;
            // =====================================================
            // LOAD ACHIEVEMENTS
            // =====================================================

            model.Achievements =
                await _achievementService
                    .GetAchievementsAsync();

            model.UnlockedAchievements =
                await _achievementService
                    .GetDeveloperAchievementsAsync(
                        developer.Id);

            model.RecentAchievements =
                await _achievementService
                    .GetRecentAchievementsAsync(
                        developer.Id);

            // =====================================================
            // STATISTICS
            // =====================================================

            model.TotalAchievements =
                model.Achievements.Count;

            model.UnlockedCount =
                model.UnlockedAchievements.Count;

            model.LockedCount =
                model.TotalAchievements -
                model.UnlockedCount;

            model.CompletionPercentage =
                await _achievementService
                    .GetCompletionPercentageAsync(
                        developer.Id);

            model.TotalXPRewards =
                await _achievementService
                    .GetTotalAchievementXPAsync(
                        developer.Id);

            model.TotalCoinRewards =
                await _achievementService
                    .GetTotalAchievementCoinsAsync(
                        developer.Id);

            // =====================================================
            // CATEGORIES
            // =====================================================

            model.CodingAchievements =
                model.Achievements
                    .Where(x =>
                        x.Category == "Coding")
                    .ToList();

            model.LevelAchievements =
                model.Achievements
                    .Where(x =>
                        x.Category == "Level")
                    .ToList();

            model.GitHubAchievements =
                model.Achievements
                    .Where(x =>
                        x.Category == "GitHub")
                    .ToList();

            model.StreakAchievements =
                model.Achievements
                    .Where(x =>
                        x.Category == "Streak")
                    .ToList();

            model.CoinAchievements =
                model.Achievements
                    .Where(x =>
                        x.Category == "Coins")
                    .ToList();

            model.XPAchievements =
                model.Achievements
                    .Where(x =>
                        x.Category == "XP")
                    .ToList();
            // =====================================================
            // RETURN VIEW
            // =====================================================

            return View(model);
        }

        // =====================================================
        // SEARCH
        // =====================================================

        [HttpGet]
        public async Task<IActionResult> Search(
            string keyword)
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

            AchievementViewModel model =
                await BuildViewModelAsync(
                    developer);

            if (!string.IsNullOrWhiteSpace(
                keyword))
            {
                keyword =
                    keyword.ToLower();

                model.Achievements =
                    model.Achievements
                        .Where(x =>
                            x.Title.ToLower()
                                .Contains(keyword) ||

                            x.Description.ToLower()
                                .Contains(keyword))
                        .ToList();
            }

            return View(
                "Index",
                model);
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

            AchievementViewModel model =
                await BuildViewModelAsync(
                    developer);

            if (!string.IsNullOrWhiteSpace(
                category) &&
                category != "All")
            {
                model.Achievements =
                    model.Achievements
                        .Where(x =>
                            x.Category ==
                            category)
                        .ToList();
            }

            return View(
                "Index",
                model);
        }

        // =====================================================
        // BUILD MODEL
        // =====================================================

        private async Task<AchievementViewModel>
            BuildViewModelAsync(
            Developer developer)
        {
            AchievementViewModel model =
                new();

            model.DeveloperId =
                developer.Id;

            model.DeveloperName =
                developer.Name;

            model.Level =
                developer.Level;

            model.XP =
                developer.XP;

            model.Coins =
                developer.Coins;

            model.Achievements =
                await _achievementService
                    .GetAchievementsAsync();

            model.UnlockedAchievements =
                await _achievementService
                    .GetDeveloperAchievementsAsync(
                        developer.Id);

            model.RecentAchievements =
                await _achievementService
                    .GetRecentAchievementsAsync(
                        developer.Id);

            model.TotalAchievements =
                model.Achievements.Count;

            model.UnlockedCount =
                model.UnlockedAchievements.Count;

            model.LockedCount =
                model.TotalAchievements -
                model.UnlockedCount;

            model.CompletionPercentage =
                await _achievementService
                    .GetCompletionPercentageAsync(
                        developer.Id);

            model.TotalXPRewards =
                await _achievementService
                    .GetTotalAchievementXPAsync(
                        developer.Id);

            model.TotalCoinRewards =
                await _achievementService
                    .GetTotalAchievementCoinsAsync(
                        developer.Id);

            return model;
        }
    }
}