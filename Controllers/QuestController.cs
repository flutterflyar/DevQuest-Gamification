using DevQuest.Services;
using DevQuest.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevQuest.Controllers
{
    public class QuestController : Controller
    {
        private readonly FirestoreService _firestore;
        private readonly QuestService _questService;

        public QuestController(
            FirestoreService firestore,
            QuestService questService)
        {
            _firestore = firestore;
            _questService = questService;
        }

        // =====================================================
        // HELPERS
        // =====================================================

        private string? GetDeveloperId()
        {
            return HttpContext.Session.GetString("DeveloperId");
        }

        private async Task<QuestViewModel?> BuildQuestViewModelAsync(
            string developerId)
        {
            var developer =
                await _firestore.GetDeveloperAsync(developerId);

            if (developer == null)
                return null;

            // Generate today's quests automatically
            await _questService.GenerateDailyQuestsAsync(
                developerId);

            var quests =
                await _firestore.GetDailyQuestsAsync(
                    developerId);

            return new QuestViewModel
            {
                Developer = developer,

                DailyQuests = quests,

                WeeklyQuests = new(),

                CompletedQuests =
                    quests
                    .Where(x => x.IsCompleted)
                    .ToList(),

                TotalQuests = quests.Count,

                CompletedCount =
                    quests.Count(x => x.IsCompleted),

                RemainingCount =
                    quests.Count(x => !x.IsCompleted),

                CompletionPercentage =
                    _questService.GetCompletionPercentage(
                        quests),

                TotalRewardXP =
                    _questService.TotalRewardXP(
                        quests),

                ClaimedRewardXP =
                    quests
                    .Where(x => x.RewardClaimed)
                    .Sum(x => x.XPReward)
            };
        }

        // =====================================================
        // ALL QUESTS
        // =====================================================

        public async Task<IActionResult> Index()
        {
            var developerId = GetDeveloperId();

            if (string.IsNullOrEmpty(developerId))
                return RedirectToAction(
                    "Login",
                    "Account");

            var vm =
                await BuildQuestViewModelAsync(
                    developerId);

            if (vm == null)
                return RedirectToAction(
                    "Login",
                    "Account");

            return View(vm);
        }

        // =====================================================
        // DAILY QUESTS
        // =====================================================

        public async Task<IActionResult> Daily()
        {
            var developerId = GetDeveloperId();

            if (string.IsNullOrEmpty(developerId))
                return RedirectToAction(
                    "Login",
                    "Account");

            var vm =
                await BuildQuestViewModelAsync(
                    developerId);

            if (vm == null)
                return RedirectToAction(
                    "Login",
                    "Account");

            return View(vm);
        }

        // =====================================================
        // WEEKLY QUESTS
        // =====================================================

        public async Task<IActionResult> Weekly()
        {
            var developerId = GetDeveloperId();

            if (string.IsNullOrEmpty(developerId))
                return RedirectToAction(
                    "Login",
                    "Account");

            var vm =
                await BuildQuestViewModelAsync(
                    developerId);

            if (vm == null)
                return RedirectToAction(
                    "Login",
                    "Account");

            return View(vm);
        }
        // =====================================================
        // COMPLETED QUESTS
        // =====================================================

        public async Task<IActionResult> Completed()
        {
            var developerId = GetDeveloperId();

            if (string.IsNullOrEmpty(developerId))
                return RedirectToAction(
                    "Login",
                    "Account");

            var vm =
                await BuildQuestViewModelAsync(
                    developerId);

            if (vm == null)
                return RedirectToAction(
                    "Login",
                    "Account");

            vm.DailyQuests =
                vm.CompletedQuests;

            return View(vm);
        }

        // =====================================================
        // QUEST DETAILS
        // =====================================================

        public async Task<IActionResult> Details(string id)
        {
            var developerId = GetDeveloperId();

            if (string.IsNullOrEmpty(developerId))
                return RedirectToAction(
                    "Login",
                    "Account");

            var vm =
                await BuildQuestViewModelAsync(
                    developerId);

            if (vm == null)
                return RedirectToAction(
                    "Login",
                    "Account");

            vm.SelectedQuest =
                vm.DailyQuests
                  .FirstOrDefault(x => x.Id == id);

            if (vm.SelectedQuest == null)
                return NotFound();

            return View(vm);
        }

        // =====================================================
        // CLAIM QUEST REWARD
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> ClaimReward(
            string questId)
        {
            var developerId = GetDeveloperId();

            if (string.IsNullOrEmpty(developerId))
                return RedirectToAction(
                    "Login",
                    "Account");

            var developer =
                await _firestore.GetDeveloperAsync(
                    developerId);

            if (developer == null)
                return RedirectToAction(
                    "Login",
                    "Account");

            await _questService.ClaimRewardAsync(
                developer,
                questId);

            TempData["Success"] =
                "Quest reward claimed successfully.";

            return RedirectToAction(nameof(Index));
        }
        // =====================================================
        // RESET DAILY QUESTS
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> Reset()
        {
            var developerId = GetDeveloperId();

            if (string.IsNullOrEmpty(developerId))
                return RedirectToAction(
                    "Login",
                    "Account");

            await _questService.ResetDailyQuestsAsync(
                developerId);

            TempData["Success"] =
                "Daily quests have been regenerated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // =====================================================
        // GENERATE DAILY QUESTS (TESTING)
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> Generate()
        {
            var developerId = GetDeveloperId();

            if (string.IsNullOrEmpty(developerId))
                return RedirectToAction(
                    "Login",
                    "Account");

            await _questService.GenerateDailyQuestsAsync(
                developerId);

            TempData["Success"] =
                "Today's quests generated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // =====================================================
        // DELETE QUEST (ADMIN / TESTING)
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction(nameof(Index));

            await _firestore.DeleteAsync(
                "DailyQuests",
                id);

            TempData["Success"] =
                "Quest deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}