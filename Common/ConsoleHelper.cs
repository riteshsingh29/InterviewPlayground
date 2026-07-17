using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPlayground.Common
{
    public static class ConsoleHelper
    {
        public static void Header(string title)
        {
            Console.Clear();
            Console.WriteLine(new string('=', 60));
            Console.WriteLine(title);
            Console.WriteLine(new string('=', 60));
            Console.WriteLine();
        }
        public static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
