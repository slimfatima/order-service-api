public class PaymentHandler : IEventHandler<OrderPlacedEvent>
{
    public async Task Handle(OrderPlacedEvent e)
    {
        Console.WriteLine($"Payment processed for {e.OrderId}");
        await Task.Delay(200);
    }
}

public class NotificationHandler : IEventHandler<OrderPlacedEvent>
{
    public async Task Handle(OrderPlacedEvent e)
    {
        Console.WriteLine($"Notification sent for {e.OrderId}");
        await Task.CompletedTask;
    }
}
