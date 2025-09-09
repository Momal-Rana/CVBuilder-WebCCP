using System.ComponentModel.DataAnnotations;

namespace CVBuilder_WebOEL.Models
{
    public class ResumeData
    {
        [Key]
        public int Id { get; set; }

        // Personality Type determined from the quiz
        public string? PersonalityType { get; set; }

        // Personal Information
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? LinkedInProfile { get; set; }
        public string? ProfessionalSummary { get; set; }

        // Work Experience (simplified as a single text block)
        public string? WorkExperience { get; set; }

        // Education (simplified as a single text block)
        public string? Education { get; set; }

        // Skills (simplified as a single text block)
        public string? Skills { get; set; }
    }
}