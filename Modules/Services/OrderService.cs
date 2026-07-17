using InterviewPlayground.Modules.DependencyInjection.Models;
using InterviewPlayground.Modules.Services;

namespace InterviewPlayground.Modules.DependencyInjection.Services;

public  class OrderService
{
    private readonly EmailService _emailService;

    public OrderService()
    {
        _emailService = new EmailService();
    }

    public void PlaceOrder(Order order)
    {
        Console.WriteLine("Order Placed Successfully.");

        _emailService.SendEmail(order.Email, $"Hi {order.CustomerName}, your order #{order.Id} has been placed.");
    }
}