using DevQuest.Models;
using Google.Cloud.Firestore.V1;

namespace DevQuest.Services
{
    public class LeaderboardService
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;

        public LeaderboardService(
            FirestoreService firestore)
        {
            _firestore = firestore;
        }

        // =====================================================
        // UPDATE PLAYER
        // =====================================================

        public async Task UpdateAsync(
            Developer developer)
        {
            LeaderboardEntry entry =
                await GetOrCreateEntryAsync(
                    developer);

            entry.Name =
                developer.Name;

            entry.Username =
                developer.Username;

            entry.AvatarUrl =
                developer.AvatarUrl;

            entry.Level =
                developer.Level;

            entry.XP =
                developer.XP;

            entry.Coins =
                developer.Coins;

            entry.RankTitle =
                developer.RankTitle;

            entry.CompletedChallenges =
                developer.CompletedChallenges;

            entry.CompletedQuests =
                developer.CompletedQuests;

            entry.TotalAchievements =
                developer.TotalAchievements;

            entry.TotalCommits =
                developer.TotalCommits;

            entry.Streak =
                developer.Streak;

            entry.Score =
                CalculateScore(
                    developer);

            entry.UpdatedAt =
                DateTime.UtcNow;

            await _firestore
                .SaveLeaderboardEntryAsync(
                    entry);

            await RefreshRankingAsync();
        }

        // =====================================================
        // SCORE
        // =====================================================

        private int CalculateScore(
            Developer developer)
        {
            int score = 0;

            score += developer.XP;

            score += developer.Level * 100;

            score += developer.CompletedChallenges * 50;

            score += developer.CompletedQuests * 30;

            score += developer.TotalAchievements * 100;

            score += developer.TotalCommits * 5;

            score += developer.Streak * 10;

            return score;
        }

        // =====================================================
        // ENTRY
        // =====================================================

        private async Task<LeaderboardEntry>
            GetOrCreateEntryAsync(
            Developer developer)
        {
            LeaderboardEntry? entry =
                await _firestore
                    .GetLeaderboardEntryAsync(
                        developer.Id);

            if (entry != null)
            {
                return entry;
            }

            return new LeaderboardEntry
            {
                DeveloperId =
                    developer.Id,

                Name =
                    developer.Name,

                Username =
                    developer.Username,

                AvatarUrl =
                    developer.AvatarUrl
            };
        }


        // =====================================================
        // TOP PLAYERS
        // =====================================================

        public async Task<List<LeaderboardEntry>>
            GetTopPlayersAsync(
            int count = 10)
        {
            List<LeaderboardEntry> players =
                await _firestore
                    .GetLeaderboardEntriesAsync();

            return players
                .OrderByDescending(x => x.Score)
                .ThenByDescending(x => x.XP)
                .Take(count)
                .ToList();
        }

        // =====================================================
        // PLAYER RANK
        // =====================================================

        public async Task<int>
            GetPlayerRankAsync(
            string developerId)
        {
            List<LeaderboardEntry> players =
                await _firestore
                    .GetLeaderboardEntriesAsync();

            List<LeaderboardEntry> ordered =
                players
                    .OrderByDescending(x => x.Score)
                    .ThenByDescending(x => x.XP)
                    .ToList();

            int index =
                ordered.FindIndex(x =>
                    x.DeveloperId == developerId);

            if (index < 0)
            {
                return 0;
            }

            return index + 1;
        }

        // =====================================================
        // REFRESH RANKINGS
        // =====================================================

        public async Task RefreshRankingAsync()
        {
            List<LeaderboardEntry> players =
                await _firestore
                    .GetLeaderboardEntriesAsync();

            players =
                players
                    .OrderByDescending(x => x.Score)
                    .ThenByDescending(x => x.XP)
                    .ToList();

            int rank = 1;

            foreach (LeaderboardEntry player
                in players)
            {
                player.Position = rank++;

                await _firestore
                    .SaveLeaderboardEntryAsync(
                        player);
            }
        }

        // =====================================================
        // PLAYER POSITION
        // =====================================================

        public async Task<LeaderboardEntry?>
            GetPlayerEntryAsync(
            string developerId)
        {
            return await _firestore
                .GetLeaderboardEntryAsync(
                    developerId);
        }

        // =====================================================
        // PLAYER EXISTS
        // =====================================================

        public async Task<bool>
            ExistsAsync(
            string developerId)
        {
            LeaderboardEntry? entry =
                await _firestore
                    .GetLeaderboardEntryAsync(
                        developerId);

            return entry != null;
        }
    }
}