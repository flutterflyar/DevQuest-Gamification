using DevQuest.Models;
using Google.Cloud.Firestore;
namespace DevQuest.Services
{
    public class FirestoreService
    {
        private readonly FirestoreDb _db;

       

        public FirestoreService(FirestoreDb db)
        {
            _db = db;
        }

        // ==========================================================
        // DEVELOPERS
        // ==========================================================

        public async Task CreateDeveloperAsync(Developer developer)
        {
            await _db
                .Collection("Developers")
                .Document(developer.Id)
                .SetAsync(developer);
        }
        // ==========================================================
        // SAVE DEVELOPER ACHIEVEMENT
        // ==========================================================

        public async Task SaveDeveloperAchievementAsync(
            DeveloperAchievement achievement)
        {
            await _db
                .Collection("DeveloperAchievements")
                .Document(achievement.Id)
                .SetAsync(achievement);
        }

        public async Task<Developer?> GetDeveloperAsync(string developerId)
        {
            DocumentSnapshot snapshot = await _db
                .Collection("Developers")
                .Document(developerId)
                .GetSnapshotAsync();

            if (!snapshot.Exists)
                return null;

            return snapshot.ConvertTo<Developer>();
        }

        public async Task UpdateDeveloperAsync(Developer developer)
        {
            await _db
                .Collection("Developers")
                .Document(developer.Id)
                .SetAsync(developer, SetOptions.MergeAll);
        }

        public async Task<List<Developer>> GetLeaderboardAsync()
        {
            QuerySnapshot snapshot = await _db
                .Collection("Developers")
                .OrderByDescending("XP")
                .Limit(20)
                .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<Developer>())
                .ToList();
        }

        // ==========================================================
        // GET DEVELOPER ACTIVITIES
        // ==========================================================

        public async Task<List<DeveloperActivity>>
            GetDeveloperActivitiesAsync(
            string developerId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("Activities")
                    .WhereEqualTo(
                        nameof(DeveloperActivity.DeveloperId),
                        developerId)
                    .OrderByDescending(
                        nameof(DeveloperActivity.CreatedAt))
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x =>
                    x.ConvertTo<DeveloperActivity>())
                .ToList();
        }

        // ==========================================================
        // ACTIVITIES
        // ==========================================================

        public async Task AddActivityAsync(DeveloperActivity activity)
        {
            await _db
                .Collection("Activities")
                .Document(activity.Id)
                .SetAsync(activity);
        }
        // ==========================================================
        // SAVE ACTIVITY
        // ==========================================================

        public async Task SaveActivityAsync(
            DeveloperActivity activity)
        {
            await _db
                .Collection("Activities")
                .Document(activity.Id)
                .SetAsync(activity);
        }

        public async Task<List<DeveloperActivity>> GetRecentActivitiesAsync(string developerId)
        {
            QuerySnapshot snapshot = await _db
                .Collection("Activities")
                .WhereEqualTo("DeveloperId", developerId)
                .OrderByDescending("CreatedAt")
                .Limit(20)
                .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<DeveloperActivity>())
                .ToList();
        }

        // ==========================================================
        // DAILY QUESTS
        // ==========================================================

        public async Task AddDailyQuestAsync(DailyQuest quest)
        {
            await _db
                .Collection("DailyQuests")
                .Document(quest.Id)
                .SetAsync(quest);
        }

        public async Task UpdateDailyQuestAsync(DailyQuest quest)
        {
            await _db
                .Collection("DailyQuests")
                .Document(quest.Id)
                .SetAsync(quest, SetOptions.MergeAll);
        }

        public async Task<List<DailyQuest>> GetDailyQuestsAsync(string developerId)
        {
            QuerySnapshot snapshot = await _db
                .Collection("DailyQuests")
                .WhereEqualTo("DeveloperId", developerId)
                .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<DailyQuest>())
                .ToList();
        }

        // ==========================================================
        // ACHIEVEMENTS
        // ==========================================================

        public async Task AddAchievementAsync(Achievement achievement)
        {
            await _db
                .Collection("Achievements")
                .Document(achievement.Id)
                .SetAsync(achievement);
        }


        // ==========================================================
        // DEVELOPER ACHIEVEMENTS
        // ==========================================================

        public async Task UnlockAchievementAsync(DeveloperAchievement achievement)
        {
            await _db
                .Collection("DeveloperAchievements")
                .Document(achievement.Id)
                .SetAsync(achievement);
        }

        public async Task<List<DeveloperAchievement>> GetDeveloperAchievementsAsync(string developerId)
        {
            QuerySnapshot snapshot = await _db
                .Collection("DeveloperAchievements")
                .WhereEqualTo("DeveloperId", developerId)
                .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<DeveloperAchievement>())
                .ToList();
        }
        // ==========================================================
        // GITHUB REPOSITORIES
        // ==========================================================

        public async Task SaveRepositoryAsync(
            GitHubRepository repository)
        {
            await _db
                .Collection("GitHubRepositories")
                .Document(repository.Id)
                .SetAsync(repository);
        }

        public async Task SaveRepositoriesAsync(
            List<GitHubRepository> repositories)
        {
            WriteBatch batch = _db.StartBatch();

            foreach (var repository in repositories)
            {
                DocumentReference doc =
                    _db.Collection("GitHubRepositories")
                       .Document(repository.Id);

                batch.Set(doc, repository);
            }

            await batch.CommitAsync();
        }

        public async Task<List<GitHubRepository>>
            GetRepositoriesAsync(
            string developerId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubRepositories")
                    .WhereEqualTo("DeveloperId", developerId)
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubRepository>())
                .ToList();
        }

        public async Task<GitHubRepository?>
            GetRepositoryAsync(
            string repositoryId)
        {
            DocumentSnapshot snapshot =
                await _db
                    .Collection("GitHubRepositories")
                    .Document(repositoryId)
                    .GetSnapshotAsync();

            if (!snapshot.Exists)
                return null;

            return snapshot.ConvertTo<GitHubRepository>();
        }

        public async Task DeleteRepositoryAsync(
            string repositoryId)
        {
            await _db
                .Collection("GitHubRepositories")
                .Document(repositoryId)
                .DeleteAsync();
        }
        // ==========================================================
        // GITHUB COMMITS
        // ==========================================================

        public async Task SaveCommitAsync(
            GitHubCommit commit)
        {
            await _db
                .Collection("GitHubCommits")
                .Document(commit.CommitSha)
                .SetAsync(commit);
        }

        public async Task<List<GitHubCommit>>
            GetCommitsAsync(
            string developerId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubCommits")
                    .WhereEqualTo("DeveloperId", developerId)
                    .OrderByDescending("CommitDate")
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubCommit>())
                .ToList();
        }

        public async Task<bool>
            CommitExistsAsync(
            string commitSha)
        {
            DocumentSnapshot snapshot =
                await _db
                    .Collection("GitHubCommits")
                    .Document(commitSha)
                    .GetSnapshotAsync();

            return snapshot.Exists;
        }
        // ==========================================================
        // GITHUB ISSUES
        // ==========================================================

        public async Task SaveIssueAsync(
            GitHubIssue issue)
        {
            await _db
                .Collection("GitHubIssues")
                .Document(issue.Id)
                .SetAsync(issue);
        }

        public async Task<List<GitHubIssue>>
            GetIssuesAsync(
            string developerId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubIssues")
                    .WhereEqualTo("DeveloperId", developerId)
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubIssue>())
                .ToList();
        }
        // ==========================================================
        // GITHUB CONNECTION
        // ==========================================================

        public async Task SaveGitHubConnectionAsync(
            GitHubConnection connection)
        {
            await _db
                .Collection("GitHubConnections")
                .Document(connection.DeveloperId)
                .SetAsync(connection);
        }

        public async Task<GitHubConnection?>
            GetGitHubConnectionAsync(
            string developerId)
        {
            DocumentSnapshot snapshot =
                await _db
                    .Collection("GitHubConnections")
                    .Document(developerId)
                    .GetSnapshotAsync();

            if (!snapshot.Exists)
                return null;

            return snapshot.ConvertTo<GitHubConnection>();
        }

        // ==========================================================
        // UPDATE GITHUB CONNECTION
        // ==========================================================

        public async Task UpdateGitHubConnectionAsync(
            GitHubConnection connection)
        {
            await _db
                .Collection("GitHubConnections")
                .Document(connection.DeveloperId)
                .SetAsync(connection, SetOptions.MergeAll);
        }

        // ==========================================================
        // DELETE GITHUB CONNECTION
        // ==========================================================

        public async Task DeleteGitHubConnectionAsync(
            string developerId)
        {
            await _db
                .Collection("GitHubConnections")
                .Document(developerId)
                .DeleteAsync();
        }

        // ==========================================================
        // GITHUB USER
        // ==========================================================

        public async Task SaveGitHubUserAsync(
            GitHubUser user)
        {
            await _db
                .Collection("GitHubUsers")
                .Document(user.DeveloperId)
                .SetAsync(user);
        }

        public async Task UpdateGitHubUserAsync(
            GitHubUser user)
        {
            await _db
                .Collection("GitHubUsers")
                .Document(user.DeveloperId)
                .SetAsync(user, SetOptions.MergeAll);
        }

        public async Task<GitHubUser?> GetGitHubUserAsync(
            string developerId)
        {
            DocumentSnapshot snapshot =
                await _db
                    .Collection("GitHubUsers")
                    .Document(developerId)
                    .GetSnapshotAsync();

            if (!snapshot.Exists)
                return null;

            return snapshot.ConvertTo<GitHubUser>();
        }

        public async Task DeleteGitHubUserAsync(
            string developerId)
        {
            await _db
                .Collection("GitHubUsers")
                .Document(developerId)
                .DeleteAsync();
        }

        // ==========================================================
        // GITHUB PULL REQUESTS
        // ==========================================================

        public async Task SavePullRequestAsync(
            GitHubPullRequest pullRequest)
        {
            await _db
                .Collection("GitHubPullRequests")
                .Document(pullRequest.Id)
                .SetAsync(pullRequest);
        }

        public async Task<List<GitHubPullRequest>>
            GetPullRequestsAsync(
            string developerId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubPullRequests")
                    .WhereEqualTo("DeveloperId", developerId)
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubPullRequest>())
                .ToList();
        }

        // ==========================================================
        // GITHUB BRANCHES
        // ==========================================================

        // ==========================================================
        // GITHUB BRANCHES
        // ==========================================================

        public async Task SaveBranchAsync(
            GitHubBranch branch)
        {
            await _db
                .Collection("GitHubBranches")
                .Document(branch.Id)
                .SetAsync(branch);
        }

        public async Task<List<GitHubBranch>>
            GetBranchesAsync(
            string repositoryId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubBranches")
                    .WhereEqualTo("RepositoryId", repositoryId)
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubBranch>())
                .ToList();
        }

        // ==========================================================
        // GET REPOSITORY BRANCHES
        // ==========================================================

        public async Task<List<GitHubBranch>>
            GetRepositoryBranchesAsync(
            string repositoryId)
        {
            return await GetBranchesAsync(
                repositoryId);
        }
        // ==========================================================
        // GITHUB RELEASES
        // ==========================================================

        public async Task SaveReleaseAsync(
            GitHubRelease release)
        {
            await _db
                .Collection("GitHubReleases")
                .Document(release.Id)
                .SetAsync(release);
        }

        public async Task<List<GitHubRelease>>
            GetReleasesAsync(
            string repositoryId)

        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubReleases")
                    .WhereEqualTo("RepositoryId", repositoryId)
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubRelease>())
                .ToList();

        }

        // ==========================================================
        // GET REPOSITORY RELEASES
        // ==========================================================

        public async Task<List<GitHubRelease>>
            GetRepositoryReleasesAsync(
            string repositoryId)
        {
            return await GetReleasesAsync(
                repositoryId);
        }

        // ==========================================================
        // GITHUB CONTRIBUTIONS
        // ==========================================================

        public async Task SaveContributionAsync(
            GitHubContribution contribution)
        {
            await _db
                .Collection("GitHubContributions")
                .Document(contribution.Id)
                .SetAsync(contribution);
        }

        public async Task<List<GitHubContribution>>
            GetContributionsAsync(
            string developerId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubContributions")
                    .WhereEqualTo("DeveloperId", developerId)
                    .OrderByDescending("Date")
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubContribution>())
                .ToList();
        }

        // ==========================================================
        // GITHUB LANGUAGES
        // ==========================================================

        public async Task SaveLanguageAsync(
            GitHubLanguage language)
        {
            await _db
                .Collection("GitHubLanguages")
                .Document(language.Id)
                .SetAsync(language);
        }

        public async Task<List<GitHubLanguage>>
            GetLanguagesAsync(
            string repositoryId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubLanguages")
                    .WhereEqualTo("RepositoryId", repositoryId)
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubLanguage>())
                .ToList();
        }
        // ==========================================================
        // DELETE RELEASE
        // ==========================================================

        public async Task DeleteReleaseAsync(
            string releaseId)
        {
            await _db
                .Collection("GitHubReleases")
                .Document(releaseId)
                .DeleteAsync();
        }

        // ==========================================================
        // GITHUB SYNC HISTORY
        // ==========================================================

        public async Task SaveSyncHistoryAsync(
            GitHubSyncHistory history)
        {
            await _db
                .Collection("GitHubSyncHistory")
                .Document(history.Id)
                .SetAsync(history);
        }

        public async Task<List<GitHubSyncHistory>>
            GetSyncHistoryAsync(
            string developerId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubSyncHistory")
                    .WhereEqualTo("DeveloperId", developerId)
                    .OrderByDescending("StartedAt")
                    .Limit(25)
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubSyncHistory>())
                .ToList();


        }

        // ==========================================================
        // GET COMMIT
        // ==========================================================

        public async Task<GitHubCommit?>
            GetCommitAsync(
            string commitSha)
        {
            DocumentSnapshot snapshot =
                await _db
                    .Collection("GitHubCommits")
                    .Document(commitSha)
                    .GetSnapshotAsync();

            if (!snapshot.Exists)
                return null;

            return snapshot.ConvertTo<GitHubCommit>();
        }

        // ==========================================================
        // GET REPOSITORY COMMITS
        // ==========================================================

        public async Task<List<GitHubCommit>>
            GetRepositoryCommitsAsync(
            string repositoryId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubCommits")
                    .WhereEqualTo(
                        "RepositoryId",
                        repositoryId)
                    .OrderByDescending("CommitDate")
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubCommit>())
                .ToList();
        }


        // ==========================================================
        // SAVE COMMITS
        // ==========================================================

        public async Task SaveCommitsAsync(
            List<GitHubCommit> commits)
        {
            WriteBatch batch =
                _db.StartBatch();

            foreach (GitHubCommit commit in commits)
            {
                batch.Set(
                    _db.Collection("GitHubCommits")
                       .Document(commit.CommitSha),
                    commit);
            }

            await batch.CommitAsync();
        }

        // ==========================================================
        // DELETE COMMIT
        // ==========================================================

        public async Task DeleteCommitAsync(
            string commitSha)
        {
            await _db
                .Collection("GitHubCommits")
                .Document(commitSha)
                .DeleteAsync();
        }

        // ==========================================================
        // ISSUE EXISTS
        // ==========================================================

        public async Task<bool>
            IssueExistsAsync(
            string repositoryId,
            int number)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubIssues")
                    .WhereEqualTo(
                        "RepositoryId",
                        repositoryId)
                    .WhereEqualTo(
                        "Number",
                        number)
                    .Limit(1)
                    .GetSnapshotAsync();

            return snapshot.Documents.Any();
        }

        // ==========================================================
        // GET REPOSITORY ISSUES
        // ==========================================================

        public async Task<List<GitHubIssue>>
            GetRepositoryIssuesAsync(
            string repositoryId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubIssues")
                    .WhereEqualTo(
                        "RepositoryId",
                        repositoryId)
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubIssue>())
                .ToList();
        }

        // ==========================================================
        // DELETE ISSUE
        // ==========================================================

        public async Task DeleteIssueAsync(
            string issueId)
        {
            await _db
                .Collection("GitHubIssues")
                .Document(issueId)
                .DeleteAsync();
        }
        // ==========================================================
        // SAVE ISSUES
        // ==========================================================

        public async Task SaveIssuesAsync(
            List<GitHubIssue> issues)
        {
            WriteBatch batch =
                _db.StartBatch();

            foreach (GitHubIssue issue in issues)
            {
                batch.Set(
                    _db.Collection("GitHubIssues")
                       .Document(issue.Id),
                    issue);
            }

            await batch.CommitAsync();
        }
        // ==========================================================
        // PULL REQUEST EXISTS
        // ==========================================================

        public async Task<bool>
            PullRequestExistsAsync(
            string repositoryId,
            int number)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubPullRequests")
                    .WhereEqualTo(
                        "RepositoryId",
                        repositoryId)
                    .WhereEqualTo(
                        "Number",
                        number)
                    .Limit(1)
                    .GetSnapshotAsync();

            return snapshot.Documents.Any();
        }

        // ==========================================================
        // GET REPOSITORY PULL REQUESTS
        // ==========================================================

        public async Task<List<GitHubPullRequest>>
            GetRepositoryPullRequestsAsync(
            string repositoryId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubPullRequests")
                    .WhereEqualTo(
                        "RepositoryId",
                        repositoryId)
                    .GetSnapshotAsync();

            return snapshot.Documents
                .Select(x => x.ConvertTo<GitHubPullRequest>())
                .ToList();
        }


        // ==========================================================
        // DELETE PULL REQUEST
        // ==========================================================

        public async Task DeletePullRequestAsync(
            string pullRequestId)
        {
            await _db
                .Collection("GitHubPullRequests")
                .Document(pullRequestId)
                .DeleteAsync();
        }

        // ==========================================================
        // RELEASE EXISTS
        // ==========================================================

        public async Task<bool> ReleaseExistsAsync(
            string repositoryId,
            string tagName)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubReleases")
                    .WhereEqualTo(
                        "RepositoryId",
                        repositoryId)
                    .WhereEqualTo(
                        "TagName",
                        tagName)
                    .Limit(1)
                    .GetSnapshotAsync();

            return snapshot.Documents.Any();

        }

        // ==========================================================
        // SAVE RELEASES
        // ==========================================================

        public async Task SaveReleasesAsync(
            List<GitHubRelease> releases)
        {
            WriteBatch batch =
                _db.StartBatch();

            foreach (GitHubRelease release in releases)
            {
                batch.Set(
                    _db.Collection("GitHubReleases")
                       .Document(release.Id),
                    release);
            }

            await batch.CommitAsync();
        }
        // ==========================================================
        // GENERIC DELETE
        // ==========================================================

        public async Task DeleteAsync(
            string collection,
            string documentId)
        {
            await _db
                .Collection(collection)
                .Document(documentId)
                .DeleteAsync();
        }

        // ==========================================================
        // BRANCH EXISTS
        // ==========================================================

        public async Task<bool> BranchExistsAsync(
            string repositoryId,
            string branchName)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("GitHubBranches")
                    .WhereEqualTo(
                        "RepositoryId",
                        repositoryId)
                    .WhereEqualTo(
                        "BranchName",
                        branchName)
                    .Limit(1)
                    .GetSnapshotAsync();

            return snapshot.Documents.Any();
        }

        // ==========================================================
        // SAVE BRANCHES
        // ==========================================================

        public async Task SaveBranchesAsync(
            List<GitHubBranch> branches)
        {
            WriteBatch batch =
                _db.StartBatch();

            foreach (GitHubBranch branch in branches)
            {
                batch.Set(
                    _db.Collection("GitHubBranches")
                        .Document(branch.Id),
                    branch);
            }

            await batch.CommitAsync();
        }

        // ==========================================================
        // DELETE BRANCH
        // ==========================================================

        public async Task DeleteBranchAsync(
            string branchId)
        {
            await _db
                .Collection("GitHubBranches")
                .Document(branchId)
                .DeleteAsync();
        }

        // =====================================================
        // GET CODING
        // 
        // =====================================================

        public async Task<CodingChallenge?> GetCodingChallengeAsync(
            string challengeId)
        {
            DocumentSnapshot document =
                await _db
                    .Collection("CodingChallenges")
                    .Document(challengeId)
                    .GetSnapshotAsync();

            if (!document.Exists)
            {
                return null;
            }

            return document.ConvertTo<CodingChallenge>();
        }

        // =====================================================
        // SAVE SUBMISSION
        // =====================================================

        public async Task SaveSubmissionAsync(
            ChallengeSubmission submission)
        {
            await _db
                .Collection("ChallengeSubmissions")
                .Document(submission.Id)
                .SetAsync(submission);
        }

        // =====================================================
        // GET SUBMISSION
        // =====================================================

        public async Task<ChallengeSubmission?>
            GetSubmissionAsync(
            string submissionId)
        {
            DocumentSnapshot document =
                await _db
                    .Collection("ChallengeSubmissions")
                    .Document(submissionId)
                    .GetSnapshotAsync();

            if (!document.Exists)
            {
                return null;
            }

            return document
                .ConvertTo<ChallengeSubmission>();
        }

        // =====================================================
        // GET DEVELOPER SUBMISSIONS
        // =====================================================

        public async Task<List<ChallengeSubmission>>
          GetDeveloperSubmissionsAsync(
          string developerId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("ChallengeSubmissions")
                    .WhereEqualTo(
                        nameof(ChallengeSubmission.DeveloperId),
                        developerId)
                    .GetSnapshotAsync();

            List<ChallengeSubmission> submissions =
                new();

            foreach (DocumentSnapshot document
                in snapshot.Documents)
            {
                submissions.Add(
                    document.ConvertTo<ChallengeSubmission>());
            }

            return submissions
                .OrderByDescending(x => x.SubmittedAt)
                .ToList();
        }

        // =====================================================
        // GET CHALLENGE SUBMISSIONS
        // =====================================================

        public async Task<List<ChallengeSubmission>>
     GetChallengeSubmissionsAsync(
     string developerId,
     string challengeId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("ChallengeSubmissions")
                    .WhereEqualTo(
                        nameof(ChallengeSubmission.DeveloperId),
                        developerId)
                    .WhereEqualTo(
                        nameof(ChallengeSubmission.ChallengeId),
                        challengeId)
                    .GetSnapshotAsync();

            List<ChallengeSubmission> submissions =
                new();

            foreach (DocumentSnapshot document
                in snapshot.Documents)
            {
                submissions.Add(
                    document.ConvertTo<ChallengeSubmission>());
            }

            return submissions
                .OrderByDescending(x => x.SubmittedAt)
                .ToList();
        }

        // =====================================================
        // DELETE SUBMISSION
        // =====================================================

        public async Task DeleteSubmissionAsync(
            string submissionId)
        {
            await _db
                .Collection("ChallengeSubmissions")
                .Document(submissionId)
                .DeleteAsync();
        }

        // =====================================================
        // GET CHALLENGE TEST CASES
        // =====================================================

        public async Task<List<ChallengeTestCase>>
            GetChallengeTestCasesAsync(
            string challengeId)
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("ChallengeTestCases")
                    .WhereEqualTo(
                        nameof(ChallengeTestCase.ChallengeId),
                        challengeId)
                    .WhereEqualTo(
                        nameof(ChallengeTestCase.IsActive),
                        true)
                    .OrderBy(
                        nameof(ChallengeTestCase.Order))
                    .GetSnapshotAsync();

            List<ChallengeTestCase> testCases =
                new();

            foreach (DocumentSnapshot document
                in snapshot.Documents)
            {
                testCases.Add(
                    document.ConvertTo<ChallengeTestCase>());
            }

            return testCases;
        }

        // =====================================================
        // SAVE LEADERBOARD ENTRY
        // =====================================================

        public async Task SaveLeaderboardEntryAsync(
            LeaderboardEntry entry)
        {
            await _db
                .Collection("Leaderboard")
                .Document(entry.DeveloperId)
                .SetAsync(entry);
        }

        // =====================================================
        // GET LEADERBOARD ENTRY
        // =====================================================

        public async Task<LeaderboardEntry?>
            GetLeaderboardEntryAsync(
            string developerId)
        {
            DocumentSnapshot document =
                await _db
                    .Collection("Leaderboard")
                    .Document(developerId)
                    .GetSnapshotAsync();

            if (!document.Exists)
            {
                return null;
            }

            return document.ConvertTo<LeaderboardEntry>();
        }

        // =====================================================
        // GET ALL LEADERBOARD ENTRIES
        // =====================================================

        public async Task<List<LeaderboardEntry>>
            GetLeaderboardEntriesAsync()
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("Leaderboard")
                    .OrderByDescending(nameof(LeaderboardEntry.Score))
                    .GetSnapshotAsync();

            List<LeaderboardEntry> entries =
                new();

            foreach (DocumentSnapshot document
                in snapshot.Documents)
            {
                entries.Add(
                    document.ConvertTo<LeaderboardEntry>());
            }

            return entries;
        }

        // =====================================================
        // DELETE LEADERBOARD ENTRY
        // =====================================================

        public async Task DeleteLeaderboardEntryAsync(
            string developerId)
        {
            await _db
                .Collection("Leaderboard")
                .Document(developerId)
                .DeleteAsync();
        }

        // =====================================================
        // GET ALL CODING CHALLENGES
        // =====================================================

        public async Task<List<CodingChallenge>>
            GetCodingChallengesAsync()
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("CodingChallenges")
                    .OrderBy(nameof(CodingChallenge.Order))
                    .GetSnapshotAsync();

            List<CodingChallenge> challenges =
                new();

            foreach (DocumentSnapshot document
                in snapshot.Documents)
            {
                if (document.Exists)
                {
                    challenges.Add(
                        document.ConvertTo<CodingChallenge>());
                }
            }

            return challenges;
        }
        // =====================================================
        // SAVE CODING CHALLENGE
        // =====================================================

        public async Task SaveCodingChallengeAsync(
            CodingChallenge challenge)
        {
            await _db
                .Collection("CodingChallenges")
                .Document(challenge.Id)
                .SetAsync(challenge);
        }

        // =====================================================
        // SAVE ACHIEVEMENT
        // =====================================================

        public async Task SaveAchievementAsync(
            Achievement achievement)
        {
            await _db
                .Collection("Achievements")
                .Document(achievement.Id)
                .SetAsync(achievement);
        }

        // =====================================================
        // GET ACHIEVEMENT
        // =====================================================

        public async Task<Achievement?>
            GetAchievementAsync(
            string achievementId)
        {
            DocumentSnapshot document =
                await _db
                    .Collection("Achievements")
                    .Document(achievementId)
                    .GetSnapshotAsync();

            if (!document.Exists)
            {
                return null;
            }

            return document
                .ConvertTo<Achievement>();
        }

        // =====================================================
        // GET ACHIEVEMENTS
        // =====================================================

        public async Task<List<Achievement>>
            GetAchievementsAsync()
        {
            QuerySnapshot snapshot =
                await _db
                    .Collection("Achievements")
                    .OrderBy(nameof(Achievement.DisplayOrder))
                    .GetSnapshotAsync();

            List<Achievement> achievements =
                new();

            foreach (DocumentSnapshot document
                in snapshot.Documents)
            {
                achievements.Add(
                    document.ConvertTo<Achievement>());
            }

            return achievements;
        }
    }


}