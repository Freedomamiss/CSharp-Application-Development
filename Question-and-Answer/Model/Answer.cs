using System;

namespace homework_4_aballinger1.Model 
{
    public class Answer
    {
        public int AnswerId { get; set; }
        public string? Text { get; set; }  
        public DateTime DatePosted { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }  

        public int QuestionId { get; set; }
        public Question? Question { get; set; }  // Made Question nullable
       
        public override string ToString()
        {
            return $"{Text} (Answered by {User?.FirstName} {User?.LastName} on {DatePosted})"; // Used null conditional operators for User's properties
        }
    }
}