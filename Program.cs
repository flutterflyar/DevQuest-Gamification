using DevQuest.Firebase;
using DevQuest.Models;
using DevQuest.Services;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Grpc.Auth;
using System.Threading.Tasks;
namespace DevQuest

{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder =
                WebApplication.CreateBuilder(args);

            // ==================================================
            // MVC
            // ==================================================

            builder.Services
                .AddControllersWithViews();

            builder.Services
                .AddResponseCaching();

            builder.Services
                .AddHttpClient();

            builder.Services
                .AddHttpContextAccessor();

            // ==================================================
            // FIREBASE INITIALIZATION
            // ==================================================

            FirebaseConfig.Initialize();

            // ==================================================
            // FIRESTORE
            // ==================================================

            builder.Services.AddSingleton(provider =>
            {
                GoogleCredential credential =
                    GoogleCredential.FromFile(
                        FirebaseConfig.CredentialPath);

                return new FirestoreDbBuilder
                {
                    ProjectId =
                        FirebaseConfig.ProjectId,

                    ChannelCredentials =
                        credential.ToChannelCredentials()
                }
                .Build();
            });

            // ==================================================
            // FIREBASE SERVICES
            // ==================================================

            builder.Services
                .AddScoped<FirebaseAuthService>();

            builder.Services
                .AddScoped<FirestoreService>();

            // ==================================================
            // PART 2
            // ==================================================
            // ==================================================
            // CORE GAME SERVICES
            // ==================================================

            builder.Services
                .AddScoped<XPService>();

            builder.Services
                .AddScoped<LevelService>();

            builder.Services
                .AddScoped<ActivityService>();

            builder.Services
                .AddScoped<AchievementService>();

            builder.Services
                .AddScoped<QuestService>();

            // ==================================================
            // GITHUB SERVICES
            // ==================================================

            // ==================================================
            // GITHUB SERVICES
            // ==================================================

            builder.Services.Configure<GitHubSettings>(
    builder.Configuration.GetSection("GitHub"));

            builder.Services
                .AddScoped<GitHubService>();

            builder.Services
                .AddScoped<GitHubRepositoryService>();

            builder.Services
                .AddScoped<GitHubCommitService>();

            builder.Services
                .AddScoped<GitHubIssueService>();

            builder.Services
                .AddScoped<GitHubPullRequestService>();

            builder.Services
                .AddScoped<GitHubReleaseService>();

            builder.Services
                .AddScoped<GitHubBranchService>();

            builder.Services
                .AddScoped<GitHubStatisticsService>();

            builder.Services
                .AddScoped<GitHubGameService>();

            builder.Services
                .AddScoped<GitHubSyncService>();

            // ==================================================
            // PART 3
            // ==================================================
            // ==================================================
            // OTHER APPLICATION SERVICES
            // ==================================================

            builder.Services
                .AddScoped<LeaderboardService>();

            builder.Services
                .AddScoped<NotificationService>();

            builder.Services
                .AddScoped<RewardService>();

            builder.Services
                .AddScoped<SubmissionService>();

            builder.Services
            .AddScoped<CodeExecutionService>();
                    builder.Services
            .AddScoped<ChallengeService>();
            builder.Services
    .AddScoped<TestCaseRunnerService>();

            builder.Services
                .AddScoped<ArenaRewardService>();

            builder.Services
                .AddScoped<ChallengeSeederService>();

            // ==================================================
            // SESSION
            // ==================================================

            builder.Services
                .AddDistributedMemoryCache();

            builder.Services
                .AddSession(options =>
                {
                    options.IdleTimeout =
                        TimeSpan.FromHours(12);

                    options.Cookie.HttpOnly = true;

                    options.Cookie.IsEssential = true;
                });

            // ==================================================
            // BUILD APPLICATION
            // ==================================================

            var app =
                builder.Build();
            // ==================================================
            // SEED CODING CHALLENGES
            // ==================================================

            using (IServiceScope scope =
                app.Services.CreateScope())
            {
                ChallengeSeederService seeder =
                    scope.ServiceProvider
                        .GetRequiredService<
                            ChallengeSeederService>();

                FirestoreService firestore =
                    scope.ServiceProvider
                        .GetRequiredService<
                            FirestoreService>();

                List<CodingChallenge> challenges =
                    await firestore
                        .GetCodingChallengesAsync();

                if (challenges.Count == 0)
                {
                    await seeder.SeedAsync();
                }
            }
            // ==================================================
            // PART 4
            // ==================================================

            // ==================================================
            // MIDDLEWARE
            // ==================================================

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");

                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthorization();

            app.UseResponseCaching();

            // ==================================================
            // PART 5
            // ==================================================
            // ==================================================
            // ROUTING
            // ==================================================

            app.MapControllerRoute(
                name: "default",
                pattern:
                "{controller=Account}/{action=Login}/{id?}");

            // ==================================================
            // RUN APPLICATION
            // ==================================================

            app.Run();
        }
    }
}