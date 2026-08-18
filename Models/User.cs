using Google.Cloud.Firestore;

namespace DevQuest.Models
{
    [FirestoreData]
    public class User
    {
        [FirestoreProperty]
        public string UserId { get; set; } = "";


    [FirestoreProperty]
        public string Name { get; set; } = "";

        [FirestoreProperty]
        public string Email { get; set; } = "";

        [FirestoreProperty]
        public int XP { get; set; } = 0;

        [FirestoreProperty]
        public int Level { get; set; } = 1;

        [FirestoreProperty]
        public int Streak { get; set; } = 0;

        [FirestoreProperty]
        public int Rank { get; set; } = 0;

        [FirestoreProperty]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }


}
