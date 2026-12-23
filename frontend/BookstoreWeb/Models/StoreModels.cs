namespace BookstoreWeb.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string? CoverUrl { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

public class CartItem
{
    public Book Book { get; set; } = new();
    public int Quantity { get; set; } = 1;
}

public class CreateOrderRequest
{
    public string CustomerName { get; set; } = "";
    public List<CreateOrderItemRequest> Items { get; set; } = [];
}

public class CreateOrderItemRequest
{
    public int BookId { get; set; }
    public int Quantity { get; set; }
}

public class OrderResponse
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; }
    public decimal TotalPrice { get; set; }
    public List<OrderItemResponse> Items { get; set; } = [];
}

public class OrderItemResponse
{
    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}