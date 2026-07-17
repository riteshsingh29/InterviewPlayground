using InterviewPlayground.Common;
using InterviewPlayground.Modules.DependencyInjection.Services;
using System.Reflection;

namespace InterviewPlayground.Modules.Reflection
{
    public class ReflectionDemo:IModule
    {
        public string Name => "Reflection - Basics";

        public void Run()
        {
            ConsoleHelper.Header(Name);

            Type type = typeof(OrderService);
            Type type2 = Type.GetType(type.FullName);

            Console.WriteLine($"Name      : {type.Name}");
            Console.WriteLine($"Namespace : {type.Namespace}");
            Console.WriteLine($"Full Name : {type.FullName}");
            Console.WriteLine($"Assembly  : {type.Assembly.GetName().Name}");
            Console.WriteLine($"Is Class  : {type.IsClass}");
            Console.WriteLine($"Is Public : {type.IsPublic}");
        }
    }
}
