using InterviewPlayground.Common;
using InterviewPlayground.Modules.DependencyInjection.Models;
using InterviewPlayground.Modules.DependencyInjection.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterviewPlayground.Modules.DependencyInjection;

public class ConstructorInjectionDemo : IModule
{
    public string Name => "Dependency Injection - Constructor Injection";

    public void Run()
    {
        ConsoleHelper.Header(Name);

        var order = new Order
        {
            Id = 1,
            CustomerName = "Ritesh",
            Email = "ritesh@gmail.com",
            Amount = 2500
        };

        var orderService = new OrderService();

        orderService.PlaceOrder(order);
    }
}
