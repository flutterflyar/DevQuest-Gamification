using DevQuest.Models;
using Octokit;

using GitHubBranchModel = DevQuest.Models.GitHubBranch;
using GitHubRepositoryModel = DevQuest.Models.GitHubRepository;
using GitHubApiBranch = Octokit.Branch;

namespace DevQuest.Services
{
    public class GitHubBranchService
    {
        private readonly FirestoreService _firestore;

        private readonly GitHubService _gitHubService;

        private readonly GitHubRepositoryService _repositoryService;

        public GitHubBranchService(
            FirestoreService firestore,
            GitHubService gitHubService,
            GitHubRepositoryService repositoryService)
        {
            _firestore = firestore;

            _gitHubService = gitHubService;

            _repositoryService = repositoryService;
        }

        // =====================================================
        // CREATE CLIENT
        // =====================================================

        private async Task<GitHubClient?> CreateClientAsync(
            string developerId)
        {
            return await _gitHubService
                .GetGitHubClientAsync(
                    developerId);
        }

        // =====================================================
        // GET SELECTED REPOSITORIES
        // =====================================================

        private async Task<List<GitHubRepositoryModel>>
            GetSelectedRepositoriesAsync(
            string developerId)
        {
            return await _repositoryService
                .GetSelectedRepositoriesAsync(
                    developerId);
        }

        // =====================================================
        // DOWNLOAD BRANCHES
        // =====================================================

        public async Task<List<GitHubBranchModel>>
            DownloadBranchesAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            GitHubClient? client =
                await CreateClientAsync(
                    developerId);

            if (client == null)
                return new();

            string[] parts =
                repository.FullName.Split('/');

            if (parts.Length != 2)
                return new();

            string owner = parts[0];

            string repo = parts[1];

            IReadOnlyList<GitHubApiBranch> apiBranches =
                await client.Repository.Branch
                    .GetAll(
                        owner,
                        repo);

            List<GitHubBranchModel> branches =
                new();

            foreach (GitHubApiBranch apiBranch
                in apiBranches)
            {
                GitHubBranchModel branch =
                    new GitHubBranchModel
                    {
                        Id =
                            Guid.NewGuid().ToString(),

                        DeveloperId =
                            developerId,

                        RepositoryId =
                            repository.RepositoryId,

                        RepositoryName =
                            repository.RepositoryName,

                        BranchName =
                            apiBranch.Name,

                        CommitSha =
                            apiBranch.Commit.Sha,

                        Url =
                            apiBranch.Commit.Url,

                        IsProtected =
                            apiBranch.Protected,

                        XPGranted = false,

                        XPReward = 15,

                        ActivityCreated = false,

                        AchievementChecked = false,

                        QuestProcessed = false,

                        IsProcessed = false,

                        CreatedAt =
                            DateTime.UtcNow,

                        UpdatedAt =
                            DateTime.UtcNow,

                        SyncedAt =
                            DateTime.UtcNow
                    };

                branches.Add(
                    branch);
            }

            return branches;
        }

        // =====================================================
        // SYNC REPOSITORY BRANCHES
        // =====================================================

        public async Task<List<GitHubBranchModel>>
            SyncRepositoryBranchesAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            List<GitHubBranchModel> branches =
                await DownloadBranchesAsync(
                    developerId,
                    repository);

            foreach (GitHubBranchModel branch
                in branches)
            {
                bool exists =
                    await _firestore
                        .BranchExistsAsync(
                            repository.RepositoryId,
                            branch.BranchName);

                if (exists)
                    continue;

                await _firestore
                    .SaveBranchAsync(
                        branch);
            }

            repository.TotalBranches =
                branches.Count;

            await _firestore
                .SaveRepositoryAsync(
                    repository);

            return branches;
        }

        // =====================================================
        // SYNC ALL REPOSITORIES
        // =====================================================

        public async Task<List<GitHubBranchModel>>
            SyncAllRepositoriesAsync(
            string developerId)
        {
            List<GitHubBranchModel> allBranches =
                new();

            List<GitHubRepositoryModel> repositories =
                await GetSelectedRepositoriesAsync(
                    developerId);

            foreach (GitHubRepositoryModel repository
                in repositories)
            {
                List<GitHubBranchModel> branches =
                    await SyncRepositoryBranchesAsync(
                        developerId,
                        repository);

                allBranches.AddRange(
                    branches);
            }

            return allBranches;
        }

        // =====================================================
        // PART 2
        // =====================================================
        // =====================================================
        // SAVE BRANCHES
        // =====================================================

        public async Task SaveBranchesAsync(
            List<GitHubBranchModel> branches)
        {
            await _firestore
                .SaveBranchesAsync(
                    branches);
        }

        // =====================================================
        // GET ALL BRANCHES
        // =====================================================

        public async Task<List<GitHubBranchModel>>
            GetBranchesAsync(
            string repositoryId)
        {
            return await _firestore
                .GetBranchesAsync(
                    repositoryId);
        }

        // =====================================================
        // GET SINGLE BRANCH
        // =====================================================

        public async Task<GitHubBranchModel?>
            GetBranchAsync(
            string repositoryId,
            string branchName)
        {
            List<GitHubBranchModel> branches =
                await GetBranchesAsync(
                    repositoryId);

            return branches.FirstOrDefault(
                x => x.BranchName.Equals(
                    branchName,
                    StringComparison.OrdinalIgnoreCase));
        }

        // =====================================================
        // GET BRANCH COUNT
        // =====================================================

        public async Task<int>
            GetBranchCountAsync(
            string repositoryId)
        {
            return (await GetBranchesAsync(
                repositoryId))
                .Count;
        }

        // =====================================================
        // GET PROTECTED BRANCHES
        // =====================================================

        public async Task<List<GitHubBranchModel>>
            GetProtectedBranchesAsync(
            string repositoryId)
        {
            return (await GetBranchesAsync(
                repositoryId))
                .Where(x => x.IsProtected)
                .ToList();
        }

        // =====================================================
        // GET UNPROTECTED BRANCHES
        // =====================================================

        public async Task<List<GitHubBranchModel>>
            GetUnprotectedBranchesAsync(
            string repositoryId)
        {
            return (await GetBranchesAsync(
                repositoryId))
                .Where(x => !x.IsProtected)
                .ToList();
        }

        // =====================================================
        // GET DEFAULT BRANCH
        // =====================================================

        public async Task<GitHubBranchModel?>
            GetDefaultBranchAsync(
            GitHubRepositoryModel repository)
        {
            return await GetBranchAsync(
                repository.RepositoryId,
                repository.DefaultBranch);
        }
        // =====================================================
        // GET DEVELOPER BRANCHES
        // =====================================================

        public async Task<List<GitHubBranchModel>>
            GetDeveloperBranchesAsync(
            string developerId)
        {
            List<GitHubRepositoryModel> repositories =
                await _repositoryService
                    .GetRepositoriesAsync(
                        developerId);

            List<GitHubBranchModel> branches =
                new();

            foreach (GitHubRepositoryModel repository
                in repositories)
            {
                branches.AddRange(
                    await _firestore
                        .GetRepositoryBranchesAsync(
                            repository.RepositoryId));
            }

            return branches;
        }
        // =====================================================
        // SEARCH BRANCHES
        // =====================================================

        public async Task<List<GitHubBranchModel>>
            SearchBranchesAsync(
            string repositoryId,
            string keyword)
        {
            List<GitHubBranchModel> branches =
                await GetBranchesAsync(
                    repositoryId);

            if (string.IsNullOrWhiteSpace(keyword))
                return branches;

            keyword = keyword.ToLower();

            return branches
                .Where(x =>

                    x.BranchName
                        .ToLower()
                        .Contains(keyword)

                    ||

                    x.CommitSha
                        .ToLower()
                        .Contains(keyword)

                )
                .ToList();
        }

        // =====================================================
        // REFRESH BRANCHES
        // =====================================================

        public async Task<List<GitHubBranchModel>>
            RefreshRepositoryBranchesAsync(
            string developerId,
            GitHubRepositoryModel repository)
        {
            return await SyncRepositoryBranchesAsync(
                developerId,
                repository);
        }

        // =====================================================
        // PART 3
        // =====================================================

        // =====================================================
        // DELETE BRANCH
        // =====================================================

        public async Task DeleteBranchAsync(
            string branchId)
        {
            await _firestore
                .DeleteBranchAsync(
                    branchId);
        }

        // =====================================================
        // DELETE REPOSITORY BRANCHES
        // =====================================================

        public async Task DeleteRepositoryBranchesAsync(
            string repositoryId)
        {
            List<GitHubBranchModel> branches =
                await GetBranchesAsync(
                    repositoryId);

            foreach (GitHubBranchModel branch
                in branches)
            {
                await _firestore
                    .DeleteBranchAsync(
                        branch.Id);
            }
        }

        // =====================================================
        // UPDATE REPOSITORY STATISTICS
        // =====================================================

        public async Task UpdateRepositoryStatisticsAsync(
            GitHubRepositoryModel repository)
        {
            repository.TotalBranches =
                await GetBranchCountAsync(
                    repository.RepositoryId);

            repository.UpdatedAt =
                DateTime.UtcNow;

            await _firestore
                .SaveRepositoryAsync(
                    repository);
        }

        // =====================================================
        // VALIDATE BRANCH
        // =====================================================

        public bool ValidateBranch(
            GitHubBranchModel branch)
        {
            if (branch == null)
                return false;

            if (string.IsNullOrWhiteSpace(
                branch.RepositoryId))
                return false;

            if (string.IsNullOrWhiteSpace(
                branch.BranchName))
                return false;

            if (string.IsNullOrWhiteSpace(
                branch.CommitSha))
                return false;

            return true;
        }

        // =====================================================
        // BRANCH STATISTICS
        // =====================================================

        public async Task<(int Total, int Protected, int Unprotected)>
            GetBranchStatisticsAsync(
            string repositoryId)
        {
            int total =
                await GetBranchCountAsync(
                    repositoryId);

            int protectedBranches =
                (await GetProtectedBranchesAsync(
                    repositoryId))
                .Count;

            int unprotectedBranches =
                (await GetUnprotectedBranchesAsync(
                    repositoryId))
                .Count;

            return (
                total,
                protectedBranches,
                unprotectedBranches);
        }

        // =====================================================
        // FUTURE FEATURES
        // =====================================================

        // Branch Activity Timeline

        // Branch Merge Detection

        // Stale Branch Detection

        // Branch Cleanup Suggestions

        // Branch Naming Analysis

        // AI Branch Classification

        // Branch XP Bonus

        // Branch Heatmap

        // Branch Dashboard

        // Branch Analytics

        // =====================================================
    }
}