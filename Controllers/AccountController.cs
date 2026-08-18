using DevQuest.Models;
using DevQuest.Services;
using DevQuest.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevQuest.Controllers
{
    public class AccountController : Controller
    {
        private readonly FirebaseAuthService _authService;

        private readonly FirestoreService _firestore;

        public AccountController(
            FirebaseAuthService authService,
            FirestoreService firestore)
        {
            _authService = authService;

            _firestore = firestore;
        }

        // ============================================================
        // REGISTER
        // ============================================================

        [HttpGet]
        public IActionResult Register()
        {
            if (HttpContext.Session.GetString(
                "DeveloperId") != null)
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard");
            }

            return View();


        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                string? developerId =
                    await _authService.RegisterAsync(
                        model.Email,
                        model.Password);

                if (string.IsNullOrWhiteSpace(developerId))
                {
                    ModelState.AddModelError(
                        "",
                        "Registration failed.");

                    return View(model);
                }

                Developer developer = new()
                {
                    Id = developerId,

                    Name = model.Name,

                    Username = model.Username,

                    Email = model.Email,

                    AvatarUrl = "/images/default-avatar.png",

                    XP = 0,

                    Level = 1,

                    Streak = 0,

                    TotalCommits = 0,

                    TotalAchievements = 0,

                    GitHubConnected = false,

                    GitHubUsername = string.Empty,

                    CreatedAt = DateTime.UtcNow,

                    LastLogin = DateTime.UtcNow
                };

                await _firestore.CreateDeveloperAsync(
                    developer);

                TempData["Success"] =
                    "Account created successfully.";

                return RedirectToAction(nameof(Login));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    ex.Message);

                return View(model);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Login(
    LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                string? developerId =
                    await _authService.LoginAsync(
                        model.Email,
                        model.Password);

                if (string.IsNullOrWhiteSpace(
                    developerId))
                {
                    ModelState.AddModelError(
                        "",
                        "Invalid email or password.");

                    return View(model);
                }

                Developer? developer =
                    await _firestore
                        .GetDeveloperAsync(
                            developerId);

                if (developer == null)
                {
                    ModelState.AddModelError(
                        "",
                        "Developer profile not found.");

                    return View(model);
                }

                developer.LastLogin =
                    DateTime.UtcNow;

                await _firestore
                    .UpdateDeveloperAsync(
                        developer);

                // =====================================================
                // SESSION
                // =====================================================

                HttpContext.Session.SetString(
                    "DeveloperId",
                    developer.Id);

                HttpContext.Session.SetString(
                    "DeveloperName",
                    developer.Name);

                HttpContext.Session.SetString(
                    "DeveloperEmail",
                    developer.Email);

                HttpContext.Session.SetString(
                    "Username",
                    developer.Username);

                HttpContext.Session.SetString(
                    "GitHubConnected",
                    developer.GitHubConnected
                        .ToString());

                HttpContext.Session.SetString(
                    "Level",
                    developer.Level
                        .ToString());

                HttpContext.Session.SetString(
                    "XP",
                    developer.XP
                        .ToString());

                HttpContext.Session.SetString(
                    "RankTitle",
                    developer.RankTitle
                    ?? string.Empty);

               return RedirectToAction(
                    "Index",
                    "Dashboard");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    ex.Message);

                return View(model);
            }
        }

        // ============================================================
        // FORGOT PASSWORD
        // ============================================================

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(
            string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError(
                    "",
                    "Please enter your email address.");

                return View();
            }

            // =====================================================
            // TODO
            // Firebase Password Reset API
            // =====================================================

            TempData["Success"] =
                "If an account exists, a password reset link has been sent.";

            return RedirectToAction(
                nameof(Login));
        }

        // ============================================================
        // LOGOUT
        // ============================================================

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                nameof(Login));
        }

        // ============================================================
        // ACCESS DENIED
        // ============================================================

        public IActionResult AccessDenied()
        {
            return View();
        }

        // ============================================================
        // SESSION CHECK
        // ============================================================

        private bool IsLoggedIn()
        {
            return !string.IsNullOrWhiteSpace(
                HttpContext.Session.GetString(
                    "DeveloperId"));
        }

        // ============================================================
        // LOGIN
        // ============================================================

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("DeveloperId") != null)
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard");
            }

            return View();
        }
    }
}