namespace OrderService.Models;

public class Order
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = "";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public decimal TotalPrice { get; set; }

    public List<OrderItem> Items { get; set; } = [];
}