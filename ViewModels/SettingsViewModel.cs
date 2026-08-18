using System.ComponentModel.DataAnnotations;

namespace DevQuest.ViewModels
{
    public class SettingsViewModel
    {
        public string DeveloperId { get; set; } = string.Empty;

        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        [Display(Name = "GitHub Connected")]
        public bool GitHubConnected { get; set; }

        [Display(Name = "GitHub Username")]
        public string GitHubUsername { get; set; } = string.Empty;
    }
}