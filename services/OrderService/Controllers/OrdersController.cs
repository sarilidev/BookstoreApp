using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Clients;
using OrderService.Data;
using OrderService.DTOs;
using OrderService.Models;

namespace OrderService.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _db;
    private readonly BookServiceClient _bookServiceClient;

    public OrdersController(OrderDbContext db, BookServiceClient bookServiceClient)
    {
        _db = db;
        _bookServiceClient = bookServiceClient;
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var order = new Order
        {
            CustomerName = request.CustomerName.Trim()
        };

        foreach (var item in request.Items)
        {
            BookDetailsResponse? book;

            try
            {
                book = await _bookServiceClient.GetBookAsync(item.BookId, cancellationToken);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    error = "Book Service is currently unavailable."
                });
            }
            catch (TaskCanceledException)
                when (!cancellationToken.IsCancellationRequested)
            {
                return StatusCode(503, new
                {
                    error = "Book Service timed out."
                });
            }

            if (book is null)
            {
                return BadRequest(new
                {
                    error = $"Book {item.BookId} does not exist."
                });
            }

            if (book.StockQuantity < item.Quantity)
            {
                return BadRequest(new
                {
                    error = $"Not enough stock for {book.Title}."
                });
            }

            order.Items.Add(new OrderItem
            {
                BookId = book.Id,
                BookTitle = book.Title,
                Quantity = item.Quantity,
                UnitPrice = book.Price
            });
        }

        order.TotalPrice = order.Items.Sum(item => item.UnitPrice * item.Quantity);

        _db.Orders.Add(order);

        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, OrderResponse.CreateResponse(order)
        );
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        return order is null ? NotFound() : Ok(OrderResponse.CreateResponse(order));
    }
}