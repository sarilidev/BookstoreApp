using OrderService.Models;

namespace OrderService.DTOs;

public record CreateOrderRequest(
    string CustomerName,
    List<CreateOrderItemRequest> Items
);

public record CreateOrderItemRequest(
    int BookId,
    int Quantity
);

public record BookDetailsResponse(
    int Id,
    string Title,
    decimal Price,
    int StockQuantity
);

public record OrderItemResponse(
    int BookId,
    string BookTitle,
    int Quantity,
    decimal UnitPrice
);

public record OrderResponse(
    int Id,
    string CustomerName,
    DateTime CreatedAtUtc,
    decimal TotalPrice,
    List<OrderItemResponse> Items
)
{
    public static OrderResponse CreateResponse(Order order)
    {
        return new OrderResponse(
            order.Id,
            order.CustomerName,
            order.CreatedAtUtc,
            order.TotalPrice,
            order.Items.Select(i => new OrderItemResponse(
                i.BookId,
                i.BookTitle,
                i.Quantity,
                i.UnitPrice
            )).ToList()
        );
    }
}