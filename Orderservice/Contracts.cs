public class CreateOrderRequest
{
    public List<OrderItemDto> Items { get; set; }
}

public class OrderItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public interface IOrderService
{
    Task<Guid> CreateOrderAsync(CreateOrderRequest request);
}
