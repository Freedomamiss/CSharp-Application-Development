using System;
using System.Collections.Generic;

namespace homework_4_aballinger1.Model
{
    public class User
    {
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        
        public DateTime RegistrationDate { get; set; }

        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<Answer> Answers { get; set; } = new List<Answer>();

        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }
    }
}