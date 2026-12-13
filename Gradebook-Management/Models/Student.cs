        using System;
        using System.Collections.Generic;

        namespace midterm_part_2_aballinger1.Models
        {

            public class Student
            {
                public int StudentId { get; set; }
                public string? FirstName { get; set; }
                public string? LastName { get; set; }
                public string? GPA { get; set; } 
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        
        public override string ToString()
        {
            return $"{FirstName} {LastName} GPA= {GPA}";
        }
    }
}




