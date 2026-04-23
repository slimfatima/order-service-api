public record OrderPlacedEvent(Guid OrderId);

public interface IEventPublisher
{
    Task PublishAsync<T>(T @event);
}

public interface IEventHandler<T>
{
    Task Handle(T @event);
}

public class InMemoryEventPublisher : IEventPublisher
{
    private readonly IServiceProvider _provider;

    public InMemoryEventPublisher(IServiceProvider provider)
    {
        _provider = provider;
    }

    public async Task PublishAsync<T>(T @event)
    {
        var handlers = _provider.GetServices<IEventHandler<T>>();
        foreach (var handler in handlers)
        {
            await handler.Handle(@event);
        }
    }
}
