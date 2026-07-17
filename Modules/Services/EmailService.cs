using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPlayground.Modules.Services;

public class EmailService
{
    public void SendEmail(string email, string message)
    {
        Console.WriteLine("Sending Email...");
        Console.WriteLine($"To      : {email}");
        Console.WriteLine($"Message : {message}");
        Console.WriteLine();
    }
}