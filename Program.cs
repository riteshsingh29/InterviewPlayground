using InterviewPlayground.Common;
using InterviewPlayground.Modules.DependencyInjection;
using InterviewPlayground.Modules.Reflection;

var menu = new Menu();

menu.Add(new ConstructorInjectionDemo());
menu.Add(new ReflectionDemo());

menu.Show();