using DevQuest.Models;
using DevQuest.Services;
using DevQuest.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevQuest.Controllers
{
    public class ProfileController : Controller
    {
        private readonly FirestoreService _firestore;

        public ProfileController(FirestoreService firestore)
        {
            _firestore = firestore;
        }

        // ============================================================
        // Helper
        // ============================================================

        private async Task<Developer?> GetCurrentDeveloperAsync()
        {
            string? developerId =
                HttpContext.Session.GetString("DeveloperId");

            if (string.IsNullOrWhiteSpace(developerId))
                return null;

            return await _firestore.GetDeveloperAsync(developerId);
        }

        private static string GetPlayerRank(int level)
        {
            if (level >= 50)
                return "Legend";

            if (level >= 40)
                return "Master";

            if (level >= 30)
                return "Diamond";

            if (level >= 20)
                return "Platinum";

            if (level >= 10)
                return "Gold";

            if (level >= 5)
                return "Silver";

            return "Bronze";
        }

        private static int GetProgressPercentage(int xp, int level)
        {
            int previousLevelXP = (level - 1) * 100;
            int currentLevelXP = level * 100;

            int requiredXP = currentLevelXP - previousLevelXP;
            int gainedXP = xp - previousLevelXP;

            if (requiredXP <= 0)
                return 0;

            return Math.Max(0,
                Math.Min(100, gainedXP * 100 / requiredXP));
        }

        // ============================================================
        // PROFILE
        // ============================================================

        public async Task<IActionResult> Index()
        {
            Developer? developer =
                await GetCurrentDeveloperAsync();

            if (developer == null)
                return RedirectToAction("Login", "Account");

            ProfileViewModel vm = new()
            {
                Developer = developer,
                ProgressPercentage =
                    GetProgressPercentage(
                        developer.XP,
                        developer.Level),

                PlayerRank =
                    GetPlayerRank(
                        developer.Level)
            };

            return View(vm);
        }

        // ============================================================
        // EDIT PROFILE
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            Developer? developer =
                await GetCurrentDeveloperAsync();

            if (developer == null)
                return RedirectToAction("Login", "Account");

            ProfileViewModel vm = new()
            {
                Developer = developer,
                ProgressPercentage =
                    GetProgressPercentage(
                        developer.XP,
                        developer.Level),

                PlayerRank =
                    GetPlayerRank(
                        developer.Level)
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            Developer? developer =
                await GetCurrentDeveloperAsync();

            if (developer == null)
                return RedirectToAction("Login", "Account");

            developer.Name = model.Developer.Name;
            developer.Username = model.Developer.Username;
            developer.AvatarUrl = model.Developer.AvatarUrl;
            developer.GitHubUsername = model.Developer.GitHubUsername;
            developer.GitHubConnected = model.Developer.GitHubConnected;

            await _firestore.UpdateDeveloperAsync(developer);

            TempData["Success"] =
                "Profile updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // STATISTICS
        // ============================================================

        public async Task<IActionResult> Statistics()
        {
            Developer? developer =
                await GetCurrentDeveloperAsync();

            if (developer == null)
                return RedirectToAction("Login", "Account");

            int previousXP = (developer.Level - 1) * 100;
            int currentXP = developer.XP - previousXP;
            int requiredXP = developer.Level * 100 - previousXP;

            StatisticsViewModel vm = new()
            {
                Developer = developer,
                CurrentXP = currentXP,
                RequiredXP = requiredXP,
                ProgressPercentage =
                    GetProgressPercentage(
                        developer.XP,
                        developer.Level),

                PlayerRank =
                    GetPlayerRank(
                        developer.Level)
            };

            return View(vm);
        }

        // ============================================================
        // SETTINGS
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> Settings()
        {
            Developer? developer =
                await GetCurrentDeveloperAsync();

            if (developer == null)
                return RedirectToAction("Login", "Account");

            SettingsViewModel vm = new()
            {
                DeveloperId = developer.Id,
                Email = developer.Email,
                CreatedAt = developer.CreatedAt,
                GitHubConnected = developer.GitHubConnected,
                GitHubUsername = developer.GitHubUsername
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Settings(SettingsViewModel model)
        {
            Developer? developer =
                await GetCurrentDeveloperAsync();

            if (developer == null)
                return RedirectToAction("Login", "Account");

            developer.GitHubConnected = model.GitHubConnected;
            developer.GitHubUsername = model.GitHubUsername;

            await _firestore.UpdateDeveloperAsync(developer);

            TempData["Success"] =
                "Settings updated successfully.";

            return RedirectToAction(nameof(Settings));
        }
    }
}