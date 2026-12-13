using System;
using System.Collections.Generic;

namespace midterm_part_2_aballinger1.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string? Name { get; set; } 
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}