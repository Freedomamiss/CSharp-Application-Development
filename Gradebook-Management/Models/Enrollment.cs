
namespace midterm_part_2_aballinger1.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public double GPA { get; set; }
        public string? Grade { get; set; }  
        
        public Student? Student { get; set; } 
        public Course? Course { get; set; }   
    }
}








