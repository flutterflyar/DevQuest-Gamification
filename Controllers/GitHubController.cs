using DevQuest.Models;
using DevQuest.Services;
using DevQuest.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevQuest.Controllers
{
    public class GitHubController : Controller
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;

        private readonly GitHubService _gitHubService;

        private readonly GitHubSyncService _gitHubSyncService;

        public GitHubController(
            FirestoreService firestore,
            GitHubService gitHubService,
            GitHubSyncService gitHubSyncService)
        {
            _firestore = firestore;

            _gitHubService = gitHubService;

            _gitHubSyncService = gitHubSyncService;
        }

        // =====================================================
        // HELPER
        // =====================================================

        private string? DeveloperId =>
            HttpContext.Session.GetString(
                "DeveloperId");

        private bool IsLoggedIn()
        {
            return !string.IsNullOrWhiteSpace(
                DeveloperId);
        }

        private IActionResult? EnsureLoggedIn()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            return null;
        }

        // =====================================================
        // INDEX
        // =====================================================

        public async Task<IActionResult> Index()
        {
            IActionResult? login =
                EnsureLoggedIn();

            if (login != null)
            {
                return login;
            }

            GitHubViewModel model =
                new GitHubViewModel();

            try
            {
                Developer? developer =
                    await _firestore.GetDeveloperAsync(
                        DeveloperId!);

                if (developer != null)
                {
                    model.IsConnected =
                        developer.GitHubConnected;

                    model.Username =
                        developer.GitHubUsername;
                }

                // Future:
                // Load profile, repositories,
                // commits, issues and statistics here.

                return View(model);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "GITHUB INDEX ERROR");

                Console.WriteLine(ex);

                Console.WriteLine(
                    "====================================");

                TempData["Error"] =
                    "Unable to load GitHub information.";

                return View(model);
            }
        }

        // =====================================================
        // CONNECT GITHUB
        // =====================================================

        public IActionResult Connect()
        {
            IActionResult? login =
                EnsureLoggedIn();

            if (login != null)
            {
                return login;
            }

            try
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "CONNECT GITHUB");

                Console.WriteLine(
                    $"Developer : {DeveloperId}");

                Console.WriteLine(
                    "====================================");

                string state =
                    Guid.NewGuid().ToString();

                HttpContext.Session.SetString(
                    "GitHubState",
                    state);

                string authorizationUrl =
                    _gitHubService.GetAuthorizationUrl(
                        state);

                Console.WriteLine(
                    authorizationUrl);

                return Redirect(
                    authorizationUrl);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "CONNECT ERROR");

                Console.WriteLine(ex);

                Console.WriteLine(
                    "====================================");

                TempData["Error"] =
                    "Unable to start GitHub authentication.";

                return RedirectToAction(
                    nameof(Index));
            }
        }

        // =====================================================
        // GITHUB CALLBACK
        // =====================================================
        // =====================================================
        // GITHUB CALLBACK
        // =====================================================

        public async Task<IActionResult> Callback(
            string? code,
            string? state)
        {
            IActionResult? login =
                EnsureLoggedIn();

            if (login != null)
            {
                return login;
            }

            try
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "GITHUB CALLBACK");

                Console.WriteLine(
                    $"Developer : {DeveloperId}");

                Console.WriteLine(
                    $"Code      : {code}");

                Console.WriteLine(
                    $"State     : {state}");

                Console.WriteLine(
                    "====================================");

                // ==========================================
                // VALIDATE STATE
                // ==========================================

                string savedState =
                    HttpContext.Session.GetString(
                        "GitHubState")
                    ?? string.Empty;

                if (string.IsNullOrWhiteSpace(state) ||
                    savedState != state)
                {
                    TempData["Error"] =
                        "Invalid GitHub authorization request.";

                    return RedirectToAction(
                        nameof(Index));
                }

                // ==========================================
                // VALIDATE CODE
                // ==========================================

                if (string.IsNullOrWhiteSpace(code))
                {
                    TempData["Error"] =
                        "GitHub authorization failed.";

                    return RedirectToAction(
                        nameof(Index));
                }

                // ==========================================
                // EXCHANGE CODE
                // ==========================================

                string accessToken =
                    await _gitHubService.ExchangeCodeAsync(
                        code);

                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    TempData["Error"] =
                        "Unable to obtain GitHub access token.";

                    return RedirectToAction(
                        nameof(Index));
                }

                Console.WriteLine(
                    "Access Token Received");

                // ==========================================
                // DOWNLOAD USER
                // ==========================================

                GitHubUser gitHubUser =
                    await _gitHubService.GetCurrentUserAsync(
                        accessToken);

                Console.WriteLine(
                    "GitHub User Downloaded");

                Console.WriteLine(
                    $"Login : {gitHubUser.Login}");

                Console.WriteLine(
                    $"Name  : {gitHubUser.Name}");

                Console.WriteLine(
                    $"Id    : {gitHubUser.Id}");

                // ==========================================
                // SAVE CONNECTION
                // ==========================================

                await _gitHubService.SaveAccountAsync(
                    DeveloperId!,
                    gitHubUser,
                    accessToken);

                Console.WriteLine(
                    "GitHub Account Saved");

                // ==========================================
                // UPDATE DEVELOPER
                // ==========================================

                Developer? developer =
                    await _firestore.GetDeveloperAsync(
                        DeveloperId!);

                if (developer != null)
                {
                    developer.GitHubConnected = true;

                    developer.GitHubUsername =
                        gitHubUser.Login;

                    await _firestore.UpdateDeveloperAsync(
                        developer);

                    Console.WriteLine(
                        "Developer Updated");
                }

                // ==========================================
                // FIRST SYNC
                // ==========================================

                Console.WriteLine(
                    "Starting Initial Sync");

                await _gitHubSyncService.SyncAsync(
                    DeveloperId!);

                Console.WriteLine(
                    "Initial Sync Complete");

                // ==========================================
                // CLEAN SESSION
                // ==========================================

                HttpContext.Session.Remove(
                    "GitHubState");

                TempData["Success"] =
                    $"GitHub account '{gitHubUser.Login}' connected successfully.";

                return RedirectToAction(
                    nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "CALLBACK ERROR");

                Console.WriteLine(ex);

                Console.WriteLine(
                    "====================================");

                TempData["Error"] =
                    ex.Message;

                return RedirectToAction(
                    nameof(Index));
            }
        }
        // =====================================================
        // SYNC GITHUB
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sync()
        {
            IActionResult? login =
                EnsureLoggedIn();

            if (login != null)
            {
                return login;
            }

            try
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "GITHUB SYNC STARTED");

                Console.WriteLine(
                    $"Developer : {DeveloperId}");

                Console.WriteLine(
                    "====================================");

                await _gitHubSyncService.SyncAsync(
                    DeveloperId!);

                Console.WriteLine(
                    "GITHUB SYNC COMPLETED");

                TempData["Success"] =
                    "GitHub synchronized successfully.";
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "SYNC ERROR");

                Console.WriteLine(ex);

                Console.WriteLine(
                    "====================================");

                TempData["Error"] =
                    "Unable to synchronize GitHub.";
            }

            return RedirectToAction(
                nameof(Index));
        }

        // =====================================================
        // DISCONNECT GITHUB
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Disconnect()
        {
            IActionResult? login =
                EnsureLoggedIn();

            if (login != null)
            {
                return login;
            }

            try
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "DISCONNECT GITHUB");

                Console.WriteLine(
                    $"Developer : {DeveloperId}");

                Console.WriteLine(
                    "====================================");

                await _gitHubService.DisconnectAsync(
                    DeveloperId!);

                Developer? developer =
                    await _firestore.GetDeveloperAsync(
                        DeveloperId!);

                if (developer != null)
                {
                    developer.GitHubConnected = false;

                    developer.GitHubUsername =
                        string.Empty;

                    await _firestore.UpdateDeveloperAsync(
                        developer);
                }

                HttpContext.Session.Remove(
                    "GitHubState");

                TempData["Success"] =
                    "GitHub account disconnected successfully.";
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "DISCONNECT ERROR");

                Console.WriteLine(ex);

                Console.WriteLine(
                    "====================================");

                TempData["Error"] =
                    "Unable to disconnect GitHub.";
            }

            return RedirectToAction(
                nameof(Index));
        }

        // =====================================================
        // SWITCH GITHUB ACCOUNT
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SwitchAccount()
        {
            IActionResult? login =
                EnsureLoggedIn();

            if (login != null)
            {
                return login;
            }

            try
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "SWITCH GITHUB ACCOUNT");

                Console.WriteLine(
                    $"Developer : {DeveloperId}");

                Console.WriteLine(
                    "====================================");

                await _gitHubService.DeleteConnectionAsync(
                    DeveloperId!);

                Developer? developer =
                    await _firestore.GetDeveloperAsync(
                        DeveloperId!);

                if (developer != null)
                {
                    developer.GitHubConnected = false;

                    developer.GitHubUsername =
                        string.Empty;

                    await _firestore.UpdateDeveloperAsync(
                        developer);
                }

                HttpContext.Session.Remove(
                    "GitHubState");

                TempData["Info"] =
                    "Please connect another GitHub account.";

                return RedirectToAction(
                    nameof(Connect));
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "====================================");

                Console.WriteLine(
                    "SWITCH ACCOUNT ERROR");

                Console.WriteLine(ex);

                Console.WriteLine(
                    "====================================");

                TempData["Error"] =
                    "Unable to switch GitHub account.";

                return RedirectToAction(
                    nameof(Index));
            }
        }

        // =====================================================
        // ERROR
        // =====================================================

        public IActionResult Error(
            string message)
        {
            TempData["Error"] = message;

            return RedirectToAction(
                nameof(Index));
        }
    }
}