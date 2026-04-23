using Microsoft.EntityFrameworkCore;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly IEventPublisher _publisher;

    public OrderService(AppDbContext context, IEventPublisher publisher)
    {
        _context = context;
        _publisher = publisher;
    }

    public async Task<Guid> CreateOrderAsync(CreateOrderRequest request)
    {
        var order = new Order();

        foreach (var item in request.Items)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null) throw new Exception("Product not found");
            if (product.Stock < item.Quantity) throw new Exception("Out of stock");

            product.Stock -= item.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity
            });
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        await _publisher.PublishAsync(new OrderPlacedEvent(order.Id));

        return order.Id;
    }
}
