using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

namespace DevQuest.Firebase
{
    public static class FirebaseConfig
    {
        public static string ProjectId => "devquest-6ba48";

        public static string CredentialPath =>
            Path.Combine(
                Directory.GetCurrentDirectory(),
                "Firebase",
                "firebase-key.json");

        public static void Initialize()
        {
            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile(CredentialPath)
                });
            }
        }
    }
}