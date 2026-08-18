using DevQuest.Models;
using DevQuest.Services;

using Microsoft.AspNetCore.Mvc;

namespace DevQuest.Controllers
{
    public class LeaderboardController : Controller
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly LeaderboardService _leaderboard;

        public LeaderboardController(
            LeaderboardService leaderboard)
        {
            _leaderboard =
                leaderboard;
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
        // LEADERBOARD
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

            List<LeaderboardEntry> players =
                await _leaderboard
                    .GetTopPlayersAsync(100);

            ViewBag.PlayerRank =
                await _leaderboard
                    .GetPlayerRankAsync(
                        DeveloperId!);

            ViewBag.CurrentPlayer =
                await _leaderboard
                    .GetPlayerEntryAsync(
                        DeveloperId!);

            return View(players);
        }
    }
}