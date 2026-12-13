using Microsoft.EntityFrameworkCore;
using System;
using homework_4_aballinger1.Model; // Adjust the namespace as needed based on your directory structure.

using var context = new AppDbContext();
context.Database.Migrate();
var service = new WTOverflowService(context);

Console.WriteLine("Welcome to WT Overflow!");

Console.Write("Please enter your email address: ");
var email = Console.ReadLine();

var user = service.LoginOrRegister(email);
if (user.FirstName == null)
{
    Console.WriteLine($"Welcome, {user.Email}! Your account has been created.");
}
else
{
    Console.WriteLine($"Welcome back, {user.FirstName} {user.LastName}!");
}

bool runProgram = true;
while (runProgram)
{
    Console.WriteLine("\nChoose an option:");
    Console.WriteLine("1. List all questions");
    Console.WriteLine("2. List unanswered questions");
    Console.WriteLine("3. Ask a question");
    Console.WriteLine("4. Remove a question");
    Console.WriteLine("5. Answer a question");
    Console.WriteLine("6. Exit");
    var choice = Console.ReadLine();
    if (choice == null) break;

    switch (choice)
    {
        case "1":
            service.ListAllQuestions();
            break;
        case "2":
            service.ListUnansweredQuestions();
            break;
        case "3":
            service.AskQuestion(user);
            break;
        case "4":
            service.RemoveQuestion(user);
            break;
        case "5":
            service.AnswerQuestion(user);
            break;
        case "6":
            runProgram = false;
            break;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}

Console.WriteLine("Thank you for using WT Overflow!");
