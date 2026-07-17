using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPlayground.Common;

public class Menu
{
    private readonly List<IModule> _modules = new();

    public void Add(IModule module)
    {
        _modules.Add(module);
    }

    public void Show()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("========== Interview Playground ==========\n");

            for (int i = 0; i < _modules.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_modules[i].Name}");
            }

            Console.WriteLine("0. Exit");
            Console.Write("\nSelect Option : ");

            var input = Console.ReadLine();

            if (input == "0")
                break;

            if (int.TryParse(input, out int option)
                && option > 0
                && option <= _modules.Count)
            {
                _modules[option - 1].Run();

                ConsoleHelper.Pause();
            }
        }
    }
}