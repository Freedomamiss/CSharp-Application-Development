using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfessorManagement.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty; // Initialized to an empty string

        // Foreign Key
        public int ProfessorId { get; set; }

        // Navigation property
        // Assuming a course must always be associated with a professor
        [ForeignKey("ProfessorId")]
        public Professor Professor { get; set; } = default!; // Non-nullable, assuming it will always be initialized
    }
}