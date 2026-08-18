using System.ComponentModel.DataAnnotations;

namespace DevQuest.ViewModels
{
    public class RunCodeRequest
    {
        // =====================================================
        //
        // 
        // =====================================================

        public string ChallengeId { get; set; }
            = string.Empty;

        // =====================================================
        // SOURCE CODE
        // =====================================================

        [Required]
        public string SourceCode { get; set; }
            = string.Empty;

        // =====================================================
        // LANGUAGE
        // =====================================================

        [Required]
        public string Language { get; set; }
            = "C#";

        // =====================================================
        // EXECUTION MODE
        // =====================================================

        public bool IsSubmission { get; set; }
            = false;

        // =====================================================
        // PLAYER
        // =====================================================

        public string DeveloperId { get; set; }
            = string.Empty;
    }
}