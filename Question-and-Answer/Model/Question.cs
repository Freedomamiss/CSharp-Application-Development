using System;
using System.Collections.Generic;

namespace homework_4_aballinger1.Model
{
    public class Question
    {
        public int QuestionId { get; set; }
        
        public string? Text { get; set; }
        public DateTime PostedDate { get; set; }

        public int UserId { get; set; }
        
        public User? User { get; set; }

        public ICollection<Answer> Answers { get; set; } = new List<Answer>();

        public override string ToString()
        {
            return $"{Text} (Asked by: {User?.FirstName} {User?.LastName}, Date: {PostedDate.ToShortDateString()})";
        }
    }
}