using System;
using System.Linq;
using homework_4_aballinger1.Model; 
public class WTOverflowService
{
    private readonly AppDbContext _context;

    public WTOverflowService(AppDbContext context)
    {
        _context = context;
    }

    public User LoginOrRegister(string? email)
{
    if (string.IsNullOrWhiteSpace(email))
        throw new ArgumentException("Email cannot be null or empty", nameof(email));

    var user = _context.Users.FirstOrDefault(u => u.Email == email);
    if (user == null)
    {
        user = new User { Email = email, RegistrationDate = DateTime.Now };
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    return user ?? throw new InvalidOperationException("User could not be created or retrieved");
}

    public void ListAllQuestions()
{
    var questions = _context.Questions.ToList();
    foreach (var question in questions)
    {
        Console.WriteLine($"ID: {question.QuestionId} - {question}");
    }
}

public void ListUnansweredQuestions()
{
    var unansweredQuestions = _context.Questions.Where(q => !q.Answers.Any()).ToList();
    foreach (var question in unansweredQuestions)
    {
        Console.WriteLine($"ID: {question.QuestionId} - {question}");
    }
}

public void AskQuestion(User user)
{
    Console.Write("Enter your question: ");
    string questionText = Console.ReadLine() ?? string.Empty;

    var question = new Question
    {
        Text = questionText,
        PostedDate = DateTime.Now,
        User = user
    };

    _context.Questions.Add(question);
    _context.SaveChanges();
    Console.WriteLine("Question added successfully!");
}

public void RemoveQuestion(User user)
{
    Console.Write("Enter the ID of the question you want to remove: ");
    if (int.TryParse(Console.ReadLine(), out int questionId))
    {
        var question = _context.Questions.FirstOrDefault(q => q.QuestionId == questionId && q.UserId == user.UserId);
        if (question != null)
        {
            _context.Questions.Remove(question);
            _context.SaveChanges();
            Console.WriteLine("Question removed successfully!");
        }
        else
        {
            Console.WriteLine("No matching question found for the given ID.");
        }
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a valid question ID.");
    }
}

public void AnswerQuestion(User user)
{
    Console.Write("Enter the ID of the question you want to answer: ");
    if (int.TryParse(Console.ReadLine(), out int questionId))
    {
        var question = _context.Questions.FirstOrDefault(q => q.QuestionId == questionId);
        if (question != null)
        {
            Console.Write("Enter your answer: ");
            string answerText = Console.ReadLine() ?? string.Empty;

            var answer = new Answer
            {
                Text = answerText,
                DatePosted = DateTime.Now,
                User = user,
                Question = question
            };

            _context.Answers.Add(answer);
            _context.SaveChanges();
            Console.WriteLine("Answer added successfully!");
        }
        else
        {
            Console.WriteLine("No matching question found for the given ID.");
        }
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a valid question ID.");
    }
}

}

