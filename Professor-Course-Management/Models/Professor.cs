using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProfessorManagement.Models
{
    public class Professor
    {
        public int ID { get; set; }
        public string FullName => FirstName + " " + LastName;

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty; 

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty; // Initialize to an empty string

        // Initialize the Courses collection to prevent null reference exceptions
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
